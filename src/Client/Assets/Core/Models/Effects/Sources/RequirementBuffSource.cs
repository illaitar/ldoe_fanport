// PORTED_CLASS: Assets.Core.Models.Effects.Sources.RequirementBuffSource
using System;
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Amount.AmountContainer;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver;
using Assets.Core.Models.PlayerPerks.Views;
using UnityEngine;

namespace Assets.Core.Models.Effects.Sources
{
    public class RequirementBuffSource : IActivePerkSource
    {
        private const double EndTsTolerance = 1.0;
        private readonly GameManager _manager;
        private readonly List<ConditionalBuffEntry> _entries = new List<ConditionalBuffEntry>();
        private bool _tickSubscribed;
        private Action<ActiveItemPerkInfo> _onActivated;
        private Action<string, int> _onEnded;

        // PORTED_RVA: 0x5ddf89c
        public RequirementBuffSource(GameManager manager)
        {
            _manager = manager;
        }

        // PORTED_RVA: 0x5de7eac
        public void Attach(Action<ActiveItemPerkInfo> onActivated, Action<string, int> onEnded)
        {
            _onActivated = onActivated;
            _onEnded = onEnded;
            ClearEntries();
            double now = _manager.TsNow.Now;

            foreach (KeyValuePair<string, PlayerBuffView> pair in _manager.References.PlayerPerkViews.Buffs)
            {
                string buffId = pair.Key;
                PlayerBuffView buffView = pair.Value;
                if (!buffView.IsHudPermanent || !buffView.PerkGroup.HasValue)
                {
                    continue;
                }
                if (!ConditionalBuffEntry.TryGetRequirement(_manager.References.Requirements, buffId, buffView, out IRequirement requirement))
                {
                    continue;
                }

                IRequirementObserver observer = FactoryManager.Factory.Build<IRequirementObserver>(
                    requirement.Type,
                    new object[] { _manager.Player, requirement });

                if (observer is EmptyRequirementObserver && requirement.Type != "true")
                {
                    Debug.LogWarning($"[RequirementBuffSource] Для условия '{buffView.RequirementId}' ({requirement.Type}) нет наблюдателя, бафф '{buffId}' не будет обновляться");
                }

                ConditionalBuffEntry entry = new ConditionalBuffEntry(buffId, buffView, requirement, observer);
                if (!string.IsNullOrEmpty(buffView.AmountId)
                    && _manager.References.Amounts.TryGetValue(buffView.AmountId, out IAmountContainer amountContainer))
                {
                    entry.Timer = amountContainer.Amount;
                }

                entry.IsActive = requirement.Check(_manager.Player, null);
                if (entry.IsActive)
                {
                    UpdateTimer(entry, now, false);
                }

                _entries.Add(entry);
                observer.Changed += OnRequirementChanged;
                observer.Attach();
            }

            UpdateTickSubscription();
        }

        // PORTED_RVA: 0x5de8f28
        public void Detach()
        {
            ClearEntries();
        }

        // PORTED_RVA: 0x5de8f2c
        public void AddActive(List<ActiveItemPerkInfo> buffer)
        {
            double now = _manager.TsNow.Now;
            foreach (ConditionalBuffEntry entry in _entries)
            {
                if (entry.IsActive)
                {
                    buffer.Add(BuildInfo(entry, now));
                }
            }
        }

        // PORTED_RVA: 0x5de8a40
        private void ClearEntries()
        {
            foreach (ConditionalBuffEntry entry in _entries)
            {
                entry.Observer.Changed -= OnRequirementChanged;
                entry.Observer.Detach();
            }
            _entries.Clear();
            SetTickSubscribed(false);
        }

        // PORTED_RVA: 0x5de93d0
        private void OnRequirementChanged(IRequirementObserver observer)
        {
            foreach (ConditionalBuffEntry entry in _entries)
            {
                if (entry.Observer == observer)
                {
                    Refresh(entry);
                    break;
                }
            }
        }

        // PORTED_RVA: 0x5de9514
        private void Refresh(ConditionalBuffEntry entry)
        {
            bool isActive = entry.Requirement.Check(_manager.Player, null);
            if (isActive == entry.IsActive)
            {
                return;
            }

            double now = _manager.TsNow.Now;
            entry.IsActive = isActive;
            if (isActive)
            {
                UpdateTimer(entry, now, true);
                _onActivated(BuildInfo(entry, now));
            }
            else
            {
                entry.EndTs = 0.0;
                _manager.Player.BuffProgress.Clear(entry.Id);
                _onEnded(entry.Id, 0);
            }

            UpdateTickSubscription();
        }

        // PORTED_RVA: 0x5de9748
        private void OnTick()
        {
            double now = _manager.TsNow.Now;
            foreach (ConditionalBuffEntry entry in _entries)
            {
                if (!entry.IsActive || entry.Timer == null)
                {
                    continue;
                }

                double endTs = GetEndTs(entry, now);
                if (Math.Abs(endTs - entry.EndTs) <= EndTsTolerance)
                {
                    continue;
                }

                if (endTs > entry.EndTs)
                {
                    _manager.Player.BuffProgress.SetStartTs(entry.Id, now);
                }

                UpdateTimer(entry, now, false);
                _onActivated(BuildInfo(entry, now));
            }
        }

        // PORTED_RVA: 0x5de8d0c
        private void UpdateTimer(ConditionalBuffEntry entry, double now, bool restart)
        {
            entry.EndTs = GetEndTs(entry, now);
            if (entry.EndTs <= now)
            {
                entry.EndTs = 0.0;
                return;
            }

            if (restart || !_manager.Player.BuffProgress.TryGetStartTs(entry.Id, out double startTs) || startTs >= entry.EndTs)
            {
                startTs = now;
                _manager.Player.BuffProgress.SetStartTs(entry.Id, now);
            }

            entry.TotalSeconds = entry.EndTs - startTs;
        }

        // PORTED_RVA: 0x5de9a54
        private double GetEndTs(ConditionalBuffEntry entry, double now)
        {
            if (entry.Timer == null)
            {
                return 0.0;
            }
            double remaining = entry.Timer.Generate(_manager.Player, null);
            return remaining > 0.0 ? now + remaining : 0.0;
        }

        // PORTED_RVA: 0x5de8de0
        private void UpdateTickSubscription()
        {
            bool needTick = false;
            foreach (ConditionalBuffEntry entry in _entries)
            {
                if (entry.IsActive && entry.Timer != null)
                {
                    needTick = true;
                    break;
                }
            }
            SetTickSubscribed(needTick);
        }

        // PORTED_RVA: 0x5de92a8
        private void SetTickSubscribed(bool subscribed)
        {
            if (_tickSubscribed == subscribed)
            {
                return;
            }
            _tickSubscribed = subscribed;
            if (subscribed)
            {
                _manager.ModelView.SecondsRate.OnTick += OnTick;
            }
            else
            {
                _manager.ModelView.SecondsRate.OnTick -= OnTick;
            }
        }

        // PORTED_RVA: 0x5de91c4
        private static ActiveItemPerkInfo BuildInfo(ConditionalBuffEntry entry, double now)
        {
            if (entry.EndTs > now)
            {
                return new ActiveItemPerkInfo(entry.Id, 0, entry.EndTs - now, entry.TotalSeconds, entry.EndTs, entry.Group, entry.View, false);
            }
            return new ActiveItemPerkInfo(entry.Id, 0, 0.0, 0.0, 0.0, entry.Group, entry.View, true);
        }
    }
}

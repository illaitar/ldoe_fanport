// PORTED_CLASS: Assets.Core.Models.Effects.Sources.DogPerksSource
using System;
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.PlayerPerks.Views;
using Assets.Core.Models.Resources;

namespace Assets.Core.Models.Effects.Sources
{
    public class DogPerksSource : IActivePerkSource
    {
        private const string FeedResourceId = "dog_enclosure_feed_ts";
        private readonly GameManager _manager;
        private readonly List<ConditionalBuffEntry> _entries = new List<ConditionalBuffEntry>();
        private Action<ActiveItemPerkInfo> _onActivated;
        private Action<string, int> _onEnded;
        private IResource _feedResource;
        private double _totalSeconds;
        private bool _tickSubscribed;

        // PORTED_RVA: 0x5ddf764
        public DogPerksSource(GameManager manager)
        {
            _manager = manager;
        }

        // PORTED_RVA: 0x5de3798
        public void Attach(Action<ActiveItemPerkInfo> onActivated, Action<string, int> onEnded)
        {
            _onActivated = onActivated;
            _onEnded = onEnded;
            _entries.Clear();

            foreach (PlayerBuffView buffView in _manager.References.PlayerPerkViews.Buffs.Values)
            {
                if (!string.IsNullOrEmpty(buffView.DogPerkResourceId)
                    && buffView.PerkGroup.HasValue
                    && ConditionalBuffEntry.TryGetRequirement(_manager.References.Requirements, buffView.DogPerkResourceId, buffView, out IRequirement requirement))
                {
                    _entries.Add(new ConditionalBuffEntry(buffView.DogPerkResourceId, buffView, requirement));
                }
            }

            if (!_manager.Player.Resources.TryGetValue(FeedResourceId, out _feedResource))
            {
                return;
            }

            _feedResource.AmountChanged += OnFeedChanged;
            foreach (ConditionalBuffEntry entry in _entries)
            {
                if (_manager.Player.Resources.TryGetValue(entry.Id, out IResource resource))
                {
                    resource.AmountChanged += OnPerkResourceChanged;
                }
            }

            double now = _manager.TsNow.Now;
            bool isFed = IsFed(now);
            if (isFed)
            {
                _totalSeconds = ResolveTotalSeconds(_feedResource.GetAmount(), now);
                EnsureTickSubscribed();
            }

            foreach (ConditionalBuffEntry entry in _entries)
            {
                entry.IsActive = isFed && entry.Requirement.Check(_manager.Player, null);
            }
        }

        // PORTED_RVA: 0x5de4348
        public void Detach()
        {
            if (_feedResource != null)
            {
                _feedResource.AmountChanged -= OnFeedChanged;
            }

            foreach (ConditionalBuffEntry entry in _entries)
            {
                if (_manager.Player.Resources.TryGetValue(entry.Id, out IResource resource))
                {
                    resource.AmountChanged -= OnPerkResourceChanged;
                }
            }

            EnsureTickUnsubscribed();
            _entries.Clear();
            _feedResource = null;
        }

        // PORTED_RVA: 0x5de47c4
        public void AddActive(List<ActiveItemPerkInfo> buffer)
        {
            if (_feedResource == null)
            {
                return;
            }

            double now = _manager.TsNow.Now;
            foreach (ConditionalBuffEntry entry in _entries)
            {
                if (entry.IsActive)
                {
                    buffer.Add(BuildInfo(entry, now));
                }
            }
        }

        // PORTED_RVA: 0x5de4bc4
        private void OnFeedChanged(IResource resource, double oldValue, double newValue)
        {
            double now = _manager.TsNow.Now;
            if (newValue <= now)
            {
                EndAll();
                return;
            }

            _manager.Player.BuffProgress.SetStartTs(FeedResourceId, now);
            _totalSeconds = newValue - now;
            EnsureTickSubscribed();

            foreach (ConditionalBuffEntry entry in _entries)
            {
                if (entry.Requirement.Check(_manager.Player, null))
                {
                    entry.IsActive = true;
                    _onActivated(BuildInfo(entry, now));
                }
                else if (entry.IsActive)
                {
                    entry.IsActive = false;
                    _onEnded(entry.Id, 0);
                }
            }
        }

        // PORTED_RVA: 0x5de5120
        private void OnPerkResourceChanged(IResource resource, double oldValue, double newValue)
        {
            foreach (ConditionalBuffEntry entry in _entries)
            {
                if (entry.Id != resource.Id)
                {
                    continue;
                }

                double now = _manager.TsNow.Now;
                bool isActive = IsFed(now) && entry.Requirement.Check(_manager.Player, null);
                if (isActive != entry.IsActive)
                {
                    entry.IsActive = isActive;
                    if (isActive)
                    {
                        _onActivated(BuildInfo(entry, now));
                    }
                    else
                    {
                        _onEnded(entry.Id, 0);
                    }
                }
                break;
            }
        }

        // PORTED_RVA: 0x5de4110
        private bool IsFed(double now)
        {
            return _feedResource.GetAmount() > now;
        }

        // PORTED_RVA: 0x5de550c
        private void OnTick()
        {
            if (!IsFed(_manager.TsNow.Now))
            {
                EndAll();
            }
        }

        // PORTED_RVA: 0x5de4f78
        private void EndAll()
        {
            _manager.Player.BuffProgress.Clear(FeedResourceId);
            EnsureTickUnsubscribed();
            foreach (ConditionalBuffEntry entry in _entries)
            {
                if (entry.IsActive)
                {
                    entry.IsActive = false;
                    _onEnded(entry.Id, 0);
                }
            }
        }

        // PORTED_RVA: 0x5de41cc
        private double ResolveTotalSeconds(double endTs, double now)
        {
            if (!_manager.Player.BuffProgress.TryGetStartTs(FeedResourceId, out double startTs) || startTs >= endTs)
            {
                startTs = now;
                _manager.Player.BuffProgress.SetStartTs(FeedResourceId, now);
            }
            return endTs - startTs;
        }

        // PORTED_RVA: 0x5de4a68
        private ActiveItemPerkInfo BuildInfo(ConditionalBuffEntry entry, double now)
        {
            double endTs = _feedResource.GetAmount();
            double remaining = Math.Max(0.0, endTs - now);
            return new ActiveItemPerkInfo(entry.Id, 0, remaining, _totalSeconds, endTs, entry.Group, entry.View, false);
        }

        // PORTED_RVA: 0x5de4294
        private void EnsureTickSubscribed()
        {
            if (_tickSubscribed)
            {
                return;
            }
            _tickSubscribed = true;
            _manager.ModelView.SecondsRate.OnTick += OnTick;
        }

        // PORTED_RVA: 0x5de4714
        private void EnsureTickUnsubscribed()
        {
            if (!_tickSubscribed)
            {
                return;
            }
            _tickSubscribed = false;
            _manager.ModelView.SecondsRate.OnTick -= OnTick;
        }
    }
}

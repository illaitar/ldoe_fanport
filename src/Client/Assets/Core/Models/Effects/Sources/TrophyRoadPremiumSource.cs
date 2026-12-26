// PORTED_CLASS: Assets.Core.Models.Effects.Sources.TrophyRoadPremiumSource
using System;
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.TrophyRoad.Models;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.PlayerPerks.Views;

namespace Assets.Core.Models.Effects.Sources
{
    public class TrophyRoadPremiumSource : IActivePerkSource
    {
        private const string ProgressKey = "trophy_road_premium";
        private readonly GameManager _manager;
        private readonly List<ConditionalBuffEntry> _entries = new List<ConditionalBuffEntry>();
        private Action<ActiveItemPerkInfo> _onActivated;
        private Action<string, int> _onEnded;
        private ITrophyRoadModel _trophyRoad;
        private bool _isPremium;
        private bool _isPremiumPlus;
        private long _premiumEndMs;
        private double _totalSeconds;

        // PORTED_RVA: 0x5ddf800
        public TrophyRoadPremiumSource(GameManager manager)
        {
            _manager = manager;
        }

        // PORTED_RVA: 0x5decf84
        public void Attach(Action<ActiveItemPerkInfo> onActivated, Action<string, int> onEnded)
        {
            _onActivated = onActivated;
            _onEnded = onEnded;
            _entries.Clear();

            foreach (KeyValuePair<string, PlayerBuffView> pair in _manager.References.PlayerPerkViews.Buffs)
            {
                if (pair.Value.IsTrophyRoadPremium
                    && pair.Value.PerkGroup.HasValue
                    && ConditionalBuffEntry.TryGetRequirement(_manager.References.Requirements, pair.Key, pair.Value, out IRequirement requirement))
                {
                    _entries.Add(new ConditionalBuffEntry(pair.Key, pair.Value, requirement));
                }
            }

            _trophyRoad = _manager.Player.TrophyRoad;
            _trophyRoad.PremiumStateChanged += OnPremiumStateChanged;
            (bool isPremium, bool isPremiumPlus, long endMs) = _trophyRoad.GetRawPremiumData();
            _isPremium = isPremium;
            _isPremiumPlus = isPremiumPlus;

            if (!isPremium)
            {
                _manager.Player.BuffProgress.Clear(ProgressKey);
                return;
            }

            _premiumEndMs = endMs;
            double now = _manager.TsNow.Now;
            _totalSeconds = ResolveTotalSeconds(endMs * 0.001, now);
            foreach (ConditionalBuffEntry entry in _entries)
            {
                entry.IsActive = entry.Requirement.Check(_manager.Player, null);
            }
        }

        // PORTED_RVA: 0x5ded754
        public void Detach()
        {
            if (_trophyRoad != null)
            {
                _trophyRoad.PremiumStateChanged -= OnPremiumStateChanged;
            }
            _trophyRoad = null;
            _entries.Clear();
        }

        // PORTED_RVA: 0x5ded8a4
        public void AddActive(List<ActiveItemPerkInfo> buffer)
        {
            if (_trophyRoad == null)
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

        // PORTED_RVA: 0x5dedc3c
        private void OnPremiumStateChanged()
        {
            (bool isPremium, bool isPremiumPlus, long endMs) = _trophyRoad.GetRawPremiumData();
            if (!isPremium)
            {
                if (!_isPremium)
                {
                    return;
                }
            }
            else if (_isPremium && endMs == _premiumEndMs && isPremiumPlus == _isPremiumPlus)
            {
                return;
            }

            _isPremiumPlus = isPremiumPlus;
            _isPremium = isPremium;
            double now = _manager.TsNow.Now;
            bool endChanged = false;
            if (!isPremium)
            {
                _manager.Player.BuffProgress.Clear(ProgressKey);
                _premiumEndMs = 0L;
            }
            else
            {
                endChanged = endMs != _premiumEndMs;
                if (endChanged)
                {
                    _manager.Player.BuffProgress.SetStartTs(ProgressKey, now);
                    _totalSeconds = Math.Max(0.0, endMs * 0.001 - now);
                }
                _premiumEndMs = endMs;
            }

            foreach (ConditionalBuffEntry entry in _entries)
            {
                if (isPremium && entry.Requirement.Check(_manager.Player, null))
                {
                    if (!entry.IsActive || endChanged)
                    {
                        entry.IsActive = true;
                        _onActivated(BuildInfo(entry, now));
                    }
                }
                else if (entry.IsActive)
                {
                    entry.IsActive = false;
                    _onEnded(entry.Id, 0);
                }
            }
        }

        // PORTED_RVA: 0x5ded68c
        private double ResolveTotalSeconds(double endTs, double now)
        {
            if (!_manager.Player.BuffProgress.TryGetStartTs(ProgressKey, out double startTs) || startTs >= endTs)
            {
                startTs = now;
                _manager.Player.BuffProgress.SetStartTs(ProgressKey, now);
            }
            return endTs - startTs;
        }

        // PORTED_RVA: 0x5dedb48
        private ActiveItemPerkInfo BuildInfo(ConditionalBuffEntry entry, double now)
        {
            double endTs = _premiumEndMs * 0.001;
            double remaining = Math.Max(0.0, endTs - now);
            return new ActiveItemPerkInfo(entry.Id, 0, remaining, _totalSeconds, endTs, entry.Group, entry.View, false);
        }
    }
}

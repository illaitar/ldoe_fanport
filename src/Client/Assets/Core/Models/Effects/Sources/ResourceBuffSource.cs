// PORTED_CLASS: Assets.Core.Models.Effects.Sources.ResourceBuffSource
using System;
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.PlayerPerks;
using Assets.Core.Models.PlayerPerks.Views;
using Assets.Core.Models.Resources;

namespace Assets.Core.Models.Effects.Sources
{
    public class ResourceBuffSource : IActivePerkSource
    {
        private readonly GameManager _manager;
        private readonly Dictionary<string, PlayerBuffView> _resourceViews = new Dictionary<string, PlayerBuffView>();
        private readonly Dictionary<string, double> _activeTotalSeconds = new Dictionary<string, double>();
        private readonly List<string> _expired = new List<string>();
        private bool _tickSubscribed;
        private Action<ActiveItemPerkInfo> _onActivated;
        private Action<string, int> _onEnded;

        // PORTED_RVA: 0x5ddf584
        public ResourceBuffSource(GameManager manager)
        {
            _manager = manager;
        }

        // PORTED_RVA: 0x5de9b3c
        public void Attach(Action<ActiveItemPerkInfo> onActivated, Action<string, int> onEnded)
        {
            _onActivated = onActivated;
            _onEnded = onEnded;
            _resourceViews.Clear();

            foreach (PlayerBuffView buffView in _manager.References.PlayerPerkViews.Buffs.Values)
            {
                if (!string.IsNullOrEmpty(buffView.ResourceId) && buffView.PerkGroup.HasValue)
                {
                    _resourceViews[buffView.ResourceId] = buffView;
                }
            }

            double now = _manager.TsNow.Now;
            foreach (string resourceId in _resourceViews.Keys)
            {
                if (_manager.Player.Resources.TryGetValue(resourceId, out IResource resource))
                {
                    resource.AmountChanged += OnResourceChanged;
                    double endTs = resource.GetAmount();
                    if (endTs > now)
                    {
                        _activeTotalSeconds[resourceId] = ResolveTotalSeconds(resourceId, endTs, now);
                    }
                }
            }

            if (_activeTotalSeconds.Count > 0)
            {
                EnsureTickSubscribed();
            }
        }

        // PORTED_RVA: 0x5dea2e4
        public void Detach()
        {
            foreach (string resourceId in _resourceViews.Keys)
            {
                if (_manager.Player.Resources.TryGetValue(resourceId, out IResource resource))
                {
                    resource.AmountChanged -= OnResourceChanged;
                }
            }

            EnsureTickUnsubscribed();
            _activeTotalSeconds.Clear();
            _resourceViews.Clear();
        }

        // PORTED_RVA: 0x5dea6d4
        public void AddActive(List<ActiveItemPerkInfo> buffer)
        {
            double now = _manager.TsNow.Now;
            foreach (string resourceId in _activeTotalSeconds.Keys)
            {
                if (_manager.Player.Resources.TryGetValue(resourceId, out IResource resource))
                {
                    double endTs = resource.GetAmount();
                    double totalSeconds = _activeTotalSeconds[resourceId];
                    buffer.Add(BuildInfo(resourceId, endTs, totalSeconds, now));
                }
            }
        }

        // PORTED_RVA: 0x5deac68
        private void OnResourceChanged(IResource resource, double oldValue, double newValue)
        {
            double now = _manager.TsNow.Now;
            if (newValue <= now)
            {
                if (!_activeTotalSeconds.Remove(resource.Id))
                {
                    return;
                }
                _manager.Player.BuffProgress.Clear(resource.Id);
                _onEnded(resource.Id, 0);
                if (_activeTotalSeconds.Count == 0)
                {
                    EnsureTickUnsubscribed();
                }
                return;
            }

            _manager.Player.BuffProgress.SetStartTs(resource.Id, now);
            _activeTotalSeconds[resource.Id] = newValue - now;
            EnsureTickSubscribed();
            _onActivated(BuildInfo(resource.Id, newValue, _activeTotalSeconds[resource.Id], now));
        }

        // PORTED_RVA: 0x5deb184
        private void OnTick()
        {
            double now = _manager.TsNow.Now;
            _expired.Clear();

            foreach (string resourceId in _activeTotalSeconds.Keys)
            {
                if (!_manager.Player.Resources.TryGetValue(resourceId, out IResource resource)
                    || resource.GetAmount() <= now)
                {
                    _expired.Add(resourceId);
                }
            }

            if (_expired.Count == 0)
            {
                return;
            }

            foreach (string resourceId in _expired)
            {
                _activeTotalSeconds.Remove(resourceId);
                _manager.Player.BuffProgress.Clear(resourceId);
                _onEnded(resourceId, 0);
            }

            if (_activeTotalSeconds.Count == 0)
            {
                EnsureTickUnsubscribed();
            }
        }

        // PORTED_RVA: 0x5dea230
        private void EnsureTickSubscribed()
        {
            if (_tickSubscribed)
            {
                return;
            }
            _tickSubscribed = true;
            _manager.ModelView.SecondsRate.OnTick += OnTick;
        }

        // PORTED_RVA: 0x5dea624
        private void EnsureTickUnsubscribed()
        {
            if (!_tickSubscribed)
            {
                return;
            }
            _tickSubscribed = false;
            _manager.ModelView.SecondsRate.OnTick -= OnTick;
        }

        // PORTED_RVA: 0x5dea190
        private double ResolveTotalSeconds(string resourceId, double endTs, double now)
        {
            if (!_manager.Player.BuffProgress.TryGetStartTs(resourceId, out double startTs) || startTs >= endTs)
            {
                startTs = now;
                _manager.Player.BuffProgress.SetStartTs(resourceId, now);
            }
            return endTs - startTs;
        }

        // PORTED_RVA: 0x5deab18
        private ActiveItemPerkInfo BuildInfo(string resourceId, double endTs, double totalSeconds, double now)
        {
            _resourceViews.TryGetValue(resourceId, out PlayerBuffView buffView);
            ActivePerkView view = buffView != null
                ? new ActivePerkView(buffView.Icon, buffView.Caption, buffView.Description, null, buffView.ShowArrow)
                : null;
            ItemPerkGroup? group = buffView != null ? buffView.PerkGroup : null;
            double remaining = endTs - now;
            if (remaining < 0.0)
            {
                remaining = 0.0;
            }
            return new ActiveItemPerkInfo(resourceId, 0, remaining, totalSeconds, endTs, group, view, false);
        }
    }
}

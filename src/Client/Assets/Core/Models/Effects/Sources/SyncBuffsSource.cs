// PORTED_CLASS: Assets.Core.Models.Effects.Sources.SyncBuffsSource
using System;
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.PlayerPerks;
using Assets.Core.Models.Sync.Rating;
using LdoeClient.Models;

namespace Assets.Core.Models.Effects.Sources
{
    public class SyncBuffsSource : IActivePerkSource
    {
        private const string IdPrefix = "sync_buff_";
        private readonly GameManager _manager;
        private readonly Dictionary<string, SyncBuffState> _active = new Dictionary<string, SyncBuffState>();
        private readonly List<string> _expired = new List<string>();
        private Action<ActiveItemPerkInfo> _onActivated;
        private Action<string, int> _onEnded;
        private CharacterBuffsModel _buffsModel;
        private bool _tickSubscribed;

        // PORTED_RVA: 0x5ddf938
        public SyncBuffsSource(GameManager manager)
        {
            _manager = manager;
        }

        // PORTED_RVA: 0x5deb758
        public void Attach(Action<ActiveItemPerkInfo> onActivated, Action<string, int> onEnded)
        {
            _onActivated = onActivated;
            _onEnded = onEnded;
            _buffsModel = _manager.Player.Context.SyncModels?.UserModel?.BuffsModel;
            if (_buffsModel == null)
            {
                return;
            }

            double now = _manager.TsNow.Now;
            foreach (KeyValuePair<string, SyncBuffViewDescription> pair in _manager.References.SyncBuffViewDescriptions)
            {
                if (_buffsModel.TryGetModel(pair.Key, out BuffModel model) && !IsExpired(model.EndTs, now))
                {
                    string perkId = IdPrefix + pair.Key;
                    double totalSeconds = ResolveTotalSeconds(perkId, model.EndTs * 0.001, now);
                    _active[pair.Key] = CreateState(perkId, pair.Value, model, totalSeconds);
                }
            }

            _buffsModel.Updated += OnBuffsUpdated;
            if (_active.Count > 0)
            {
                EnsureTickSubscribed();
            }
        }

        // PORTED_RVA: 0x5dec010
        public void Detach()
        {
            if (_buffsModel != null)
            {
                _buffsModel.Updated -= OnBuffsUpdated;
            }
            EnsureTickUnsubscribed();
            _buffsModel = null;
            _active.Clear();
        }

        // PORTED_RVA: 0x5dec190
        public void AddActive(List<ActiveItemPerkInfo> buffer)
        {
            if (_buffsModel == null)
            {
                return;
            }

            double now = _manager.TsNow.Now;
            foreach (SyncBuffState state in _active.Values)
            {
                buffer.Add(BuildInfo(state, now));
            }
        }

        // PORTED_RVA: 0x5dec54c
        private void OnBuffsUpdated()
        {
            double now = _manager.TsNow.Now;
            foreach (KeyValuePair<string, SyncBuffViewDescription> pair in _manager.References.SyncBuffViewDescriptions)
            {
                bool wasActive = _active.TryGetValue(pair.Key, out SyncBuffState state);
                if (!_buffsModel.TryGetModel(pair.Key, out BuffModel model) || IsExpired(model.EndTs, now))
                {
                    if (wasActive)
                    {
                        End(pair.Key, state);
                    }
                    continue;
                }

                string perkId;
                double totalSeconds;
                if (wasActive)
                {
                    if (state.Level == model.Level && state.EndMs == model.EndTs)
                    {
                        continue;
                    }
                    perkId = state.PerkId;
                    totalSeconds = state.TotalSeconds;
                    if (model.EndTs > state.EndMs)
                    {
                        _manager.Player.BuffProgress.SetStartTs(perkId, now);
                        totalSeconds = Math.Max(0.0, model.EndTs * 0.001 - now);
                    }
                }
                else
                {
                    perkId = IdPrefix + pair.Key;
                    _manager.Player.BuffProgress.SetStartTs(perkId, now);
                    totalSeconds = Math.Max(0.0, model.EndTs * 0.001 - now);
                }

                state = CreateState(perkId, pair.Value, model, totalSeconds);
                _active[pair.Key] = state;
                _onActivated(BuildInfo(state, now));
            }

            if (_active.Count > 0)
            {
                EnsureTickSubscribed();
            }
            else
            {
                EnsureTickUnsubscribed();
            }
        }

        // PORTED_RVA: 0x5decb70
        private void OnTick()
        {
            double now = _manager.TsNow.Now;
            _expired.Clear();

            foreach (KeyValuePair<string, SyncBuffState> pair in _active)
            {
                if (IsExpired(pair.Value.EndMs, now))
                {
                    _expired.Add(pair.Key);
                }
            }

            foreach (string id in _expired)
            {
                End(id, _active[id]);
            }

            if (_active.Count == 0)
            {
                EnsureTickUnsubscribed();
            }
        }

        // PORTED_RVA: 0x5decac0
        private void End(string id, SyncBuffState state)
        {
            _active.Remove(id);
            _manager.Player.BuffProgress.Clear(state.PerkId);
            _onEnded(state.PerkId, 0);
        }

        // PORTED_RVA: 0x5debc7c
        private static bool IsExpired(long endMs, double now)
        {
            return endMs * 0.001 <= now;
        }

        // PORTED_RVA: 0x5debf5c
        private void EnsureTickSubscribed()
        {
            if (_tickSubscribed)
            {
                return;
            }
            _tickSubscribed = true;
            _manager.ModelView.SecondsRate.OnTick += OnTick;
        }

        // PORTED_RVA: 0x5dec0e0
        private void EnsureTickUnsubscribed()
        {
            if (!_tickSubscribed)
            {
                return;
            }
            _tickSubscribed = false;
            _manager.ModelView.SecondsRate.OnTick -= OnTick;
        }

        // PORTED_RVA: 0x5debc98
        private double ResolveTotalSeconds(string perkId, double endTs, double now)
        {
            if (!_manager.Player.BuffProgress.TryGetStartTs(perkId, out double startTs) || startTs >= endTs)
            {
                _manager.Player.BuffProgress.SetStartTs(perkId, now);
                return Math.Max(0.0, endTs - now);
            }
            return endTs - startTs;
        }

        // PORTED_RVA: 0x5debd8c
        private static SyncBuffState CreateState(string perkId, SyncBuffViewDescription description, BuffModel model, double totalSeconds)
        {
            float amount = model.Level >= 0 && model.Level < description.Amounts.Count
                ? description.Amounts[model.Level]
                : 0f;
            ActivePerkView view = new ActivePerkView(
                description.Icon,
                description.Name,
                description.Description,
                new string[] { amount.ToString() });
            return new SyncBuffState(perkId, model.Level, model.EndTs, totalSeconds, view);
        }

        // PORTED_RVA: 0x5dec42c
        private static ActiveItemPerkInfo BuildInfo(SyncBuffState state, double now)
        {
            double endTs = state.EndMs * 0.001;
            double remaining = Math.Max(0.0, endTs - now);
            return new ActiveItemPerkInfo(state.PerkId, 0, remaining, state.TotalSeconds, endTs, ItemPerkGroup.General, state.View, false);
        }
    }
}

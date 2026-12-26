// PORTED_CLASS: Assets.Core.Models.Effects.Sources.ItemPerkEffectsSource
using System;
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Effect;
using Assets.Core.Models.PlayerPerks;
using UnityEngine.Pool;

namespace Assets.Core.Models.Effects.Sources
{
    public class ItemPerkEffectsSource : IActivePerkSource
    {
        private readonly GameManager _manager;
        private readonly HashSet<(string, int)> _activePlayerPerks = new HashSet<(string, int)>();
        private readonly HashSet<(string, int)> _activeCharacterPerks = new HashSet<(string, int)>();
        private readonly Dictionary<string, (string, ItemPerkGradeDescription)> _perkByEffectId = new Dictionary<string, (string, ItemPerkGradeDescription)>();
        private Effects _subscribedCharacterEffects;
        private Action<ActiveItemPerkInfo> _onActivated;
        private Action<string, int> _onEnded;

        // PORTED_RVA: 0x5ddf470
        public ItemPerkEffectsSource(GameManager manager)
        {
            _manager = manager;
        }

        // PORTED_RVA: 0x5de55dc
        public void Attach(Action<ActiveItemPerkInfo> onActivated, Action<string, int> onEnded)
        {
            _onActivated = onActivated;
            _onEnded = onEnded;
            BuildPerkIndex();
            _manager.Player.OnCharacterUpdated += OnCharacterUpdated;
            _manager.Player.Effects.OnAdded += OnPlayerEffectAdded;
            _manager.Player.Effects.OnRemoved += OnPlayerEffectRemoved;
            _manager.Player.Effects.OnEffectReset += OnPlayerEffectAdded;
            _activePlayerPerks.Clear();
            CollectActivePerkIds(_manager.Player.Effects, _activePlayerPerks);
            SubscribeToCharacterEffects(_manager.Player.Character.Effects);
        }

        // PORTED_RVA: 0x5de5f84
        public void Detach()
        {
            _manager.Player.OnCharacterUpdated -= OnCharacterUpdated;
            _manager.Player.Effects.OnAdded -= OnPlayerEffectAdded;
            _manager.Player.Effects.OnRemoved -= OnPlayerEffectRemoved;
            _manager.Player.Effects.OnEffectReset -= OnPlayerEffectAdded;
            UnsubscribeFromCharacterEffects();
            _perkByEffectId.Clear();
        }

        // PORTED_RVA: 0x5de628c
        public void AddActive(List<ActiveItemPerkInfo> buffer)
        {
            CollectActive(_manager.Player.Effects, buffer);
            CollectActive(_manager.Player.Character.Effects, buffer);
        }

        // PORTED_RVA: 0x5de62f8
        private void CollectActive(Effects effects, List<ActiveItemPerkInfo> buffer)
        {
            foreach (IEffect effect in effects)
            {
                if (TryBuildInfo(effect, out ActiveItemPerkInfo info))
                {
                    buffer.Add(info);
                }
            }
        }

        // PORTED_RVA: 0x5de5b6c
        private void CollectActivePerkIds(Effects effects, HashSet<(string, int)> activeSet)
        {
            foreach (IEffect effect in effects)
            {
                if (TryBuildInfo(effect, out ActiveItemPerkInfo info))
                {
                    activeSet.Add((info.PerkId, info.Grade));
                }
            }
        }

        // PORTED_RVA: 0x5de5e30
        private void SubscribeToCharacterEffects(Effects effects)
        {
            _subscribedCharacterEffects = effects;
            _subscribedCharacterEffects.OnAdded += OnCharacterEffectAdded;
            _subscribedCharacterEffects.OnRemoved += OnCharacterEffectRemoved;
            _subscribedCharacterEffects.OnEffectReset += OnCharacterEffectAdded;
            _activeCharacterPerks.Clear();
            CollectActivePerkIds(effects, _activeCharacterPerks);
        }

        // PORTED_RVA: 0x5de615c
        private void UnsubscribeFromCharacterEffects()
        {
            if (_subscribedCharacterEffects == null)
            {
                return;
            }
            _subscribedCharacterEffects.OnAdded -= OnCharacterEffectAdded;
            _subscribedCharacterEffects.OnRemoved -= OnCharacterEffectRemoved;
            _subscribedCharacterEffects.OnEffectReset -= OnCharacterEffectAdded;
            _subscribedCharacterEffects = null;
        }

        // PORTED_RVA: 0x5de6a1c
        private void OnCharacterUpdated()
        {
            using (CollectionPool<HashSet<(string, int)>, (string, int)>.Get(out HashSet<(string, int)> previous))
            {
                previous.UnionWith(_activeCharacterPerks);
                UnsubscribeFromCharacterEffects();
                SubscribeToCharacterEffects(_manager.Player.Character.Effects);

                foreach ((string perkId, int grade) in previous)
                {
                    if (!_activeCharacterPerks.Contains((perkId, grade)))
                    {
                        _onEnded(perkId, grade);
                    }
                }

                foreach (IEffect effect in _manager.Player.Character.Effects)
                {
                    if (TryBuildInfo(effect, out ActiveItemPerkInfo info)
                        && !previous.Contains((info.PerkId, info.Grade)))
                    {
                        _onActivated(info);
                    }
                }
            }
        }

        // PORTED_RVA: 0x5de6ff4
        private void OnPlayerEffectAdded(IEffect effect)
        {
            HandleEffectAdded(effect, _activePlayerPerks);
        }

        // PORTED_RVA: 0x5de70e4
        private void OnPlayerEffectRemoved(IEffect effect)
        {
            HandleEffectRemoved(effect, _activePlayerPerks);
        }

        // PORTED_RVA: 0x5de72d8
        private void OnCharacterEffectAdded(IEffect effect)
        {
            HandleEffectAdded(effect, _activeCharacterPerks);
        }

        // PORTED_RVA: 0x5de72e0
        private void OnCharacterEffectRemoved(IEffect effect)
        {
            HandleEffectRemoved(effect, _activeCharacterPerks);
        }

        // PORTED_RVA: 0x5de6ffc
        private void HandleEffectAdded(IEffect effect, HashSet<(string, int)> activeSet)
        {
            if (!TryBuildInfo(effect, out ActiveItemPerkInfo info))
            {
                return;
            }
            activeSet.Add((info.PerkId, info.Grade));
            _onActivated(info);
        }

        // PORTED_RVA: 0x5de70ec
        private void HandleEffectRemoved(IEffect effect, HashSet<(string, int)> activeSet)
        {
            if (!_perkByEffectId.TryGetValue(effect.Description.Id, out (string perkId, ItemPerkGradeDescription grade) entry))
            {
                return;
            }
            activeSet.Remove((entry.perkId, entry.grade.Grade));
            _onEnded(entry.perkId, entry.grade.Grade);
        }

        // PORTED_RVA: 0x5de65f8
        private bool TryBuildInfo(IEffect effect, out ActiveItemPerkInfo info)
        {
            info = default;
            if (!(effect is ITimeEffect timeEffect))
            {
                return false;
            }
            if (!_perkByEffectId.TryGetValue(effect.Description.Id, out (string perkId, ItemPerkGradeDescription grade) entry))
            {
                return false;
            }

            float remaining = timeEffect.Duration - timeEffect.Progress;
            if (remaining < 0f)
            {
                remaining = 0f;
            }
            double now = _manager.TsNow.Now;
            ItemsPerkDescription perkDescription = _manager.References.ItemsPerks[entry.perkId];
            info = new ActiveItemPerkInfo(
                entry.perkId,
                entry.grade.Grade,
                remaining,
                timeEffect.Duration,
                now + remaining,
                perkDescription.Group);
            return true;
        }

        // PORTED_RVA: 0x5de5828
        private void BuildPerkIndex()
        {
            _perkByEffectId.Clear();
            foreach (KeyValuePair<string, ItemsPerkDescription> perkPair in _manager.References.ItemsPerks)
            {
                foreach (KeyValuePair<string, ItemPerkGradeDescription> gradePair in perkPair.Value.Grades)
                {
                    _perkByEffectId[gradePair.Key] = (perkPair.Key, gradePair.Value);
                }
            }
        }
    }
}

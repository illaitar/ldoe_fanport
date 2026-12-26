// PORTED_CLASS: LdoeClient.Models.Battle.CharacterHealthModel
using System;
using System.Collections.Generic;
using Framework.Legacy.Core.Now;
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Models.Fields;
using LdoeClient.Utils;
using Models.Model.CharacterDescription;
using Models.Model.HealthHistory;
using Models.Model.TimeEffect;

namespace LdoeClient.Models.Battle
{
    public class CharacterHealthModel : HealthHistoryModel
    {
        private readonly ITimeEffectsModel _timeEffectsModel;
        private readonly ILongField _radiationMaxHealthModifier;
        private readonly ILongField _maxHealth;
        private readonly INow _now;
        private readonly Dictionary<string, ITimeEffect> _timeEffects = new Dictionary<string, ITimeEffect>();
        private long _hotValue;
        private float _blockedPercent;

        // PORTED_RVA: 0x8a04460
        public event Action HotChanged;

        // PORTED_RVA: 0x8a04598
        public event Action CurrentMaxChanged;

        // PORTED_RVA: 0x8a05a9c
        public float BlockedPercent
        {
            get
            {
                return _blockedPercent;
            }
        }

        // PORTED_RVA: 0x8a05aa4
        protected override int BaseMax
        {
            get
            {
                return (int)_maxHealth.Value - (int)_radiationMaxHealthModifier.Value;
            }
        }

        // PORTED_RVA: 0x8a046d0
        public CharacterHealthModel(
            IEntity entity,
            ICharacterDescription characterDescription,
            IResourceField health,
            IHealthHistory healthHistory,
            ITimeEffectsModel timeEffectsModel,
            ILongField maxHealth,
            ILongField radiationMaxHealthModifier,
            INow now)
            : base(entity, characterDescription, health, healthHistory)
        {
            _timeEffectsModel = timeEffectsModel;
            _radiationMaxHealthModifier = radiationMaxHealthModifier;
            _now = now;
            _maxHealth = maxHealth;
        }

        // PORTED_RVA: 0x8a048cc
        private void UpdateBlocked()
        {
            if (_radiationMaxHealthModifier.Value == 0)
            {
                _blockedPercent = 0f;
                return;
            }

            long maxHealth = _maxHealth.Value;
            long modifier = _radiationMaxHealthModifier.Value;
            _blockedPercent = (float)Math.Abs(_radiationMaxHealthModifier.Value) / (float)(maxHealth - modifier);
        }

        // PORTED_RVA: 0x8a04b0c
        private void UpdateEffects()
        {
            long hotValue = 0;
            foreach (KeyValuePair<string, ITimeEffect> pair in _timeEffects)
            {
                ITimeEffect timeEffect = pair.Value;
                ITimeEffectDescription description = timeEffect.Description;
                long time = description.Time;
                long tickDamagePeriod = description.TickDamagePeriod;
                double duration = timeEffect.Ts - _now.Get;
                int count = (int)Math.Round((float)duration / (float)description.TickDamagePeriod);
                if (count > 0)
                {
                    int effectHot = -(count * description.TickDamage);
                    hotValue += effectHot;
                    if (_hotValue != hotValue)
                    {
                        ClientLogger.LogFormat(
                            LogChannel.TRASH,
                            "Update effect: {0} duration: {1} count: {2}/{3}, effectHot: {4} ",
                            description.Id,
                            duration,
                            count,
                            time / tickDamagePeriod,
                            effectHot);
                    }
                }
            }

            if (_hotValue != hotValue)
            {
                _hotValue = hotValue;
                _hotPercent = (float)_hotValue / (float)BaseMax;
                SetCurrentProgress();
                if (HotChanged != null)
                {
                    HotChanged();
                }
            }
        }

        // PORTED_RVA: 0x8a05440
        protected override void OnHealthChanged(string entityId, long oldAmount, long newAmount)
        {
            if (oldAmount != newAmount)
            {
                UpdateEffects();
            }

            base.OnHealthChanged(entityId, oldAmount, newAmount);
        }

        // PORTED_RVA: 0x8a055d0
        private void OnAdded(ITimeEffect timeEffect)
        {
            if (timeEffect.Description.TickDamageType.IsHealing)
            {
                _timeEffects.Add(timeEffect.Id, timeEffect);
                UpdateEffects();
            }
        }

        // PORTED_RVA: 0x8a05810
        private void OnRemoved(ITimeEffect timeEffect)
        {
            if (timeEffect.Description.TickDamageType.IsHealing)
            {
                _timeEffects.Remove(timeEffect.Id);
                UpdateEffects();
            }
        }

        // PORTED_RVA: 0x8a05a4c
        private void MaxHealthChanged(string entityId, long oldValue, long newValue)
        {
            _currentMax = MaxHealth;
            UpdateBlocked();
            SetCurrentProgress();
            if (CurrentMaxChanged != null)
            {
                CurrentMaxChanged();
            }
        }

        // PORTED_RVA: 0x8a05bb8
        public override void AddListeners()
        {
            base.AddListeners();
            UpdateBlocked();
            foreach (ITimeEffect timeEffect in _timeEffectsModel)
            {
                if (timeEffect.Description.TickDamageType.IsHealing)
                {
                    _timeEffects.Add(timeEffect.Id, timeEffect);
                }
            }

            UpdateEffects();
            SetCurrentProgress();
            _timeEffectsModel.Added += OnAdded;
            _timeEffectsModel.Removed += OnRemoved;
            _radiationMaxHealthModifier.ValueChanged += MaxHealthChanged;
            _maxHealth.ValueChanged += MaxHealthChanged;
        }

        // PORTED_RVA: 0x8a06430
        public override void RemoveListeners()
        {
            _timeEffectsModel.Added -= OnAdded;
            _timeEffectsModel.Removed -= OnRemoved;
            _radiationMaxHealthModifier.ValueChanged -= MaxHealthChanged;
            _maxHealth.ValueChanged -= MaxHealthChanged;
            _timeEffects.Clear();
            base.RemoveListeners();
        }
    }
}

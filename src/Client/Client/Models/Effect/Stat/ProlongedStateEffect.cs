// PORTED_CLASS: Client.Models.Effect.Stat.ProlongedStateEffect
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Effect;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Core.Models.Typed;
using Extensions;

namespace Client.Models.Effect.Stat
{
    public sealed class ProlongedStateEffect : Effect<ProlongedStateEffectDescription>, ITimeEffect, IEffect, ITyped, IModel, ISerializableObject
    {
        private readonly double _duration;
        private readonly double _prolongDuration;
        private double _tickElapsedTime;
        private double _elapsedTimeWithoutBeingProlonged;
        private double _effectTimeLeft;
        private StatEffectState _state;

        public float Duration
        {
            // PORTED_RVA: 0x4c71c34
            get => (float)(_duration + _prolongDuration);
        }

        public float Progress
        {
            // PORTED_RVA: 0x4c71c44
            get
            {
                if (_state == StatEffectState.BeingProlonged)
                {
                    return (float)_elapsedTimeWithoutBeingProlonged;
                }
                if (_state == StatEffectState.Decreasing)
                {
                    return (float)((double)Duration - _effectTimeLeft);
                }
                if (_state == StatEffectState.Ended)
                {
                    return (float)(_duration + _prolongDuration);
                }
                return 0f;
            }
        }

        // PORTED_RVA: 0x4c71c98
        public ProlongedStunModel StunModel { get; }

        // PORTED_RVA: 0x4c71ca0
        public ProlongedStateEffect(IEntity entity, ProlongedStateEffectDescription prolongedStateEffectDescription)
            : base(entity, prolongedStateEffectDescription)
        {
            _duration = prolongedStateEffectDescription.Duration.Generate(_entity, _arguments);
            _prolongDuration = _description.ProlongDuration.Generate(_entity, _arguments);
            StunModel = _description.Stun == null ? null : new ProlongedStunModel((CharacterModel)_entity, _description.Stun);
        }

        // PORTED_RVA: 0x4c71f90
        public ProlongedStateEffect(IEntity entity, ProlongedStateEffectDescription prolongedStateEffectDescription, IDictionary<string, object> initNode)
            : base(entity, prolongedStateEffectDescription)
        {
            _effectTimeLeft = initNode.GetDouble("time_left");
            _elapsedTimeWithoutBeingProlonged = initNode.GetDouble("elapsed_time_without_being_prolonged");
            _tickElapsedTime = initNode.GetDouble("elapsed_time");
            _state = (StatEffectState)initNode.GetInt("state", 0);
            StunModel = initNode.ContainsKey("stun")
                ? new ProlongedStunModel((CharacterModel)_entity, _description.Stun, initNode.GetNode("stun"))
                : null;
        }

        // PORTED_RVA: 0x4c72370
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x4c72374
        protected override void OnStop()
        {
            StunModel?.Stop();
        }

        // PORTED_RVA: 0x4c7242c
        public override void Init()
        {
        }

        // PORTED_RVA: 0x4c72430
        public override void Update(double dt)
        {
            if (_state == StatEffectState.Ended)
            {
                return;
            }

            _elapsedTimeWithoutBeingProlonged += dt;
            _tickElapsedTime += dt;
            StunModel?.Update(dt);
            if (_state == StatEffectState.Decreasing)
            {
                _effectTimeLeft -= dt;
            }

            double tickPeriod = _description.DamageTickPeriod.Generate(_entity, _arguments);
            if (_tickElapsedTime >= tickPeriod)
            {
                DamageCharacter();
                _tickElapsedTime = 0.0;
            }

            _state = UpdateState(_elapsedTimeWithoutBeingProlonged, _effectTimeLeft);
        }

        // PORTED_RVA: 0x4c72a48
        protected override void OnReset()
        {
            if (_state == StatEffectState.Ended)
            {
                return;
            }

            _elapsedTimeWithoutBeingProlonged = 0.0;
            _effectTimeLeft = _description.Duration.Generate(_entity, _arguments);
        }

        // PORTED_RVA: 0x4c72b1c
        protected override bool GetOverState()
        {
            return _state == StatEffectState.Ended;
        }

        // PORTED_RVA: 0x4c7295c
        private StatEffectState UpdateState(double newElapsedTime, double effectTimeLeft)
        {
            if (effectTimeLeft <= 0.0)
            {
                return StatEffectState.Ended;
            }

            double prolongDuration = _description.ProlongDuration.Generate(_entity, _arguments);
            return newElapsedTime <= prolongDuration ? StatEffectState.BeingProlonged : StatEffectState.Decreasing;
        }

        // PORTED_RVA: 0x4c7266c
        private void DamageCharacter()
        {
            CharacterModel character = (CharacterModel)_entity;
            if (character.IsDead)
            {
                return;
            }

            object owner = _arguments.Get<object>("owner", null);
            HitSource hitSource = owner == _entity.Context.Player ? HitSource.Player : _description.HitSource;
            int damage = Convert.ToInt32(_description.TickDamage.Generate(_entity, _arguments));
            int armorDamage = Convert.ToInt32(_description.TickArmorDamage.Generate(_entity, _arguments));
            character.StraightHit(damage, hitSource);
            character.ChangeArmorDurability(-armorDamage, true);
        }

        // PORTED_RVA: 0x4c72b2c
        public override string ToString()
        {
            return string.Format(
                "{0}: state({1}) duration({2}) timeProlonged({3}) effectTimeLeft({4}) tickElapsedTime({5})",
                _description.Id,
                _state,
                _duration,
                _elapsedTimeWithoutBeingProlonged,
                _effectTimeLeft,
                _tickElapsedTime);
        }

        // PORTED_RVA: 0x4c72d9c
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("time_left", _effectTimeLeft);
            writer.NextValue();
            writer.WriteKeyValue("elapsed_time_without_being_prolonged", _elapsedTimeWithoutBeingProlonged);
            writer.NextValue();
            writer.WriteKeyValue("elapsed_time", _tickElapsedTime);
            writer.NextValue();
            writer.WriteKeyValue("state", (int)_state);
            if (StunModel != null)
            {
                writer.NextValue();
                writer.WriteKeyValue("stun", StunModel);
            }
            writer.WriteDictionaryEnd();
        }
    }
}

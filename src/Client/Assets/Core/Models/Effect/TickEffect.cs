// PORTED_CLASS: Assets.Core.Models.Effect.TickEffect
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.States;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.Effect
{
    public class TickEffect : Effect<TickEffectDescription>, ITimeEffect, IEffect, ITyped, IModel, ISerializableObject
    {
        private int _ticks;
        private double _elapsedTime;

        // PORTED_RVA: 0x5df554c
        // PORTED_RVA: 0x5df55e8
        public event Action OnTick;

        // PORTED_RVA: 0x5df5684
        public float Duration { get; }

        // PORTED_RVA: 0x5df568c
        public float Progress => (float)(_description.Time * _ticks / _description.TicksInc);

        // PORTED_RVA: 0x5df4340
        public TickEffect(IEntity entity, TickEffectDescription description)
            : base(entity, description)
        {
            _arguments.Set("ticks_count", 1);
            Duration = (float)(_description.Time * (int)(_description.Ticks.Generate(_entity, _arguments) / _description.TicksInc));
        }

        // PORTED_RVA: 0x5df4500
        public TickEffect(IEntity entity, TickEffectDescription description, IDictionary<string, object> initNode)
            : this(entity, description)
        {
            _elapsedTime = initNode.GetDouble("elapsed_time", 0.0);
            _ticks = initNode.GetInt("ticks", 0);
        }

        // PORTED_RVA: 0x5df56c0
        protected override bool GetOverState()
        {
            double totalTicks = _description.Ticks.Generate(_entity, _arguments);
            return double.IsInfinity(totalTicks) || _ticks >= (int)totalTicks;
        }

        // PORTED_RVA: 0x5df579c
        public override bool CheckApplyToEntity()
        {
            if (!base.CheckApplyToEntity())
            {
                return false;
            }
            IStates states = _entity.TryGet<IStates>("states");
            if (states != null)
            {
                if (_description.Tags.Contains("bleeding") && states["bleed_immune"].Activated)
                {
                    return false;
                }
                if (_description.Tags.Contains("slowing") && states["slow_immune"].Activated)
                {
                    return false;
                }
            }
            return true;
        }

        // PORTED_RVA: 0x5df5b28
        protected override void OnReset()
        {
        }

        // PORTED_RVA: 0x5df471c
        public override void Init()
        {
        }

        // PORTED_RVA: 0x5df5b2c
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x5df5b30
        public override void Update(double dt)
        {
            _elapsedTime += dt;
            double generatedTicks = _description.Ticks.Generate(_entity, _arguments);
            int totalTicks = double.IsInfinity(generatedTicks) ? int.MinValue : (int)generatedTicks;
            double time = _description.Time;
            while (_elapsedTime >= time)
            {
                if (_ticks >= totalTicks)
                {
                    return;
                }
                if (!_description.ContinueRequirement.Check(_entity, _arguments))
                {
                    _ticks = totalTicks;
                }
                else
                {
                    _ticks += _description.TicksInc;
                    _elapsedTime -= time;
                    Tick();
                }
            }
        }

        // PORTED_RVA: 0x5df5df8
        public int GetTicksLeft()
        {
            double generatedTicks = _description.Ticks.Generate(_entity, _arguments);
            int totalTicks = double.IsInfinity(generatedTicks) ? int.MinValue : (int)generatedTicks;
            int diff = totalTicks - _ticks;
            if (diff <= 0)
            {
                return 0;
            }
            int inc = _description.TicksInc < 2 ? 1 : _description.TicksInc;
            return diff / inc;
        }

        // PORTED_RVA: 0x5df5d10
        private void Tick()
        {
            _description.TickReward.Award(_entity, _arguments);
            OnTick?.Invoke();
        }

        // PORTED_RVA: 0x5df5efc
        protected override void OnStop()
        {
        }

        // PORTED_RVA: 0x5df5f00
        protected override void OnImmediateComplete()
        {
            _arguments.Set("ticks_count", GetTicksLeft());
            if (_description.ContinueRequirement.Check(_entity, _arguments))
            {
                _description.TickReward.Award(_entity, _arguments);
            }
        }

        // PORTED_RVA: 0x5df60cc
        public override string ToString()
        {
            return string.Format("{0}: ticks({1}) elapsed({2})", _description.Id, _ticks, _elapsedTime);
        }

        // PORTED_RVA: 0x5df617c
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("elapsed_time", _elapsedTime);
            writer.NextValue();
            writer.WriteKeyValue("ticks", _ticks);
            writer.WriteDictionaryEnd();
        }
    }
}

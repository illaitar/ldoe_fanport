// PORTED_CLASS: Assets.Core.Models.Effect.Effect`1
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Core.Models.Typed;

namespace Assets.Core.Models.Effect
{
    public abstract class Effect<T> : IEffect, ITyped, IModel, ISerializableObject where T : IEffectDescription
    {
        protected readonly T _description;
        protected readonly IEntity _entity;
        protected readonly Arguments.Arguments _arguments;
        private readonly string _type;
        private bool _isComplete;

        // PORTED_RVA: 0x85f1bf8
        // PORTED_RVA: 0x85f1ca8
        public event Action<IEffect> Reseted;

        // PORTED_RVA: 0x85f1d58
        public bool IsSerializable => _description.Serializable;

        // PORTED_RVA: 0x85f1dfc
        public bool IsOver => _isComplete || GetOverState() || RequiredStop();

        // PORTED_RVA: 0x85f1e38
        public string Type => _type;

        // PORTED_RVA: 0x85f1e40
        public IEntity Entity => _entity;

        // PORTED_RVA: 0x85f1e48
        public IEffectDescription Description => _description;

        // PORTED_RVA: 0x85f1e50
        protected Effect(IEntity entity, T description)
        {
            _entity = entity;
            _type = description.Type;
            _description = description;
            _arguments = new Arguments.Arguments();
            _arguments.AddEntity("player", _entity.Context.Player);
            _arguments.Set<IEntity>("location", _entity.Context.Location);
        }

        // PORTED_RVA: 0x85f20c0
        public virtual bool CheckApplyToEntity()
        {
            return _description.ApplyEffectRequirement.Check(_entity, _arguments);
        }

        // PORTED_RVA: 0x85f21e4
        public void Start()
        {
            _description.StartReward.Award(_entity, _arguments);
            OnStart();
        }

        // PORTED_RVA: 0x85f2328
        public void Stop()
        {
            _description.StopReward.Award(_entity, _arguments);
            OnStop();
            _isComplete = true;
        }

        // PORTED_RVA: 0x85f2478
        public void ResetToInitialState()
        {
            OnReset();
            Reseted?.Invoke(this);
        }

        // PORTED_RVA: 0x85f24b8
        public void SetExternalArguments(IReadOnlyArguments arguments)
        {
            foreach (KeyValuePair<string, object> pair in arguments)
            {
                _arguments.Set(pair.Key, pair.Value);
            }
        }

        // PORTED_RVA: 0x85f27d0
        public void ImmediateComplete()
        {
            OnImmediateComplete();
            _isComplete = true;
        }

        // PORTED_RVA: 0x85f27f8
        protected void SetCompleted()
        {
            _isComplete = true;
        }

        // PORTED_RVA: 0x85f2804
        protected virtual void OnImmediateComplete()
        {
        }

        // PORTED_RVA: 0x85f2808
        private bool RequiredStop()
        {
            return !_description.ContinueRequirement.Check(_entity, _arguments);
        }

        protected abstract void OnStart();

        public abstract void Update(double dt);

        protected abstract void OnStop();

        protected abstract void OnReset();

        public abstract void Init();

        protected abstract bool GetOverState();

        public abstract void Serialize(ISerializeWriter writer);
    }
}

// PORTED_CLASS: Assets.Core.Models.State.State`1
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Extensions;

namespace Assets.Core.Models.State
{
    public abstract class State<T> : IState, IModel, ISerializableObject where T : IStateDescription
    {
        private readonly IEntity _entity;
        private readonly T _description;
        private bool _activated;

        // PORTED_RVA: 0x7b802ec
        // PORTED_RVA: 0x7b80388
        public event StateHandler Changed;

        // PORTED_RVA: 0x7b80424
        public bool IsSerializable => _description.Serialized;

        // PORTED_RVA: 0x7b804c4
        public IStateDescription Description => _description;

        // PORTED_RVA: 0x7b804cc
        public bool Activated => _activated;

        // PORTED_RVA: 0x7b804d4
        protected State(IEntity entity, T description, IDictionary<string, object> initNode)
        {
            _entity = entity;
            _description = description;
            if (_description.Serialized)
            {
                _activated = initNode.GetBool("activated");
            }
            if (_description.ActivateOnCreate)
            {
                Activate(_entity);
            }
        }

        // PORTED_RVA: 0x7b80670
        public T GetDescription()
        {
            return _description;
        }

        // PORTED_RVA: 0x7b80678
        public void Activate(IEntity entity)
        {
            if (_activated)
            {
                return;
            }
            if (!_description.ActivateRequirement.Check(entity))
            {
                return;
            }
            _description.ActivateReward.Award(entity);
            OnActivate();
            _activated = true;
            CallChanged();
        }

        // PORTED_RVA: 0x7b808d8
        public void Deactivate(IEntity entity)
        {
            if (!_activated)
            {
                return;
            }
            if (!_description.DeactivateRequirement.Check(entity))
            {
                return;
            }
            _description.DeactivateReward.Award(entity);
            OnDeactivate();
            _activated = false;
            CallChanged();
        }

        protected abstract void OnActivate();

        protected abstract void OnDeactivate();

        // PORTED_RVA: 0x7b80b38
        public bool Check(IEntity entity)
        {
            return true;
        }

        // PORTED_RVA: 0x7b80b40
        private void CallChanged()
        {
            Changed?.Invoke(this);
        }

        // PORTED_RVA: 0x7b80b60
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            if (_description.Serialized)
            {
                writer.WriteKeyValue("activated", _activated);
            }
            writer.WriteDictionaryEnd();
        }
    }
}

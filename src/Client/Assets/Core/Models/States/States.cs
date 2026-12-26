// PORTED_CLASS: Assets.Core.Models.States.States
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Models.Description;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.State;
using Extensions;

namespace Assets.Core.Models.States
{
    public class States : IStates, IModel, ISerializableObject, IEnumerable<IState>, IEnumerable
    {
        private readonly IEntity _entity;
        private readonly IDictionary<string, IState> _states;

        // PORTED_RVA: 0x5bc3f90
        // PORTED_RVA: 0x5bc402c
        public event StatesHandler Changed;

        // PORTED_RVA: 0x5bc40c8
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5bc40d0
        public IState this[string key] => _states[key];

        // PORTED_RVA: 0x5bc4178
        public States(IEntity entity, Descriptions<IStateDescription> descriptions, IDictionary<string, object> initNode)
        {
            _entity = entity;
            _states = new Dictionary<string, IState>(descriptions.Count);
            foreach (IStateDescription description in descriptions.Values)
            {
                IState state = FactoryManager.Factory.Build<IState>(description.Type, _entity, description, initNode.TryGetNode(description.Id));
                AddState(state);
            }
        }

        // PORTED_RVA: 0x5bc4618
        private void AddState(IState state)
        {
            _states[state.Description.Id] = state;
            if (state.Description.Serialized)
            {
                state.Changed += OnStateChanged;
            }
        }

        // PORTED_RVA: 0x5bc4a44
        public bool ContainsKey(string key)
        {
            return _states.ContainsKey(key);
        }

        // PORTED_RVA: 0x5bc4af0
        private void OnStateChanged(IState state)
        {
            CallChanged();
        }

        // PORTED_RVA: 0x5bc4b30
        public void Activate(string stateId)
        {
            IState state = _states[stateId];
            if (!state.Activated)
            {
                state.Activate(_entity);
            }
        }

        // PORTED_RVA: 0x5bc4cc4
        public void Deactivate(string stateId)
        {
            IState state = _states[stateId];
            if (state.Activated)
            {
                state.Deactivate(_entity);
            }
        }

        // PORTED_RVA: 0x5bc4e58
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            bool hasPrevious = false;
            foreach (KeyValuePair<string, IState> pair in _states)
            {
                if (pair.Value.IsSerializable && pair.Value.Activated)
                {
                    if (hasPrevious)
                    {
                        writer.NextValue();
                    }
                    writer.WriteKeyValue(pair.Key, pair.Value);
                    hasPrevious = true;
                }
            }
            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x5bc4b10
        private void CallChanged()
        {
            Changed?.Invoke(this);
        }

        // PORTED_RVA: 0x5bc53d4
        public IEnumerator<IState> GetEnumerator()
        {
            return _states.Values.GetEnumerator();
        }

        // PORTED_RVA: 0x5bc54ec
        IEnumerator IEnumerable.GetEnumerator()
        {
            return _states.Values.GetEnumerator();
        }
    }
}

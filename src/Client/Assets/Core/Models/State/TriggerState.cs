// PORTED_CLASS: Assets.Core.Models.State.TriggerState
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;

namespace Assets.Core.Models.State
{
    public class TriggerState : IState, IModel, ISerializableObject
    {
        // PORTED_RVA: 0x5bc5ccc
        // PORTED_RVA: 0x5bc5d68
        public event StateHandler Changed;

        // PORTED_RVA: 0x5bc5c2c
        public bool IsSerializable => Description.Serialized;

        // PORTED_RVA: 0x5bc5e04
        // PORTED_RVA: 0x5bc5e0c
        public IStateDescription Description { get; private set; }

        // PORTED_RVA: 0x5bc5e14
        // PORTED_RVA: 0x5bc5e1c
        public bool Activated { get; private set; }

        // PORTED_RVA: 0x5bc5e24
        public TriggerState(IEntity entity, IStateDescription description, IDictionary<string, object> initNode)
        {
            Description = description;
            Activated = false;
        }

        // PORTED_RVA: 0x5bc5e5c
        public void Activate(IEntity entity)
        {
            CallChanged();
        }

        // PORTED_RVA: 0x5bc5e9c
        public void Deactivate(IEntity entity)
        {
            CallChanged();
        }

        // PORTED_RVA: 0x5bc5e7c
        protected void CallChanged()
        {
            Changed?.Invoke(this);
        }

        // PORTED_RVA: 0x5bc5ebc
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteDictionaryEnd();
        }
    }
}

// PORTED_CLASS: Assets.Core.Models.Property.Property
using Assets.Core.Any;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;

namespace Assets.Core.Models.Property
{
    public abstract class Property : IProperty, IModel, ISerializableObject
    {
        protected bool _isSerializable = true;

        // PORTED_RVA: 0x5c7fef4
        // PORTED_RVA: 0x5c7ff90
        public event PropertyHandler Changed;

        // PORTED_RVA: 0x5c7feec
        public bool IsSerializable => _isSerializable;

        // PORTED_RVA: 0x5c8002c
        protected void CallChanged()
        {
            Changed?.Invoke(this);
        }

        public abstract void Serialize(ISerializeWriter writer);

        // PORTED_RVA: 0x5c8004c
        protected Property()
        {
        }
    }
}

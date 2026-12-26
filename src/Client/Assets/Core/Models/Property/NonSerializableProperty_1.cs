// PORTED_CLASS: Assets.Core.Models.Property.NonSerializableProperty`1
using Assets.Core.Any;

namespace Assets.Core.Models.Property
{
    public sealed class NonSerializableProperty<T> : PrimitiveProperty<T>
    {
        // PORTED_RVA: 0x75c2080
        public NonSerializableProperty(T value) : base(value)
        {
            _isSerializable = false;
        }

        // PORTED_RVA: 0x75c20a4
        public override void Serialize(ISerializeWriter writer)
        {
        }
    }
}

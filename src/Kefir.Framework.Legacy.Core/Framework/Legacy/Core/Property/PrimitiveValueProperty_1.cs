// PORTED_CLASS: Framework.Legacy.Core.Property.PrimitiveValueProperty`1
using Framework.Legacy.Core.BinaryStream;
using Framework.Legacy.Core.ReplicationSettings;
using Framework.Legacy.Core.Value;

namespace Framework.Legacy.Core.Property
{
    public abstract class PrimitiveValueProperty<T> : PrimitiveProperty<T> where T : struct
    {
        protected readonly T _defaultValue;

        // PORTED_RVA: 0x773b4d0
        protected PrimitiveValueProperty(string id, T defaultValue)
            : base(id)
        {
            _defaultValue = defaultValue;
            _value = defaultValue;
        }

        // PORTED_RVA: 0x773b4f8
        public override IValue To(IReplicationSettings settings)
        {
            return _value.Equals(_defaultValue) ? _nullValue : ToValue(_value);
        }

        // PORTED_RVA: 0x773b594
        public override void ToBinary(IReplicationSettings settings, IBinaryWriteStream stream)
        {
            ToBinaryItem(settings, stream, _value);
        }
    }
}

// PORTED_CLASS: Framework.Legacy.Core.Property.NullableProperty`1
using Framework.Legacy.Core.BinaryStream;
using Framework.Legacy.Core.ReplicationSettings;
using Framework.Legacy.Core.Value;

namespace Framework.Legacy.Core.Property
{
    public abstract class NullableProperty<T> : PrimitiveProperty<T> where T : class
    {
        // PORTED_RVA: 0x75c4524
        protected NullableProperty(string id)
            : base(id)
        {
        }

        // PORTED_RVA: 0x75c4534
        public override IValue To(IReplicationSettings settings)
        {
            return _value == null ? _nullValue : ToValue(_value);
        }

        // PORTED_RVA: 0x75c4554
        public override void ToBinary(IReplicationSettings settings, IBinaryWriteStream stream)
        {
            bool hasValue = _value != null;
            stream.WriteBool(hasValue);
            if (hasValue)
            {
                ToBinaryItem(settings, stream, _value);
            }
        }

        // PORTED_RVA: 0x75c4640
        public override void FromBinary(IReplicationSettings settings, IBinaryReadStream stream)
        {
            if (stream.TryReadBool(out bool hasValue) && hasValue)
            {
                base.FromBinary(settings, stream);
            }
            else
            {
                UpdateItem(null);
            }
        }
    }
}

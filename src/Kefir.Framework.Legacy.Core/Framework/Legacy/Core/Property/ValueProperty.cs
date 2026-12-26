// PORTED_CLASS: Framework.Legacy.Core.Property.ValueProperty
using Framework.Legacy.Core.BinaryStream;
using Framework.Legacy.Core.ReplicationSettings;
using Framework.Legacy.Core.Value;

namespace Framework.Legacy.Core.Property
{
    public class ValueProperty : NullableProperty<IValue>
    {
        // PORTED_RVA: 0x88ed424
        public ValueProperty(string id)
            : base(id)
        {
        }

        // PORTED_RVA: 0x88ed47c
        protected override IValue ToValue(IValue value)
        {
            return value;
        }

        // PORTED_RVA: 0x88ed484
        protected override IValue FromValue(IValue value)
        {
            return value;
        }

        // PORTED_RVA: 0x88ed48c
        protected override void ToBinaryItem(IReplicationSettings settings, IBinaryWriteStream stream, IValue item)
        {
            stream.WriteByteArray(item.AsByteArray());
        }

        // PORTED_RVA: 0x88ed5ac
        protected override bool TryFromBinaryItem(IReplicationSettings settings, IBinaryReadStream stream, out IValue item)
        {
            if (stream.TryReadByteArray(out byte[] bytes))
            {
                item = new ByteArrayValue(bytes);
                return true;
            }

            item = _nullValue;
            return false;
        }
    }
}

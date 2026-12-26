// PORTED_CLASS: Framework.Legacy.Core.Property.ByteArrayProperty
using Framework.Legacy.Core.BinaryStream;
using Framework.Legacy.Core.ReplicationSettings;
using Framework.Legacy.Core.Value;

namespace Framework.Legacy.Core.Property
{
    public class ByteArrayProperty : NullableProperty<byte[]>
    {
        // PORTED_RVA: 0x88e7a04
        public ByteArrayProperty(string id)
            : base(id)
        {
        }

        // PORTED_RVA: 0x88e7a5c
        protected override byte[] FromValue(IValue value)
        {
            value.TryAsByteArray(out byte[] result);
            return result;
        }

        // PORTED_RVA: 0x88e7b0c
        protected override IValue ToValue(byte[] value)
        {
            return new ByteArrayValue(value);
        }

        // PORTED_RVA: 0x88e7b64
        protected override bool TryFromBinaryItem(IReplicationSettings settings, IBinaryReadStream stream, out byte[] item)
        {
            return stream.TryReadByteArray(out item);
        }

        // PORTED_RVA: 0x88e7c0c
        protected override void ToBinaryItem(IReplicationSettings settings, IBinaryWriteStream stream, byte[] item)
        {
            stream.WriteByteArray(item);
        }
    }
}

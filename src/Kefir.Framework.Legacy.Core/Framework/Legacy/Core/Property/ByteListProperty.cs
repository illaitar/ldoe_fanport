// PORTED_CLASS: Framework.Legacy.Core.Property.ByteListProperty
using Framework.Legacy.Core.BinaryStream;
using Framework.Legacy.Core.ReplicationSettings;
using Framework.Legacy.Core.Value;

namespace Framework.Legacy.Core.Property
{
    public class ByteListProperty : ListProperty<byte>
    {
        // PORTED_RVA: 0x88e7cb4
        public ByteListProperty(string id)
            : base(id)
        {
        }

        // PORTED_RVA: 0x88e7d0c
        protected override IValue ToValue(byte item)
        {
            return new ByteValue(item);
        }

        // PORTED_RVA: 0x88e7d64
        protected override byte FromValue(IValue value)
        {
            return value.AsByte(0);
        }

        // PORTED_RVA: 0x88e7e08
        protected override void ToBinaryItem(IReplicationSettings settings, IBinaryWriteStream stream, byte item)
        {
            stream.WriteByte(item);
        }

        // PORTED_RVA: 0x88e7eb0
        protected override bool TryFromBinaryItem(IReplicationSettings settings, IBinaryReadStream stream, out byte item)
        {
            return stream.TryReadByte(out item);
        }
    }
}

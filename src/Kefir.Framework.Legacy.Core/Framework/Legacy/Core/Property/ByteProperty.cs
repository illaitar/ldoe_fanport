// PORTED_CLASS: Framework.Legacy.Core.Property.ByteProperty
using Framework.Legacy.Core.BinaryStream;
using Framework.Legacy.Core.ReplicationSettings;
using Framework.Legacy.Core.Value;

namespace Framework.Legacy.Core.Property
{
    public class ByteProperty : PrimitiveValueProperty<byte>
    {
        // PORTED_RVA: 0x88e7f58
        public ByteProperty(string id, byte defaultValue = 0)
            : base(id, defaultValue)
        {
        }

        // PORTED_RVA: 0x88e7fb8
        protected override byte FromValue(IValue value)
        {
            return value.AsByte(_defaultValue);
        }

        // PORTED_RVA: 0x88e8064
        protected override IValue ToValue(byte value)
        {
            return new ByteValue(value);
        }

        // PORTED_RVA: 0x88e80bc
        protected override bool TryFromBinaryItem(IReplicationSettings settings, IBinaryReadStream stream, out byte item)
        {
            return stream.TryReadByte(out item);
        }

        // PORTED_RVA: 0x88e8164
        protected override void ToBinaryItem(IReplicationSettings settings, IBinaryWriteStream stream, byte item)
        {
            stream.WriteByte(item);
        }
    }
}

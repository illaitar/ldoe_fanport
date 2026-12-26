// PORTED_CLASS: Framework.Legacy.Core.Property.LongProperty
using Framework.Legacy.Core.BinaryStream;
using Framework.Legacy.Core.ReplicationSettings;
using Framework.Legacy.Core.Value;

namespace Framework.Legacy.Core.Property
{
    public class LongProperty : PrimitiveValueProperty<long>
    {
        // PORTED_RVA: 0x88eb748
        public LongProperty(string id, long defaultValue = 0L)
            : base(id, defaultValue)
        {
        }

        // PORTED_RVA: 0x88eb7a8
        protected override long FromValue(IValue value)
        {
            return value.AsLong(_defaultValue);
        }

        // PORTED_RVA: 0x88eb854
        protected override IValue ToValue(long value)
        {
            return new LongValue(value);
        }

        // PORTED_RVA: 0x88eb8ac
        protected override bool TryFromBinaryItem(IReplicationSettings settings, IBinaryReadStream stream, out long item)
        {
            return stream.TryReadLong(out item);
        }

        // PORTED_RVA: 0x88eb954
        protected override void ToBinaryItem(IReplicationSettings settings, IBinaryWriteStream stream, long item)
        {
            stream.WriteLong(item);
        }
    }
}

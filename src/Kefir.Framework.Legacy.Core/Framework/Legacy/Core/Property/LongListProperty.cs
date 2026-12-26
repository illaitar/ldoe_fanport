// PORTED_CLASS: Framework.Legacy.Core.Property.LongListProperty
using Framework.Legacy.Core.BinaryStream;
using Framework.Legacy.Core.ReplicationSettings;
using Framework.Legacy.Core.Value;

namespace Framework.Legacy.Core.Property
{
    public class LongListProperty : ListProperty<long>
    {
        // PORTED_RVA: 0x88eb4a4
        public LongListProperty(string id)
            : base(id)
        {
        }

        // PORTED_RVA: 0x88eb4fc
        protected override IValue ToValue(long item)
        {
            return new LongValue(item);
        }

        // PORTED_RVA: 0x88eb554
        protected override long FromValue(IValue value)
        {
            return value.AsLong(0L);
        }

        // PORTED_RVA: 0x88eb5f8
        protected override void ToBinaryItem(IReplicationSettings settings, IBinaryWriteStream stream, long item)
        {
            stream.WriteLong(item);
        }

        // PORTED_RVA: 0x88eb6a0
        protected override bool TryFromBinaryItem(IReplicationSettings settings, IBinaryReadStream stream, out long item)
        {
            return stream.TryReadLong(out item);
        }
    }
}

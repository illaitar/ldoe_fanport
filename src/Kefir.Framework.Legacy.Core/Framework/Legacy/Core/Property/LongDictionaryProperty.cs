// PORTED_CLASS: Framework.Legacy.Core.Property.LongDictionaryProperty
using Framework.Legacy.Core.BinaryStream;
using Framework.Legacy.Core.ReplicationSettings;
using Framework.Legacy.Core.Value;

namespace Framework.Legacy.Core.Property
{
    public class LongDictionaryProperty : PrimitiveDictionaryProperty<long>
    {
        // PORTED_RVA: 0x88eb200
        public LongDictionaryProperty(string id)
            : base(id)
        {
        }

        // PORTED_RVA: 0x88eb258
        protected override IValue ToValue(long item)
        {
            return new LongValue(item);
        }

        // PORTED_RVA: 0x88eb2b0
        protected override long FromValue(IValue value)
        {
            return value.AsLong(0L);
        }

        // PORTED_RVA: 0x88eb354
        protected override void ToBinaryItem(IReplicationSettings settings, IBinaryWriteStream stream, long item)
        {
            stream.WriteLong(item);
        }

        // PORTED_RVA: 0x88eb3fc
        protected override bool TryFromBinaryItem(IReplicationSettings settings, IBinaryReadStream stream, out long item)
        {
            return stream.TryReadLong(out item);
        }
    }
}

// PORTED_CLASS: Framework.Legacy.Core.Property.IntDictionaryProperty
using Framework.Legacy.Core.BinaryStream;
using Framework.Legacy.Core.ReplicationSettings;
using Framework.Legacy.Core.Value;

namespace Framework.Legacy.Core.Property
{
    public class IntDictionaryProperty : PrimitiveDictionaryProperty<int>
    {
        // PORTED_RVA: 0x88eaa04
        public IntDictionaryProperty(string id)
            : base(id)
        {
        }

        // PORTED_RVA: 0x88eaa5c
        protected override IValue ToValue(int item)
        {
            return new IntValue(item);
        }

        // PORTED_RVA: 0x88eaab4
        protected override int FromValue(IValue value)
        {
            return value.AsInt(0);
        }

        // PORTED_RVA: 0x88eab58
        protected override void ToBinaryItem(IReplicationSettings settings, IBinaryWriteStream stream, int item)
        {
            stream.WriteInt(item);
        }

        // PORTED_RVA: 0x88eac00
        protected override bool TryFromBinaryItem(IReplicationSettings settings, IBinaryReadStream stream, out int item)
        {
            return stream.TryReadInt(out item);
        }
    }
}

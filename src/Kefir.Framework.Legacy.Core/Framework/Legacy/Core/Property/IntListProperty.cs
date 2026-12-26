// PORTED_CLASS: Framework.Legacy.Core.Property.IntListProperty
using Framework.Legacy.Core.BinaryStream;
using Framework.Legacy.Core.ReplicationSettings;
using Framework.Legacy.Core.Value;

namespace Framework.Legacy.Core.Property
{
    public class IntListProperty : ListProperty<int>
    {
        // PORTED_RVA: 0x88eaca8
        public IntListProperty(string id)
            : base(id)
        {
        }

        // PORTED_RVA: 0x88ead00
        protected override IValue ToValue(int item)
        {
            return new IntValue(item);
        }

        // PORTED_RVA: 0x88ead58
        protected override int FromValue(IValue value)
        {
            return value.AsInt(0);
        }

        // PORTED_RVA: 0x88eadfc
        protected override void ToBinaryItem(IReplicationSettings settings, IBinaryWriteStream stream, int item)
        {
            stream.WriteInt(item);
        }

        // PORTED_RVA: 0x88eaea4
        protected override bool TryFromBinaryItem(IReplicationSettings settings, IBinaryReadStream stream, out int item)
        {
            return stream.TryReadInt(out item);
        }
    }
}

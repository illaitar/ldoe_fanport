// PORTED_CLASS: Models.Property.OrderedSetProperty.IntOrderedSetProperty
using Framework.Legacy.Core.BinaryStream;
using Framework.Legacy.Core.ReplicationSettings;
using Framework.Legacy.Core.Value;

namespace Models.Property.OrderedSetProperty
{
    public class IntOrderedSetProperty : OrderedSetProperty<int>
    {
        // PORTED_RVA: 0x8afce34
        public IntOrderedSetProperty(string id)
            : base(id)
        {
        }

        // PORTED_RVA: 0x8afce8c
        protected override IValue ToValue(int item)
        {
            return new IntValue(item);
        }

        // PORTED_RVA: 0x8afcee8
        protected override int FromValue(IValue value)
        {
            return value.AsInt(0);
        }

        // PORTED_RVA: 0x8afcf8c
        protected override void ToBinaryItem(IReplicationSettings settings, IBinaryWriteStream stream, int item)
        {
            stream.WriteInt(item);
        }

        // PORTED_RVA: 0x8afd034
        protected override bool TryFromBinaryItem(IReplicationSettings settings, IBinaryReadStream stream, out int item)
        {
            return stream.TryReadInt(out item);
        }
    }
}

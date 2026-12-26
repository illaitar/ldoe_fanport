// PORTED_CLASS: Framework.Legacy.Core.Property.ShortProperty
using Framework.Legacy.Core.BinaryStream;
using Framework.Legacy.Core.ReplicationSettings;
using Framework.Legacy.Core.Value;

namespace Framework.Legacy.Core.Property
{
    public class ShortProperty : PrimitiveValueProperty<short>
    {
        // PORTED_RVA: 0x88ec380
        public ShortProperty(string id, short defaultValue = 0)
            : base(id, defaultValue)
        {
        }

        // PORTED_RVA: 0x88ec3e0
        protected override short FromValue(IValue value)
        {
            return value.AsShort(_defaultValue);
        }

        // PORTED_RVA: 0x88ec48c
        protected override IValue ToValue(short value)
        {
            return new ShortValue(value);
        }

        // PORTED_RVA: 0x88ec4e4
        protected override bool TryFromBinaryItem(IReplicationSettings settings, IBinaryReadStream stream, out short item)
        {
            return stream.TryReadShort(out item);
        }

        // PORTED_RVA: 0x88ec58c
        protected override void ToBinaryItem(IReplicationSettings settings, IBinaryWriteStream stream, short item)
        {
            stream.WriteShort(item);
        }
    }
}

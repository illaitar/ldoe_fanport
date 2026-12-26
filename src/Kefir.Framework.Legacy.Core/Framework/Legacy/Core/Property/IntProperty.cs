// PORTED_CLASS: Framework.Legacy.Core.Property.IntProperty
using Framework.Legacy.Core.BinaryStream;
using Framework.Legacy.Core.ReplicationSettings;
using Framework.Legacy.Core.Value;

namespace Framework.Legacy.Core.Property
{
    public class IntProperty : PrimitiveValueProperty<int>
    {
        // PORTED_RVA: 0x88eaf4c
        public IntProperty(string id, int defaultValue = 0)
            : base(id, defaultValue)
        {
        }

        // PORTED_RVA: 0x88eafac
        protected override int FromValue(IValue value)
        {
            return value.AsInt(_defaultValue);
        }

        // PORTED_RVA: 0x88eb058
        protected override IValue ToValue(int value)
        {
            return new IntValue(value);
        }

        // PORTED_RVA: 0x88eb0b0
        protected override bool TryFromBinaryItem(IReplicationSettings settings, IBinaryReadStream stream, out int item)
        {
            return stream.TryReadInt(out item);
        }

        // PORTED_RVA: 0x88eb158
        protected override void ToBinaryItem(IReplicationSettings settings, IBinaryWriteStream stream, int item)
        {
            stream.WriteInt(item);
        }
    }
}

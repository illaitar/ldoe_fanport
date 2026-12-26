// PORTED_CLASS: Framework.Legacy.Core.Property.BoolProperty
using Framework.Legacy.Core.BinaryStream;
using Framework.Legacy.Core.ReplicationSettings;
using Framework.Legacy.Core.Value;

namespace Framework.Legacy.Core.Property
{
    public class BoolProperty : PrimitiveValueProperty<bool>
    {
        // PORTED_RVA: 0x88e7750
        public BoolProperty(string id, bool defaultValue = false)
            : base(id, defaultValue)
        {
        }

        // PORTED_RVA: 0x88e77b0
        protected override bool FromValue(IValue value)
        {
            return value.AsBool(_defaultValue);
        }

        // PORTED_RVA: 0x88e7860
        protected override IValue ToValue(bool value)
        {
            return new BoolValue(value);
        }

        // PORTED_RVA: 0x88e78b8
        protected override void ToBinaryItem(IReplicationSettings settings, IBinaryWriteStream stream, bool item)
        {
            stream.WriteBool(item);
        }

        // PORTED_RVA: 0x88e795c
        protected override bool TryFromBinaryItem(IReplicationSettings settings, IBinaryReadStream stream, out bool item)
        {
            return stream.TryReadBool(out item);
        }
    }
}

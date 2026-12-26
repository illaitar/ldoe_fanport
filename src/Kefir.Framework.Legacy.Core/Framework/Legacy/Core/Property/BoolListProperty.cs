// PORTED_CLASS: Framework.Legacy.Core.Property.BoolListProperty
using Framework.Legacy.Core.BinaryStream;
using Framework.Legacy.Core.ReplicationSettings;
using Framework.Legacy.Core.Value;

namespace Framework.Legacy.Core.Property
{
    public class BoolListProperty : ListProperty<bool>
    {
        // PORTED_RVA: 0x88e74b0
        public BoolListProperty(string id)
            : base(id)
        {
        }

        // PORTED_RVA: 0x88e7508
        protected override IValue ToValue(bool item)
        {
            return new BoolValue(item);
        }

        // PORTED_RVA: 0x88e7560
        protected override bool FromValue(IValue value)
        {
            return value.AsBool(false);
        }

        // PORTED_RVA: 0x88e7604
        protected override void ToBinaryItem(IReplicationSettings settings, IBinaryWriteStream stream, bool item)
        {
            stream.WriteBool(item);
        }

        // PORTED_RVA: 0x88e76a8
        protected override bool TryFromBinaryItem(IReplicationSettings settings, IBinaryReadStream stream, out bool item)
        {
            return stream.TryReadBool(out item);
        }
    }
}

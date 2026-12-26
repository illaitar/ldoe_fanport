// PORTED_CLASS: Framework.Legacy.Core.Property.StringProperty
using Framework.Legacy.Core.BinaryStream;
using Framework.Legacy.Core.ReplicationSettings;
using Framework.Legacy.Core.Value;

namespace Framework.Legacy.Core.Property
{
    public class StringProperty : NullableProperty<string>
    {
        // PORTED_RVA: 0x88ecdbc
        public StringProperty(string id)
            : base(id)
        {
        }

        // PORTED_RVA: 0x88ece14
        protected override IValue ToValue(string value)
        {
            return new StringValue(value);
        }

        // PORTED_RVA: 0x88ece6c
        protected override string FromValue(IValue value)
        {
            return value.AsString(null);
        }

        // PORTED_RVA: 0x88ecf10
        protected override void ToBinaryItem(IReplicationSettings settings, IBinaryWriteStream stream, string item)
        {
            stream.WriteString(item);
        }

        // PORTED_RVA: 0x88ecfb8
        protected override bool TryFromBinaryItem(IReplicationSettings settings, IBinaryReadStream stream, out string item)
        {
            return stream.TryReadString(out item);
        }
    }
}

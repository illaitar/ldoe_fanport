// PORTED_CLASS: Framework.Legacy.Core.Property.StringListProperty
using Framework.Legacy.Core.BinaryStream;
using Framework.Legacy.Core.ReplicationSettings;
using Framework.Legacy.Core.Value;

namespace Framework.Legacy.Core.Property
{
    public class StringListProperty : ListProperty<string>
    {
        // PORTED_RVA: 0x88ec9f8
        public StringListProperty(string id)
            : base(id)
        {
        }

        // PORTED_RVA: 0x88eca50
        protected override IValue ToValue(string item)
        {
            return new StringValue(item);
        }

        // PORTED_RVA: 0x88ecaa8
        protected override string FromValue(IValue value)
        {
            return value.AsString(null);
        }

        // PORTED_RVA: 0x88ecb4c
        protected override void ToBinaryItem(IReplicationSettings settings, IBinaryWriteStream stream, string item)
        {
            stream.WriteBool(item != null);
            if (item != null)
            {
                stream.WriteString(item);
            }
        }

        // PORTED_RVA: 0x88ecc64
        protected override bool TryFromBinaryItem(IReplicationSettings settings, IBinaryReadStream stream, out string item)
        {
            if (!stream.TryReadBool(out bool hasValue))
            {
                item = null;
                return false;
            }
            if (!hasValue)
            {
                item = null;
                return true;
            }
            return stream.TryReadString(out item);
        }
    }
}

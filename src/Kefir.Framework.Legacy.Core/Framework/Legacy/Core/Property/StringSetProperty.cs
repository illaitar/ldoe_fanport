// PORTED_CLASS: Framework.Legacy.Core.Property.StringSetProperty
using Framework.Legacy.Core.BinaryStream;
using Framework.Legacy.Core.ReplicationSettings;
using Framework.Legacy.Core.Value;

namespace Framework.Legacy.Core.Property
{
    public class StringSetProperty : SetProperty<string>
    {
        // PORTED_RVA: 0x88ed060
        public StringSetProperty(string id)
            : base(id)
        {
        }

        // PORTED_RVA: 0x88ed0b8
        protected override IValue ToValue(string item)
        {
            return new StringValue(item);
        }

        // PORTED_RVA: 0x88ed110
        protected override string FromValue(IValue value)
        {
            return value.AsString(null);
        }

        // PORTED_RVA: 0x88ed1b4
        protected override void ToBinaryItem(IReplicationSettings settings, IBinaryWriteStream stream, string item)
        {
            stream.WriteBool(item != null);
            if (item != null)
            {
                stream.WriteString(item);
            }
        }

        // PORTED_RVA: 0x88ed2cc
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

// PORTED_CLASS: Framework.Legacy.Core.Property.StringDictionaryProperty
using Framework.Legacy.Core.BinaryStream;
using Framework.Legacy.Core.ReplicationSettings;
using Framework.Legacy.Core.Value;

namespace Framework.Legacy.Core.Property
{
    public class StringDictionaryProperty : PrimitiveDictionaryProperty<string>
    {
        // PORTED_RVA: 0x88ec634
        public StringDictionaryProperty(string id)
            : base(id)
        {
        }

        // PORTED_RVA: 0x88ec68c
        protected override IValue ToValue(string item)
        {
            return new StringValue(item);
        }

        // PORTED_RVA: 0x88ec6e4
        protected override string FromValue(IValue value)
        {
            return value.AsString(null);
        }

        // PORTED_RVA: 0x88ec788
        protected override void ToBinaryItem(IReplicationSettings settings, IBinaryWriteStream stream, string item)
        {
            stream.WriteBool(item != null);
            if (item != null)
            {
                stream.WriteString(item);
            }
        }

        // PORTED_RVA: 0x88ec8a0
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

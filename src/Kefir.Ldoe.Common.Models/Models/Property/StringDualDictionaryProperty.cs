// PORTED_CLASS: Models.Property.StringDualDictionaryProperty
using Framework.Legacy.Core.BinaryStream;
using Framework.Legacy.Core.ReplicationSettings;
using Framework.Legacy.Core.Value;

namespace Models.Property
{
    public class StringDualDictionaryProperty : PrimitiveDualDictionaryProperty<string>
    {
        // PORTED_RVA: 0x8afc8bc
        public StringDualDictionaryProperty(string id)
            : base(id)
        {
        }

        // PORTED_RVA: 0x8afc914
        protected override IValue ToValue(string item)
        {
            return new StringValue(item);
        }

        // PORTED_RVA: 0x8afc970
        protected override string FromValue(IValue value)
        {
            return value.AsString(null);
        }

        // PORTED_RVA: 0x8afca14
        protected override void ToBinaryValue(IReplicationSettings settings, IBinaryWriteStream stream, string item)
        {
            stream.WriteString(item);
        }

        // PORTED_RVA: 0x8afcabc
        protected override bool FromBinaryValue(IReplicationSettings settings, IBinaryReadStream stream, out string item)
        {
            return stream.TryReadString(out item);
        }
    }
}

// PORTED_CLASS: Models.Property.ValueDictionaryProperty
using Framework.Legacy.Core.BinaryStream;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Core.ReplicationSettings;
using Framework.Legacy.Core.Value;

namespace Models.Property
{
    public class ValueDictionaryProperty : PrimitiveDictionaryProperty<IValue>
    {
        private readonly IValue _nullValue = new NullValue();

        // PORTED_RVA: 0x8afcb64
        public ValueDictionaryProperty(string id)
            : base(id)
        {
        }

        // PORTED_RVA: 0x8afcbf4
        protected override IValue ToValue(IValue item)
        {
            return item;
        }

        // PORTED_RVA: 0x8afcbfc
        protected override IValue FromValue(IValue value)
        {
            return value;
        }

        // PORTED_RVA: 0x8afcc04
        protected override void ToBinaryItem(IReplicationSettings settings, IBinaryWriteStream stream, IValue item)
        {
            stream.WriteByteArray(item.AsByteArray());
        }

        // PORTED_RVA: 0x8afcd24
        protected override bool TryFromBinaryItem(IReplicationSettings settings, IBinaryReadStream stream, out IValue item)
        {
            bool result = stream.TryReadByteArray(out byte[] bytes);
            item = result ? (IValue)new ByteArrayValue(bytes) : _nullValue;
            return result;
        }
    }
}

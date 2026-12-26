// PORTED_CLASS: Framework.Legacy.Core.Property.ReferenceProperty`1
using Framework.Legacy.Core.BinaryStream;
using Framework.Legacy.Core.Collection;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.ReplicationSettings;
using Framework.Legacy.Core.Value;

namespace Framework.Legacy.Core.Property
{
    public class ReferenceProperty<T> : NullableProperty<T> where T : class, IIdentified
    {
        private readonly IReadOnlyCollection<T> _references;

        // PORTED_RVA: 0x7a3fd58
        public ReferenceProperty(string id, IReadOnlyCollection<T> references)
            : base(id)
        {
            _references = references;
        }

        // PORTED_RVA: 0x7a3fd90
        protected override T FromValue(IValue value)
        {
            string id = value.AsString(null);
            if (id == null)
            {
                return null;
            }
            if (!_references.TryGetValue(id, out T result))
            {
                return null;
            }
            return result;
        }

        // PORTED_RVA: 0x7a3feec
        protected override IValue ToValue(T value)
        {
            return new StringValue(value?.Id);
        }

        // PORTED_RVA: 0x7a3ffbc
        protected override bool TryFromBinaryItem(IReplicationSettings settings, IBinaryReadStream stream, out T item)
        {
            int count = _references.Count;
            if (count < 2)
            {
                return _references.TryGetValue(0, out item);
            }
            if (stream.TryReadInt(out int index, 0, count - 1))
            {
                return _references.TryGetValue(index, out item);
            }
            item = null;
            return false;
        }

        // PORTED_RVA: 0x7a40258
        protected override void ToBinaryItem(IReplicationSettings settings, IBinaryWriteStream stream, T item)
        {
            int count = _references.Count;
            if (count >= 2)
            {
                int index = _references.GetIndex(item.Id);
                stream.WriteInt(index, 0, count - 1);
            }
        }
    }
}

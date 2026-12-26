// PORTED_CLASS: Framework.Legacy.Core.Property.ReferenceListProperty`1
using Framework.Legacy.Core.BinaryStream;
using Framework.Legacy.Core.Collection;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.ReplicationSettings;
using Framework.Legacy.Core.Value;

namespace Framework.Legacy.Core.Property
{
    public class ReferenceListProperty<T> : ListProperty<T> where T : class, IIdentified
    {
        private readonly IReadOnlyCollection<T> _references;

        // PORTED_RVA: 0x7a3f534
        public ReferenceListProperty(string id, IReadOnlyCollection<T> references)
            : base(id)
        {
            _references = references;
        }

        // PORTED_RVA: 0x7a3f56c
        protected override IValue ToValue(T item)
        {
            return new StringValue(item?.Id);
        }

        // PORTED_RVA: 0x7a3f63c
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

        // PORTED_RVA: 0x7a3f798
        protected override void ToBinaryItem(IReplicationSettings settings, IBinaryWriteStream stream, T item)
        {
            stream.WriteBool(item != null);
            int count = _references.Count;
            if (item != null && count >= 2)
            {
                int index = _references.GetIndex(item.Id);
                stream.WriteInt(index, 0, count - 1);
            }
        }

        // PORTED_RVA: 0x7a3fa54
        protected override bool TryFromBinaryItem(IReplicationSettings settings, IBinaryReadStream stream, out T item)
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
    }
}

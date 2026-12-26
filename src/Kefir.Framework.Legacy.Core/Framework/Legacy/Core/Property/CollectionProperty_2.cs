// PORTED_CLASS: Framework.Legacy.Core.Property.CollectionProperty`2
using System.Collections;
using System.Collections.Generic;
using Framework.Legacy.Core.BinaryStream;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.ReplicationSettings;
using Framework.Legacy.Core.Value;

namespace Framework.Legacy.Core.Property
{
    public abstract class CollectionProperty<TCollection, TValue> : Property, IProperty, IIdentified, ICollection<TValue>, IEnumerable<TValue>, IEnumerable where TCollection : ICollection<TValue>
    {
        private readonly IValue _nullValue = new NullValue();
        protected readonly TCollection _collection;

        // PORTED_RVA: 0x815c1a8
        // PORTED_RVA: 0x815c258
        public event UpdatedCollectionHandler<TValue> Updated;

        // PORTED_RVA: 0x815d7c8
        public int Count => _collection.Count;

        // PORTED_RVA: 0x815d854
        public bool IsReadOnly => _collection.IsReadOnly;

        // PORTED_RVA: 0x815c308
        protected CollectionProperty(string id, TCollection collection)
            : base(id)
        {
            _collection = collection;
        }

        // PORTED_RVA: 0x815c398
        public override IValue To(IReplicationSettings settings)
        {
            return _collection.Count != 0 ? Diff(settings) : _nullValue;
        }

        // PORTED_RVA: 0x815c464
        public override IValue Diff(IReplicationSettings settings)
        {
            List<IValue> list = new List<IValue>(_collection.Count);
            foreach (TValue item in _collection)
            {
                list.Add(ToValue(item));
            }
            return new ListValue(list);
        }

        // PORTED_RVA: 0x815c8b8
        public override void From(IValue value)
        {
            _collection.Clear();
            foreach (IValue item in value.TryAsList())
            {
                _collection.Add(FromValue(item));
            }
            CallUpdated();
        }

        // PORTED_RVA: 0x815cd1c
        public override void Update(IValue value)
        {
            From(value);
        }

        protected abstract IValue ToValue(TValue item);
        protected abstract TValue FromValue(IValue value);

        // PORTED_RVA: 0x815cd38
        public override void ToBinary(IReplicationSettings settings, IBinaryWriteStream stream)
        {
            stream.WriteInt(_collection.Count);
            foreach (TValue item in _collection)
            {
                ToBinaryItem(settings, stream, item);
            }
        }

        // PORTED_RVA: 0x815d114
        public override void FromBinary(IReplicationSettings settings, IBinaryReadStream stream)
        {
            _collection.Clear();
            stream.TryReadInt(out int count);
            for (int i = 0; i < count; i++)
            {
                ReadItem(settings, stream);
            }
            CallUpdated();
        }

        // PORTED_RVA: 0x815d2b8
        private void ReadItem(IReplicationSettings settings, IBinaryReadStream stream)
        {
            if (TryFromBinaryItem(settings, stream, out TValue item))
            {
                _collection.Add(item);
            }
        }

        // PORTED_RVA: 0x815d384
        public override void UpdateBinary(IReplicationSettings settings, IBinaryReadStream stream)
        {
            FromBinary(settings, stream);
        }

        protected abstract void ToBinaryItem(IReplicationSettings settings, IBinaryWriteStream stream, TValue item);
        protected abstract bool TryFromBinaryItem(IReplicationSettings settings, IBinaryReadStream stream, out TValue item);

        // PORTED_RVA: 0x815d3a0
        private void CallUpdated()
        {
            Updated?.Invoke(this);
        }

        // PORTED_RVA: 0x815d3c0
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        // PORTED_RVA: 0x815d3d0
        public IEnumerator<TValue> GetEnumerator()
        {
            return _collection.GetEnumerator();
        }

        // PORTED_RVA: 0x815d45c
        public void Add(TValue item)
        {
            _collection.Add(item);
            MarkChanges();
        }

        // PORTED_RVA: 0x815d510
        public void Clear()
        {
            _collection.Clear();
            MarkChanges();
        }

        // PORTED_RVA: 0x815d5bc
        public bool Contains(TValue item)
        {
            return _collection.Contains(item);
        }

        // PORTED_RVA: 0x815d65c
        public void CopyTo(TValue[] array, int arrayIndex)
        {
            _collection.CopyTo(array, arrayIndex);
        }

        // PORTED_RVA: 0x815d704
        public bool Remove(TValue item)
        {
            bool result = _collection.Remove(item);
            if (result)
            {
                MarkChanges();
            }
            return result;
        }
    }
}

// PORTED_CLASS: Extensions.CollectionValue`2
using System.Collections.Generic;
using System.IO;

namespace Extensions
{
    public abstract class CollectionValue<T, T1> : ICollectionValueCustom<T> where T : ICustomValue
    {
        protected List<T> _items;
        private T[] _itemsData;
        protected Dictionary<T1, int> _cache;

        public abstract byte Id { get; }

        public abstract ProxyValue Get(object value);

        // PORTED_RVA: 0x8167278
        public void Serialize(BinaryWriter stream)
        {
            stream.Write(_items.Count);
            foreach (T item in _items)
            {
                SerializeItem(item, stream);
            }
        }

        // PORTED_RVA: 0x81673a4
        public void Deserialize(BinaryReader stream, bool buildCache = true)
        {
            int count = stream.ReadInt32();
            _itemsData = new T[count];
            bool doCache = buildCache && this is StringCollectionValue;
            _cache = new Dictionary<T1, int>(doCache ? count : 0);
            for (int i = 0; i < count; i++)
            {
                T item = DeserializeItem(stream);
                _itemsData[i] = item;
                if (doCache)
                {
                    CacheItem(item, i);
                }
            }
        }

        // PORTED_RVA: 0x81675ac
        protected virtual void CacheItem(T deserializeItem, int index)
        {
        }

        protected abstract void SerializeItem(T item, BinaryWriter stream);

        protected abstract T DeserializeItem(BinaryReader stream);

        // PORTED_RVA: 0x81675b0
        public T GetCustomValue(int index)
        {
            return _itemsData[index];
        }

        protected abstract T CreateItem(T1 item);

        // PORTED_RVA: 0x81675e0
        public T GetCustomValue(T1 item)
        {
            if (_cache.TryGetValue(item, out int index))
            {
                return index < 0 ? _items[~index] : _itemsData[index];
            }
            int newIndex = _items.Count;
            T value = CreateItem(item);
            _items.Add(value);
            _cache[item] = ~newIndex;
            return value;
        }

        // PORTED_RVA: 0x816777c
        protected CollectionValue()
        {
            _items = new List<T>();
            _cache = new Dictionary<T1, int>();
        }
    }
}

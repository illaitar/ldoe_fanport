// PORTED_CLASS: Assets.Core.Models.Description.OrderedDictionary`2
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Assets.Core.Models.Description
{
    public sealed class OrderedDictionary<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IReadOnlyDictionary<TKey, TValue>, IReadOnlyCollection<KeyValuePair<TKey, TValue>>
    {
        private readonly List<KeyValuePair<TKey, TValue>> _items;
        private readonly Dictionary<TKey, int> _indexByKey;

        // PORTED_RVA: 0x76d4f5c
        public int Count => _items.Count;

        // PORTED_RVA: 0x76d4f74
        public bool IsReadOnly => false;

        // PORTED_RVA: 0x76d4f7c
        public ICollection<TKey> Keys => _items.Select(item => item.Key).ToList();

        // PORTED_RVA: 0x76d50f8
        public ICollection<TValue> Values => _items.Select(item => item.Value).ToList();

        // PORTED_RVA: 0x76d5274
        IEnumerable<TKey> IReadOnlyDictionary<TKey, TValue>.Keys => Keys;

        // PORTED_RVA: 0x76d5284
        IEnumerable<TValue> IReadOnlyDictionary<TKey, TValue>.Values => Values;

        public TValue this[TKey key]
        {
            // PORTED_RVA: 0x76d5294
            get => _items[_indexByKey[key]].Value;
            // PORTED_RVA: 0x76d52f0
            set
            {
                if (_indexByKey.TryGetValue(key, out int index))
                {
                    _items[index] = new KeyValuePair<TKey, TValue>(key, value);
                }
                else
                {
                    Add(key, value);
                }
            }
        }

        // PORTED_RVA: 0x76d4e8c
        public OrderedDictionary() : this(0)
        {
        }

        // PORTED_RVA: 0x76d4ea0
        public OrderedDictionary(int capacity)
        {
            _items = new List<KeyValuePair<TKey, TValue>>(capacity);
            _indexByKey = new Dictionary<TKey, int>(capacity);
        }

        // PORTED_RVA: 0x76d53b4
        public void Add(TKey key, TValue value)
        {
            _indexByKey.Add(key, _items.Count);
            _items.Add(new KeyValuePair<TKey, TValue>(key, value));
        }

        // PORTED_RVA: 0x76d54a0
        public void Add(KeyValuePair<TKey, TValue> item)
        {
            Add(item.Key, item.Value);
        }

        // PORTED_RVA: 0x76d54b0
        public bool ContainsKey(TKey key)
        {
            return _indexByKey.ContainsKey(key);
        }

        // PORTED_RVA: 0x76d54d0
        public bool TryGetValue(TKey key, out TValue value)
        {
            if (_indexByKey.TryGetValue(key, out int index))
            {
                value = _items[index].Value;
                return true;
            }
            value = default;
            return false;
        }

        // PORTED_RVA: 0x76d5558
        public bool Remove(TKey key)
        {
            if (!_indexByKey.TryGetValue(key, out int index))
            {
                return false;
            }
            _items.RemoveAt(index);
            _indexByKey.Remove(key);
            for (int i = index; i < _items.Count; i++)
            {
                _indexByKey[_items[i].Key] = i;
            }
            return true;
        }

        // PORTED_RVA: 0x76d564c
        public bool Remove(KeyValuePair<TKey, TValue> item)
        {
            return Remove(item.Key);
        }

        // PORTED_RVA: 0x76d565c
        public bool Contains(KeyValuePair<TKey, TValue> item)
        {
            return TryGetValue(item.Key, out TValue value) && EqualityComparer<TValue>.Default.Equals(value, item.Value);
        }

        // PORTED_RVA: 0x76d56cc
        public void Clear()
        {
            _items.Clear();
            _indexByKey.Clear();
        }

        // PORTED_RVA: 0x76d572c
        public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
        {
            _items.CopyTo(array, arrayIndex);
        }

        // PORTED_RVA: 0x76d574c
        public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
        {
            return _items.GetEnumerator();
        }

        // PORTED_RVA: 0x76d57a0
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}

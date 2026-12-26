// PORTED_CLASS: Models.Extensions.EmptyRawBase`2
using System.Collections;
using System.Collections.Generic;

namespace Models.Extensions
{
    public class EmptyRawBase<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable
    {
        private TKey[] _keys;
        private TValue[] _values;

        // PORTED_RVA: 0x867dad4
        public int Count => 0;

        // PORTED_RVA: 0x867dadc
        public bool IsReadOnly => true;

        // PORTED_RVA: 0x867db04
        // PORTED_RVA: 0x867db0c
        public TValue this[TKey key]
        {
            get => default;
            set { }
        }

        // PORTED_RVA: 0x867db10
        public ICollection<TKey> Keys => _keys;

        // PORTED_RVA: 0x867db18
        public ICollection<TValue> Values => _values;

        // PORTED_RVA: 0x867db20
        public EmptyRawBase()
        {
            _keys = new TKey[0];
            _values = new TValue[0];
        }

        // PORTED_RVA: 0x867da5c
        public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
        {
            yield break;
        }

        // PORTED_RVA: 0x867daa8
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        // PORTED_RVA: 0x867dab8
        public void Add(KeyValuePair<TKey, TValue> item)
        {
        }

        // PORTED_RVA: 0x867dabc
        public void Clear()
        {
        }

        // PORTED_RVA: 0x867dac0
        public bool Contains(KeyValuePair<TKey, TValue> item)
        {
            return false;
        }

        // PORTED_RVA: 0x867dac8
        public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
        {
        }

        // PORTED_RVA: 0x867dacc
        public bool Remove(KeyValuePair<TKey, TValue> item)
        {
            return false;
        }

        // PORTED_RVA: 0x867dae4
        public void Add(TKey key, TValue value)
        {
        }

        // PORTED_RVA: 0x867dae8
        public bool ContainsKey(TKey key)
        {
            return false;
        }

        // PORTED_RVA: 0x867daf0
        public bool Remove(TKey key)
        {
            return false;
        }

        // PORTED_RVA: 0x867daf8
        public bool TryGetValue(TKey key, out TValue value)
        {
            value = default;
            return false;
        }
    }
}

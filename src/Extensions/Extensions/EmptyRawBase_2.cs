// PORTED_CLASS: Extensions.EmptyRawBase`2
using System.Collections;
using System.Collections.Generic;

namespace Extensions
{
    public class EmptyRawBase<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable
    {
        private TKey[] _keys;
        private TValue[] _values;

        // PORTED_RVA: 0x867d67c
        public int Count => 0;

        // PORTED_RVA: 0x867d684
        public bool IsReadOnly => true;

        public TValue this[TKey key]
        {
            // PORTED_RVA: 0x867d6ac
            get => default;
            // PORTED_RVA: 0x867d6b4
            set { }
        }

        // PORTED_RVA: 0x867d6b8
        public ICollection<TKey> Keys => _keys;

        // PORTED_RVA: 0x867d6c0
        public ICollection<TValue> Values => _values;

        // PORTED_RVA: 0x867d604
        public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
        {
            yield break;
        }

        // PORTED_RVA: 0x867d650
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        // PORTED_RVA: 0x867d660
        public void Add(KeyValuePair<TKey, TValue> item)
        {
        }

        // PORTED_RVA: 0x867d664
        public void Clear()
        {
        }

        // PORTED_RVA: 0x867d668
        public bool Contains(KeyValuePair<TKey, TValue> item) => false;

        // PORTED_RVA: 0x867d670
        public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
        {
        }

        // PORTED_RVA: 0x867d674
        public bool Remove(KeyValuePair<TKey, TValue> item) => false;

        // PORTED_RVA: 0x867d68c
        public void Add(TKey key, TValue value)
        {
        }

        // PORTED_RVA: 0x867d690
        public bool ContainsKey(TKey key) => false;

        // PORTED_RVA: 0x867d698
        public bool Remove(TKey key) => false;

        // PORTED_RVA: 0x867d6a0
        public bool TryGetValue(TKey key, out TValue value)
        {
            value = default;
            return false;
        }

        // PORTED_RVA: 0x867d6c8
        public EmptyRawBase()
        {
            _keys = new TKey[0];
            _values = new TValue[0];
        }
    }
}

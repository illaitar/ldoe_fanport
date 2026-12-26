// PORTED_CLASS: fastJSON.SafeDictionary`2
using System.Collections.Generic;

namespace fastJSON
{
    public sealed class SafeDictionary<TKey, TValue>
    {
        private readonly object _Padlock = new object();
        private readonly Dictionary<TKey, TValue> _Dictionary;

        // PORTED_RVA: 0x7a78458
        public int Count
        {
            get
            {
                lock (_Padlock)
                {
                    return _Dictionary.Count;
                }
            }
        }

        // PORTED_RVA: 0x7a78540
        // PORTED_RVA: 0x7a78634
        public TValue this[TKey key]
        {
            get
            {
                lock (_Padlock)
                {
                    return _Dictionary[key];
                }
            }
            set
            {
                lock (_Padlock)
                {
                    _Dictionary[key] = value;
                }
            }
        }

        // PORTED_RVA: 0x7a781d8
        public SafeDictionary(int capacity)
        {
            _Dictionary = new Dictionary<TKey, TValue>(capacity);
        }

        // PORTED_RVA: 0x7a7829c
        public SafeDictionary()
        {
            _Dictionary = new Dictionary<TKey, TValue>();
        }

        // PORTED_RVA: 0x7a78358
        public bool TryGetValue(TKey key, out TValue value)
        {
            lock (_Padlock)
            {
                return _Dictionary.TryGetValue(key, out value);
            }
        }

        // PORTED_RVA: 0x7a78724
        public void Add(TKey key, TValue value)
        {
            lock (_Padlock)
            {
                if (_Dictionary.ContainsKey(key) == false)
                {
                    _Dictionary.Add(key, value);
                }
            }
        }
    }
}

// PORTED_CLASS: Framework.Legacy.Core.Collection.ProxyCollection`1
using System.Collections.Generic;

namespace Framework.Legacy.Core.Collection
{
    public class ProxyCollection<T> : ReadOnlyCollection<T> where T : class
    {
        private readonly IReadOnlyCollection<T> _collection;
        private readonly IList<string> _keys;
        private readonly IDictionary<string, int> _hash = new Dictionary<string, int>();

        public override T this[string key]
        {
            // PORTED_RVA: 0x77e108c
            get
            {
                if (!Contains(key))
                {
                    throw new KeyNotFoundException();
                }

                return _collection[key];
            }
        }

        public override IEnumerable<string> Keys
        {
            // PORTED_RVA: 0x77e1220
            get => _keys;
        }

        public override T this[int index]
        {
            // PORTED_RVA: 0x77e13c0
            get => this[_keys[index]];
        }

        public override int Count
        {
            // PORTED_RVA: 0x77e1484
            get => _keys.Count;
        }

        // PORTED_RVA: 0x77e0c4c
        public ProxyCollection(IReadOnlyCollection<T> collection, IList<string> keys)
        {
            _collection = collection;
            _keys = keys;
            int index = 0;
            foreach (string key in _keys)
            {
                _hash.Add(key, index);
                index++;
            }
        }

        // PORTED_RVA: 0x77e1010
        // PORTED_RVA: 0x80cf9f8
        // PORTED_RVA: 0x80cfa20
        // PORTED_RVA: 0x80cfa3c
        // PORTED_RVA: 0x80cfd84
        // PORTED_RVA: 0x80cfe34
        // PORTED_RVA: 0x80cfe3c
        // PORTED_RVA: 0x80cfe70
        public override IEnumerator<T> GetEnumerator()
        {
            foreach (string key in _keys)
            {
                yield return _collection[key];
            }
        }

        // PORTED_RVA: 0x77e1174
        public override bool Contains(string key)
        {
            return _hash.ContainsKey(key);
        }

        // PORTED_RVA: 0x77e1228
        public override bool TryGetValue(string key, out T value)
        {
            if (Contains(key))
            {
                value = _collection[key];
                return true;
            }

            value = null;
            return false;
        }

        // PORTED_RVA: 0x77e1318
        public override int GetIndex(string key)
        {
            return _hash[key];
        }
    }
}

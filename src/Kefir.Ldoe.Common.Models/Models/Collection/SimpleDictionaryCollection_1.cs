// PORTED_CLASS: Models.Collection.SimpleDictionaryCollection`1
using System.Collections.Generic;
using Framework.Legacy.Core.Collection;

namespace Models.Collection
{
    public class SimpleDictionaryCollection<T> : IDictionaryCollection<T>
    {
        private readonly IDictionary<string, T> _dictionary;

        // PORTED_RVA: 0x7a984c4
        public IEnumerable<string> Keys => _dictionary.Keys;

        // PORTED_RVA: 0x7a98554
        public T this[string key] => _dictionary[key];

        // PORTED_RVA: 0x7a983f4
        public SimpleDictionaryCollection(IDictionary<string, T> dictionary)
        {
            _dictionary = dictionary;
        }

        // PORTED_RVA: 0x7a98424
        public bool Contains(string key)
        {
            return _dictionary.ContainsKey(key);
        }

        // PORTED_RVA: 0x7a985f0
        public bool TryGetValue(string key, out T value)
        {
            return _dictionary.TryGetValue(key, out value);
        }
    }
}

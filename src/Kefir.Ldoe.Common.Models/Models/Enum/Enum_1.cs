// PORTED_CLASS: Models.Enum.Enum`1
using System.Collections;
using System.Collections.Generic;
using Framework.Legacy.Core.Identified;

namespace Models.Enum
{
    public class Enum<T> : IEnum<T>, IEnumerable<T>, IEnumerable where T : class, IIdentified
    {
        private readonly IList<T> _items = new List<T>();
        private readonly IDictionary<T, int> _indexesCache = new Dictionary<T, int>();
        private readonly IDictionary<string, T> _idsCache = new Dictionary<string, T>();

        public int Count
        {
            // PORTED_RVA: 0x8691cf0
            get => _items.Count;
        }

        public IEnumerable<string> Keys
        {
            // PORTED_RVA: 0x8691d7c
            get => _idsCache.Keys;
        }

        // PORTED_RVA: 0x8691a1c
        public void Add(T item)
        {
            _indexesCache.Add(item, _items.Count);
            _idsCache.Add(item.Id, item);
            _items.Add(item);
        }

        // PORTED_RVA: 0x8691e0c
        public bool TryFromId(string id, out T item)
        {
            return _idsCache.TryGetValue(id, out item);
        }

        // PORTED_RVA: 0x8691eb4
        public IEnumerator<T> GetEnumerator()
        {
            return _items.GetEnumerator();
        }

        // PORTED_RVA: 0x8691f40
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        // PORTED_RVA: 0x8691f50
        public Enum()
        {
        }
    }
}

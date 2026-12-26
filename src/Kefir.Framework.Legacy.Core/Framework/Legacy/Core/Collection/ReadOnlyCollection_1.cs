// PORTED_CLASS: Framework.Legacy.Core.Collection.ReadOnlyCollection`1
using System.Collections;
using System.Collections.Generic;

namespace Framework.Legacy.Core.Collection
{
    public abstract class ReadOnlyCollection<T> : IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable, IDictionaryCollection<T>, IListCollection<T>, IIndexedCollection where T : class
    {
        public abstract T this[string key] { get; }
        public abstract T this[int index] { get; }
        public abstract int Count { get; }
        public abstract IEnumerable<string> Keys { get; }

        // PORTED_RVA: 0x782d9a8
        // PORTED_RVA: 0x80c8030
        // PORTED_RVA: 0x80c8058
        // PORTED_RVA: 0x80c8074
        // PORTED_RVA: 0x80c8350
        // PORTED_RVA: 0x80c8400
        // PORTED_RVA: 0x80c8408
        // PORTED_RVA: 0x80c843c
        public virtual IEnumerator<T> GetEnumerator()
        {
            foreach (string key in Keys)
            {
                yield return this[key];
            }
        }

        // PORTED_RVA: 0x782da24
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        // PORTED_RVA: 0x62b851c
        public TResult Get<TResult>(string key) where TResult : T
        {
            return (TResult)this[key];
        }

        // PORTED_RVA: 0x782da34
        public bool TryGetValue(int index, out T value)
        {
            if (index < 0 || index >= Count)
            {
                value = null;
                return false;
            }

            value = this[index];
            return true;
        }

        public abstract bool TryGetValue(string key, out T value);
        public abstract bool Contains(string key);
        public abstract int GetIndex(string key);

        // PORTED_RVA: 0x782daa8
        protected ReadOnlyCollection()
        {
        }
    }
}

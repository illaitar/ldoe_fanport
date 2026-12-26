// PORTED_CLASS: Assets.Core.Collections.UniqueList`1
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Assets.Core.Collections
{
    public class UniqueList<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable
    {
        private readonly IList<T> _list;
        private readonly HashSet<T> _set;

        // PORTED_RVA: 0x7cbf194
        public int Count => _list.Count;

        // PORTED_RVA: 0x7cbf220
        public bool IsReadOnly => _list.IsReadOnly;

        public T this[int index]
        {
            // PORTED_RVA: 0x7cbf920
            get => _list[index];
            // PORTED_RVA: 0x7cbfa54
            set => _list[index] = value;
        }

        // PORTED_RVA: 0x7cbf2b0
        public UniqueList()
        {
            _list = new List<T>();
            _set = new HashSet<T>();
        }

        // PORTED_RVA: 0x7cbf360
        public UniqueList(IList<T> list)
        {
            _list = list;
            _set = new HashSet<T>(_list);
            if (_list.Count != _set.Count)
            {
                var seen = new HashSet<T>();
                foreach (var dup in _list.Where(x => !seen.Add(x)).ToList())
                {
                    _list.Remove(dup);
                }
            }
        }

        // PORTED_RVA: 0x7cbfbbc
        public int IndexOf(T item)
        {
            if (!_set.Contains(item))
            {
                return -1;
            }
            return _list.IndexOf(item);
        }

        // PORTED_RVA: 0x7cbfd98
        public void Insert(int index, T item)
        {
            if (!_set.Contains(item))
            {
                _list.Insert(index, item);
                _set.Add(item);
            }
        }

        // PORTED_RVA: 0x7cbffe0
        public void RemoveAt(int index)
        {
            T item = _list[index];
            Remove(item);
        }

        // PORTED_RVA: 0x7cc0164
        public void Add(T item)
        {
            if (!_set.Contains(item))
            {
                _list.Add(item);
                _set.Add(item);
            }
        }

        // PORTED_RVA: 0x7cc0398
        public void Clear()
        {
            _list.Clear();
            _set.Clear();
        }

        // PORTED_RVA: 0x7cc0454
        public bool Contains(T item) => _set.Contains(item);

        // PORTED_RVA: 0x7cc0534
        public void CopyTo(T[] array, int arrayIndex) => _list.CopyTo(array, arrayIndex);

        // PORTED_RVA: 0x7cc05dc
        public bool Remove(T item)
        {
            if (!_set.Contains(item))
            {
                return false;
            }
            _list.Remove(item);
            return _set.Remove(item);
        }

        // PORTED_RVA: 0x7cc0818
        public IEnumerator<T> GetEnumerator() => _list.GetEnumerator();

        // PORTED_RVA: 0x7cc08a4
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}

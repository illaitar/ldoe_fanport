// PORTED_CLASS: Models.ListDescription.ListDescription`1
using System.Collections;
using System.Collections.Generic;

namespace Models.ListDescription
{
    public class ListDescription<T> : IListDescription<T>, IEnumerable<T>, IEnumerable
    {
        private readonly IList<T> _list;

        // PORTED_RVA: 0x6f39ff4
        public int Count => _list.Count;

        // PORTED_RVA: 0x6f3a080
        public T this[int index] => _list[index];

        // PORTED_RVA: 0x6f39fc4
        public ListDescription(IList<T> list)
        {
            _list = list;
        }

        // PORTED_RVA: 0x6f3a11c
        public IEnumerator<T> GetEnumerator()
        {
            return _list.GetEnumerator();
        }

        // PORTED_RVA: 0x6f3a1a8
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}

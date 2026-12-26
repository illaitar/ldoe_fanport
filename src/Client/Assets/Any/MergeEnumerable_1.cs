// PORTED_CLASS: Assets.Any.MergeEnumerable`1
using System.Collections;
using System.Collections.Generic;

namespace Assets.Any
{
    public class MergeEnumerable<T> : IEnumerable<T>, IEnumerable
    {
        private readonly IEnumerable<T> _first;
        private readonly IEnumerable<T> _second;

        // PORTED_RVA: 0x746c848
        public MergeEnumerable(IEnumerable<T> first, IEnumerable<T> second)
        {
            _first = first;
            _second = second;
        }

        // PORTED_RVA: 0x746c88c
        public IEnumerator<T> GetEnumerator()
        {
            foreach (T item in _first)
            {
                yield return item;
            }
            foreach (T item in _second)
            {
                yield return item;
            }
        }

        // PORTED_RVA: 0x746c908
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}

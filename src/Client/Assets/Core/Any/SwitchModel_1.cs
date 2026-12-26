// PORTED_CLASS: Assets.Core.Any.SwitchModel`1
using System.Collections.Generic;

namespace Assets.Core.Any
{
    public sealed class SwitchModel<T>
    {
        private readonly IReadOnlyList<T> _items;
        private int _index;

        public T Current
        {
            // PORTED_RVA: 0x7b92bec
            get
            {
                if (_items.Count == 0)
                {
                    return default;
                }

                return _items[_index];
            }
        }

        public int Count
        {
            // PORTED_RVA: 0x7b92d24
            get => _items.Count;
        }

        // PORTED_RVA: 0x7b92bbc
        public SwitchModel(IReadOnlyList<T> items)
        {
            _items = items;
        }

        // PORTED_RVA: 0x7b92db0
        public void SwitchToNext()
        {
            if (_items.Count != 0)
            {
                _index = (_index + 1) % _items.Count;
            }
        }
    }
}

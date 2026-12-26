// PORTED_CLASS: Assets.Core.Extensions.ShuffledBag`1
namespace Assets.Core.Extensions
{
    public class ShuffledBag<T>
    {
        private readonly global::System.Collections.Generic.IReadOnlyList<T> _items;
        private readonly int[] _order;
        private readonly global::System.Random _random;
        private int _currentIndex;

        // PORTED_RVA: 0x7a953bc
        public int Count
        {
            get => _order.Length;
        }

        // PORTED_RVA: 0x7a953d4
        public ShuffledBag(global::System.Collections.Generic.IReadOnlyList<T> items, global::System.Random random = default)
        {
            _items = items ?? global::System.Array.Empty<T>();
            _order = new int[_items.Count];
            for (int i = 0; i < _order.Length; i++)
            {
                _order[i] = i;
            }
            _random = random ?? new global::System.Random();
            _currentIndex = 0;
        }

        // PORTED_RVA: 0x7a955d8
        public T Next()
        {
            if (_order.Length == 0)
            {
                return default;
            }
            if (_currentIndex >= _order.Length)
            {
                _currentIndex = 0;
            }
            int swapIndex = _random.Next(_currentIndex, _order.Length);
            int tmp = _order[_currentIndex];
            _order[_currentIndex] = _order[swapIndex];
            _order[swapIndex] = tmp;
            return _items[_order[_currentIndex++]];
        }
    }
}

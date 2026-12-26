// PORTED_CLASS: Models.Collection.OrderedSet`1
using System.Collections;
using System.Collections.Generic;

namespace Models.Collection
{
    public class OrderedSet<T> : ICollection<T>, IEnumerable<T>, IEnumerable, IOrderedEnumerable<T>
    {
        private readonly LinkedList<T> _items = new LinkedList<T>();
        private readonly IDictionary<T, LinkedListNode<T>> _nodes = new Dictionary<T, LinkedListNode<T>>();

        // PORTED_RVA: 0x76e6d80
        public int Count => _items.Count;

        // PORTED_RVA: 0x76e6d98
        public bool IsReadOnly => _nodes.IsReadOnly;

        // PORTED_RVA: 0x76e6e28
        public T First => _items.First.Value;

        // PORTED_RVA: 0x76e6808
        public OrderedSet()
        {
        }

        // PORTED_RVA: 0x76e68c0
        public IEnumerator<T> GetEnumerator()
        {
            return _items.GetEnumerator();
        }

        // PORTED_RVA: 0x76e6914
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        // PORTED_RVA: 0x76e6924
        public void Add(T item)
        {
            if (!_nodes.ContainsKey(item))
            {
                LinkedListNode<T> value = _items.AddLast(item);
                _nodes.Add(item, value);
            }
        }

        // PORTED_RVA: 0x76e6a94
        public void Clear()
        {
            _items.Clear();
            _nodes.Clear();
        }

        // PORTED_RVA: 0x76e6b4c
        public bool Contains(T item)
        {
            return _nodes.ContainsKey(item);
        }

        // PORTED_RVA: 0x76e6bec
        public void CopyTo(T[] array, int arrayIndex)
        {
            _items.CopyTo(array, arrayIndex);
        }

        // PORTED_RVA: 0x76e6c0c
        public bool Remove(T item)
        {
            if (!_nodes.TryGetValue(item, out LinkedListNode<T> value))
            {
                return false;
            }
            _nodes.Remove(item);
            _items.Remove(value);
            return true;
        }
    }
}

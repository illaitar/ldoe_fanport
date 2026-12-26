// PORTED_CLASS: Models.Utils.Heap.BinarySetHeap`1
using System;
using System.Collections.Generic;

namespace Models.Utils.Heap
{
    public class BinarySetHeap<T> : IHeap<T>
    {
        private readonly BinaryHeapComparator<T> _comparator;
        private int _capacity;
        private int _size;
        private T[] _heap = new T[0];
        private readonly IDictionary<T, int> _indexes = new Dictionary<T, int>();

        // PORTED_RVA: 0x7fa3cc4
        public bool IsEmpty => _size == 0;

        // PORTED_RVA: 0x7fa3c08
        public BinarySetHeap(BinaryHeapComparator<T> comparator)
        {
            _comparator = comparator;
        }

        // PORTED_RVA: 0x7fa3cd4
        public T GetMax()
        {
            if (_size == 0)
            {
                throw new NullReferenceException();
            }
            return _heap[0];
        }

        // PORTED_RVA: 0x7fa3d3c
        public void RemoveMax()
        {
            T item = _heap[0];
            T last = _heap[_size - 1];
            _indexes[last] = 0;
            _heap[0] = last;
            DecSize();
            _indexes.Remove(item);
            HeapifyDown(0);
        }

        // PORTED_RVA: 0x7fa3efc
        public void Insert(T item)
        {
            IncSize();
            _heap[_size - 1] = item;
            _indexes.Add(item, _size - 1);
            HeapifyUp(_size - 1);
        }

        // PORTED_RVA: 0x7fa4020
        private void HeapifyDown(int i)
        {
            while (2 * i + 1 < _size)
            {
                int left = 2 * i + 1;
                int right = 2 * i + 2;
                int best = right < _size && _comparator(_heap[right], _heap[left]) < 0 ? right : left;
                if (_comparator(_heap[i], _heap[best]) <= 0)
                {
                    break;
                }
                Swap(i, best);
                i = best;
            }
        }

        // PORTED_RVA: 0x7fa4170
        private void HeapifyUp(int i)
        {
            while (i > 0)
            {
                int parent = (i - 1) / 2;
                if (_comparator(_heap[i], _heap[parent]) >= 0)
                {
                    break;
                }
                Swap(i, parent);
                i = parent;
            }
        }

        // PORTED_RVA: 0x7fa4238
        private void Swap(int i, int j)
        {
            T a = _heap[i];
            T b = _heap[j];
            _indexes[a] = j;
            _indexes[b] = i;
            _heap[i] = b;
            _heap[j] = a;
        }

        // PORTED_RVA: 0x7fa4438
        private void IncSize()
        {
            int oldSize = _size;
            _size++;
            if (_size <= _capacity)
            {
                return;
            }
            _capacity = oldSize == 0 ? 1 : _capacity * 2;
            T[] oldHeap = _heap;
            _heap = new T[_capacity];
            oldHeap.CopyTo(_heap, 0);
        }

        // PORTED_RVA: 0x7fa44d0
        private void DecSize()
        {
            _size--;
        }
    }
}

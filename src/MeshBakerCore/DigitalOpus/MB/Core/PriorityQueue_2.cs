#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections;
using System.Collections.Generic;

namespace DigitalOpus.MB.Core
{
    public class PriorityQueue<TPriority, TValue> : ICollection<KeyValuePair<TPriority, TValue>>, IEnumerable<KeyValuePair<TPriority, TValue>>, IEnumerable
    {
        public List<KeyValuePair<TPriority, TValue>> _baseHeap;
        private IComparer<TPriority> _comparer;

        public bool IsEmpty
        {
            // PORTED_RVA: 0x773ef2c
            get => _baseHeap.Count == 0;
        }

        public int Count
        {
            // PORTED_RVA: 0x773f5f4
            get => _baseHeap.Count;
        }

        public bool IsReadOnly
        {
            // PORTED_RVA: 0x773f62c
            get => false;
        }

        // PORTED_RVA: 0x773ed8c
        public PriorityQueue() : this(Comparer<TPriority>.Default)
        {
        }

        // PORTED_RVA: 0x773edd0
        public PriorityQueue(IComparer<TPriority> comparer)
        {
            if (comparer == null)
            {
                throw new ArgumentNullException();
            }
            _baseHeap = new List<KeyValuePair<TPriority, TValue>>();
            _comparer = comparer;
        }

        // PORTED_RVA: 0x773ee74
        public void Enqueue(TPriority priority, TValue value)
        {
            Insert(priority, value);
        }

        // PORTED_RVA: 0x773ee84
        public KeyValuePair<TPriority, TValue> Dequeue()
        {
            if (!IsEmpty)
            {
                KeyValuePair<TPriority, TValue> result = _baseHeap[0];
                DeleteRoot();
                return result;
            }
            throw new InvalidOperationException("Priority queue is empty");
        }

        // PORTED_RVA: 0x773ef4c
        private void ExchangeElements(int pos1, int pos2)
        {
            KeyValuePair<TPriority, TValue> val = _baseHeap[pos1];
            _baseHeap[pos1] = _baseHeap[pos2];
            _baseHeap[pos2] = val;
        }

        // PORTED_RVA: 0x773f004
        private void Insert(TPriority priority, TValue value)
        {
            KeyValuePair<TPriority, TValue> val = new KeyValuePair<TPriority, TValue>(priority, value);
            _baseHeap.Add(val);
            HeapifyFromEndToBeginning(_baseHeap.Count - 1);
        }

        // PORTED_RVA: 0x773f0d8
        private int HeapifyFromEndToBeginning(int pos)
        {
            if (pos >= _baseHeap.Count)
            {
                return -1;
            }
            while (pos > 0)
            {
                int parentPos = (pos - 1) / 2;
                if (_comparer.Compare(_baseHeap[parentPos].Key, _baseHeap[pos].Key) > 0)
                {
                    ExchangeElements(parentPos, pos);
                    pos = parentPos;
                }
                else
                {
                    break;
                }
            }
            return pos;
        }

        // PORTED_RVA: 0x773f248
        private void DeleteRoot()
        {
            if (_baseHeap.Count <= 1)
            {
                _baseHeap.Clear();
                return;
            }
            _baseHeap[0] = _baseHeap[_baseHeap.Count - 1];
            _baseHeap.RemoveAt(_baseHeap.Count - 1);
            HeapifyFromBeginningToEnd(0);
        }

        // PORTED_RVA: 0x773f320
        private void HeapifyFromBeginningToEnd(int pos)
        {
            if (pos >= _baseHeap.Count)
            {
                return;
            }
            while (true)
            {
                int smallest = pos;
                int left = 2 * pos + 1;
                int right = 2 * pos + 2;
                if (left < _baseHeap.Count && _comparer.Compare(_baseHeap[smallest].Key, _baseHeap[left].Key) > 0)
                {
                    smallest = left;
                }
                if (right < _baseHeap.Count && _comparer.Compare(_baseHeap[smallest].Key, _baseHeap[right].Key) > 0)
                {
                    smallest = right;
                }
                if (smallest != pos)
                {
                    ExchangeElements(smallest, pos);
                    pos = smallest;
                }
                else
                {
                    break;
                }
            }
        }

        // PORTED_RVA: 0x773f574
        public void Add(KeyValuePair<TPriority, TValue> item)
        {
            Enqueue(item.Key, item.Value);
        }

        // PORTED_RVA: 0x773f59c
        public void Clear()
        {
            _baseHeap.Clear();
        }

        // PORTED_RVA: 0x773f5d4
        public bool Contains(KeyValuePair<TPriority, TValue> item)
        {
            return _baseHeap.Contains(item);
        }

        // PORTED_RVA: 0x773f60c
        public void CopyTo(KeyValuePair<TPriority, TValue>[] array, int arrayIndex)
        {
            _baseHeap.CopyTo(array, arrayIndex);
        }

        // PORTED_RVA: 0x773f634
        public bool Remove(KeyValuePair<TPriority, TValue> item)
        {
            int elementIdx = _baseHeap.IndexOf(item);
            if (elementIdx < 0)
            {
                return false;
            }
            _baseHeap[elementIdx] = _baseHeap[_baseHeap.Count - 1];
            _baseHeap.RemoveAt(_baseHeap.Count - 1);
            int newPos = HeapifyFromEndToBeginning(elementIdx);
            if (newPos == elementIdx)
            {
                HeapifyFromBeginningToEnd(elementIdx);
            }
            return true;
        }

        // PORTED_RVA: 0x773f720
        public IEnumerator<KeyValuePair<TPriority, TValue>> GetEnumerator()
        {
            return _baseHeap.GetEnumerator();
        }

        // PORTED_RVA: 0x773f774
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}

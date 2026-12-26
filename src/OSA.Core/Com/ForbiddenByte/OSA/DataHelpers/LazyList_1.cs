// PORTED_CLASS: Com.ForbiddenByte.OSA.DataHelpers.LazyList`1

using System;
using System.Collections;
using System.Collections.Generic;

namespace Com.ForbiddenByte.OSA.DataHelpers
{
    public class LazyList<T> : IList, ICollection, IEnumerable
    {
        public class EnumerableLazyList : IEnumerable<T>, IEnumerable
        {
            private LazyList<T> _LazyList;

            // PORTED_RVA: 0x8692a3c
            public EnumerableLazyList(LazyList<T> lazyList)
            {
                _LazyList = lazyList;
            }

            // PORTED_RVA: 0x8692a6c
            public IEnumerator<T> GetEnumerator()
            {
                return _LazyList.GetEnumeratorForExistingItems();
            }

            // PORTED_RVA: 0x8692a8c
            IEnumerator IEnumerable.GetEnumerator()
            {
                return GetEnumerator();
            }
        }

        private class IniniteNullList : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable
        {
            public T this[int index]
            {
                // PORTED_RVA: 0x6cc8030
                get { return default(T); }
                // PORTED_RVA: 0x6cc8038
                set { }
            }

            public int Count
            {
                // PORTED_RVA: 0x6cc803c
                get { return -1; }
            }

            public bool IsReadOnly
            {
                // PORTED_RVA: 0x6cc8044
                get { return true; }
            }

            // PORTED_RVA: 0x6cc804c
            public void Add(T item) { }

            // PORTED_RVA: 0x6cc8050
            public void Clear() { }

            // PORTED_RVA: 0x6cc8054
            public bool Contains(T item) { throw new NotImplementedException(); }

            // PORTED_RVA: 0x6cc8088
            public void CopyTo(T[] array, int arrayIndex) { }

            // PORTED_RVA: 0x6cc808c
            public IEnumerator<T> GetEnumerator() { throw new NotImplementedException(); }

            // PORTED_RVA: 0x6cc80c0
            public int IndexOf(T item) { throw new NotImplementedException(); }

            // PORTED_RVA: 0x6cc80f4
            public void Insert(int index, T item) { }

            // PORTED_RVA: 0x6cc80f8
            public bool Remove(T item) { throw new NotImplementedException(); }

            // PORTED_RVA: 0x6cc812c
            public void RemoveAt(int index) { }

            // PORTED_RVA: 0x6cc8130
            IEnumerator IEnumerable.GetEnumerator() { throw new NotImplementedException(); }

            // PORTED_RVA: 0x6cc8164
            public IniniteNullList() { }
        }

        private Dictionary<int, T> _BackingMap;
        private List<int> _Keys = new List<int>();
        private Func<int, T> _NewValueCreator;
        private IniniteNullList _InfiniteNullList = new IniniteNullList();

        object IList.this[int key]
        {
            // PORTED_RVA: 0x6f125bc
            get { return this[key]; }
            // PORTED_RVA: 0x6f125cc
            set { this[key] = (T)value; }
        }

        public T this[int key]
        {
            // PORTED_RVA: 0x6f12664
            get
            {
                if (key >= Count)
                    throw new ArgumentOutOfRangeException("key", key, "must be less than Count=" + Count);

                T val;
                if (TryGet(key, out val))
                    return val;

                val = _NewValueCreator(key);
                if (!_BackingMap.ContainsKey(key))
                    SetManuallyCreatedValueForFirstTime(key, val);

                return val;
            }
            // PORTED_RVA: 0x6f127bc
            set { SetOrUpdateManuallyCreatedValue(key, value); }
        }

        // PORTED_RVA: 0x6f127cc
        // PORTED_RVA: 0x6f127d4
        public int Count { get; private set; }

        public int ExistingCount
        {
            // PORTED_RVA: 0x6f127dc
            get { return _Keys.Count; }
        }

        public EnumerableLazyList AsEnumerableForExistingItems
        {
            // PORTED_RVA: 0x6f12824
            get { return new EnumerableLazyList(this); }
        }

        bool IList.IsFixedSize
        {
            // PORTED_RVA: 0x6f12888
            get { return false; }
        }

        bool IList.IsReadOnly
        {
            // PORTED_RVA: 0x6f12890
            get { return false; }
        }

        bool ICollection.IsSynchronized
        {
            // PORTED_RVA: 0x6f12898
            get { return false; }
        }

        object ICollection.SyncRoot
        {
            // PORTED_RVA: 0x6f128a0
            get { return this; }
        }

        // PORTED_RVA: 0x6f128a4
        public LazyList(Func<int, T> newValueCreator, int initialCount)
        {
            _NewValueCreator = newValueCreator;
            if (initialCount < 0)
                initialCount = 0;
            InitWithNewCount(initialCount);
        }

        // PORTED_RVA: 0x6f129b0
        public void InitWithNewCount(int newCount)
        {
            int initialCapacity = Math.Min(newCount, 1024);
            _BackingMap = new Dictionary<int, T>(initialCapacity);
            _Keys = new List<int>(initialCapacity);
            Count = newCount;
        }

        // PORTED_RVA: 0x6f12ad4
        public void Add(int count)
        {
            Count += count;
        }

        // PORTED_RVA: 0x6f12ae4
        public void InsertAtStart(int count)
        {
            InsertWhenKeyStartIdxKnown(0, 0, count);
        }

        // PORTED_RVA: 0x6f12afc
        public void Insert(int index, int count)
        {
            int keyStartIdx = _Keys.BinarySearch(index);
            if (keyStartIdx < 0)
                keyStartIdx = ~keyStartIdx;
            InsertWhenKeyStartIdxKnown(keyStartIdx, index, count);
        }

        // PORTED_RVA: 0x6f12b80
        private void InsertWhenKeyStartIdxKnown(int keyStartIdx, int index, int count)
        {
            for (int i = _Keys.Count - 1; i >= keyStartIdx; i--)
            {
                int key = _Keys[i];
                int newKey = key + count;
                _Keys[i] = newKey;
                _BackingMap[newKey] = _BackingMap[key];
                _BackingMap.Remove(key);
            }
            Count += count;
        }

        // PORTED_RVA: 0x6f12cc8
        public void Clear()
        {
            _BackingMap.Clear();
            _Keys.Clear();
            Count = 0;
        }

        // PORTED_RVA: 0x6f12d38
        [Obsolete("Use Remove(int index, int count) below")]
        public void RemoveAt(int index)
        {
            Remove(index, 1);
        }

        // PORTED_RVA: 0x6f12d4c
        public int Remove(T value)
        {
            foreach (KeyValuePair<int, T> kv in _BackingMap)
            {
                if (kv.Value.Equals(value))
                {
                    Remove(kv.Key, 1);
                    return kv.Key;
                }
            }
            return -1;
        }

        // PORTED_RVA: 0x6f12e98
        public void Remove(int index, int count)
        {
            int keyIdx = _Keys.BinarySearch(index);
            if (keyIdx < 0)
                keyIdx = ~keyIdx;

            int indexEndExcl = index + count;
            while (keyIdx < _Keys.Count)
            {
                int key = _Keys[keyIdx];
                if (key >= indexEndExcl)
                    break;
                _Keys.RemoveAt(keyIdx);
                _BackingMap.Remove(key);
            }

            while (keyIdx < _Keys.Count)
            {
                int key = _Keys[keyIdx];
                int newKey = key - count;
                _Keys[keyIdx] = newKey;
                _BackingMap[newKey] = _BackingMap[key];
                _BackingMap.Remove(key);
                keyIdx++;
            }

            Count -= count;
        }

        // PORTED_RVA: 0x6f13088
        private IEnumerator<T> GetEnumeratorForExistingItems()
        {
            for (int i = 0; i < _Keys.Count; i++)
                yield return _BackingMap[_Keys[i]];
        }

        // PORTED_RVA: 0x6f13104
        public bool TryGet(int index, out T val)
        {
            return _BackingMap.TryGetValue(index, out val);
        }

        // PORTED_RVA: 0x6f13124
        public T GetUnchecked(int index)
        {
            return _BackingMap[index];
        }

        // PORTED_RVA: 0x6f13144
        public void GetIndicesOfClosestExistingItems(int index, out int prevIndex, out int nextIndex)
        {
            if (index < 0)
                throw new ArgumentOutOfRangeException("index", "can't be negative");
            if (index == int.MaxValue)
                throw new ArgumentOutOfRangeException("index", "can't be int.MaxValue");

            int keyIdx = _Keys.BinarySearch(index);
            int prevKeyIdx;
            int nextKeyIdx;
            if (keyIdx < 0)
            {
                int nextIfInserted = ~keyIdx;
                if (nextIfInserted == 0)
                {
                    prevKeyIdx = -1;
                    nextKeyIdx = 1;
                }
                else
                {
                    prevKeyIdx = nextIfInserted - 1;
                    prevIndex = _Keys[prevKeyIdx];
                    nextKeyIdx = nextIfInserted;
                }
            }
            else
            {
                prevKeyIdx = keyIdx - 1;
                nextKeyIdx = keyIdx + 1;
            }

            if (prevKeyIdx >= 0 && prevKeyIdx < _Keys.Count)
                prevIndex = _Keys[prevKeyIdx];
            else
                prevIndex = -1;

            if (nextKeyIdx >= 0 && nextKeyIdx < _Keys.Count)
                nextIndex = _Keys[nextKeyIdx];
            else
                nextIndex = -1;
        }

        // PORTED_RVA: 0x6f1332c
        public void SetOrUpdateManuallyCreatedValue(int index, T val)
        {
            if (index < 0 || index >= Count)
                throw new ArgumentOutOfRangeException("index", index, "Must be >=0 and less than Count(" + Count + ")");

            if (_BackingMap.ContainsKey(index))
                _BackingMap[index] = val;
            else
                SetManuallyCreatedValueForFirstTime(index, val);
        }

        // PORTED_RVA: 0x6f13480
        public bool UncacheValue(int index)
        {
            if (index < 0 || index >= Count)
                throw new ArgumentOutOfRangeException("index", index, "Must be >=0 and less than Count(" + Count + ")");

            if (!_BackingMap.Remove(index))
                return false;

            int keyIdx = _Keys.BinarySearch(index);
            if (keyIdx < 0)
                throw new InvalidOperationException("Internal bug: Key index " + keyIdx + " for key " + index + ", but the value was found in the backing map. Count=" + Count);

            _Keys.RemoveAt(keyIdx);
            return true;
        }

        // PORTED_RVA: 0x6f13714
        public void AllocateNullSlots(int startingIndex, int valuesReadCount)
        {
            SetOrUpdateManuallyCreatedValues(startingIndex, _InfiniteNullList, 0, valuesReadCount);
        }

        // PORTED_RVA: 0x6f13730
        public void SetOrUpdateManuallyCreatedValues(int startingIndex, IList<T> values, int valsReadIndex, int valsReadCount)
        {
            int keyIdx = _Keys.BinarySearch(startingIndex);
            if (keyIdx < 0)
                keyIdx = ~keyIdx;

            for (int i = 0; i < valsReadCount; i++)
            {
                int idx = startingIndex + i;
                _BackingMap[idx] = values[valsReadIndex + i];
                int curKeyIdx = keyIdx + i;
                if (curKeyIdx == _Keys.Count || _Keys[curKeyIdx] != idx)
                    _Keys.Insert(curKeyIdx, idx);
            }
        }

        // PORTED_RVA: 0x6f138f8
        private void SetManuallyCreatedValueForFirstTime(int index, T val)
        {
            _BackingMap.Add(index, val);
            int keyIdx = _Keys.BinarySearch(index);
            _Keys.Insert(~keyIdx, index);
        }

        // PORTED_RVA: 0x6f139ac
        int IList.Add(object value)
        {
            int count = Count;
            ((IList)this).Insert(count, value);
            return count;
        }

        // PORTED_RVA: 0x6f13a64
        void IList.Clear()
        {
            Clear();
        }

        // PORTED_RVA: 0x6f13a74
        bool IList.Contains(object value)
        {
            return IndexOf(value) != -1;
        }

        // PORTED_RVA: 0x6f13a98
        int IList.IndexOf(object value)
        {
            return IndexOf(value);
        }

        // PORTED_RVA: 0x6f13aa8
        void IList.Insert(int index, object value)
        {
            AllocateNullSlots(index, 1);
            SetOrUpdateManuallyCreatedValue(index, (T)value);
        }

        // PORTED_RVA: 0x6f13b5c
        void IList.Remove(object value)
        {
            int index = IndexOf(value);
            if (index == -1)
                return;
            Remove(index, 1);
        }

        // PORTED_RVA: 0x6f13bb4
        void IList.RemoveAt(int index)
        {
            Remove(index, 1);
        }

        // PORTED_RVA: 0x6f13bc8
        void ICollection.CopyTo(Array array, int index)
        {
            for (int i = 0; i < Count; i++)
                array.SetValue(this[i], index + i);
        }

        // PORTED_RVA: 0x6f13c48
        IEnumerator IEnumerable.GetEnumerator()
        {
            for (int i = 0; i < Count; i++)
                yield return this[i];
        }

        // PORTED_RVA: 0x6f13cc4
        private int IndexOf(object value)
        {
            foreach (KeyValuePair<int, T> kv in _BackingMap)
            {
                if ((object)kv.Value == value)
                    return kv.Key;
            }
            return -1;
        }
    }
}

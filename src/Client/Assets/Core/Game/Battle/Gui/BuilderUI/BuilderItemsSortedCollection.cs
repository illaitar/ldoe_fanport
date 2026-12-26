// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.BuilderItemsSortedCollection
using System;
using System.Collections;
using System.Collections.Generic;

namespace Assets.Core.Game.Battle.Gui.BuilderUI
{
    public sealed class BuilderItemsSortedCollection :
        ICollection<BuilderItemDataProvider>,
        IEnumerable<BuilderItemDataProvider>,
        IEnumerable,
        ICollection,
        IReadOnlyList<BuilderItemDataProvider>,
        IReadOnlyCollection<BuilderItemDataProvider>
    {
        private readonly SortedList<int, BuilderItemDataProvider> _sortedList;

        // PORTED_RVA: 0x4ca5430
        // PORTED_RVA: 0x4ca54cc
        public event Action Changed = delegate { };

        // PORTED_RVA: 0x4ca5568
        public bool IsReadOnly => false;

        // PORTED_RVA: 0x4ca5570
        public bool IsSynchronized => false;

        // PORTED_RVA: 0x4ca5578
        public object SyncRoot => ((ICollection)_sortedList).SyncRoot;

        // PORTED_RVA: 0x4ca561c
        public int Count => _sortedList.Count;

        // PORTED_RVA: 0x4ca57b8
        // PORTED_RVA: 0x4ca58b4
        public BuilderItemDataProvider this[int index]
        {
            get => _sortedList[_sortedList.Keys[index]];
            set => _sortedList[_sortedList.Keys[index]] = value;
        }

        // PORTED_RVA: 0x4ca5664
        public BuilderItemsSortedCollection()
        {
            _sortedList = new SortedList<int, BuilderItemDataProvider>();
        }

        // PORTED_RVA: 0x4ca566c
        public BuilderItemsSortedCollection(int capacity)
        {
            _sortedList = new SortedList<int, BuilderItemDataProvider>(capacity);
        }

        // PORTED_RVA: 0x4ca59b8
        public IEnumerator<BuilderItemDataProvider> GetEnumerator()
        {
            return _sortedList.Values.GetEnumerator();
        }

        // PORTED_RVA: 0x4ca5a7c
        IEnumerator IEnumerable.GetEnumerator()
        {
            return _sortedList.Values.GetEnumerator();
        }

        // PORTED_RVA: 0x4ca5a80
        public void Add(int key, BuilderItemDataProvider item)
        {
            _sortedList.Add(key, item);
            CallChanged();
        }

        // PORTED_RVA: 0x4ca5b2c
        public void Add(BuilderItemDataProvider item)
        {
            _sortedList.Add(_sortedList.Count, item);
            CallChanged();
        }

        // PORTED_RVA: 0x4ca5b80
        public void Clear()
        {
            _sortedList.Clear();
            CallChanged();
        }

        // PORTED_RVA: 0x4ca5bf4
        public bool Contains(BuilderItemDataProvider item)
        {
            return _sortedList.Values.Contains(item);
        }

        // PORTED_RVA: 0x4ca5cc4
        public bool ContainsKey(int key)
        {
            return _sortedList.ContainsKey(key);
        }

        // PORTED_RVA: 0x4ca5d1c
        public void CopyTo(BuilderItemDataProvider[] array, int arrayIndex)
        {
            _sortedList.Values.CopyTo(array, arrayIndex);
        }

        // PORTED_RVA: 0x4ca5dfc
        public void CopyTo(Array array, int index)
        {
            ((ICollection)_sortedList.Values).CopyTo(array, index);
        }

        // PORTED_RVA: 0x4ca5f18
        public bool Remove(BuilderItemDataProvider item)
        {
            int index = _sortedList.IndexOfValue(item);
            if (index != -1)
            {
                RemoveAtIndex(index);
            }
            return index != -1;
        }

        // PORTED_RVA: 0x4ca6010
        public void RemoveAtKey(int key)
        {
            _sortedList.Remove(key);
            CallChanged();
        }

        // PORTED_RVA: 0x4ca5f94
        public void RemoveAtIndex(int index)
        {
            _sortedList.RemoveAt(index);
            CallChanged();
        }

        // PORTED_RVA: 0x4ca608c
        public BuilderItemsSortedCollection Clone(Func<BuilderItemDataProvider, bool> filterPredicate = null)
        {
            BuilderItemsSortedCollection clone = new BuilderItemsSortedCollection(_sortedList.Count);
            foreach (KeyValuePair<int, BuilderItemDataProvider> pair in _sortedList)
            {
                if (filterPredicate == null || filterPredicate(pair.Value))
                {
                    clone.Add(pair.Key, pair.Value);
                }
            }
            return clone;
        }

        // PORTED_RVA: 0x4ca5b10
        private void CallChanged()
        {
            Changed.Invoke();
        }
    }
}

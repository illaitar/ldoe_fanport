// PORTED_CLASS: Com.ForbiddenByte.OSA.DataHelpers.FilterableDataHelper`1

using System;
using System.Collections;
using System.Collections.Generic;
using Com.ForbiddenByte.OSA.Core;

namespace Com.ForbiddenByte.OSA.DataHelpers
{
    public class FilterableDataHelper<T> : IEnumerable<T>, IEnumerable
    {
        private List<T> _FilteredList;
        private List<T> _DataList;
        private List<int> _FilteredItemIndex;
        private bool _UseFilteredData = true;
        private IOSA _Adapter;
        private bool _KeepVelocityOnCountChange;
        private Predicate<T> _FilteringCriteria;

        public bool UseFilteredData
        {
            // PORTED_RVA: 0x6b88c50
            get { return _UseFilteredData; }
            // PORTED_RVA: 0x6b88c58
            set { _UseFilteredData = value; }
        }

        public T this[int index]
        {
            // PORTED_RVA: 0x6b88c60
            get { return CurrentList[index]; }
        }

        public int Count
        {
            // PORTED_RVA: 0x6b88d44
            get { return CurrentList.Count; }
        }

        public Predicate<T> FilteringCriteria
        {
            // PORTED_RVA: 0x6b88d80
            set
            {
                if (value == null)
                    throw new ArgumentNullException("Please make sure your predicate is valid");

                _FilteringCriteria = value;
                RemakeFilteredItems();
                _Adapter.ResetItems(CurrentList.Count, false, false);
            }
        }

        private List<T> CurrentList
        {
            // PORTED_RVA: 0x6b88edc
            get { return _UseFilteredData ? _FilteredList : _DataList; }
        }

        // PORTED_RVA: 0x6b889bc
        public FilterableDataHelper(IOSA iAdapter, bool keepVelocityOnCountChange = true)
        {
            _DataList = new List<T>();
            _Adapter = iAdapter;
            _FilteredList = new List<T>();
            _FilteredItemIndex = new List<int>();
            _FilteringCriteria = item => true;
            _KeepVelocityOnCountChange = keepVelocityOnCountChange;
        }

        // PORTED_RVA: 0x6b88ef8
        IEnumerator<T> IEnumerable<T>.GetEnumerator()
        {
            return CurrentList.GetEnumerator();
        }

        // PORTED_RVA: 0x6b88fc8
        IEnumerator IEnumerable.GetEnumerator()
        {
            return CurrentList.GetEnumerator();
        }

        // PORTED_RVA: 0x6b89098
        public void InsertItems(int index, IList<T> models, bool freezeEndEdge = false)
        {
            _DataList.InsertRange(index, models);

            int binarySearchResult = _FilteredItemIndex.BinarySearch(index);
            List<T> filteredModelsToAdd = new List<T>();
            List<int> filteredIndicesToAdd = new List<int>();

            int filteredStartIndex = binarySearchResult < 0 ? ~binarySearchResult : binarySearchResult;
            int filteredInsertIndex = binarySearchResult < 0 ? Math.Max(0, filteredStartIndex - 1) : filteredStartIndex;

            for (int i = 0; i < models.Count; i++)
            {
                T item = models[i];
                if (_FilteringCriteria(item))
                {
                    filteredModelsToAdd.Add(item);
                    filteredIndicesToAdd.Add(index + i);
                }
            }

            for (int i = filteredStartIndex; i < _FilteredItemIndex.Count; i++)
                _FilteredItemIndex[i] += models.Count;

            _FilteredList.InsertRange(filteredInsertIndex, filteredModelsToAdd);
            _FilteredItemIndex.InsertRange(filteredInsertIndex, filteredIndicesToAdd);

            if (_Adapter.InsertAtIndexSupported)
            {
                if (_UseFilteredData)
                    _Adapter.InsertItems(filteredStartIndex, filteredModelsToAdd.Count, freezeEndEdge, _KeepVelocityOnCountChange);
                else
                    _Adapter.InsertItems(index, models.Count, freezeEndEdge, _KeepVelocityOnCountChange);
            }
            else
            {
                _Adapter.ResetItems(CurrentList.Count, freezeEndEdge, _KeepVelocityOnCountChange);
            }
        }

        // PORTED_RVA: 0x6b898f0
        public void InsertItemsAtStart(IList<T> models, bool freezeEndEdge = false)
        {
            InsertItems(0, models, freezeEndEdge);
        }

        // PORTED_RVA: 0x6b89914
        public void InsertItemsAtEnd(IList<T> models, bool freezeEndEdge = false)
        {
            InsertItems(_DataList.Count, models, freezeEndEdge);
        }

        // PORTED_RVA: 0x6b89980
        public void InsertOne(int unfilteredIndex, T model, bool freezeEndEdge = false)
        {
            _DataList.Insert(unfilteredIndex, model);

            int binarySearchResult = _FilteredItemIndex.BinarySearch(unfilteredIndex);
            int filteredIndex = binarySearchResult < 0 ? Math.Max(0, ~binarySearchResult - 1) : binarySearchResult;

            for (int i = filteredIndex; i < _FilteredItemIndex.Count; i++)
                _FilteredItemIndex[i]++;

            bool matches = _FilteringCriteria(model);
            if (matches)
            {
                _FilteredList.Insert(filteredIndex, model);
                _FilteredItemIndex.Insert(filteredIndex, unfilteredIndex);
            }

            if (_Adapter.InsertAtIndexSupported)
            {
                int count = UseFilteredData ? (matches ? 1 : 0) : 1;
                int idx = _UseFilteredData ? filteredIndex : unfilteredIndex;
                _Adapter.InsertItems(idx, count, freezeEndEdge, _KeepVelocityOnCountChange);
            }
            else
            {
                _Adapter.ResetItems(CurrentList.Count, freezeEndEdge, _KeepVelocityOnCountChange);
            }
        }

        // PORTED_RVA: 0x6b89e6c
        public void InsertOneAtStart(T model, bool freezeEndEdge = false)
        {
            InsertOne(0, model, freezeEndEdge);
        }

        // PORTED_RVA: 0x6b89f44
        public void InsertOneAtEnd(T model, bool freezeEndEdge = false)
        {
            InsertOne(_DataList.Count, model, freezeEndEdge);
        }

        // PORTED_RVA: 0x6b8a070
        public void RemoveItems(int index, int count, bool freezeEndEdge = false)
        {
            _DataList.RemoveRange(index, count);

            int endIdx = _FilteredItemIndex.BinarySearch(index + count);
            int startIdx = _FilteredItemIndex.BinarySearch(index);
            if (startIdx < 0)
                startIdx = ~startIdx;
            if (endIdx < 0)
                endIdx = ~endIdx;

            int filteredRemoveCount = endIdx - startIdx;
            for (int i = endIdx; i < _FilteredItemIndex.Count; i++)
                _FilteredItemIndex[i] -= count;

            _FilteredItemIndex.RemoveRange(startIdx, filteredRemoveCount);
            _FilteredList.RemoveRange(startIdx, filteredRemoveCount);

            if (_Adapter.RemoveFromIndexSupported)
            {
                if (_UseFilteredData)
                {
                    if (filteredRemoveCount <= 0)
                        return;
                    _Adapter.RemoveItems(startIdx, filteredRemoveCount, freezeEndEdge, _KeepVelocityOnCountChange);
                }
                else
                {
                    _Adapter.RemoveItems(index, count, _KeepVelocityOnCountChange, false);
                }
            }
            else
            {
                _Adapter.ResetItems(CurrentList.Count, freezeEndEdge, _KeepVelocityOnCountChange);
            }
        }

        // PORTED_RVA: 0x6b8a484
        public void RemoveItemsFromStart(int count, bool freezeEndEdge = false)
        {
            RemoveItems(0, count, freezeEndEdge);
        }

        // PORTED_RVA: 0x6b8a4a8
        public void RemoveItemsFromEnd(int count, bool freezeEndEdge = false)
        {
            RemoveItems(_DataList.Count - count, count, freezeEndEdge);
        }

        // PORTED_RVA: 0x6b8a514
        public void RemoveOne(int unfilteredIndex, bool freezeEndEdge = false)
        {
            RemoveItems(unfilteredIndex, 1, freezeEndEdge);
        }

        // PORTED_RVA: 0x6b8a534
        public void RemoveOneFromStart(bool freezeEndEdge = false)
        {
            RemoveOne(0, freezeEndEdge);
        }

        // PORTED_RVA: 0x6b8a554
        public void RemoveOneFromEnd(bool freezeEndEdge = false)
        {
            RemoveOne(_DataList.Count - 1, freezeEndEdge);
        }

        // PORTED_RVA: 0x6b8a5b0
        public void ResetItems(IList<T> models, bool freezeEndEdge = false)
        {
            _DataList.Clear();
            _DataList.AddRange(models);
            RemakeFilteredItems();
            _Adapter.ResetItems(CurrentList.Count, freezeEndEdge, _KeepVelocityOnCountChange);
        }

        // PORTED_RVA: 0x6b8a704
        public void ResetItemsByReplacingListInstance(List<T> newListInstance, bool freezeEndEdge = false)
        {
            _DataList.Clear();
            _DataList = newListInstance;
            RemakeFilteredItems();
            _Adapter.ResetItems(CurrentList.Count, freezeEndEdge, _KeepVelocityOnCountChange);
        }

        // PORTED_RVA: 0x6b8a84c
        public void NotifyListChangedExternally(bool freezeEndEdge = false)
        {
            RemakeFilteredItems();
            _Adapter.ResetItems(CurrentList.Count, freezeEndEdge, _KeepVelocityOnCountChange);
        }

        // PORTED_RVA: 0x6b8a960
        public int GetUnfilteredIdex(int filteredIndex)
        {
            if (!_UseFilteredData)
                return filteredIndex;

            return _FilteredItemIndex[filteredIndex];
        }

        // PORTED_RVA: 0x6b8a9d0
        private void RemakeFilteredItems()
        {
            _FilteredList.Clear();
            _FilteredItemIndex.Clear();
            for (int i = 0; i < _DataList.Count; i++)
            {
                T item = _DataList[i];
                if (_FilteringCriteria(item))
                {
                    _FilteredList.Add(item);
                    _FilteredItemIndex.Add(i);
                }
            }
        }
    }
}

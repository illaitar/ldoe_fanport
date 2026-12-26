// PORTED_CLASS: Com.ForbiddenByte.OSA.DataHelpers.LazyDataHelper`1

using System;
using Com.ForbiddenByte.OSA.Core;

namespace Com.ForbiddenByte.OSA.DataHelpers
{
    public class LazyDataHelper<T>
    {
        protected IOSA _Adapter;
        protected LazyList<T> _DataList;
        private bool _KeepVelocityOnCountChange;

        public int Count
        {
            // PORTED_RVA: 0x6f116bc
            get { return _DataList.Count; }
        }

        public LazyList<T> List
        {
            // PORTED_RVA: 0x6f116e0
            get { return _DataList; }
        }

        // PORTED_RVA: 0x6f116e8
        // PORTED_RVA: 0x6f116f0
        public bool SkipNotifyingAdapterForNextEvent { get; set; }

        // PORTED_RVA: 0x6f116f8
        public LazyDataHelper(IOSA iAdapter, Func<int, T> newModelCreator, bool keepVelocityOnCountChange = true)
        {
            _Adapter = iAdapter;
            _DataList = new LazyList<T>(newModelCreator, 0);
            _KeepVelocityOnCountChange = keepVelocityOnCountChange;
        }

        // PORTED_RVA: 0x6f11798
        public T GetOrCreate(int index)
        {
            return _DataList[index];
        }

        // PORTED_RVA: 0x6f1185c
        public LazyList<T>.EnumerableLazyList GetEnumerableForExistingItems()
        {
            return _DataList.AsEnumerableForExistingItems;
        }

        // PORTED_RVA: 0x6f11880
        public void InsertItems(int index, int count, bool freezeEndEdge = false)
        {
            _DataList.Insert(index, count);
            if (SkipNotifyingAdapterForNextEvent)
                SkipNotifyingAdapterForNextEvent = false;
            else
                InsertItemsInternal(index, count, freezeEndEdge);
        }

        // PORTED_RVA: 0x6f1192c
        public void InsertItemsAtStart(int count, bool freezeEndEdge = false)
        {
            InsertItems(0, count, freezeEndEdge);
        }

        // PORTED_RVA: 0x6f11950
        public void InsertItemsAtEnd(int count, bool freezeEndEdge = false)
        {
            InsertItems(_DataList.Count, count, freezeEndEdge);
        }

        // PORTED_RVA: 0x6f119bc
        public void InsertOneManuallyCreated(int index, T model, bool freezeEndEdge = false)
        {
            _DataList.Insert(index, 1);
            _DataList.SetOrUpdateManuallyCreatedValue(index, model);
            if (SkipNotifyingAdapterForNextEvent)
                SkipNotifyingAdapterForNextEvent = false;
            else
                InsertItemsInternal(index, 1, freezeEndEdge);
        }

        // PORTED_RVA: 0x6f11b40
        public void RemoveItems(int index, int count, bool freezeEndEdge = false)
        {
            _DataList.Remove(index, count);
            if (SkipNotifyingAdapterForNextEvent)
                SkipNotifyingAdapterForNextEvent = false;
            else
                RemoveItemsInternal(index, count, freezeEndEdge);
        }

        // PORTED_RVA: 0x6f11bec
        public void RemoveItemsFromStart(int count, bool freezeEndEdge = false)
        {
            RemoveItems(0, count, freezeEndEdge);
        }

        // PORTED_RVA: 0x6f11c10
        public void RemoveItemsFromEnd(int count, bool freezeEndEdge = false)
        {
            RemoveItems(_DataList.Count - count, count, freezeEndEdge);
        }

        // PORTED_RVA: 0x6f11c7c
        public void RemoveOne(T model, bool freezeEndEdge = false)
        {
            int index = _DataList.Remove(model);
            if (index == -1)
                throw new OSAException("Not found: " + model);

            if (SkipNotifyingAdapterForNextEvent)
                SkipNotifyingAdapterForNextEvent = false;
            else
                RemoveItemsInternal(index, 1, freezeEndEdge);
        }

        // PORTED_RVA: 0x6f11f5c
        public void ResetItems(int count, bool freezeEndEdge = false)
        {
            _DataList.InitWithNewCount(count);
            if (SkipNotifyingAdapterForNextEvent)
                SkipNotifyingAdapterForNextEvent = false;
            else
                _Adapter.ResetItems(_DataList.Count, freezeEndEdge, _KeepVelocityOnCountChange);
        }

        // PORTED_RVA: 0x6f120ac
        public void NotifyListChangedExternally(bool freezeEndEdge = false)
        {
            if (SkipNotifyingAdapterForNextEvent)
                throw new OSAException("Don't set SkipNotifyingAdapterForNextEvent=true before calling NotifyListChangedExternally");

            _Adapter.ResetItems(_DataList.Count, freezeEndEdge, _KeepVelocityOnCountChange);
        }

        // PORTED_RVA: 0x6f121ec
        private void InsertItemsInternal(int index, int count, bool freezeEndEdge)
        {
            if (_Adapter.InsertAtIndexSupported)
                _Adapter.InsertItems(index, count, freezeEndEdge, _KeepVelocityOnCountChange);
            else
                _Adapter.ResetItems(_DataList.Count, freezeEndEdge, _KeepVelocityOnCountChange);
        }

        // PORTED_RVA: 0x6f123d4
        private void RemoveItemsInternal(int index, int count, bool freezeEndEdge)
        {
            if (_Adapter.RemoveFromIndexSupported)
                _Adapter.RemoveItems(index, count, freezeEndEdge, _KeepVelocityOnCountChange);
            else
                _Adapter.ResetItems(_DataList.Count, freezeEndEdge, _KeepVelocityOnCountChange);
        }
    }
}

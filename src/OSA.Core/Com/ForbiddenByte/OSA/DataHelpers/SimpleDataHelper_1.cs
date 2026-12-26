// PORTED_CLASS: Com.ForbiddenByte.OSA.DataHelpers.SimpleDataHelper`1

using System.Collections;
using System.Collections.Generic;
using Com.ForbiddenByte.OSA.Core;

namespace Com.ForbiddenByte.OSA.DataHelpers
{
    public class SimpleDataHelper<T> : IEnumerable<T>, IEnumerable
    {
        protected IOSA _Adapter;
        protected List<T> _DataList;
        private bool _KeepVelocityOnCountChange;

        public int Count
        {
            // PORTED_RVA: 0x7a962dc
            get { return _DataList.Count; }
        }

        public T this[int index]
        {
            // PORTED_RVA: 0x7a962f4
            get { return _DataList[index]; }
        }

        public List<T> List
        {
            // PORTED_RVA: 0x7a96314
            get { return _DataList; }
        }

        // PORTED_RVA: 0x7a9631c
        public SimpleDataHelper(IOSA iAdapter, bool keepVelocityOnCountChange = true)
        {
            _Adapter = iAdapter;
            _DataList = new List<T>();
            _KeepVelocityOnCountChange = keepVelocityOnCountChange;
        }

        // PORTED_RVA: 0x7a963ac
        IEnumerator<T> IEnumerable<T>.GetEnumerator()
        {
            return _DataList.GetEnumerator();
        }

        // PORTED_RVA: 0x7a96408
        IEnumerator IEnumerable.GetEnumerator()
        {
            return _DataList.GetEnumerator();
        }

        // PORTED_RVA: 0x7a96464
        public void InsertItems(int index, IList<T> models, bool freezeEndEdge = false)
        {
            _DataList.InsertRange(index, models);
            if (_Adapter.InsertAtIndexSupported)
                _Adapter.InsertItems(index, models.Count, freezeEndEdge, _KeepVelocityOnCountChange);
            else
                _Adapter.ResetItems(_DataList.Count, freezeEndEdge, _KeepVelocityOnCountChange);
        }

        // PORTED_RVA: 0x7a966d8
        public void InsertItemsAtStart(IList<T> models, bool freezeEndEdge = false)
        {
            InsertItems(0, models, freezeEndEdge);
        }

        // PORTED_RVA: 0x7a966f8
        public void InsertItemsAtEnd(IList<T> models, bool freezeEndEdge = false)
        {
            InsertItems(_DataList.Count, models, freezeEndEdge);
        }

        // PORTED_RVA: 0x7a96728
        public void InsertOne(int index, T model, bool freezeEndEdge = false)
        {
            _DataList.Insert(index, model);
            if (_Adapter.InsertAtIndexSupported)
                _Adapter.InsertItems(index, 1, freezeEndEdge, _KeepVelocityOnCountChange);
            else
                _Adapter.ResetItems(_DataList.Count, freezeEndEdge, _KeepVelocityOnCountChange);
        }

        // PORTED_RVA: 0x7a9691c
        public void InsertOneAtStart(T model, bool freezeEndEdge = false)
        {
            InsertOne(0, model, freezeEndEdge);
        }

        // PORTED_RVA: 0x7a9693c
        public void InsertOneAtEnd(T model, bool freezeEndEdge = false)
        {
            InsertOne(_DataList.Count, model, freezeEndEdge);
        }

        // PORTED_RVA: 0x7a9696c
        public void RemoveItems(int index, int count, bool freezeEndEdge = false)
        {
            _DataList.RemoveRange(index, count);
            if (_Adapter.RemoveFromIndexSupported)
                _Adapter.RemoveItems(index, count, freezeEndEdge, _KeepVelocityOnCountChange);
            else
                _Adapter.ResetItems(_DataList.Count, freezeEndEdge, _KeepVelocityOnCountChange);
        }

        // PORTED_RVA: 0x7a96b60
        public void RemoveItemsFromStart(int count, bool freezeEndEdge = false)
        {
            RemoveItems(0, count, freezeEndEdge);
        }

        // PORTED_RVA: 0x7a96b80
        public void RemoveItemsFromEnd(int count, bool freezeEndEdge = false)
        {
            RemoveItems(_DataList.Count - count, count, freezeEndEdge);
        }

        // PORTED_RVA: 0x7a96bb4
        public void RemoveOne(int index, bool freezeEndEdge = false)
        {
            _DataList.RemoveAt(index);
            if (_Adapter.RemoveFromIndexSupported)
                _Adapter.RemoveItems(index, 1, freezeEndEdge, _KeepVelocityOnCountChange);
            else
                _Adapter.ResetItems(_DataList.Count, freezeEndEdge, _KeepVelocityOnCountChange);
        }

        // PORTED_RVA: 0x7a96d94
        public void RemoveOneFromStart(bool freezeEndEdge = false)
        {
            RemoveOne(0, freezeEndEdge);
        }

        // PORTED_RVA: 0x7a96dac
        public void RemoveOneFromEnd(bool freezeEndEdge = false)
        {
            RemoveOne(_DataList.Count - 1, freezeEndEdge);
        }

        // PORTED_RVA: 0x7a96ddc
        public void ResetItems(IList<T> models, bool freezeEndEdge = false)
        {
            _DataList.Clear();
            _DataList.AddRange(models);
            _Adapter.ResetItems(_DataList.Count, freezeEndEdge, _KeepVelocityOnCountChange);
        }

        // PORTED_RVA: 0x7a96efc
        public void ResetItemsByReplacingListInstance(List<T> newListInstance, bool freezeEndEdge = false)
        {
            _DataList.Clear();
            _DataList = newListInstance;
            _Adapter.ResetItems(_DataList.Count, freezeEndEdge, _KeepVelocityOnCountChange);
        }

        // PORTED_RVA: 0x7a97010
        public void NotifyListChangedExternally(bool freezeEndEdge = false)
        {
            _Adapter.ResetItems(_DataList.Count, freezeEndEdge, _KeepVelocityOnCountChange);
        }
    }
}

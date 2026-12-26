// PORTED_CLASS: Com.ForbiddenByte.OSA.CustomAdapters.TableView.TableData
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Com.ForbiddenByte.OSA.CustomAdapters.TableView
{
    public abstract class TableData : ITupleProvider
    {
        protected class ObjectComparerForNull : IComparer
        {
            // PORTED_RVA: 0x9044968
            public int Compare(object x, object y)
            {
                if (x == null)
                    return y == null ? 0 : -1;
                if (y == null)
                    return 1;
                return 0;
            }

            // PORTED_RVA: 0x9044640
            public ObjectComparerForNull()
            {
            }
        }

        protected class EnumComparerSupportingNull : ObjectComparerForNull
        {
            private Comparer<Enum> _SystemComparer = Comparer<Enum>.Default;

            // PORTED_RVA: 0x904498c
            public int Compare(Enum x, Enum y)
            {
                if (x == null)
                    return y == null ? 0 : -1;
                if (y == null)
                    return 1;
                return _SystemComparer.Compare(x, y);
            }

            // PORTED_RVA: 0x9044648
            public EnumComparerSupportingNull()
            {
            }
        }

        protected class TupleComparerWrapper : IComparer
        {
            private IComparer _Comparer;
            private readonly int _ColumnIndex;
            private int _Sign;

            // PORTED_RVA: 0x9044800
            public TupleComparerWrapper(IComparer comparer, bool asc, int columnIndex)
            {
                _Comparer = comparer;
                _ColumnIndex = columnIndex;
                _Sign = asc ? 1 : -1;
            }

            // PORTED_RVA: 0x90449c4
            int IComparer.Compare(object a, object b)
            {
                var tupleA = a as ITuple;
                var tupleB = b as ITuple;
                return _Comparer.Compare(tupleA.GetValue(_ColumnIndex), tupleB.GetValue(_ColumnIndex)) * _Sign;
            }
        }

        private bool _ColumnSortingSupported;
        private Dictionary<TableValueType, IComparer> _MapValueTypeToComparer;

        public ITableColumns Columns { get; protected set; }
        public abstract int Count { get; }
        public abstract bool ColumnClearingSupported { get; }

        public bool ColumnSortingSupported
        {
            // PORTED_RVA: 0x90440e4
            get => _ColumnSortingSupported;
            // PORTED_RVA: 0x90440ec
            protected set => _ColumnSortingSupported = value;
        }

        // PORTED_RVA: 0x90440f4
        public TableData(ITableColumns columnsProvider, bool columnSortingSupported)
        {
            Init(columnsProvider, _ColumnSortingSupported);
        }

        // PORTED_RVA: 0x9044638
        protected TableData()
        {
        }

        // PORTED_RVA: 0x9044124
        protected void Init(ITableColumns columns, bool columnSortingSupported)
        {
            Columns = columns;
            if (Count > 50000 && columnSortingSupported)
            {
                Debug.Log(typeof(TableData).Name + ": columnSortingSupported is true, but the count exceeds MAX_TABLE_ENTRIES_FOR_ACCEPTABLE_COLUMN_SORTING_TIME (" + Count + " > " + 50000 + "). Setting columnSortingSupported=false");
                _ColumnSortingSupported = false;
                return;
            }

            _ColumnSortingSupported = columnSortingSupported;
            if (!_ColumnSortingSupported)
                return;

            _MapValueTypeToComparer = new Dictionary<TableValueType, IComparer>(9);
            var objComparerForNull = new ObjectComparerForNull();
            _MapValueTypeToComparer[TableValueType.RAW] = objComparerForNull;
            _MapValueTypeToComparer[TableValueType.STRING] = StringComparer.OrdinalIgnoreCase;
            _MapValueTypeToComparer[TableValueType.INT] = Comparer<int>.Default;
            _MapValueTypeToComparer[TableValueType.LONG_INT] = Comparer<long>.Default;
            _MapValueTypeToComparer[TableValueType.FLOAT] = Comparer<float>.Default;
            _MapValueTypeToComparer[TableValueType.DOUBLE] = Comparer<double>.Default;
            _MapValueTypeToComparer[TableValueType.ENUMERATION] = new EnumComparerSupportingNull();
            _MapValueTypeToComparer[TableValueType.BOOL] = Comparer<bool>.Default;
            _MapValueTypeToComparer[TableValueType.TEXTURE] = objComparerForNull;
        }

        public abstract ITuple GetTuple(int index);

        // PORTED_RVA: 0x90446a8
        public bool ChangeColumnSortType(int columnIndex, TableValueType columnType, TableValueSortType currentSorting, TableValueSortType nextSorting)
        {
            if (!_ColumnSortingSupported)
                throw new InvalidOperationException("Cannot sort this table model because it was constructed with columnSortingSupported = false");

            IComparer comparer;
            if (_MapValueTypeToComparer.TryGetValue(columnType, out comparer))
            {
                if (currentSorting == TableValueSortType.NONE)
                    SortTuplesListIfSupported(new TupleComparerWrapper(comparer, nextSorting == TableValueSortType.ASCENDING, columnIndex));
                else
                    ReverseTuplesListIfSupported();
                return true;
            }

            return false;
        }

        // PORTED_RVA: 0x9044854
        public void SetAllValuesOnColumn(int columnIndex, object sameColumnValueInAllTuples)
        {
            for (int i = 0; i < Count; i++)
                GetTuple(i).SetValue(columnIndex, sameColumnValueInAllTuples);
        }

        protected abstract bool SortTuplesListIfSupported(IComparer comparerToUse);
        protected abstract bool ReverseTuplesListIfSupported();
    }
}

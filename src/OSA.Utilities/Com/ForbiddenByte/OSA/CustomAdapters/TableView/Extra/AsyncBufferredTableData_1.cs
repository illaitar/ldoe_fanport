// PORTED_CLASS: Com.ForbiddenByte.OSA.CustomAdapters.TableView.Extra.AsyncBufferredTableData`1
using System;
using Com.ForbiddenByte.OSA.DataHelpers;

namespace Com.ForbiddenByte.OSA.CustomAdapters.TableView.Extra
{
    public class AsyncBufferredTableData<TTuple> : ITupleProvider where TTuple : ITuple, new()
    {
        private AsyncBufferredDataSource<TTuple> _DataSource;

        public ITableColumns Columns { get; private set; }

        public int Count
        {
            // PORTED_RVA: 0x794a2fc
            get => _DataSource.Count;
        }

        public bool ColumnClearingSupported
        {
            // PORTED_RVA: 0x794a320
            get => false;
        }

        public bool ColumnSortingSupported
        {
            // PORTED_RVA: 0x794a328
            get => false;
        }

        public AsyncBufferredDataSource<TTuple> Source
        {
            // PORTED_RVA: 0x794a330
            get => _DataSource;
        }

        // PORTED_RVA: 0x794a338
        public AsyncBufferredTableData(ITableColumns columns, int tuplesCount, int chunkBufferSize, AsyncBufferredDataSource<TTuple>.Loader loader)
        {
            _DataSource = new AsyncBufferredDataSource<TTuple>(tuplesCount, chunkBufferSize, loader);
            Columns = columns;
        }

        // PORTED_RVA: 0x794a3e8
        public ITuple GetTuple(int index)
        {
            return _DataSource.GetValue(index);
        }

        // PORTED_RVA: 0x794a4b0
        public bool ChangeColumnSortType(int columnIndex, TableValueType columnType, TableValueSortType currentSorting, TableValueSortType nextSorting)
        {
            throw new NotSupportedException();
        }

        // PORTED_RVA: 0x794a4e4
        public void SetAllValuesOnColumn(int columnIndex, object sameColumnValueInAllTuples)
        {
            throw new NotSupportedException();
        }
    }
}

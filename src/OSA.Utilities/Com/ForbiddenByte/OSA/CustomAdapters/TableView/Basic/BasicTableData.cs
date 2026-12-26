// PORTED_CLASS: Com.ForbiddenByte.OSA.CustomAdapters.TableView.Basic.BasicTableData
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Com.ForbiddenByte.OSA.CustomAdapters.TableView.Basic
{
    public class BasicTableData : global::Com.ForbiddenByte.OSA.CustomAdapters.TableView.TableData
    {
        private global::System.Collections.IList _RowTuples;

        // PORTED_RVA: 0x904c694
        public override int Count
        {
            get => _RowTuples.Count;
        }

        // PORTED_RVA: 0x904c738
        public override bool ColumnClearingSupported
        {
            get => Count < 50000;
        }

        // PORTED_RVA: 0x904c75c
        public BasicTableData(global::Com.ForbiddenByte.OSA.CustomAdapters.TableView.ITableColumns columnsProvider, global::System.Collections.IList rowTuples, bool columnSortingSupported)
        {
            _RowTuples = rowTuples;
            Init(columnsProvider, columnSortingSupported);
        }

        // PORTED_RVA: 0x904c7ac
        public override global::Com.ForbiddenByte.OSA.CustomAdapters.TableView.ITuple GetTuple(int index)
        {
            return _RowTuples[index] as global::Com.ForbiddenByte.OSA.CustomAdapters.TableView.ITuple;
        }

        // PORTED_RVA: 0x904c870
        protected override bool ReverseTuplesListIfSupported()
        {
            global::System.Collections.ArrayList.Adapter(_RowTuples).Reverse();
            return true;
        }

        // PORTED_RVA: 0x904c8a4
        protected override bool SortTuplesListIfSupported(global::System.Collections.IComparer comparerToUse)
        {
            global::System.Collections.ArrayList.Adapter(_RowTuples).Sort(comparerToUse);
            return true;
        }
    }
}

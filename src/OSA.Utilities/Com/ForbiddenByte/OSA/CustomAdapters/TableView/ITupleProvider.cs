// PORTED_CLASS: Com.ForbiddenByte.OSA.CustomAdapters.TableView.ITupleProvider
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Com.ForbiddenByte.OSA.CustomAdapters.TableView
{
    public interface ITupleProvider
    {
        int Count { get; }
        bool ColumnClearingSupported { get; }
        bool ColumnSortingSupported { get; }
        global::Com.ForbiddenByte.OSA.CustomAdapters.TableView.ITuple GetTuple(int index);
        bool ChangeColumnSortType(int columnIndex, global::Com.ForbiddenByte.OSA.CustomAdapters.TableView.TableValueType columnType, global::Com.ForbiddenByte.OSA.CustomAdapters.TableView.TableValueSortType currentSorting, global::Com.ForbiddenByte.OSA.CustomAdapters.TableView.TableValueSortType nextSorting);
        void SetAllValuesOnColumn(int columnIndex, object sameColumnValueInAllTuples);
    }
}

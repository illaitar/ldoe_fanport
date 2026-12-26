// PORTED_CLASS: Com.ForbiddenByte.OSA.CustomAdapters.TableView.ITableColumns
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Com.ForbiddenByte.OSA.CustomAdapters.TableView
{
    public interface ITableColumns
    {
        int ColumnsCount { get; }
        global::Com.ForbiddenByte.OSA.CustomAdapters.TableView.ITuple GetColumnsAsTuple();
        global::Com.ForbiddenByte.OSA.CustomAdapters.TableView.IColumnState GetColumnState(int index);
    }
}

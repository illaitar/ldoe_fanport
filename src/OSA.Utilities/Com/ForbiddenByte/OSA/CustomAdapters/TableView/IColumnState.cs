// PORTED_CLASS: Com.ForbiddenByte.OSA.CustomAdapters.TableView.IColumnState
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Com.ForbiddenByte.OSA.CustomAdapters.TableView
{
    public interface IColumnState
    {
        global::Com.ForbiddenByte.OSA.CustomAdapters.TableView.IColumnInfo Info { get; }
        global::Com.ForbiddenByte.OSA.CustomAdapters.TableView.TableValueSortType CurrentSortingType { get; set; }
        bool CurrentlyReadOnly { get; set; }
        float CurrentSize { get; set; }
    }
}

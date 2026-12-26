// PORTED_CLASS: Com.ForbiddenByte.OSA.CustomAdapters.TableView.Basic.BasicColumnState
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Com.ForbiddenByte.OSA.CustomAdapters.TableView.Basic
{
    public class BasicColumnState : global::Com.ForbiddenByte.OSA.CustomAdapters.TableView.IColumnState
    {
        public global::Com.ForbiddenByte.OSA.CustomAdapters.TableView.IColumnInfo Info { get; private set; }
        public global::Com.ForbiddenByte.OSA.CustomAdapters.TableView.TableValueSortType CurrentSortingType { get; set; }
        public bool CurrentlyReadOnly { get; set; }
        public float CurrentSize { get; set; }

        // PORTED_RVA: 0x904b918
        public BasicColumnState(global::Com.ForbiddenByte.OSA.CustomAdapters.TableView.IColumnInfo info, bool readonlyByDefault)
        {
            Info = info;
            CurrentSortingType = global::Com.ForbiddenByte.OSA.CustomAdapters.TableView.TableValueSortType.NONE;
            CurrentlyReadOnly = readonlyByDefault;
            CurrentSize = info.Size;
        }
    }
}

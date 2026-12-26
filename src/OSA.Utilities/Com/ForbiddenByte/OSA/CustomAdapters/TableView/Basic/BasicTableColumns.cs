// PORTED_CLASS: Com.ForbiddenByte.OSA.CustomAdapters.TableView.Basic.BasicTableColumns
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Com.ForbiddenByte.OSA.CustomAdapters.TableView.Basic
{
    public class BasicTableColumns : global::Com.ForbiddenByte.OSA.CustomAdapters.TableView.ITuple, global::Com.ForbiddenByte.OSA.CustomAdapters.TableView.ITableColumns
    {
        private global::System.Collections.Generic.IList<global::Com.ForbiddenByte.OSA.CustomAdapters.TableView.Basic.BasicColumnState> _ColumnStates;

        // PORTED_RVA: 0x904b9fc
        public int ColumnsCount
        {
            get => _ColumnStates.Count;
        }

        // PORTED_RVA: 0x904ba9c
        int global::Com.ForbiddenByte.OSA.CustomAdapters.TableView.ITuple.Length
        {
            get => ColumnsCount;
        }

        // PORTED_RVA: 0x904baa0
        public BasicTableColumns(global::System.Collections.Generic.IList<global::Com.ForbiddenByte.OSA.CustomAdapters.TableView.IColumnInfo> columnInfos)
        {
            _ColumnStates = new global::System.Collections.Generic.List<global::Com.ForbiddenByte.OSA.CustomAdapters.TableView.Basic.BasicColumnState>(columnInfos.Count);
            for (int i = 0; i < columnInfos.Count; ++i)
                _ColumnStates.Add(new global::Com.ForbiddenByte.OSA.CustomAdapters.TableView.Basic.BasicColumnState(columnInfos[i], false));
        }

        // PORTED_RVA: 0x904bd54
        public BasicTableColumns(global::System.Collections.Generic.IList<global::Com.ForbiddenByte.OSA.CustomAdapters.TableView.Basic.BasicColumnInfo> columnInfos)
        {
            _ColumnStates = new global::System.Collections.Generic.List<global::Com.ForbiddenByte.OSA.CustomAdapters.TableView.Basic.BasicColumnState>(columnInfos.Count);
            for (int i = 0; i < columnInfos.Count; ++i)
                _ColumnStates.Add(new global::Com.ForbiddenByte.OSA.CustomAdapters.TableView.Basic.BasicColumnState(columnInfos[i], false));
        }

        // PORTED_RVA: 0x904c008
        public global::Com.ForbiddenByte.OSA.CustomAdapters.TableView.IColumnState GetColumnState(int index)
        {
            return _ColumnStates[index];
        }

        // PORTED_RVA: 0x904c0b0
        public global::Com.ForbiddenByte.OSA.CustomAdapters.TableView.ITuple GetColumnsAsTuple()
        {
            return this;
        }

        // PORTED_RVA: 0x904c0b4
        object global::Com.ForbiddenByte.OSA.CustomAdapters.TableView.ITuple.GetValue(int index)
        {
            return _ColumnStates[index].Info.DisplayName;
        }

        // PORTED_RVA: 0x904c1d8
        void global::Com.ForbiddenByte.OSA.CustomAdapters.TableView.ITuple.SetValue(int index, object value)
        {
            _ColumnStates[index].Info.Name = value == null ? "" : value.ToString();
        }

        // PORTED_RVA: 0x904c340
        void global::Com.ForbiddenByte.OSA.CustomAdapters.TableView.ITuple.ResetValues(global::System.Collections.IList newValues, bool cloneList)
        {
            if (_ColumnStates == null || newValues.Count != _ColumnStates.Count)
                throw new global::System.InvalidOperationException("Not supported for " + typeof(global::Com.ForbiddenByte.OSA.CustomAdapters.TableView.Basic.BasicTableColumns).Name + " if the count is different");

            for (int i = 0; i < newValues.Count; ++i)
                ((global::Com.ForbiddenByte.OSA.CustomAdapters.TableView.ITuple)this).SetValue(i, newValues[i]);
        }
    }
}

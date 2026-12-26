// PORTED_CLASS: Com.ForbiddenByte.OSA.CustomAdapters.TableView.Extra.BufferredTableData
using System.Collections;
using Com.ForbiddenByte.OSA.DataHelpers;

namespace Com.ForbiddenByte.OSA.CustomAdapters.TableView.Extra
{
    public class BufferredTableData : TableData
    {
        public delegate void TuplesChunkReader(ITuple[] into, int firstItemIndex, int countToRead);

        private BufferredDataSource<ITuple> _DataSource;
        private TuplesChunkReader _ChunkReader;

        public override int Count
        {
            // PORTED_RVA: 0x904b174
            get => _DataSource.Count;
        }

        public override bool ColumnClearingSupported
        {
            // PORTED_RVA: 0x904b1c4
            get => false;
        }

        // PORTED_RVA: 0x904b1cc
        public BufferredTableData(ITableColumns columnsProvider, int tuplesCount, TuplesChunkReader tuplesChunkReader, int chunkBufferSize, bool columnSortingSupported)
        {
            _ChunkReader = tuplesChunkReader;
            _DataSource = new BufferredDataSource<ITuple>(tuplesCount, ReadTuplesChunk, chunkBufferSize, false);
            Init(columnsProvider, columnSortingSupported);
        }

        // PORTED_RVA: 0x904b2f4
        private void ReadTuplesChunk(ITuple[] into, int firstItemIndex, int countToRead)
        {
            _ChunkReader(into, firstItemIndex, countToRead);
        }

        // PORTED_RVA: 0x904b314
        public override ITuple GetTuple(int index)
        {
            return _DataSource.GetValue(index);
        }

        // PORTED_RVA: 0x904b36c
        public bool TryGetCachedTuple(int index, out ITuple tuple)
        {
            return _DataSource.TryGetCachedValue(index, out tuple);
        }

        // PORTED_RVA: 0x904b3d4
        public ITuple GetExistingTuple(int index)
        {
            return _DataSource.GetValueUnchecked(index);
        }

        // PORTED_RVA: 0x904b42c
        protected override bool SortTuplesListIfSupported(IComparer comparerToUse)
        {
            return false;
        }

        // PORTED_RVA: 0x904b434
        protected override bool ReverseTuplesListIfSupported()
        {
            return false;
        }
    }
}

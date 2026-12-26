// PORTED_CLASS: Com.ForbiddenByte.OSA.DataHelpers.BufferredDataSource`1

using System;
using Com.ForbiddenByte.OSA.Core;

namespace Com.ForbiddenByte.OSA.DataHelpers
{
    public class BufferredDataSource<T>
    {
        public delegate void ChunkReader(T[] into, int firstItemIndex, int countToRead);

        public int BUFFER_MAX_SIZE_DEFAULT = 100;
        private LazyList<T> _LazyList;
        private ChunkReader _ChunkReader;
        private int _BufferSize;
        private readonly bool _ExpectManualBufferUpdates;
        private T[] _ReadBuffer;

        public T this[int index]
        {
            // PORTED_RVA: 0x80ef938
            get { return _LazyList[index]; }
        }

        public int Count
        {
            // PORTED_RVA: 0x80ef958
            get { return _LazyList.Count; }
        }

        public int ExistingCount
        {
            // PORTED_RVA: 0x80ef970
            get { return _LazyList.ExistingCount; }
        }

        public int BufferSize
        {
            // PORTED_RVA: 0x80ef990
            get { return _BufferSize; }
        }

        // PORTED_RVA: 0x80ef998
        public BufferredDataSource(int totalCount, ChunkReader chunkReader, int bufferMaxSize, bool expectManualBufferUpdates)
        {
            if (bufferMaxSize < 1)
                bufferMaxSize = BUFFER_MAX_SIZE_DEFAULT;
            else if (bufferMaxSize > totalCount)
                bufferMaxSize = totalCount;

            _ChunkReader = chunkReader;
            _BufferSize = bufferMaxSize;
            _ExpectManualBufferUpdates = expectManualBufferUpdates;
            _ReadBuffer = new T[_BufferSize];
            _LazyList = new LazyList<T>(ValueCreator, totalCount);
        }

        // PORTED_RVA: 0x80efad4
        public bool TryGetCachedValue(int index, out T tuple)
        {
            return _LazyList.TryGet(index, out tuple);
        }

        // PORTED_RVA: 0x80efaf4
        private T ValueCreator(int index)
        {
            T existing;
            if (TryGetCachedValue(index, out existing))
                return existing;

            int half = _BufferSize / 2;
            int rawFirst = index - half;
            int firstIndex = Math.Max(0, rawFirst);
            int extraFromLeft = rawFirst < 0 ? -rawFirst : 0;
            long lastIndexExclLong = (long)index + half + (_BufferSize % 2) + extraFromLeft;
            if (lastIndexExclLong > int.MaxValue)
                lastIndexExclLong = int.MaxValue;
            int lastIndexExcl = lastIndexExclLong > _LazyList.Count ? _LazyList.Count : (int)lastIndexExclLong;

            int prevIndex;
            int nextIndex;
            _LazyList.GetIndicesOfClosestExistingItems(index, out prevIndex, out nextIndex);
            if (prevIndex != -1 && prevIndex > firstIndex)
                firstIndex = prevIndex + 1;
            if (nextIndex != -1 && nextIndex < lastIndexExcl)
                lastIndexExcl = nextIndex;

            int countToRead = lastIndexExcl - firstIndex;
            _ChunkReader(_ReadBuffer, firstIndex, countToRead);
            if (_ExpectManualBufferUpdates)
                _LazyList.AllocateNullSlots(firstIndex, countToRead);
            else
                _LazyList.SetOrUpdateManuallyCreatedValues(firstIndex, _ReadBuffer, 0, countToRead);

            return _LazyList.GetUnchecked(index);
        }

        // PORTED_RVA: 0x80efc74
        public T GetValue(int index)
        {
            return _LazyList[index];
        }

        // PORTED_RVA: 0x80efc94
        public T GetValueUnchecked(int index)
        {
            return _LazyList.GetUnchecked(index);
        }

        // PORTED_RVA: 0x80efcb4
        public void ManuallyUpdateCreatedValues(int firstItemIndex, T[] values, int readStartIndex, int readCount)
        {
            if (!_ExpectManualBufferUpdates)
                throw new OSAException("Not supported because _ExpectManualBufferUpdates is false");

            _LazyList.SetOrUpdateManuallyCreatedValues(firstItemIndex, values, readStartIndex, readCount);
        }
    }
}

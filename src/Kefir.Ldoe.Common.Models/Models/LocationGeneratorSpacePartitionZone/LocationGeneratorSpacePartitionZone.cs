// PORTED_CLASS: Models.LocationGeneratorSpacePartitionZone.LocationGeneratorSpacePartitionZone
using System;
using System.Collections.Generic;

namespace Models.LocationGeneratorSpacePartitionZone
{
    public class LocationGeneratorSpacePartitionZone : ILocationGeneratorSpacePartitionZone
    {
        private readonly IList<IList<int>> _cells;
        private readonly IList<int> _cellsCounts = new List<int>();
        private readonly IList<IDictionary<int, int>> _cellsCache = new List<IDictionary<int, int>>();

        // PORTED_RVA: 0x8c0ca5c
        public LocationGeneratorSpacePartitionZone(IList<IList<int>> cells)
        {
            if (cells == null)
            {
                throw new ArgumentException("wrong cells argument");
            }
            _cells = cells;
            for (int i = 0; i < cells.Count; i++)
            {
                IList<int> layerCells = cells[i];
                _cellsCounts.Add(layerCells.Count);
                Dictionary<int, int> cache = new Dictionary<int, int>();
                _cellsCache.Add(cache);
                for (int j = 0; j < layerCells.Count; j++)
                {
                    cache.Add(layerCells[j], j);
                }
            }
        }

        // PORTED_RVA: 0x8c0cf9c
        public int GetFreeCellsCount(int layerIndex)
        {
            return _cellsCounts[layerIndex];
        }

        // PORTED_RVA: 0x8c0d044
        public int GetCellId(int layerIndex, int index)
        {
            return _cells[layerIndex][index];
        }

        // PORTED_RVA: 0x8c0d170
        public void OccupyCell(int layerIndex, int id)
        {
            int index = _cellsCache[layerIndex][id];
            int freeCount = GetFreeCellsCount(layerIndex);
            if (index >= freeCount)
            {
                return;
            }
            int lastIndex = freeCount - 1;
            int lastCellId = GetCellId(layerIndex, lastIndex);
            _cellsCounts[layerIndex] = _cellsCounts[layerIndex] - 1;
            _cells[layerIndex][index] = lastCellId;
            _cells[layerIndex][lastIndex] = id;
            _cellsCache[layerIndex][id] = lastIndex;
            _cellsCache[layerIndex][lastCellId] = index;
        }
    }
}

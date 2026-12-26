// PORTED_CLASS: Models.BuilderGridLayer.BuilderGridLayer
using System;
using System.Collections.Generic;
using Models.Model.BuilderSettings;

namespace Models.BuilderGridLayer
{
    public class BuilderGridLayer : IBuilderGridLayer
    {
        private readonly IBuilderSettingsDescription _builderSettings;
        private readonly IDictionary<int, int> _occupiedCells = new Dictionary<int, int>();
        private readonly IDictionary<int, IEnumerable<int>> _idToCellIndexesCache = new Dictionary<int, IEnumerable<int>>();

        // PORTED_RVA: 0x8c4a6b0
        public BuilderGridLayer(IBuilderSettingsDescription builderSettings)
        {
            if (builderSettings == null)
            {
                throw new ArgumentException("wrong builderSettings argument");
            }
            _builderSettings = builderSettings;
        }

        // PORTED_RVA: 0x8c4a7ec
        public bool TryGetId(int x, int y, out int id)
        {
            return _occupiedCells.TryGetValue(GetCellIndex(x, y), out id);
        }

        // PORTED_RVA: 0x8c4a97c
        public bool IsFree(int x, int y, int sizeX, int sizeY, int ignoreId)
        {
            foreach (int cellIndex in GetCellIndexes(x, y, sizeX, sizeY))
            {
                if (_occupiedCells.TryGetValue(cellIndex, out int id) && id != ignoreId)
                {
                    return false;
                }
            }
            return true;
        }

        // PORTED_RVA: 0x8c4adac
        public void Occupy(int x, int y, int sizeX, int sizeY, int id)
        {
            List<int> cellIndexes = new List<int>();
            _idToCellIndexesCache.Add(id, cellIndexes);
            foreach (int cellIndex in GetCellIndexes(x, y, sizeX, sizeY))
            {
                _occupiedCells.Add(cellIndex, id);
                cellIndexes.Add(cellIndex);
            }
        }

        // PORTED_RVA: 0x8c4b250
        public void Free(int id)
        {
            IEnumerable<int> cellIndexes = _idToCellIndexesCache[id];
            _idToCellIndexesCache.Remove(id);
            foreach (int cellIndex in cellIndexes)
            {
                _occupiedCells.Remove(cellIndex);
            }
        }

        // PORTED_RVA: 0x8c4acfc
        private IEnumerable<int> GetCellIndexes(int x, int y, int sizeX, int sizeY)
        {
            for (int cy = y; cy < y + sizeY; cy++)
            {
                for (int cx = x; cx < x + sizeX; cx++)
                {
                    yield return GetCellIndex(cx, cy);
                }
            }
        }

        // PORTED_RVA: 0x8c4a8c0
        private int GetCellIndex(int x, int y)
        {
            return x + _builderSettings.Size.x * y;
        }
    }
}

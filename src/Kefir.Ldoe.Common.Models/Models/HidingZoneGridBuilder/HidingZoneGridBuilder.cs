// PORTED_CLASS: Models.HidingZoneGridBuilder.HidingZoneGridBuilder
using System;
using System.Collections.Generic;
using System.Linq;
using Models.HidingZoneGrid;

namespace Models.HidingZoneGridBuilder
{
    public class HidingZoneGridBuilder : IHidingZoneGridBuilder
    {
        private readonly int _width;
        private readonly int _height;
        private readonly float _cellSize;
        private readonly float _offsetX;
        private readonly float _offsetY;
        private readonly IList<ValueTuple<int, int>> _cells;
        private IHidingZoneGrid _hidingZoneGrid;

        // PORTED_RVA: 0x8c12bbc
        public HidingZoneGridBuilder(int width, int height, float cellSize, float offsetX, float offsetY, IEnumerable<ValueTuple<int, int>> cells)
        {
            _width = width;
            _height = height;
            _cellSize = cellSize;
            _offsetX = offsetX;
            _offsetY = offsetY;
            _cells = cells.ToList();
        }

        // PORTED_RVA: 0x8c12c64
        public void Build()
        {
            _hidingZoneGrid = new HidingZoneGrid.HidingZoneGrid(_width, _height, _cellSize, _offsetX, _offsetY);
        }

        // PORTED_RVA: 0x8c12ebc
        public void InitializeChunk(int start, int count)
        {
            int end = start + count;
            for (int i = start; i < end; i++)
            {
                if (i >= _cells.Count)
                {
                    return;
                }
                ValueTuple<int, int> cell = _cells[i];
                _hidingZoneGrid.Set(cell.Item1, cell.Item2);
            }
        }

        // PORTED_RVA: 0x8c1309c
        public IHidingZoneGrid GetResult()
        {
            return _hidingZoneGrid;
        }
    }
}

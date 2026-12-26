// PORTED_CLASS: Models.HidingZoneGrid.HidingZoneGrid
using System;
using System.Collections.Generic;
using Models.Maths;

namespace Models.HidingZoneGrid
{
    public class HidingZoneGrid : IHidingZoneGrid
    {
        private readonly ICollection<int> _setCells = new HashSet<int>();
        private readonly Vector2D GridSize;

        // PORTED_RVA: 0x8c130a4
        public int Width { get; }

        // PORTED_RVA: 0x8c130ac
        public int Height { get; }

        // PORTED_RVA: 0x8c130b4
        public float CellSize { get; }

        // PORTED_RVA: 0x8c130bc
        public Vector2D GridStart { get; }

        // PORTED_RVA: 0x8c12cf8
        public HidingZoneGrid(int width, int height, float cellSize, float offsetX, float offsetY)
        {
            if (width < 0)
            {
                throw new ArgumentException("wrong width");
            }
            if (height < 0)
            {
                throw new ArgumentException("wrong height");
            }
            if (cellSize <= 0f)
            {
                throw new ArgumentException("wrong cellSize");
            }

            Width = width;
            Height = height;
            CellSize = cellSize;
            GridSize = new Vector2D(width * cellSize, height * cellSize);
            GridStart = new Vector2D(offsetX - width * cellSize * 0.5f, offsetY - height * cellSize * 0.5f);
        }

        // PORTED_RVA: 0x8c130c4
        public Vector2D GetCellCenter(int x, int y)
        {
            if (x < 0 || x >= Width)
            {
                throw new ArgumentException("wrong x");
            }
            if (y < 0 || y >= Height)
            {
                throw new ArgumentException("wrong y");
            }
            return GetCellStart(x, y) + CellSize * 0.5f;
        }

        // PORTED_RVA: 0x8c131ec
        public Vector2D GetCellStart(int x, int y)
        {
            if (x < 0 || x >= Width)
            {
                throw new ArgumentException("wrong x");
            }
            if (y < 0 || y >= Height)
            {
                throw new ArgumentException("wrong y");
            }
            return new Vector2D(GridStart.x + CellSize * x, GridStart.y + CellSize * y);
        }

        // PORTED_RVA: 0x8c132bc
        public bool TryGetCellByPosition(Vector2D position, out int x, out int y)
        {
            x = (int)((position.x - GridStart.x) / CellSize);
            y = (int)((position.y - GridStart.y) / CellSize);
            if (x < 0 || x >= Width || y < 0 || y >= Height)
            {
                x = -1;
                y = -1;
                return false;
            }
            return true;
        }

        // PORTED_RVA: 0x8c13340
        public Vector2D GetPositionByCell(int x, int y)
        {
            return new Vector2D(GridStart.x + CellSize * x, GridStart.y + CellSize * y);
        }

        // PORTED_RVA: 0x8c1337c
        public bool IsSet(int x, int y)
        {
            if (x < 0 || x >= Width)
            {
                throw new ArgumentException("wrong x");
            }
            if (y < 0 || y >= Height)
            {
                throw new ArgumentException("wrong y");
            }
            return _setCells.Contains(GetCellIndex(x, y));
        }

        // PORTED_RVA: 0x8c134c8
        public void Set(int x, int y)
        {
            if (x < 0 || x >= Width)
            {
                throw new ArgumentException("wrong x");
            }
            if (y < 0 || y >= Height)
            {
                throw new ArgumentException("wrong y");
            }
            _setCells.Add(GetCellIndex(x, y));
        }

        // PORTED_RVA: 0x8c134bc
        private int GetCellIndex(int x, int y)
        {
            return x + Width * y;
        }
    }
}

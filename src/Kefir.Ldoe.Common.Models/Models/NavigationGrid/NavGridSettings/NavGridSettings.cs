// PORTED_CLASS: Models.NavigationGrid.NavGridSettings.NavGridSettings
using System;

namespace Models.NavigationGrid.NavGridSettings
{
    public class NavGridSettings : INavGridSettings
    {
        private readonly int _width;
        private readonly int _height;
        private readonly float _cellSize;
        private readonly float _startX;
        private readonly float _startY;

        // PORTED_RVA: 0x8b0d634
        public int Width => _width;

        // PORTED_RVA: 0x8b0d63c
        public int Height => _height;

        // PORTED_RVA: 0x8b0d644
        public float CellSize => _cellSize;

        // PORTED_RVA: 0x8b0d64c
        public float StartX => _startX;

        // PORTED_RVA: 0x8b0d654
        public float StartY => _startY;

        // PORTED_RVA: 0x8b0d544
        public NavGridSettings(int width, int height, float cellSize, float startX, float startY)
        {
            if (width <= 0)
            {
                throw new ArgumentException("wrong width argument");
            }
            if (height <= 0)
            {
                throw new ArgumentException("wrong height argument");
            }
            if (cellSize <= 0f)
            {
                throw new ArgumentException("wrong cellSize argument");
            }
            _width = width;
            _height = height;
            _cellSize = cellSize;
            _startX = startX;
            _startY = startY;
        }
    }
}

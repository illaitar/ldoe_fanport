// PORTED_CLASS: LdoeClient.Utils.Grid2d`1
using System;

namespace LdoeClient.Utils
{
    public class Grid2d<T> where T : class
    {
        private T[] _grid;
        private int _width;
        private int _height;
        private int _minX;
        private int _minY;

        // PORTED_RVA: 0x6c0bb8c
        public Grid2d(int initialCenterX = 0, int initialCenterY = 0, int initialWidth = 4, int initialHeight = 4)
        {
            if (initialWidth <= 0)
            {
                throw new ArgumentOutOfRangeException("initialWidth");
            }

            if (initialHeight <= 0)
            {
                throw new ArgumentOutOfRangeException("initialHeight");
            }

            _grid = new T[initialWidth * initialHeight];
            _width = initialWidth;
            _height = initialHeight;
            _minX = initialCenterX - initialWidth / 2;
            _minY = initialCenterY - initialHeight / 2;
        }

        // PORTED_RVA: 0x6c0bc80
        public void AddItem(T item, int x, int y)
        {
            int minX = _minX;
            int minY = _minY;
            int width = _width;

            if (minY - y > 0)
            {
                AddRowsAtStart(minY - y);
            }
            else
            {
                int maxY = minY + _height - 1;
                if (y - maxY > 0)
                {
                    AddRowsAtEnd(y - maxY);
                }
            }

            if (_minX - x > 0)
            {
                AddColumnsAtStart(_minX - x);
            }
            else
            {
                int maxX = minX + width - 1;
                if (x - maxX > 0)
                {
                    AddColumnsAtEnd(x - maxX);
                }
            }

            int index = (x - _minX) + (y - _minY) * _width;
            if (_grid[index] != null)
            {
                throw new InvalidOperationException("Grid item already exists!");
            }

            _grid[index] = item;
        }

        // PORTED_RVA: 0x6c0bde0
        public void RemoveItem(int x, int y)
        {
            if (y >= _minY && y <= _minY + _height - 1 && x >= _minX && x <= _minX + _width - 1)
            {
                _grid[(x - _minX) + (y - _minY) * _width] = null;
            }
        }

        // PORTED_RVA: 0x6c0be60
        public T GetItem(int x, int y)
        {
            if (y >= _minY && y <= _minY + _height - 1 && x >= _minX && x <= _minX + _width - 1)
            {
                return _grid[(x - _minX) + (y - _minY) * _width];
            }

            return null;
        }

        // PORTED_RVA: 0x6c0bedc
        public void ProcessItems(Action<Grid2d<T>, int, int, T> handler)
        {
            for (int y = 0; y < _height; y++)
            {
                for (int x = 0; x < _width; x++)
                {
                    T item = _grid[x + y * _width];
                    if (item != null)
                    {
                        handler(this, x + _minX, y + _minY, item);
                    }
                }
            }
        }

        // PORTED_RVA: 0x6c0bf94
        public void Clear()
        {
            for (int y = 0; y < _height; y++)
            {
                for (int x = 0; x < _width; x++)
                {
                    _grid[x + y * _width] = null;
                }
            }
        }

        // PORTED_RVA: 0x6c0c028
        private void AddRowsAtStart(int count)
        {
            int offset = _width * count;
            T[] newGrid = new T[_grid.Length + offset];
            Array.Copy(_grid, 0, newGrid, offset, _grid.Length);
            _grid = newGrid;
            _minY -= count;
            _height += count;
        }

        // PORTED_RVA: 0x6c0c0dc
        private void AddRowsAtEnd(int count)
        {
            Array.Resize(ref _grid, _grid.Length + _width * count);
            _height += count;
        }

        // PORTED_RVA: 0x6c0c12c
        private void AddColumnsAtStart(int count)
        {
            T[] newGrid = new T[_grid.Length + _height * count];
            int newWidth = _width + count;
            for (int y = 0; y < _height; y++)
            {
                for (int x = 0; x < _width; x++)
                {
                    newGrid[x + count + y * newWidth] = _grid[x + y * _width];
                }
            }

            _grid = newGrid;
            _minX -= count;
            _width = newWidth;
        }

        // PORTED_RVA: 0x6c0c268
        private void AddColumnsAtEnd(int count)
        {
            T[] newGrid = new T[_grid.Length + _height * count];
            int newWidth = _width + count;
            for (int y = 0; y < _height; y++)
            {
                for (int x = 0; x < _width; x++)
                {
                    newGrid[x + y * newWidth] = _grid[x + y * _width];
                }
            }

            _grid = newGrid;
            _width = newWidth;
        }
    }
}

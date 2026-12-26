using System;
using System.Collections.Generic;
using UnityEngine;

namespace Client.Game.Battle.Location.Roads.Grid
{
    public class ByteRoadsGrid : BaseRoadsGrid<byte>
    {
        private readonly List<float> _alphaValueToSurfaceCodeBorders;

        public void DrawGizmos()
        {
        }

        public ByteRoadsGrid(Vector2Int worldSize, int countGridElementsInLine, int countGridElementsInColumn, List<float> alphaValueToSurfaceCodeBorders)
            : base(worldSize)
        {
            GridSize = new Vector2Int(countGridElementsInLine, countGridElementsInColumn);
            _grid = new byte[countGridElementsInLine * countGridElementsInColumn];
            _alphaValueToSurfaceCodeBorders = alphaValueToSurfaceCodeBorders;
        }

        public void DrawRect(Vector3 center, Vector2 extents, byte traceId, bool isErase)
        {
            Vector2Int centerIndex = GetNearestIndex2D(center);
            int minRow = Mathf.Max(0, Mathf.FloorToInt(centerIndex.y - extents.x));
            int maxRow = Mathf.Min(GridSize.y - 1, Mathf.CeilToInt(centerIndex.y + extents.x));
            int minCol = Mathf.Max(0, Mathf.FloorToInt(centerIndex.x - extents.y));
            int maxCol = Mathf.Min(GridSize.x - 1, Mathf.CeilToInt(centerIndex.x + extents.y));
            for (int row = minRow; row <= maxRow; row++)
            {
                for (int col = minCol; col <= maxCol; col++)
                {
                    DrawToGridCell(row, col, traceId, isErase);
                }
            }
        }

        public void EraseAll()
        {
            for (int i = 0; i < _grid.Length; i++)
            {
                _grid[i] = 0;
            }
        }

        public void DrawBrush(Vector3 center, float radius, byte traceId, bool isErase)
        {
            Vector2Int centerIndex = GetNearestIndex2D(center);
            int minRow = Mathf.Max(0, Mathf.FloorToInt(centerIndex.y - radius));
            int maxRow = Mathf.Min(GridSize.y - 1, Mathf.CeilToInt(centerIndex.y + radius));
            int minCol = Mathf.Max(0, Mathf.FloorToInt(centerIndex.x - radius));
            int maxCol = Mathf.Min(GridSize.x - 1, Mathf.CeilToInt(centerIndex.x + radius));
            float sqrRadius = radius * radius;
            for (int row = minRow; row <= maxRow; row++)
            {
                for (int col = minCol; col <= maxCol; col++)
                {
                    int dy = centerIndex.y - row;
                    int dx = centerIndex.x - col;
                    if (dy * dy + dx * dx <= sqrRadius)
                    {
                        DrawToGridCell(row, col, traceId, isErase);
                    }
                }
            }
        }

        public void ApplyTextureToGrid(Texture2D texture, Vector2 position, Quaternion rotation, Vector2 size)
        {
            Quaternion invRotation = Quaternion.Inverse(rotation);
            ReadOnlySpan<byte> pixelData = texture.GetPixelData<byte>(0);
            int width = texture.width;
            int height = texture.height;
            float halfW = size.x * 0.5f;
            float halfH = size.y * 0.5f;
            for (int row = 0; row < GridSize.y; row++)
            {
                for (int col = 0; col < GridSize.x; col++)
                {
                    float wx = ((col + 0.5f) / GridSize.x - 0.5f) * _worldSize.x;
                    float wz = ((row + 0.5f) / GridSize.y - 0.5f) * _worldSize.y;
                    Vector3 localPos = invRotation * new Vector3(wx - position.x, 0f, wz - position.y);
                    if (Mathf.Abs(localPos.x) <= halfW && Mathf.Abs(localPos.z) <= halfH)
                    {
                        int px = Mathf.FloorToInt((localPos.x / size.x + 0.5f) * width);
                        int py = Mathf.FloorToInt((localPos.z / size.y + 0.5f) * height);
                        if (px >= 0 && px < width && py >= 0 && py < height)
                        {
                            float alpha = pixelData[px + py * width] / 255f;
                            _grid[row * GridSize.x + col] = GetSurfaceCodeByAlphaValue(alpha);
                        }
                    }
                }
            }
        }

        private byte GetSurfaceCodeByAlphaValue(float alphaValue)
        {
            int low = 0;
            int high = _alphaValueToSurfaceCodeBorders.Count - 1;
            while (low <= high)
            {
                int mid = (low + high) / 2;
                if (alphaValue <= _alphaValueToSurfaceCodeBorders[mid])
                {
                    high = mid - 1;
                }
                else
                {
                    low = mid + 1;
                }
            }
            return (byte)low;
        }

        private Vector3 GetWorldPositionByIndex(int index)
        {
            int row = GridSize.x != 0 ? index / GridSize.x : 0;
            int col = index - row * GridSize.x;
            float wx = ((col + 0.5f) / GridSize.x - 0.5f) * _worldSize.x;
            float wz = ((row + 0.5f) / GridSize.y - 0.5f) * _worldSize.y;
            return new Vector3(wx, 0f, wz);
        }

        private void DrawToGridCell(int row, int column, byte traceId, bool isErase)
        {
            DrawToGridCell(column + GridSize.x * row, traceId, isErase);
        }

        private void DrawToGridCell(int index, byte traceId, bool isErase)
        {
            if (isErase)
            {
                if (_grid[index] == traceId)
                {
                    _grid[index] = 0;
                }
            }
            else
            {
                _grid[index] = traceId;
            }
        }
    }
}

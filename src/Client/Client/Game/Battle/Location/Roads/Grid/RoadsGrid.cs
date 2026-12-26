using UnityEngine;

namespace Client.Game.Battle.Location.Roads.Grid
{
    public class RoadsGrid : BaseRoadsGrid<GridElement>
    {
        private readonly Texture _roadsTexture;
        private readonly int _gridPrecision;
        private readonly int _maxTraceCount;

        public RoadsGrid(Vector2Int worldSize, Texture roadsTexture, int maxTraceCount, int countGridElementsInLine)
            : base(worldSize)
        {
            if (!(roadsTexture == null) && roadsTexture.isReadable)
            {
                _roadsTexture = roadsTexture;
                _gridPrecision = countGridElementsInLine != 0 ? roadsTexture.width / countGridElementsInLine : 0;
                _maxTraceCount = maxTraceCount;
                GenerateGrid();
            }
        }

        public override bool TryGetElement(Vector3 position, out GridElement gridElement)
        {
            if (_bounds.Contains(position))
            {
                gridElement = GetElement(position);
                return true;
            }
            gridElement = GridElement.Empty;
            return false;
        }

        public void DrawBrush(Vector3 center, float radius, byte channelMask, bool isErase, int traceId, bool allTraces = false)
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
                        int index = col + row * GridSize.x;
                        if (!isErase)
                        {
                            _grid[index].AddTrace(traceId, channelMask);
                        }
                        else if (!allTraces)
                        {
                            _grid[index].RemoveTrace(traceId);
                        }
                        else
                        {
                            _grid[index].RemoveAllTraces();
                        }
                    }
                }
            }
        }

        public void DrawRect(Vector3 center, Vector2 extents, byte channelMask, bool isErase, int traceId)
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
                    int index = col + row * GridSize.x;
                    if (!isErase)
                    {
                        _grid[index].AddTrace(traceId, channelMask);
                    }
                    else
                    {
                        _grid[index].RemoveTrace(traceId);
                    }
                }
            }
        }

        public void EraseAll()
        {
            for (int i = 0; i < _grid.Length; i++)
            {
                _grid[i].RemoveAllTraces();
            }
        }

        public Vector2Int CalculateViewExtents(Camera camera, int reserve = 1)
        {
            Vector3[] viewportCorners = new Vector3[4]
            {
                new Vector3(0f, 0f, 1f),
                new Vector3(1f, 0f, 1f),
                new Vector3(1f, 1f, 1f),
                new Vector3(0f, 1f, 1f)
            };
            Vector3[] groundCorners = new Vector3[4];
            Vector3 camPos = camera.transform.position;
            for (int i = 0; i < 4; i++)
            {
                Vector3 dir = (camera.ViewportToWorldPoint(viewportCorners[i]) - camPos).normalized;
                float t = -camPos.y / dir.y;
                groundCorners[i] = camPos + dir * t;
            }
            Vector2Int bounds = CalculateBounds(groundCorners);
            return new Vector2Int((bounds.x + reserve * 2) / 2, (bounds.y + reserve * 2) / 2);
        }

        private void GenerateGrid()
        {
            Color32[] pixels = GetColors(_roadsTexture);
            int width = _roadsTexture.width;
            int height = _roadsTexture.height;
            int gridW = _gridPrecision != 0 ? width / _gridPrecision : 0;
            int gridH = _gridPrecision != 0 ? height / _gridPrecision : 0;
            GridSize = new Vector2Int(gridW, gridH);
            _grid = new GridElement[gridW * gridH];
            for (int i = 0; i < _grid.Length; i++)
            {
                int col = GridSize.x != 0 ? i % GridSize.x : i;
                int row = GridSize.y != 0 ? i / GridSize.y : 0;
                int origIdx = GetOriginalIndex(i, GridSize.x, _roadsTexture.width, _gridPrecision);
                GetMeanColorValue(pixels, _roadsTexture.width, origIdx, _gridPrecision);
                float wx = ((col + 0.5f) / GridSize.x - 0.5f) * _worldSize.x;
                float wz = ((row + 0.5f) / GridSize.y - 0.5f) * _worldSize.y;
                _grid[i] = new GridElement(new Vector3(wx, Vector3.zero.y, wz), _maxTraceCount);
            }
        }

        private int GetOriginalIndex(int reducedIndex, int reducedSize, int originalSize, int blockSize)
        {
            int row = reducedSize != 0 ? reducedIndex / reducedSize : 0;
            int col = reducedIndex - row * reducedSize;
            return (col + row * originalSize) * blockSize;
        }

        private Color32 GetMeanColorValue(Color32[] pixels, int width, int current, int precision)
        {
            if (precision == 1)
            {
                return pixels[current];
            }
            int r = 0;
            int g = 0;
            int b = 0;
            int a = 0;
            for (int y = 0; y < precision; y++)
            {
                for (int x = 0; x < precision; x++)
                {
                    int idx = current + x;
                    if (idx < pixels.Length)
                    {
                        Color32 c = pixels[idx];
                        r += c.r;
                        g += c.g;
                        b += c.b;
                        a += c.a;
                    }
                }
                current += width;
            }
            int count = precision * precision;
            byte br = (byte)(count != 0 ? r / count : 0);
            byte bg = (byte)(count != 0 ? g / count : 0);
            byte bb = (byte)(count != 0 ? b / count : 0);
            byte ba = (byte)(count != 0 ? a / count : 0);
            return new Color32(br, bg, bb, ba);
        }

        private static Color32[] GetColors(Texture texture)
        {
            if (texture == null)
            {
                return null;
            }
            Texture2D tex2d = texture as Texture2D;
            if (tex2d == null)
            {
                if (!(texture is RenderTexture rt))
                {
                    return null;
                }
                RenderTexture prev = RenderTexture.active;
                RenderTexture.active = rt;
                tex2d = new Texture2D(rt.width, rt.height, TextureFormat.RGBA32, false);
                tex2d.ReadPixels(new Rect(0f, 0f, rt.width, rt.height), 0, 0);
                tex2d.Apply();
                RenderTexture.active = prev;
            }
            return tex2d.GetPixels32();
        }
    }
}

// PORTED_CLASS: Terrain.Quadrilateral
namespace Terrain
{
    [global::System.Serializable]
    public class Quadrilateral : global::Terrain.Shape
    {
        public readonly global::UnityEngine.Vector2[] Corners;

        // PORTED_RVA: 0x543cce8
        public Quadrilateral(global::UnityEngine.Color color, global::UnityEngine.Vector3[] corners, float opacity = 1f, float falloff = 1f)
            : base(color, global::Terrain.ShapeType.Quadrilateral, opacity, falloff)
        {
            Corners = new global::UnityEngine.Vector2[corners.Length];
            for (int i = 0; i < corners.Length; i++)
            {
                Corners[i] = new global::UnityEngine.Vector2(corners[i].x, corners[i].z);
            }
        }

        // PORTED_RVA: 0x543ce00
        public Quadrilateral(global::UnityEngine.Color color, global::UnityEngine.Vector3 position, global::UnityEngine.Vector2 extents, float angle = 0f, float opacity = 1f, float falloff = 1f)
            : base(color, global::Terrain.ShapeType.Rectangle, opacity, falloff)
        {
            global::UnityEngine.Vector3[] rotated = Rotate(position, extents.x, extents.y, angle);
            Corners = new global::UnityEngine.Vector2[rotated.Length];
            for (int i = 0; i < rotated.Length; i++)
            {
                Corners[i] = new global::UnityEngine.Vector2(rotated[i].x, rotated[i].z);
            }
        }

        // PORTED_RVA: 0x543d150
        public Quadrilateral(global::UnityEngine.Color color, global::UnityEngine.Vector3 position, float extents, float opacity = 1f, float angle = 0f, float falloff = 1f)
            : base(color, global::Terrain.ShapeType.Square, opacity, falloff)
        {
            global::UnityEngine.Vector3[] rotated = Rotate(position, extents, extents, angle);
            Corners = new global::UnityEngine.Vector2[rotated.Length];
            for (int i = 0; i < rotated.Length; i++)
            {
                Corners[i] = new global::UnityEngine.Vector2(rotated[i].x, rotated[i].z);
            }
        }

        // PORTED_RVA: 0x543d2a0
        public override void Apply(global::UnityEngine.Color[] target, int resolution, float density)
        {
            int height = target.Length / resolution;
            global::UnityEngine.Vector2Int c0 = global::Terrain.TerrainPainter.GetNearest2DIndex(Corners[0], resolution, height);
            global::UnityEngine.Vector2Int c1 = global::Terrain.TerrainPainter.GetNearest2DIndex(Corners[1], resolution, height);
            global::UnityEngine.Vector2Int c2 = global::Terrain.TerrainPainter.GetNearest2DIndex(Corners[2], resolution, height);
            global::UnityEngine.Vector2Int c3 = global::Terrain.TerrainPainter.GetNearest2DIndex(Corners[3], resolution, height);

            int minX = global::UnityEngine.Mathf.Min(global::UnityEngine.Mathf.Min(c0.x, c1.x), global::UnityEngine.Mathf.Min(c2.x, c3.x));
            int maxX = global::UnityEngine.Mathf.Max(global::UnityEngine.Mathf.Max(c0.x, c1.x), global::UnityEngine.Mathf.Max(c2.x, c3.x));
            int minY = global::UnityEngine.Mathf.Min(global::UnityEngine.Mathf.Min(c0.y, c1.y), global::UnityEngine.Mathf.Min(c2.y, c3.y));
            int maxY = global::UnityEngine.Mathf.Max(global::UnityEngine.Mathf.Max(c0.y, c1.y), global::UnityEngine.Mathf.Max(c2.y, c3.y));

            float centerX = (c0.x + c1.x + c2.x + c3.x) / 4f;
            float centerY = (c0.y + c1.y + c2.y + c3.y) / 4f;
            float halfX = global::UnityEngine.Mathf.Max(
                global::UnityEngine.Mathf.Max(global::UnityEngine.Mathf.Abs(c0.x - centerX), global::UnityEngine.Mathf.Abs(c1.x - centerX)),
                global::UnityEngine.Mathf.Max(global::UnityEngine.Mathf.Abs(c2.x - centerX), global::UnityEngine.Mathf.Abs(c3.x - centerX)));
            float halfY = global::UnityEngine.Mathf.Max(
                global::UnityEngine.Mathf.Max(global::UnityEngine.Mathf.Abs(c0.y - centerY), global::UnityEngine.Mathf.Abs(c1.y - centerY)),
                global::UnityEngine.Mathf.Max(global::UnityEngine.Mathf.Abs(c2.y - centerY), global::UnityEngine.Mathf.Abs(c3.y - centerY)));

            minX = global::UnityEngine.Mathf.Max(0, minX);
            maxX = global::UnityEngine.Mathf.Min(resolution - 1, maxX);
            minY = global::UnityEngine.Mathf.Max(0, minY);
            maxY = global::UnityEngine.Mathf.Min(height - 1, maxY);

            global::UnityEngine.Vector2Int[] quad = new global::UnityEngine.Vector2Int[] { c0, c1, c2, c3 };
            for (int y = minY; y <= maxY; y++)
            {
                float dy = global::UnityEngine.Mathf.Abs(y - centerY);
                if (dy > halfY)
                {
                    continue;
                }
                int row = y * resolution;
                for (int x = minX; x <= maxX; x++)
                {
                    float dx = global::UnityEngine.Mathf.Abs(x - centerX);
                    if (dx <= halfX && IsPointInsideQuad(new global::UnityEngine.Vector2(x, y), quad))
                    {
                        float f = (1f - dy / halfY) * (1f - dx / halfX);
                        float t = (f + (1f - f) * Falloff) * Opacity;
                        target[row + x] = global::UnityEngine.Color.Lerp(target[row + x], Color, t);
                    }
                }
            }
        }

        // PORTED_RVA: 0x543d650
        private bool IsPointInsideQuad(global::UnityEngine.Vector2 p, global::UnityEngine.Vector2Int[] quad)
        {
            return PointInTriangle(p, quad[0], quad[1], quad[2]) || PointInTriangle(p, quad[2], quad[3], quad[0]);
        }

        // PORTED_RVA: 0x543d738
        private bool PointInTriangle(global::UnityEngine.Vector2 p, global::UnityEngine.Vector2 a, global::UnityEngine.Vector2 b, global::UnityEngine.Vector2 c)
        {
            float area = 0.5f * (b.x * c.y + a.x * (b.y - c.y) + a.y * (c.x - b.x) - b.y * c.x);
            float inv = 1f / (2f * area);
            float s = (p.y * (a.x - c.x) + (a.y * c.x - a.x * c.y) + p.x * (c.y - a.y)) * inv;
            if (s < 0f)
            {
                return false;
            }
            float t = (p.y * (b.x - a.x) + (a.x * b.y - a.y * b.x) + p.x * (a.y - b.y)) * inv;
            return t >= 0f && s + t <= 1f;
        }

        // PORTED_RVA: 0x543cf4c
        private global::UnityEngine.Vector3[] Rotate(global::UnityEngine.Vector3 c, float extentX, float extentY, float a)
        {
            global::UnityEngine.Quaternion q = global::UnityEngine.Quaternion.Euler(0f, a, 0f);
            return new global::UnityEngine.Vector3[]
            {
                c + q * new global::UnityEngine.Vector3(-extentX, 0f, -extentY),
                c + q * new global::UnityEngine.Vector3(extentX, 0f, -extentY),
                c + q * new global::UnityEngine.Vector3(extentX, 0f, extentY),
                c + q * new global::UnityEngine.Vector3(-extentX, 0f, extentY),
            };
        }
    }
}

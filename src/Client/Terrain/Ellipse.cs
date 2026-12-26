// PORTED_CLASS: Terrain.Ellipse
namespace Terrain
{
    [global::System.Serializable]
    public class Ellipse : global::Terrain.Shape
    {
        public readonly global::UnityEngine.Vector2 Position;
        public readonly global::UnityEngine.Vector2 Radius;
        public readonly float Angle;

        // PORTED_RVA: 0x543c8c4
        public Ellipse(global::UnityEngine.Color color, global::UnityEngine.Vector3 position, global::UnityEngine.Vector2 radius, float angle = 0f, float opacity = 1f, float falloff = 1f)
            : base(color, global::Terrain.ShapeType.Ellipse, opacity, falloff)
        {
            Position = new global::UnityEngine.Vector2(position.x, position.z);
            Radius = radius;
            Angle = angle;
        }

        // PORTED_RVA: 0x543c950
        public override void Apply(global::UnityEngine.Color[] target, int resolution, float density)
        {
            int height = target.Length / resolution;
            global::UnityEngine.Vector2Int center = global::Terrain.TerrainPainter.GetNearest2DIndex(Position, resolution, height);
            int rx = global::UnityEngine.Mathf.RoundToInt(Radius.x * density);
            int ry = global::UnityEngine.Mathf.RoundToInt(Radius.y * density);
            float halfPow = global::UnityEngine.Mathf.Lerp(0.01f, 2f, Falloff) * 0.5f;
            int minY = global::UnityEngine.Mathf.Max(0, center.y - ry);
            int maxY = global::UnityEngine.Mathf.Min(height - 1, center.y + ry);
            int minX = global::UnityEngine.Mathf.Max(0, center.x - rx);
            int maxX = global::UnityEngine.Mathf.Min(resolution - 1, center.x + rx);
            float rad = -Angle * global::UnityEngine.Mathf.Deg2Rad;
            float sin = global::UnityEngine.Mathf.Sin(rad);
            float cos = global::UnityEngine.Mathf.Cos(rad);
            for (int y = minY; y <= maxY; y++)
            {
                int row = y * resolution;
                float ny = (y - center.y) / (float)ry;
                for (int x = minX; x <= maxX; x++)
                {
                    float nx = (x - center.x) / (float)rx;
                    float rxp = cos * nx - sin * ny;
                    float ryp = cos * ny + sin * nx;
                    float distSq = rxp * rxp + ryp * ryp;
                    if (distSq <= 1f)
                    {
                        float f = global::UnityEngine.Mathf.Pow(distSq, halfPow);
                        float t = (1f - f) * Opacity;
                        target[row + x] = global::UnityEngine.Color.Lerp(target[row + x], Color, t);
                    }
                }
            }
        }
    }
}

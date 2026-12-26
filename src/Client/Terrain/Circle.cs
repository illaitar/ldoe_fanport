// PORTED_CLASS: Terrain.Circle
namespace Terrain
{
    [global::System.Serializable]
    public class Circle : global::Terrain.Shape
    {
        public readonly global::UnityEngine.Vector2 Position;
        public readonly float Radius;

        // PORTED_RVA: 0x543c380
        public Circle(global::UnityEngine.Color color, global::UnityEngine.Vector3 position, float radius, float opacity = 1f, float falloff = 1f)
            : base(color, global::Terrain.ShapeType.Circle, opacity, falloff)
        {
            Position = new global::UnityEngine.Vector2(position.x, position.z);
            Radius = radius;
        }

        // PORTED_RVA: 0x543c400
        public override void Apply(global::UnityEngine.Color[] target, int resolution, float density)
        {
            int height = target.Length / resolution;
            global::UnityEngine.Vector2Int center = global::Terrain.TerrainPainter.GetNearest2DIndex(Position, resolution, height);
            int r = global::UnityEngine.Mathf.RoundToInt(Radius * density);
            int maxX = global::UnityEngine.Mathf.Min(resolution - 1, center.x + r);
            int maxY = global::UnityEngine.Mathf.Min(height - 1, center.y + r);
            int minY = global::UnityEngine.Mathf.Max(0, center.y - r);
            int minX = global::UnityEngine.Mathf.Max(0, center.x - r);
            float pow = global::UnityEngine.Mathf.Lerp(0.01f, 2f, Falloff);
            int rSq = r * r;
            for (int y = minY; y <= maxY; y++)
            {
                int row = y * resolution;
                int dy = y - center.y;
                int dySq = dy * dy;
                for (int x = minX; x <= maxX; x++)
                {
                    int dx = x - center.x;
                    int distSq = dySq + dx * dx;
                    if (distSq <= rSq)
                    {
                        float f = global::UnityEngine.Mathf.Pow(global::UnityEngine.Mathf.Sqrt(distSq) / r, pow);
                        float t = (1f - f) * Opacity;
                        target[row + x] = global::UnityEngine.Color.Lerp(target[row + x], Color, t);
                    }
                }
            }
        }
    }
}

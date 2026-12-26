// PORTED_CLASS: Terrain.ThickCurve
namespace Terrain
{
    [global::System.Serializable]
    public class ThickCurve : global::Terrain.Shape
    {
        public readonly global::UnityEngine.Vector2[] Points;
        public readonly float CurveWidth;

        // PORTED_RVA: 0x543d7e8
        public ThickCurve(global::UnityEngine.Color color, global::UnityEngine.Vector3[] points3D, float curveWidth, float opacity = 1f, float falloff = 1f)
            : base(color, global::Terrain.ShapeType.Curve, opacity, falloff)
        {
            CurveWidth = curveWidth;
            Points = new global::UnityEngine.Vector2[points3D.Length];
            for (int i = 0; i < points3D.Length; i++)
            {
                Points[i] = new global::UnityEngine.Vector2(points3D[i].x, points3D[i].z);
            }
        }

        // PORTED_RVA: 0x543d910
        public override void Apply(global::UnityEngine.Color[] target, int resolution, float density)
        {
            int height = target.Length / resolution;
            int widthPx = global::UnityEngine.Mathf.RoundToInt(CurveWidth * density);
            int count = Points.Length;
            global::UnityEngine.Vector2Int[] pts = new global::UnityEngine.Vector2Int[count];
            int minX = resolution;
            int maxX = -1;
            int minY = height;
            int maxY = -1;
            for (int i = 0; i < count; i++)
            {
                global::UnityEngine.Vector2Int pt = global::Terrain.TerrainPainter.GetNearest2DIndex(Points[i], resolution, height);
                pts[i] = pt;
                if (pt.x < minX) minX = pt.x;
                if (pt.x > maxX) maxX = pt.x;
                if (pt.y < minY) minY = pt.y;
                if (pt.y > maxY) maxY = pt.y;
            }
            int startY = global::UnityEngine.Mathf.Max(0, minY - widthPx);
            int endY = global::UnityEngine.Mathf.Min(height - 1, maxY + widthPx);
            int startX = global::UnityEngine.Mathf.Max(0, minX - widthPx);
            int endX = global::UnityEngine.Mathf.Min(resolution - 1, maxX + widthPx);
            int segCount = count - 1;
            for (int y = startY; y <= endY; y++)
            {
                for (int x = startX; x <= endX; x++)
                {
                    float minDist = float.MaxValue;
                    for (int i = 0; i < segCount; i++)
                    {
                        float d = DistanceToSegment(new global::UnityEngine.Vector2Int(x, y), pts[i], pts[i + 1]);
                        if (d < minDist)
                        {
                            minDist = d;
                        }
                    }
                    if (minDist <= widthPx)
                    {
                        int idx = x + y * resolution;
                        float factor = 1f - minDist / widthPx;
                        float t = global::UnityEngine.Mathf.Lerp(factor, 1f, Falloff) * Opacity;
                        target[idx] = global::UnityEngine.Color.Lerp(target[idx], Color, t);
                    }
                }
            }
        }

        // PORTED_RVA: 0x543dcbc
        private float DistanceToSegment(global::UnityEngine.Vector2Int p, global::UnityEngine.Vector2Int a, global::UnityEngine.Vector2Int b)
        {
            float dx = b.x - a.x;
            float dy = b.y - a.y;
            float t = global::UnityEngine.Mathf.Clamp01(((p.x - a.x) * dx + (p.y - a.y) * dy) / (dx * dx + dy * dy));
            float px = p.x - (a.x + t * dx);
            float py = p.y - (a.y + t * dy);
            return global::UnityEngine.Mathf.Sqrt(px * px + py * py);
        }
    }
}

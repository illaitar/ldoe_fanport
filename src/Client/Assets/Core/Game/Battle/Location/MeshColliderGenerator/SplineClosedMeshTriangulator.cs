// PORTED_CLASS: Assets.Core.Game.Battle.Location.MeshColliderGenerator.SplineClosedMeshTriangulator
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Location.MeshColliderGenerator
{
    internal static class SplineClosedMeshTriangulator
    {
        private const float CollinearEpsilon = 0.0001f;

        // PORTED_RVA: 0x4b79e24
        public static global::System.Collections.Generic.List<int> Triangulate(global::System.Collections.Generic.List<global::UnityEngine.Vector3> points)
        {
            global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>();
            if (points.Count < 3)
            {
                return list;
            }
            global::System.Collections.Generic.List<int> list2 = BuildTriangulationIndices(points);
            if (list2.Count < 3)
            {
                return list;
            }
            bool clockwise = CalculateSignedArea(points) < 0f;
            int num = points.Count * points.Count;
            while (num-- > 0 && list2.Count > 3)
            {
                if (!TryAddEar(points, list2, clockwise, list))
                {
                    list.Clear();
                    return list;
                }
            }
            if (list2.Count == 3)
            {
                list.Add(list2[0]);
                list.Add(list2[1]);
                list.Add(list2[2]);
            }
            return list;
        }

        // PORTED_RVA: 0x4b7a0ac
        private static global::System.Collections.Generic.List<int> BuildTriangulationIndices(global::System.Collections.Generic.List<global::UnityEngine.Vector3> points)
        {
            int count = points.Count;
            global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>(count);
            for (int i = 0; i < count; i++)
            {
                global::UnityEngine.Vector3 a = points[(i + count - 1) % count];
                global::UnityEngine.Vector3 b = points[i];
                global::UnityEngine.Vector3 c = points[(i + 1) % count];
                if (!IsCollinear(a, b, c))
                {
                    list.Add(i);
                }
            }
            return list;
        }

        // PORTED_RVA: 0x4b7a358
        private static bool TryAddEar(global::System.Collections.Generic.List<global::UnityEngine.Vector3> points, global::System.Collections.Generic.List<int> indices, bool clockwise, global::System.Collections.Generic.List<int> triangles)
        {
            int count = indices.Count;
            for (int i = 0; i < count; i++)
            {
                int num = indices[(i + count - 1) % count];
                int num2 = indices[i];
                int num3 = indices[(i + 1) % count];
                if (IsConvex(points[num], points[num2], points[num3], clockwise) && !ContainsPointInTriangle(points, indices, num, num2, num3))
                {
                    triangles.Add(num);
                    triangles.Add(num2);
                    triangles.Add(num3);
                    indices.RemoveAt(i);
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x4b7a6bc
        private static bool IsConvex(global::UnityEngine.Vector3 a, global::UnityEngine.Vector3 b, global::UnityEngine.Vector3 c, bool clockwise)
        {
            float num = CrossXZ(a, b, c);
            return clockwise ? num < -global::UnityEngine.Mathf.Epsilon : num > global::UnityEngine.Mathf.Epsilon;
        }

        // PORTED_RVA: 0x4b7a770
        private static bool ContainsPointInTriangle(global::System.Collections.Generic.List<global::UnityEngine.Vector3> points, global::System.Collections.Generic.List<int> indices, int a, int b, int c)
        {
            for (int i = 0; i < indices.Count; i++)
            {
                int num = indices[i];
                if (num != c && num != a && num != b && IsPointInTriangle(points[num], points[a], points[b], points[c]))
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x4b7a938
        private static bool IsPointInTriangle(global::UnityEngine.Vector3 point, global::UnityEngine.Vector3 a, global::UnityEngine.Vector3 b, global::UnityEngine.Vector3 c)
        {
            float num = (b.z - c.z) * (a.x - c.x) + (c.x - b.x) * (a.z - c.z);
            if (global::UnityEngine.Mathf.Abs(num) <= global::UnityEngine.Mathf.Epsilon)
            {
                return false;
            }
            float num2 = ((b.z - c.z) * (point.x - c.x) + (c.x - b.x) * (point.z - c.z)) / num;
            float num3 = ((c.z - a.z) * (point.x - c.x) + (a.x - c.x) * (point.z - c.z)) / num;
            return num2 > global::UnityEngine.Mathf.Epsilon && num3 > global::UnityEngine.Mathf.Epsilon && 1f - num2 - num3 > global::UnityEngine.Mathf.Epsilon;
        }

        // PORTED_RVA: 0x4b7a280
        private static float CalculateSignedArea(global::System.Collections.Generic.List<global::UnityEngine.Vector3> points)
        {
            float num = 0f;
            for (int i = 0; i < points.Count; i++)
            {
                global::UnityEngine.Vector3 vector = points[i];
                global::UnityEngine.Vector3 vector2 = points[(i + 1) % points.Count];
                num += vector.x * vector2.z - vector2.x * vector.z;
            }
            return num * 0.5f;
        }

        // PORTED_RVA: 0x4b7a910
        private static float CrossXZ(global::UnityEngine.Vector3 a, global::UnityEngine.Vector3 b, global::UnityEngine.Vector3 c)
        {
            return (b.x - a.x) * (c.z - a.z) - (b.z - a.z) * (c.x - a.x);
        }

        // PORTED_RVA: 0x4b7a684
        private static bool IsCollinear(global::UnityEngine.Vector3 a, global::UnityEngine.Vector3 b, global::UnityEngine.Vector3 c)
        {
            return global::UnityEngine.Mathf.Abs(CrossXZ(a, b, c)) <= 0.0001f;
        }
    }
}

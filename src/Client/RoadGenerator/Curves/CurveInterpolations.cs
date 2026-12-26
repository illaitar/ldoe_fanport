// PORTED_CLASS: RoadGenerator.Curves.CurveInterpolations
using UnityEngine;

namespace RoadGenerator.Curves
{
    public static class CurveInterpolations
    {
        // PORTED_RVA: 0x544ba58
        public static Vector3 CubicBezier(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
        {
            float num = 1f - t;
            return num * num * num * p0 + 3f * num * t * (num * p1 + t * p2) + t * t * t * p3;
        }

        // PORTED_RVA: 0x544baf4
        public static Vector3 Hermite(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
        {
            float num = t * t;
            float num2 = num * t;
            float num3 = 2f * num2 - 3f * num + 1f;
            float num4 = num2 - 2f * num + t;
            float num5 = 3f * num - 2f * num2;
            float num6 = num2 - num;
            return num3 * p0 + num4 * p2 + num5 * p1 + num6 * p3;
        }

        // PORTED_RVA: 0x544bb94
        public static Vector3 CatmullRom(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
        {
            Vector3 vector = 0.5f * (p2 - p0);
            Vector3 vector2 = 0.5f * (p3 - p1);
            Vector3 vector3 = 2f * p1 - 2f * p2 + vector + vector2;
            Vector3 vector4 = 3f * p2 - 3f * p1 - 2f * vector - vector2;
            return p1 + vector * t + vector4 * t * t + vector3 * t * t * t;
        }
    }
}

// PORTED_CLASS: frame8.Logic.Misc.Other.Extensions.VectorExtensions
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;

namespace frame8.Logic.Misc.Other.Extensions
{
    public static class VectorExtensions
    {
        // PORTED_RVA: 0x902609c
        public static bool HasComponentsWithin01(this Vector2 v)
        {
            return Mathf.Min(v.x, v.y) >= 0f && Mathf.Max(v.x, v.y) <= 1f;
        }

        // PORTED_RVA: 0x9027b8c
        public static Vector2 Rotate(this Vector2 v, float degreesCounterClockwise)
        {
            float rad = degreesCounterClockwise * Mathf.Deg2Rad;
            float sin = Mathf.Sin(rad);
            float cos = Mathf.Cos(rad);
            return new Vector2(v.x * cos - v.y * sin, v.x * sin + v.y * cos);
        }
    }
}

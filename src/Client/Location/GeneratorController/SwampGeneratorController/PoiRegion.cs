// PORTED_CLASS: Location.GeneratorController.SwampGeneratorController.PoiRegion
using System.Collections.Generic;
using UnityEngine;

namespace Location.GeneratorController.SwampGeneratorController
{
    public static class PoiRegion
    {
        public const int HeightMapDivider = 10;
        public const float MinRegionSide = 8f;

        // PORTED_RVA: 0x5591028
        public static Vector2Int ComputeSizeChunks(float boundingRadius, float maxZoneExtent, float lowBlur, float highBlur, int chunkSize)
        {
            float margin = BlurMarginWorld(lowBlur, highBlur, chunkSize);
            float halfSide = Mathf.Max(boundingRadius, maxZoneExtent + margin);
            float side = Mathf.Max(MinRegionSide, halfSide * 2f);
            int safeChunkSize = Mathf.Max(1, chunkSize);
            int chunks = Mathf.Max(1, Mathf.CeilToInt(side / safeChunkSize));
            return new Vector2Int(chunks, chunks);
        }

        // PORTED_RVA: 0x55910f4
        public static float BlurMarginWorld(float lowBlur, float highBlur, int chunkSize)
        {
            float maxBlur = Mathf.Max(lowBlur, highBlur);
            int pixels = Mathf.Max(0, Mathf.CeilToInt(maxBlur * 3f));
            return (pixels * Mathf.Max(1, chunkSize)) / (float)HeightMapDivider;
        }

        // PORTED_RVA: 0x55911a0
        public static float MaxExtent(IEnumerable<Vector3> points)
        {
            if (points == null)
            {
                return 0f;
            }
            float max = 0f;
            foreach (Vector3 p in points)
            {
                float extent = Mathf.Max(Mathf.Abs(p.x), Mathf.Abs(p.z));
                if (extent > max)
                {
                    max = extent;
                }
            }
            return max;
        }
    }
}

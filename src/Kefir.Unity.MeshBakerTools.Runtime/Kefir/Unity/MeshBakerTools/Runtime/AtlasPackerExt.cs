// PORTED_CLASS: Kefir.Unity.MeshBakerTools.Runtime.AtlasPackerExt
using System;
using System.Collections.Generic;
using Kefir.Unity.AtlasPacker.Runtime;
using UnityEngine;

namespace Kefir.Unity.MeshBakerTools.Runtime
{
    public static class AtlasPackerExt
    {
        private static PackingRectangle[] _packingRectangle;

        // PORTED_RVA: 0x8c56bd4
        public static Vector2Int CalculateLayout(List<Vector2Int> textureSizes, ref Rect[] uvs)
        {
            ArrayHelper.EnsureCapacity(ref _packingRectangle, textureSizes.Count);
            Span<PackingRectangle> rectangles = new Span<PackingRectangle>(_packingRectangle, 0, textureSizes.Count);
            for (int i = 0; i < textureSizes.Count; i++)
            {
                rectangles[i] = new PackingRectangle(0u, 0u, (uint)textureSizes[i].x, (uint)textureSizes[i].y, i);
            }

            RectanglePacker.Pack(rectangles, out PackingRectangle bounds);
            ArrayHelper.EnsureCapacity(ref uvs, textureSizes.Count);
            for (int i = 0; i < rectangles.Length; i++)
            {
                ref PackingRectangle r = ref rectangles[i];
                uvs[r.Id] = new Rect(
                    (float)r.X / bounds.Width,
                    (float)r.Y / bounds.Height,
                    (float)r.Width / bounds.Width,
                    (float)r.Height / bounds.Height);
            }

            Array.Clear(_packingRectangle, 0, rectangles.Length);
            return new Vector2Int((int)bounds.Width, (int)bounds.Height);
        }
    }
}

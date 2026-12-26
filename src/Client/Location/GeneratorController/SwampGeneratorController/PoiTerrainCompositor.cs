// PORTED_CLASS: Location.GeneratorController.SwampGeneratorController.PoiTerrainCompositor
using System.Collections.Generic;
using UnityEngine;

namespace Location.GeneratorController.SwampGeneratorController
{
    public static class PoiTerrainCompositor
    {
        public readonly struct Patch
        {
            public readonly string PoiId;
            public readonly Texture2D Texture;
            public readonly Vector2 AnchorWorldXZ;
            public readonly float RotationDegrees;

            // PORTED_RVA: 0x55921a0
            public Patch(string poiId, Texture2D texture, Vector2 anchorWorldXZ, float rotationDegrees)
            {
                PoiId = poiId;
                Texture = texture;
                AnchorWorldXZ = anchorWorldXZ;
                RotationDegrees = rotationDegrees;
            }
        }

        // PORTED_RVA: 0x559145c
        public static Texture2D Compose(Texture2D baseHar, Vector2Int locationWorldSize, IReadOnlyList<Patch> patches)
        {
            if (baseHar == null || patches == null || patches.Count == 0)
            {
                return baseHar;
            }
            int width = baseHar.width;
            int height = baseHar.height;
            Color32[] pixels = baseHar.GetPixels32();
            List<Patch> sorted = new List<Patch>(patches);
            sorted.Sort((Patch a, Patch b) => string.CompareOrdinal(a.PoiId, b.PoiId));
            foreach (Patch patch in sorted)
            {
                if (patch.Texture != null)
                {
                    Stamp(pixels, width, height, locationWorldSize.x / 2f, locationWorldSize.y / 2f, patch);
                }
            }
            Texture2D result = new Texture2D(width, height, TextureFormat.RGBA32, false);
            result.SetPixels32(pixels);
            result.Apply();
            return result;
        }

        // PORTED_RVA: 0x55918c8
        private static void Stamp(Color32[] basePixels, int width, int height, float halfWorldX, float halfWorldZ, Patch patch)
        {
            int pw = patch.Texture.width;
            int ph = patch.Texture.height;
            Color32[] patchPixels = patch.Texture.GetPixels32();
            float halfPW = pw / 2f;
            float halfPH = ph / 2f;
            Quaternion invRot = Quaternion.Euler(0f, -patch.RotationDegrees, 0f);
            float radius = Mathf.Sqrt(halfPW * halfPW + halfPH * halfPH);
            int minX = Mathf.Max(0, Mathf.FloorToInt(patch.AnchorWorldXZ.x - radius + halfWorldX));
            int maxX = Mathf.Min(width - 1, Mathf.CeilToInt(patch.AnchorWorldXZ.x + radius + halfWorldX));
            int minZ = Mathf.Max(0, Mathf.FloorToInt(patch.AnchorWorldXZ.y - radius + halfWorldZ));
            int maxZ = Mathf.Min(height - 1, Mathf.CeilToInt(patch.AnchorWorldXZ.y + radius + halfWorldZ));
            for (int z = minZ; z <= maxZ; z++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    Vector3 local = invRot * new Vector3((x + 0.5f) - halfWorldX - patch.AnchorWorldXZ.x, 0f, (z + 0.5f) - halfWorldZ - patch.AnchorWorldXZ.y);
                    float px = local.x + halfPW - 0.5f;
                    float pz = local.z + halfPH - 0.5f;
                    if (px >= 0f && pz >= 0f && px <= pw - 1 && pz <= ph - 1)
                    {
                        SampleBilinear(patchPixels, pw, ph, px, pz, out byte r, out byte g);
                        if (g != 0)
                        {
                            int idx = z * width + x;
                            Color32 c = basePixels[idx];
                            float alpha = Mathf.Clamp01(g / 255f);
                            c.r = (byte)Mathf.RoundToInt(Mathf.Lerp(c.r, r, alpha));
                            basePixels[idx] = c;
                        }
                    }
                }
            }
        }

        // PORTED_RVA: 0x5591de0
        private static void SampleBilinear(Color32[] pixels, int width, int height, float x, float z, out byte r, out byte g)
        {
            int x0 = Mathf.FloorToInt(x);
            int z0 = Mathf.FloorToInt(z);
            int x1 = Mathf.Min(x0 + 1, width - 1);
            int z1 = Mathf.Min(z0 + 1, height - 1);
            Color32 c00 = pixels[z0 * width + x0];
            Color32 c10 = pixels[z0 * width + x1];
            Color32 c01 = pixels[z1 * width + x0];
            Color32 c11 = pixels[z1 * width + x1];
            float tx = Mathf.Clamp01(x - x0);
            float tz = Mathf.Clamp01(z - z0);
            float r0 = Mathf.Lerp(c00.r, c10.r, tx);
            float r1 = Mathf.Lerp(c01.r, c11.r, tx);
            r = (byte)Mathf.RoundToInt(Mathf.Lerp(r0, r1, tz));
            float g0 = Mathf.Lerp(c00.g, c10.g, tx);
            float g1 = Mathf.Lerp(c01.g, c11.g, tx);
            g = (byte)Mathf.RoundToInt(Mathf.Lerp(g0, g1, tz));
        }
    }
}

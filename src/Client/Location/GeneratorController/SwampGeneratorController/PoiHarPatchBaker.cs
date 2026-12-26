// PORTED_CLASS: Location.GeneratorController.SwampGeneratorController.PoiHarPatchBaker
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace Location.GeneratorController.SwampGeneratorController
{
    public static class PoiHarPatchBaker
    {
        public readonly struct HeightZoneInput
        {
            public readonly sbyte HeightStep;
            public readonly byte Order;
            public readonly IList<Vector3> Points;

            // PORTED_RVA: 0x5591014
            public HeightZoneInput(sbyte heightStep, byte order, IList<Vector3> points)
            {
                HeightStep = heightStep;
                Order = order;
                Points = points;
            }
        }

        // PORTED_RVA: 0x558fd54
        public static Texture2D Bake(IReadOnlyList<HeightZoneInput> zones, Vector2Int sizeChunks, int chunkSize, SwampGeneratorController generator)
        {
            Vector2Int texSize = new Vector2Int(sizeChunks.x * PoiRegion.HeightMapDivider, sizeChunks.y * PoiRegion.HeightMapDivider);
            ZoneRasterizer harRasterizer = new ZoneRasterizer(texSize, true, new Color32(128, 0, 0, 255));
            ZoneRasterizer coverageRasterizer = new ZoneRasterizer(texSize, true, new Color32(0, 0, 0, 255));
            using (CollectionPool<List<HeightZoneInput>, HeightZoneInput>.Get(out List<HeightZoneInput> sorted))
            using (CollectionPool<List<(Color, List<Vector3>)>, (Color, List<Vector3>)>.Get(out List<(Color, List<Vector3>)> harShapes))
            using (CollectionPool<List<(Color, List<Vector3>)>, (Color, List<Vector3>)>.Get(out List<(Color, List<Vector3>)> coverageShapes))
            {
                foreach (HeightZoneInput zone in zones)
                {
                    sorted.Add(zone);
                }
                sorted.Sort(CompareByOrderThenStep);
                float scale = (float)PoiRegion.HeightMapDivider / chunkSize;
                foreach (HeightZoneInput zone in sorted)
                {
                    if (zone.Points.Count < 3)
                    {
                        continue;
                    }
                    List<Vector3> scaledPoints = CollectionPool<List<Vector3>, Vector3>.Get();
                    foreach (Vector3 point in zone.Points)
                    {
                        scaledPoints.Add(new Vector3(point.x * scale, point.y, point.z * scale));
                    }
                    Color harColor = new Color(((zone.HeightStep + 128) & 0xff) / 255f, 0f, 0f, 1f);
                    harShapes.Add((harColor, scaledPoints));
                    coverageShapes.Add((new Color(1f, 0f, 0f, 1f), scaledPoints));
                }
                harRasterizer.DrawSmoothShapes(harShapes);
                Texture2D harRaw = harRasterizer.Rasterize();
                coverageRasterizer.DrawSmoothShapes(coverageShapes);
                Texture2D coverageRaw = coverageRasterizer.Rasterize();
                foreach ((Color, List<Vector3>) item in harShapes)
                {
                    CollectionPool<List<Vector3>, Vector3>.Release(item.Item2);
                }
                Texture2D result = generator.BuildBlurredHarMapEditor(harRaw);
                byte[] coverage = generator.BuildBlurredCoverageEditor(coverageRaw);
                WriteCoverageChannel(result, coverage);
                Object.DestroyImmediate(harRaw);
                Object.DestroyImmediate(coverageRaw);
                return result;
            }
        }

        // PORTED_RVA: 0x5590fcc
        public static int CompareByOrderThenStep(HeightZoneInput a, HeightZoneInput b)
        {
            int cmp = a.Order.CompareTo(b.Order);
            return (cmp != 0) ? cmp : a.HeightStep.CompareTo(b.HeightStep);
        }

        // PORTED_RVA: 0x5590f30
        private static void WriteCoverageChannel(Texture2D dataTexture, byte[] coverage)
        {
            Color32[] pixels = dataTexture.GetPixels32();
            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i].g = coverage[i];
            }
            dataTexture.SetPixels32(pixels);
            dataTexture.Apply(false);
        }
    }
}

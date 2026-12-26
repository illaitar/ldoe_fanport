// PORTED_CLASS: Location.GeneratorController.SwampGeneratorController.SoftExpansionJob
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace Location.GeneratorController.SwampGeneratorController
{
    [BurstCompile]
    public struct SoftExpansionJob : IJobParallelFor
    {
        [ReadOnly]
        public NativeArray<Color32> Source;
        public NativeArray<byte> Result;
        public int Width;
        public int Height;
        public float ExpansionRadius;
        public float Softness;

        // PORTED_RVA: 0x5592328
        public void Execute(int index)
        {
            int x = index % Width;
            int y = index / Width;
            int radius = Mathf.CeilToInt(ExpansionRadius);
            float maxVal = 0f;
            for (int dy = -radius; dy <= radius; dy++)
            {
                int ny = Mathf.Clamp(y + dy, 0, Height - 1);
                for (int dx = -radius; dx <= radius; dx++)
                {
                    int nx = Mathf.Clamp(x + dx, 0, Width - 1);
                    byte val = Source[ny * Width + nx].r;
                    float weight = Mathf.Exp(-(dx * dx + dy * dy) / (2f * Softness * Softness));
                    float expanded = val * weight;
                    if (expanded > maxVal)
                    {
                        maxVal = expanded;
                    }
                }
            }
            Result[index] = (byte)Mathf.Clamp(maxVal, 0f, 255f);
        }

        // PORTED_RVA: 0x5592518
        public static byte[] Expand(NativeArray<Color32> source, int width, int height, float radius, float softness)
        {
            NativeArray<byte> result = new NativeArray<byte>(source.Length, Allocator.TempJob);
            SoftExpansionJob job = new SoftExpansionJob
            {
                Source = source,
                Result = result,
                Width = width,
                Height = height,
                ExpansionRadius = radius,
                Softness = softness
            };
            job.Schedule(source.Length, 64).Complete();
            byte[] arr = result.ToArray();
            result.Dispose();
            return arr;
        }
    }
}

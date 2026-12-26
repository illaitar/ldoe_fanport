// PORTED_CLASS: Location.GeneratorController.SwampGeneratorController.GaussianBlurJob
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace Location.GeneratorController.SwampGeneratorController
{
    [BurstCompile]
    public struct GaussianBlurJob : IJobParallelFor
    {
        [ReadOnly]
        public NativeArray<Color32> Source;
        public NativeArray<byte> Result;
        public int Width;
        public int Height;
        public float LowRadius;
        public float HighRadius;
        public byte Threshold;

        // PORTED_RVA: 0x558f5a0
        public void Execute(int index)
        {
            int x = index % Width;
            int y = index / Width;
            float radius = (Source[index].r > Threshold) ? HighRadius : LowRadius;
            int kernelRadius = Mathf.CeilToInt(radius * 3f);
            float sum = 0f;
            float weightSum = 0f;
            for (int dy = -kernelRadius; dy <= kernelRadius; dy++)
            {
                int ny = Mathf.Clamp(y + dy, 0, Height - 1);
                for (int dx = -kernelRadius; dx <= kernelRadius; dx++)
                {
                    int nx = Mathf.Clamp(x + dx, 0, Width - 1);
                    float weight = Mathf.Exp(-(dx * dx + dy * dy) / (2f * radius * radius));
                    sum += Source[ny * Width + nx].r * weight;
                    weightSum += weight;
                }
            }
            Result[index] = (byte)(sum / weightSum);
        }

        // PORTED_RVA: 0x558f794
        public static byte[] Blur(NativeArray<Color32> source, int width, int height, float lowRadius = 1f, float highRadius = 1f, byte threshold = 128)
        {
            NativeArray<byte> result = new NativeArray<byte>(source.Length, Allocator.TempJob);
            GaussianBlurJob job = new GaussianBlurJob
            {
                Source = source,
                Result = result,
                Width = width,
                Height = height,
                LowRadius = lowRadius,
                HighRadius = highRadius,
                Threshold = threshold
            };
            job.Schedule(source.Length, 64).Complete();
            return result.ToArray();
        }
    }
}

// PORTED_CLASS: LocationGenerator.Jobs.PrepareHeightMapJob
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace LocationGenerator.Jobs
{
    [BurstCompile(FloatPrecision.Standard, FloatMode.Fast)]
    public struct PrepareHeightMapJob : IJobParallelFor
    {
        [ReadOnly]
        public NativeArray<bool> SourceHeightMap;

        [WriteOnly]
        public NativeArray<bool> ResultHeightMap;

        public int ResolutionX;
        public int ResolutionY;
        public int Subsize;

        // PORTED_RVA: 0x8c9d9a4
        public void Execute(int index)
        {
            int y = index / ResolutionX;
            int x = index % ResolutionX;
            ResultHeightMap[index] = false;
            if (y < Subsize || x < Subsize || x >= ResolutionX - Subsize || y >= ResolutionY - Subsize)
            {
                ResultHeightMap[index] = SourceHeightMap[index];
                return;
            }
            for (int dx = x - Subsize; dx < x + Subsize; dx++)
            {
                for (int dy = y - Subsize; dy < y + Subsize; dy++)
                {
                    if (SourceHeightMap[dy * ResolutionX + dx])
                    {
                        ResultHeightMap[index] = true;
                        return;
                    }
                }
            }
        }
    }
}

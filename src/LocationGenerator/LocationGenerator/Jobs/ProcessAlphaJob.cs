// PORTED_CLASS: LocationGenerator.Jobs.ProcessAlphaJob
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace LocationGenerator.Jobs
{
    [BurstCompile]
    public struct ProcessAlphaJob : IJobParallelFor
    {
        [ReadOnly]
        public NativeArray<byte> RawData;

        [WriteOnly]
        public NativeArray<bool> Occupancy;

        // PORTED_RVA: 0x8c9da5c
        public void Execute(int index)
        {
            Occupancy[index] = RawData[index * 4 + 3] != 0;
        }
    }
}

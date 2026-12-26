// PORTED_CLASS: LocationGenerator.Jobs.ProcessHeightJob
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace LocationGenerator.Jobs
{
    [BurstCompile]
    public struct ProcessHeightJob : IJobParallelFor
    {
        [ReadOnly]
        public NativeArray<byte> RawData;

        [WriteOnly]
        public NativeArray<sbyte> ChannelData;

        // PORTED_RVA: 0x8c9da80
        public void Execute(int index)
        {
            ChannelData[index] = (sbyte)(RawData[index * 4] - 128);
        }

        // PORTED_RVA: 0x8c9da9c
        public static sbyte[] GetHeights(Texture2D texture)
        {
            return GetHeights(texture.GetRawTextureData<byte>(), texture.width, texture.height);
        }

        // PORTED_RVA: 0x8c9db38
        public static sbyte[] GetHeights(NativeArray<byte> colors, int width, int height)
        {
            NativeArray<sbyte> channelData = new NativeArray<sbyte>(width * height, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
            new ProcessHeightJob
            {
                RawData = colors,
                ChannelData = channelData
            }.Schedule(channelData.Length, 64).Complete();
            sbyte[] result = channelData.ToArray();
            channelData.Dispose();
            return result;
        }
    }
}

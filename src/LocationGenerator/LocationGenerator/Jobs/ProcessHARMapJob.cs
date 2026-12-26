// PORTED_CLASS: LocationGenerator.Jobs.ProcessHARMapJob
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace LocationGenerator.Jobs
{
    [BurstCompile]
    public struct ProcessHARMapJob : IJobParallelFor
    {
        [ReadOnly]
        public NativeArray<byte> RawData;

        [WriteOnly]
        public NativeArray<byte> ChannelData;

        public int ChannelId;

        // PORTED_RVA: 0x8c9dc58
        public void Execute(int index)
        {
            ChannelData[index] = RawData[index * 4 + ChannelId];
        }

        // PORTED_RVA: 0x8c9dc74
        public static byte[] GetChannel(Texture2D texture, int channelId)
        {
            NativeArray<byte> rawData = texture.GetRawTextureData<byte>();
            NativeArray<byte> channelData = new NativeArray<byte>(texture.width * texture.height, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
            new ProcessHARMapJob
            {
                RawData = rawData,
                ChannelData = channelData,
                ChannelId = channelId
            }.Schedule(channelData.Length, 64).Complete();
            byte[] result = channelData.ToArray();
            channelData.Dispose();
            return result;
        }
    }
}

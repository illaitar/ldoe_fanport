// PORTED_CLASS: Assets.Core.Models.Location.LocationLiteDescription
using System.Collections.Generic;
using Client.Models.Location;
using Extensions;

namespace Assets.Core.Models.Location
{
    public sealed class LocationLiteDescription : ILocationBorders
    {
        // PORTED_RVA: 0x5cfbc14
        public string Id { get; }
        // PORTED_RVA: 0x5cfbc1c
        public int SiegeTime { get; }
        // PORTED_RVA: 0x5cfbc24
        public float XRange { get; }
        // PORTED_RVA: 0x5cfbc2c
        public float ZRange { get; }
        // PORTED_RVA: 0x5cfbc34
        public float MinBorderX { get; }
        // PORTED_RVA: 0x5cfbc3c
        public float MaxBorderX { get; }
        // PORTED_RVA: 0x5cfbc44
        public float MinBorderZ { get; }
        // PORTED_RVA: 0x5cfbc4c
        public float MaxBorderZ { get; }

        // PORTED_RVA: 0x5cfbc54
        private LocationLiteDescription(string id, int siegeTime, float xRange, float zRange, float minBorderX, float maxBorderX, float minBorderZ, float maxBorderZ)
        {
            Id = id;
            SiegeTime = siegeTime;
            XRange = xRange;
            ZRange = zRange;
            MinBorderX = minBorderX;
            MaxBorderX = maxBorderX;
            MinBorderZ = minBorderZ;
            MaxBorderZ = maxBorderZ;
        }

        // PORTED_RVA: 0x5cfbccc
        public static LocationLiteDescription Create(string id, IDictionary<string, object> descrNode)
        {
            if (descrNode != null && descrNode.Count != 0)
            {
                float chunkScale = descrNode.GetFloat("chunk_scale", 0f);
                int chunksCountX = descrNode.GetInt("chunks_count_x", 0);
                int chunksCountZ = descrNode.GetInt("chunks_count_z", 0);
                int chunkBorder = descrNode.GetInt("chunk_border", 0);
                float xRange = chunkScale * (chunksCountX - chunkBorder * 2);
                float zRange = chunkScale * (chunksCountZ - chunkBorder * 2);
                int siegeTime = descrNode.GetInt("siege_time", 0);
                return new LocationLiteDescription(id, siegeTime, xRange, zRange, -(xRange * 0.5f), xRange * 0.5f, -(zRange * 0.5f), zRange * 0.5f);
            }
            return new LocationLiteDescription(id, 0, 0f, 0f, 0f, 0f, 0f, 0f);
        }
    }
}

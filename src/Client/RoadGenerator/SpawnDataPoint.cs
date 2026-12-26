// PORTED_CLASS: RoadGenerator.SpawnDataPoint
using Assets.Core.Models.Location;
using UnityEngine;

namespace RoadGenerator
{
    public readonly struct SpawnDataPoint
    {
        public readonly Vector3 Position;
        public readonly LsdZoneType ZoneType;
        public readonly string Id;
        public readonly string BehaviourId;

        // PORTED_RVA: 0x543e0bc
        public SpawnDataPoint(Vector3 position, LsdZoneType zoneType, string id, string behaviourId)
        {
            Position = position;
            ZoneType = zoneType;
            Id = id;
            BehaviourId = behaviourId;
        }
    }
}

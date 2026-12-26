// PORTED_CLASS: Location.GeneratorController.SwampGeneratorController.PlacedPoiHeightZones
using System.Collections.Generic;
using Assets.Core.Models.Location;
using UnityEngine;

namespace Location.GeneratorController.SwampGeneratorController
{
    public readonly struct PlacedPoiHeightZones
    {
        public readonly IList<HeightZoneDescription> Zones;
        public readonly Vector2 ZoneOriginWorldXZ;
        public readonly float RotationDegrees;

        // PORTED_RVA: 0x558f8b4
        public PlacedPoiHeightZones(IList<HeightZoneDescription> zones, Vector2 zoneOriginWorldXZ, float rotationDegrees)
        {
            Zones = zones;
            ZoneOriginWorldXZ = zoneOriginWorldXZ;
            RotationDegrees = rotationDegrees;
        }

        // PORTED_RVA: 0x558f8f0
        public List<Vector3> ToWorldPoints(HeightZoneDescription zone)
        {
            Quaternion rot = Quaternion.Euler(0f, RotationDegrees, 0f);
            List<Vector3> result = new List<Vector3>(zone.Points.Count);
            foreach (Vector3 point in zone.Points)
            {
                Vector3 rotated = rot * new Vector3(point.x, 0f, point.z);
                result.Add(new Vector3(rotated.x + ZoneOriginWorldXZ.x, 0f, rotated.z + ZoneOriginWorldXZ.y));
            }
            return result;
        }
    }
}

// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerChunkZonesList
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LocationTerrain
{
    public class LocationControllerChunkZonesList
    {
        private readonly global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerChunkZone> _zones = new List<LocationControllerChunkZone>();
        private readonly bool _containsReturnCount;

        // PORTED_RVA: 0x4b4a690
        public LocationControllerChunkZonesList(bool containsReturnCount)
        {
            _containsReturnCount = containsReturnCount;
        }

        // PORTED_RVA: 0x4b4a728
        public void Add(global::Assets.Core.Models.Location.ILocationSizeData sizeData, global::UnityEngine.Vector4 vector)
        {
            _zones.Add(new LocationControllerChunkZone(sizeData, vector));
        }

        // PORTED_RVA: 0x4b4a840
        public bool Contains(global::UnityEngine.Vector3 position)
        {
            foreach (LocationControllerChunkZone zone in _zones)
            {
                if (zone.ZoneRect.Contains(new Vector2(position.x, position.z)))
                {
                    return true;
                }
            }
            if (!_containsReturnCount)
            {
                return false;
            }
            return _zones.Count == 0;
        }

        // PORTED_RVA: 0x4b4aa7c
        public void DrawGizmos()
        {
            foreach (LocationControllerChunkZone zone in _zones)
            {
                zone.DrawGizmos();
            }
        }
    }
}

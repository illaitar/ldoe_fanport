// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerGeneratorChunkZones
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LocationTerrain
{
    public class LocationControllerGeneratorChunkZones
    {
        private readonly global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerChunkZonesList _emptyZones;
        private readonly global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerChunkZonesList _lootZones;
        private readonly global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerChunkZonesList _avatarsZones;
        private readonly global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerChunkZonesList _decorZones;
        private readonly global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerChunkZonesList _grasslessZones;

        // PORTED_RVA: 0x4b4b4ac
        public LocationControllerGeneratorChunkZones(global::Assets.Core.Models.Location.ILocationSizeData sizeData, global::Assets.Core.Models.Location.ILocationGroundData groundData, global::System.Collections.Generic.List<global::UnityEngine.Vector4> grasslessZones)
        {
            _emptyZones = new LocationControllerChunkZonesList(false);
            foreach (Vector4 zone in groundData.EmptyZones)
            {
                _emptyZones.Add(sizeData, zone);
            }
            _lootZones = new LocationControllerChunkZonesList(true);
            foreach (Vector4 zone in groundData.LootZones)
            {
                _lootZones.Add(sizeData, zone);
            }
            _avatarsZones = new LocationControllerChunkZonesList(true);
            foreach (Vector4 zone in groundData.AvatarsZones)
            {
                _avatarsZones.Add(sizeData, zone);
            }
            _decorZones = new LocationControllerChunkZonesList(true);
            foreach (Vector4 zone in groundData.DecorZones)
            {
                _decorZones.Add(sizeData, zone);
            }
            _grasslessZones = new LocationControllerChunkZonesList(false);
            foreach (Vector4 zone in grasslessZones)
            {
                _grasslessZones.Add(sizeData, zone);
            }
        }

        // PORTED_RVA: 0x4b4dfc0
        public bool EmptyZonesContains(global::UnityEngine.Vector3 position)
        {
            return _emptyZones.Contains(position);
        }

        // PORTED_RVA: 0x4b4dfd4
        public bool LootZonesContains(global::UnityEngine.Vector3 position)
        {
            return _lootZones.Contains(position);
        }

        // PORTED_RVA: 0x4b4dfe8
        public bool AvatarsZonesContains(global::UnityEngine.Vector3 position)
        {
            return _avatarsZones.Contains(position);
        }

        // PORTED_RVA: 0x4b4dffc
        public bool DecorZonesContains(global::UnityEngine.Vector3 position)
        {
            return _decorZones.Contains(position);
        }

        // PORTED_RVA: 0x4b4e010
        public bool GrasslessZonesContains(global::UnityEngine.Vector3 position)
        {
            return _grasslessZones.Contains(position);
        }

        // PORTED_RVA: 0x4b4d76c
        public void DrawZonesGizmos()
        {
            Gizmos.color = Color.cyan;
            _emptyZones.DrawGizmos();
            Gizmos.color = Color.yellow;
            _lootZones.DrawGizmos();
            Gizmos.color = Color.blue;
            _avatarsZones.DrawGizmos();
            Gizmos.color = Color.red;
            _avatarsZones.DrawGizmos();
            Gizmos.color = Color.green;
            _grasslessZones.DrawGizmos();
        }
    }
}

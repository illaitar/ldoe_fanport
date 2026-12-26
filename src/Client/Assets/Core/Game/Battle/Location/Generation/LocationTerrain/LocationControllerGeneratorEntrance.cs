// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerGeneratorEntrance
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Transport;
using UnityEngine;
using Utils;

namespace Assets.Core.Game.Battle.Location.Generation.LocationTerrain
{
    public sealed class LocationControllerGeneratorEntrance
    {
        private readonly global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController _locationController;

        // PORTED_RVA: 0x4b4c2b4
        public LocationControllerGeneratorEntrance(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController locationController)
        {
            _locationController = locationController;
            InitFixedEntranceSlots(locationController);
            InitRandomEntranceSlots(locationController);
            InitClearEntranceSlots(locationController);
        }

        // PORTED_RVA: 0x4b4eecc
        private static void InitFixedEntranceSlots(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController locationController)
        {
            foreach (KeyValuePair<string, Vector3> entranceSlot in locationController.LocationModel.EntranceSlots)
            {
                float height = GenerateEntranceHeight(locationController, entranceSlot);
                LocationSlot slot = new LocationSlot
                {
                    Id = entranceSlot.Key,
                    Position = locationController.TryPutOnTheGround(new Vector3(entranceSlot.Value.x, height, entranceSlot.Value.z)),
                    Position2D = new Vector2(entranceSlot.Value.x, entranceSlot.Value.z),
                    Rotation = new Vector3(0f, entranceSlot.Value.y, 0f),
                };
                if (entranceSlot.Key == "player_spawn")
                {
                    locationController.PlayerSpawnSlot = slot;
                }
                else
                {
                    locationController.FixedEntranceSlots.Add(slot);
                }
            }
        }

        // PORTED_RVA: 0x4b4f93c
        private static float GenerateEntranceHeight(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController locationController, global::System.Collections.Generic.KeyValuePair<string, global::UnityEngine.Vector3> entranceSlot)
        {
            if (locationController.LocationModel.EntranceHeights.TryGetValue(entranceSlot.Key, out IAmount amount))
            {
                return (float)amount.Generate(locationController.Manager.Player);
            }
            return 0f;
        }

        // PORTED_RVA: 0x4b4f228
        private static void InitRandomEntranceSlots(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController locationController)
        {
            TransportModel transport = locationController.Manager.Player.TransportModels.GetGlobalMapTransport();
            float offset = transport != null ? transport.TransportDescription.ArriveDriverOffset : 0f;
            for (int i = 0; i < 4; i++)
            {
                Vector3 from = Vector3.zero;
                Vector3 to = Vector3.zero;
                int rotation = 0;
                int driveRotation = 0;
                switch (i)
                {
                    case 0:
                        from = new Vector3(-locationController.LocationScaleX * 0.85f, 0f, locationController.LocationScaleZ - offset);
                        to = new Vector3(locationController.LocationScaleX * 0.85f, 0f, locationController.LocationScaleZ - offset);
                        rotation = 180;
                        driveRotation = -100;
                        break;
                    case 1:
                        from = new Vector3(locationController.LocationScaleX - offset, 0f, locationController.LocationScaleZ * 0.85f);
                        to = new Vector3(locationController.LocationScaleX - offset, 0f, -locationController.LocationScaleZ * 0.85f);
                        rotation = 270;
                        driveRotation = -5;
                        break;
                    case 2:
                        from = new Vector3(locationController.LocationScaleX * 0.85f, 0f, -locationController.LocationScaleZ + offset);
                        to = new Vector3(-locationController.LocationScaleX * 0.85f, 0f, -locationController.LocationScaleZ + offset);
                        rotation = 0;
                        driveRotation = 80;
                        break;
                    case 3:
                        from = new Vector3(-locationController.LocationScaleX + offset, 0f, -locationController.LocationScaleZ * 0.85f);
                        to = new Vector3(-locationController.LocationScaleX + offset, 0f, locationController.LocationScaleZ * 0.85f);
                        rotation = 90;
                        driveRotation = 175;
                        break;
                }
                Vector3 pos = Vector3.Lerp(from, to, Random.value);
                if (transport != null && LdoePlayerPrefs.GetInt("drive_transport", 0) > 0)
                {
                    rotation = driveRotation;
                }
                LocationSlot slot = new LocationSlot
                {
                    Position = locationController.TryPutOnTheGround(pos),
                    Position2D = new Vector2(pos.x, pos.z),
                    Rotation = new Vector3(0f, rotation, 0f),
                };
                locationController.RandomEntranceSlots.Add(slot);
            }
        }

        // PORTED_RVA: 0x4b4f578
        private static void InitClearEntranceSlots(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController locationController)
        {
            foreach ((string key, Vector3 place) in locationController.ViewDescription.GetClearSlots(locationController.LocationModel))
            {
                LocationSlot slot = new LocationSlot
                {
                    Id = key,
                    Position = new Vector3(place.x, 0f, place.z),
                    Position2D = new Vector2(place.x, place.z),
                    Radius = place.y,
                };
                locationController.ClearSlots.Add(slot);
            }
        }

        // PORTED_RVA: 0x4b4d5f8
        public void DrawZonesGizmos()
        {
            foreach (LocationSlot slot in _locationController.ClearSlots)
            {
                Gizmos.color = Color.white;
                Gizmos.DrawWireSphere(slot.Position, slot.Radius);
            }
        }
    }
}

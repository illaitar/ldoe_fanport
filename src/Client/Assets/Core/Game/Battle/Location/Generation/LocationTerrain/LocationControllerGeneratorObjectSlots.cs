// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerGeneratorObjectSlots
using System;
using System.Collections.Generic;
using Assets.Core.Game.Battle.Location.Campfires;
using Assets.Core.Game.Battle.Transport;
using Assets.Core.Models.LocationCampfires;
using Assets.Core.Models.LootObjects;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LocationTerrain
{
    public sealed class LocationControllerGeneratorObjectSlots
    {
        private const int CalculateObjectsSlotsIterations = 3;
        private const float EntranceEmptyZoneRadiusSqr = 16f;
        private readonly int _resourcesCount;
        private readonly int _charactersCount;
        private global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerGeneratorObjectSlot> _resourcesSlots = new List<LocationControllerGeneratorObjectSlot>();
        private global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerGeneratorObjectSlot _defaultResourceSlot;
        private global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerGeneratorObjectSlot> _charactersSlots = new List<LocationControllerGeneratorObjectSlot>();
        private global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerGeneratorObjectSlot _defaultCharacterSlot;

        // PORTED_RVA: 0x4b506f0
        public int ObjectsGridResolution { get; }

        // PORTED_RVA: 0x4b4c7a0
        public LocationControllerGeneratorObjectSlots(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController locationController)
        {
            _charactersCount = locationController.LocationModel.Characters.Count;
            _resourcesCount = locationController.LocationModel.ResourceObjects.Count;
            ObjectsGridResolution = PrepareObjectsSlots(locationController);
            GenerateCharactersSlots(locationController);
        }

        // PORTED_RVA: 0x4b506f8
        private int PrepareObjectsSlots(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController locationController)
        {
            int objectsGridResolution = locationController.ViewDescription.ObjectsGridResolution;
            for (int i = 0; i < CalculateObjectsSlotsIterations; i++)
            {
                FillObjectsSlotsList(locationController, objectsGridResolution);
                int charactersSlotsCount = _charactersSlots.Count;
                float resRatio = (float)_resourcesCount / (_resourcesSlots.Count - charactersSlotsCount);
                float charRatio = (float)(_charactersCount + _resourcesCount) / charactersSlotsCount;
                if (resRatio <= charRatio)
                {
                    resRatio = charRatio;
                }
                if (resRatio > 1f)
                {
                    objectsGridResolution <<= 1;
                    continue;
                }
                break;
            }
            return objectsGridResolution;
        }

        // PORTED_RVA: 0x4b50b84
        private void FillObjectsSlotsList(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController locationController, int objectsGridResolution)
        {
            _resourcesSlots = new List<LocationControllerGeneratorObjectSlot>();
            _charactersSlots = new List<LocationControllerGeneratorObjectSlot>();
            _defaultResourceSlot = null;
            _defaultCharacterSlot = null;

            LocationControllerChunk[,] chunks = locationController.Chunks;
            foreach (LocationControllerChunk chunk in chunks)
            {
                if (chunk.IsBorder || locationController.Generator.Zones.EmptyZonesContains(chunk.Position))
                {
                    continue;
                }

                for (int z = 0; z < objectsGridResolution; z++)
                {
                    for (int x = 0; x < objectsGridResolution; x++)
                    {
                        Vector3 localPos = new Vector3(
                            (x - objectsGridResolution / 2f + 0.5f) / objectsGridResolution,
                            0f,
                            (z - objectsGridResolution / 2f + 0.5f) / objectsGridResolution) * locationController.Description.ChunkScale;
                        Vector3 worldPos = chunk.Position + localPos;

                        if (!CheckPositionAvailable(locationController, worldPos) ||
                            EntranceSlotsContains(locationController, worldPos) ||
                            TransportSlotsContains(locationController, worldPos))
                        {
                            continue;
                        }

                        Vector2 noise = LocationControllerGeneratorNoise.GetRiggedBillowValue(
                            worldPos,
                            locationController.LocationModel.NoiseShiftA,
                            locationController.LocationModel.NoiseScaleA,
                            locationController.LocationModel.NoiseShiftB,
                            locationController.LocationModel.NoiseScaleB);

                        LocationControllerGeneratorObjectSlot slot = new LocationControllerGeneratorObjectSlot
                        {
                            Chunk = chunk,
                            Position = localPos,
                            Order = z + x + (chunk.X + chunk.Z - 2) * objectsGridResolution,
                            ValueA = noise.x,
                            ValueB = noise.y
                        };

                        if (_defaultResourceSlot == null)
                        {
                            _defaultResourceSlot = slot;
                        }
                        _resourcesSlots.Add(slot);

                        if (!slot.Chunk.IsFrontier && locationController.Generator.Zones.AvatarsZonesContains(worldPos))
                        {
                            if (_defaultCharacterSlot == null)
                            {
                                _defaultCharacterSlot = slot;
                            }
                            _charactersSlots.Add(slot);
                        }
                    }
                }
            }

            if (_defaultResourceSlot == null)
            {
                _defaultResourceSlot = new LocationControllerGeneratorObjectSlot
                {
                    Chunk = locationController.Chunks[0, 0],
                    Position = Vector3.zero,
                    Order = 0,
                    ValueA = 0f,
                    ValueB = 0f
                };
                _resourcesSlots.Add(_defaultResourceSlot);
            }

            if (_defaultCharacterSlot == null)
            {
                _defaultCharacterSlot = _defaultResourceSlot;
            }
        }

        // PORTED_RVA: 0x4b51250
        private static bool CheckPositionAvailable(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController locationController, global::UnityEngine.Vector3 position)
        {
            foreach (KeyValuePair<LocationCampfire, CampfireController> pair in locationController.ObjectsCollection.LocationCampfires)
            {
                if (pair.Value.ResourceCheckerContainsPoint(position))
                {
                    return false;
                }
            }

            foreach (KeyValuePair<LootObjectModel, LocationChestController> pair in locationController.ObjectsCollection.LocationLoots)
            {
                if (pair.Value.ResourceCheckerContainsPoint(position))
                {
                    return false;
                }
            }

            foreach (LocationDecorController decor in locationController.ObjectsCollection.LocationDecors.Values)
            {
                if (decor.ResourceCheckerContainsPoint(position))
                {
                    return false;
                }
            }

            foreach (KeyValuePair<LocationObjectModel, KeyValuePair<GameObject, ILocationObjectController>> pair in locationController.ObjectsCollection.LyingObjectValuesCollection)
            {
                if (pair.Value.Value.ResourceCheckerContainsPoint(position))
                {
                    return false;
                }
            }

            return true;
        }

        // PORTED_RVA: 0x4b51990
        private static bool EntranceSlotsContains(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController locationController, global::UnityEngine.Vector3 position)
        {
            foreach (LocationSlot slot in locationController.FixedEntranceSlots)
            {
                if ((position - slot.Position).sqrMagnitude <= EntranceEmptyZoneRadiusSqr)
                {
                    return true;
                }
            }

            foreach (LocationSlot slot in locationController.RandomEntranceSlots)
            {
                if ((position - slot.Position).sqrMagnitude <= EntranceEmptyZoneRadiusSqr)
                {
                    return true;
                }
            }

            foreach (LocationSlot slot in locationController.ClearSlots)
            {
                if (Vector3.Distance(position, slot.Position) <= slot.Radius)
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x4b51d00
        private static bool TransportSlotsContains(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController locationController, global::UnityEngine.Vector3 position)
        {
            foreach (KeyValuePair<TransportModel, GeneralTransportController> pair in locationController.ObjectsCollection.LocationTransports)
            {
                if ((position - pair.Value.StaticTransportContainer.RootTransform.position).sqrMagnitude <= EntranceEmptyZoneRadiusSqr)
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x4b51eb8
        public void SetRandomDefaultResourceSlot()
        {
            if (_resourcesSlots.Count != 0)
            {
                _defaultResourceSlot = _resourcesSlots[UnityEngine.Random.Range(0, _resourcesSlots.Count)];
            }
        }

        // PORTED_RVA: 0x4b51f54
        public global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerGeneratorObjectSlot GetRandomResourcesSlot()
        {
            if (_resourcesSlots.Count < 1)
            {
                return _defaultResourceSlot;
            }

            LocationControllerGeneratorObjectSlot slot = _resourcesSlots[0];
            _resourcesSlots.Remove(slot);
            _charactersSlots.Remove(slot);
            return slot;
        }

        // PORTED_RVA: 0x4b52014
        public void SortResourceSlotsBySetZone(bool isSetZoneA)
        {
            Comparison<LocationControllerGeneratorObjectSlot> comparison = isSetZoneA
                ? new Comparison<LocationControllerGeneratorObjectSlot>(LocationControllerStatic.ObjectsSlotsSortZoneA)
                : new Comparison<LocationControllerGeneratorObjectSlot>(LocationControllerStatic.ObjectsSlotsSortZoneB);
            _resourcesSlots.Sort(comparison);
        }

        // PORTED_RVA: 0x4b4deb0
        public void ReleaseTemporaryData()
        {
            _resourcesSlots = new List<LocationControllerGeneratorObjectSlot>(0);
            _charactersSlots = new List<LocationControllerGeneratorObjectSlot>(0);
            _defaultCharacterSlot = null;
        }

        // PORTED_RVA: 0x4b507cc
        private void GenerateCharactersSlots(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController locationController, float characterTranslate = 1f)
        {
            if (_charactersSlots.Count > 0)
            {
                _defaultCharacterSlot = _charactersSlots[UnityEngine.Random.Range(0, _charactersSlots.Count)];
            }

            int count = Math.Min(_charactersCount, _charactersSlots.Count);
            for (int i = 0; i < count; i++)
            {
                LocationControllerGeneratorObjectSlot slot;
                if (_charactersSlots.Count < 1)
                {
                    slot = _defaultCharacterSlot;
                }
                else
                {
                    slot = _charactersSlots[UnityEngine.Random.Range(0, _charactersSlots.Count)];
                    _resourcesSlots.Remove(slot);
                    _charactersSlots.Remove(slot);
                }

                Vector3 worldPos = slot.Chunk.Position + slot.Position +
                    Quaternion.Euler(0f, UnityEngine.Random.Range(0f, 360f), 0f) * Vector3.forward * UnityEngine.Random.value * characterTranslate;
                int rotY = UnityEngine.Random.Range(0, 360);

                locationController.CharactersSlots.Add(new LocationSlot
                {
                    Id = null,
                    Position = locationController.TryPutOnTheGround(worldPos),
                    Position2D = new Vector2(worldPos.x, worldPos.z),
                    Rotation = new Vector3(0f, rotY, 0f),
                    Radius = 0f
                });
            }
        }
    }
}

// PORTED_CLASS: Client.Models.Location.LocationSpawnHelper
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Factory;
using Assets.Core.Game.Battle;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DecorObjects;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DragBoxObjects;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Location;
using Assets.Core.Models.LocationEvent;
using Assets.Core.Models.LootObjects;
using Assets.Core.Models.Property;
using Assets.Core.Models.ResourceObjects;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Tuple;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Client.Models.Location
{
    public sealed class LocationSpawnHelper
    {
        private const float _fallbackGridStep = 1f;
        private const float _gridEpsilon = 0.0001f;
        private readonly LocationModel _location;

        // PORTED_RVA: 0x4c68aa0
        public LocationSpawnHelper(LocationModel location)
        {
            _location = location;
        }

        // PORTED_RVA: 0x4c68ad0
        public IEnumerable<ResourceObjectModel> GetResourceObjects(IEnumerable<KeyValuePair<string, IAmount>> resourceObjects)
        {
            foreach (KeyValuePair<string, IAmount> kvp in resourceObjects)
            {
                int count = (int)kvp.Value.Generate(_location.Context.Player, _location.Arguments);
                ResourceObjectDescription desc = _location.Context.References.ResourceObjects[kvp.Key];
                for (int i = 0; i < count; i++)
                {
                    yield return new ResourceObjectModel(kvp.Key, desc, EmptyRaw.Default);
                }
            }
        }

        // PORTED_RVA: 0x4c68ba0
        public void SpawnLocationObjects(IEnumerable<ValueTuple<string, LocationObjectGenerateDescription, string, string>> locationObjects)
        {
            foreach ((string objectId, LocationObjectGenerateDescription desc, string pointOfInterestId, string scenarioId) in locationObjects)
            {
                int count = (int)desc.Amount.Generate(_location.Context.Player, _location.Arguments);
                for (int i = 0; i < count && i < desc.Places.Count; i++)
                {
                    LocationObjectPlaceDescription place = desc.Places[i];
                    Dictionary<string, object> initNode = new Dictionary<string, object>();
                    if (!string.IsNullOrEmpty(place.LocationBlackboardKey))
                    {
                        initNode.Add("location_blackboard_key", place.LocationBlackboardKey);
                    }
                    if (!string.IsNullOrEmpty(place.Roof))
                    {
                        initNode.Add("roof", place.Roof);
                    }

                    Vector3 adjustedPos = _location.AdjustPositionRelativeToPointOfInterest(place.Place, pointOfInterestId);
                    float adjustedRot = _location.AdjustRotationRelativeToPointOfInterest(place.Place.y, pointOfInterestId);
                    LocationObjectModel model = _location.LocationObjects.CreateItem(null, objectId, initNode);
                    model.GetProperty<Vector3Property>("position").Value = new Vector3(adjustedPos.x, place.Height, adjustedPos.z);
                    model.GetProperty<Vector3Property>("rotation").Value = new Vector3(0f, adjustedRot, 0f);
                    _location.LocationObjects.AddItem(model, string.Empty, initNode);
                    desc.Reward.Award(_location.Context.Player, _location.Arguments);
                }
            }
        }

        // PORTED_RVA: 0x4c69338
        public void SpawnDecorObjects(
            IEnumerable<ValueTuple<string, SimpleObjectGenerateDescription, Nullable<ValueTuple<IAmount, List<Vector4>>>, string, string>> decorObjects,
            Dictionary<string, UltraMinorPointOfInterestModel> ultraMinorPointsOfInterests)
        {
            _location.DecorObjects.Clear();
            foreach ((string decorObjectId, SimpleObjectGenerateDescription desc, (IAmount, List<Vector4>)? overrideData, string scenarioId, string pointOfInterestId) in decorObjects)
            {
                IAmount amount = desc?.Amount ?? overrideData.Value.Item1;
                double amountValue = amount.Generate(_location.Context.Player, _location.Context.Arguments);
                int? placesCount = desc != null ? desc.Places.Count : overrideData.Value.Item2?.Count;
                double count = Math.Min(placesCount ?? amountValue, amountValue);
                for (int i = 0; i < count; i++)
                {
                    Vector4? place;
                    if (desc != null)
                    {
                        LocationObjectPlaceDescription placeDesc = desc.Places[i];
                        place = new Vector4(placeDesc.Place.x, placeDesc.Place.y, placeDesc.Place.z, placeDesc.Height);
                    }
                    else
                    {
                        place = overrideData.Value.Item2 != null ? (Vector4?)overrideData.Value.Item2[i] : null;
                    }
                    SpawnDecorObject(decorObjectId, place, pointOfInterestId, scenarioId);
                }
            }

            foreach (KeyValuePair<string, UltraMinorPointOfInterestModel> kvp in ultraMinorPointsOfInterests)
            {
                SpawnDecorObject(kvp.Value.Description.Id, Vector4.zero, kvp.Key, string.Empty);
            }
        }

        // PORTED_RVA: 0x4c69e04
        public DecorObjectModel AddDecorObject(string decorObjectId, Vector3 position, float rotation, string pointOfInterestId)
        {
            Vector3 adjustedPos = _location.AdjustPositionRelativeToPointOfInterest(position, pointOfInterestId);
            float adjustedRot = _location.AdjustRotationRelativeToPointOfInterest(rotation, pointOfInterestId);
            return _location.DecorObjects.Add(decorObjectId, (adjustedPos, adjustedRot), string.Empty, pointOfInterestId);
        }

        // PORTED_RVA: 0x4c69c54
        private void SpawnDecorObject(string decorObjectId, Nullable<Vector4> place, string pointOfInterestId, string scenarioId)
        {
            (Vector3, float)? data = null;
            if (place.HasValue)
            {
                Vector3 adjustedPos = _location.AdjustPositionRelativeToPointOfInterest(
                    new Vector3(place.Value.x, place.Value.w, place.Value.z),
                    pointOfInterestId);
                float adjustedRot = _location.AdjustRotationRelativeToPointOfInterest(place.Value.y, pointOfInterestId);
                data = (adjustedPos, adjustedRot);
            }
            _location.DecorObjects.Add(decorObjectId, data, scenarioId, pointOfInterestId);
        }

        // PORTED_RVA: 0x4c69f64
        public IEnumerable<ValueTuple<ValueTuple<LootObjectModel, string>, string>> GetLootObjects(
            IEnumerable<KeyValuePair<string, ValueTuple<string, string, bool, LootObjectGenerateDescription, IAmount>>> lootObjects,
            LootObjects allLootObjects)
        {
            foreach (KeyValuePair<string, (string, string, bool, LootObjectGenerateDescription, IAmount)> kvp in lootObjects)
            {
                (string pointOfInterestId, string scenarioId, bool hasPlaces, LootObjectGenerateDescription spawnDescription, IAmount amount) = kvp.Value;
                if (hasPlaces)
                {
                    foreach ((LootObjectModel, string) item in GetLootObjectsWithPlaces(kvp.Key, spawnDescription, pointOfInterestId, scenarioId, allLootObjects))
                    {
                        yield return (item, pointOfInterestId);
                    }
                }
                else
                {
                    foreach ((LootObjectModel, string) item in GetLootObjectsByAmount(kvp.Key, amount, allLootObjects))
                    {
                        yield return (item, null);
                    }
                }
            }
        }

        // PORTED_RVA: 0x4c6a048
        private IEnumerable<ValueTuple<LootObjectModel, string>> GetLootObjectsByAmount(string lootObjectId, IAmount amount, LootObjects allLootObjects)
        {
            int count = (int)amount.Generate(_location.Context.Player, _location.Arguments);
            LootObjectDescription desc = _location.Context.References.LootObjects[lootObjectId];
            for (int i = 0; i < count; i++)
            {
                string uId = allLootObjects.GetNewUniqueIndex();
                LootObjectModel model = new LootObjectModel(uId, _location.Context, desc, EmptyRaw.Default);
                yield return (model, model.UId);
                model.Init(_location);
            }
        }

        // PORTED_RVA: 0x4c6a148
        private IEnumerable<ValueTuple<LootObjectModel, string>> GetLootObjectsWithPlaces(
            string lootObjectId,
            LootObjectGenerateDescription spawnDescription,
            string pointOfInterestId,
            string scenarioId,
            LootObjects allLootObjects)
        {
            int count = (int)spawnDescription.Amount.Generate(_location.Context.Player, _location.Arguments);
            LootObjectDescription desc = _location.Context.References.LootObjects[lootObjectId];
            for (int i = 0; i < count && i < spawnDescription.Places.Count; i++)
            {
                string uId = allLootObjects.GetNewUniqueIndex();
                LootObjectModel model = new LootObjectModel(uId, _location.Context, desc, EmptyRaw.Default);
                yield return (model, model.UId);
                model.Init(_location);
                spawnDescription.Reward.Award(_location.Context.Player, _location.Arguments);
                LocationObjectPlaceDescription place = spawnDescription.Places[i];
                Vector3 adjustedPos = _location.AdjustPositionRelativeToPointOfInterest(place.Place, pointOfInterestId);
                float adjustedRot = _location.AdjustRotationRelativeToPointOfInterest(place.Place.y, pointOfInterestId);
                model.Place(new Vector3(adjustedPos.x, place.Height, adjustedPos.z), new Vector3(0f, adjustedRot, 0f));
                model.GetProperty<Vector3Property>("position").Value = new Vector3(adjustedPos.x, place.Height, adjustedPos.z);
                model.GetProperty<Vector3Property>("rotation").Value = new Vector3(0f, adjustedRot, 0f);
            }
        }

        // PORTED_RVA: 0x4c6a25c
        public IEnumerable<DragBoxObjectModel> GetDragBoxObjects(
            IEnumerable<KeyValuePair<string, ValueTuple<string, bool, SimpleObjectGenerateDescription, IAmount>>> dragBoxObjects)
        {
            foreach (KeyValuePair<string, (string, bool, SimpleObjectGenerateDescription, IAmount)> kvp in dragBoxObjects)
            {
                (string pointOfInterestId, bool hasPlaces, SimpleObjectGenerateDescription spawnDescription, IAmount amount) = kvp.Value;
                if (hasPlaces)
                {
                    foreach (DragBoxObjectModel model in GetDragBoxObjectsWithPlaces(kvp.Key, pointOfInterestId, spawnDescription))
                    {
                        yield return model;
                    }
                }
                else
                {
                    foreach (DragBoxObjectModel model in GetDragBoxObjectsByAmount(kvp.Key, amount))
                    {
                        yield return model;
                    }
                }
            }
        }

        // PORTED_RVA: 0x4c6a32c
        private IEnumerable<DragBoxObjectModel> GetDragBoxObjectsByAmount(string dragBoxObjectId, IAmount amount)
        {
            double count = amount.Generate(_location.Context.Player, _location.Arguments);
            for (int i = 0; i < count; i++)
            {
                yield return CreateDragBox(dragBoxObjectId);
            }
        }

        // PORTED_RVA: 0x4c6a410
        private IEnumerable<DragBoxObjectModel> GetDragBoxObjectsWithPlaces(
            string dragBoxObjectId,
            string pointOfInterestId,
            SimpleObjectGenerateDescription spawnDescription)
        {
            double count = spawnDescription.Amount.Generate(_location.Context.Player, _location.Arguments);
            for (int i = 0; i < count; i++)
            {
                DragBoxObjectModel model = CreateDragBox(dragBoxObjectId);
                if (i < spawnDescription.Places.Count)
                {
                    LocationObjectPlaceDescription place = spawnDescription.Places[i];
                    Vector3 adjustedPos = _location.AdjustPositionRelativeToPointOfInterest(place.Place, pointOfInterestId);
                    float adjustedRot = _location.AdjustRotationRelativeToPointOfInterest(place.Place.y, pointOfInterestId);
                    model.SetPosition(new Vector3(adjustedPos.x, place.Height, adjustedPos.z), new Vector3(0f, adjustedRot, 0f));
                }
                yield return model;
            }
        }

        // PORTED_RVA: 0x4c6a510
        public DragBoxObjectModel CreateDragBox(IInventoryStack stack, Vector3 position, Vector3 rotation)
        {
            DragBoxObjectDescription desc = _location.Context.References.DragBoxes.Get<DragBoxObjectDescription>(stack.Id);
            DragBoxObjectModel model = new DragBoxObjectModel(_location.Context, stack, _location.Context.TsNow, desc);
            model.SetPosition(position, rotation);
            return model;
        }

        // PORTED_RVA: 0x4c6a6ac
        public DragBoxObjectModel CreateDragBox(string key, Vector3 position, Vector3 rotation)
        {
            DragBoxObjectModel model = CreateDragBox(key);
            model.SetPosition(position, rotation);
            return model;
        }

        // PORTED_RVA: 0x4c6a71c
        private DragBoxObjectModel CreateDragBox(string key)
        {
            DragBoxObjectDescription desc = _location.Context.References.DragBoxes.Get<DragBoxObjectDescription>(key);
            return new DragBoxObjectModel(key, _location.Context, _location.Context.TsNow, desc, EmptyRaw.Default);
        }

        // PORTED_RVA: 0x4c6a858
        public void SpawnTransports(IEnumerable<KeyValuePair<string, ValueTuple<LocationTransportDescription, string>>> transports)
        {
            foreach (KeyValuePair<string, (LocationTransportDescription, string)> kvp in transports)
            {
                (LocationTransportDescription desc, string pointOfInterestId) = kvp.Value;
                if (desc.SpawnRequirement.Check(_location.Context.Player, _location.Arguments))
                {
                    TransportDescription transportDesc = _location.Context.References.Transport[desc.Transport];
                    TransportModel transport = new TransportModel(kvp.Key, _location.Context, transportDesc, desc.Data);
                    transport.SetSpawnDescription((desc, pointOfInterestId));
                    _location.LocationTransports.AddItem(transport, string.Empty, desc.Data);
                    desc.SpawnReward.Award(_location.Context.Player, _location.Arguments);
                }
            }
        }

        // PORTED_RVA: 0x4c6ae68
        public void SpawnAvatars(IEnumerable<LocationCharacterDescription> avatars)
        {
            foreach (LocationCharacterDescription desc in avatars)
            {
                int count = (int)desc.Amount.Generate(_location.Context.Player);
                for (int i = 0; i < count; i++)
                {
                    if (string.IsNullOrEmpty(desc.SpawnZoneId))
                    {
                        desc.Generate(_location, Vector3.zero, 0f);
                    }
                }
            }

            foreach (KeyValuePair<string, IList<CustomTuple<Vector3, Vector3>>> kvp in _location.Description.UniqueAvatars)
            {
                foreach (CustomTuple<Vector3, Vector3> tuple in kvp.Value)
                {
                    CharacterModel avatar = _location.Characters.AddAvatar(
                        kvp.Key,
                        tuple.Item1,
                        _location,
                        _location.Context.Player,
                        0f,
                        string.Empty);
                    avatar.SetRotation(tuple.Item2, true);
                    avatar.InitPosition();
                }
            }
        }

        // PORTED_RVA: 0x4c6b858
        public void SpawnAvatarsInZones(
            IEnumerable<LocationCharacterDescription> avatarDescriptions,
            IEnumerable<ValueTuple<string, SpawnZoneDescription, string>> spawnZoneDescriptions,
            int locationSeed)
        {
            System.Random random = new System.Random(locationSeed);
            Dictionary<string, SpawnZone> zones = CalcSpawnZones(spawnZoneDescriptions, random);
            foreach (LocationCharacterDescription desc in avatarDescriptions)
            {
                int count = (int)desc.Amount.Generate(_location.Context.Player);
                for (int i = 0; i < count; i++)
                {
                    if (!string.IsNullOrEmpty(desc.SpawnZoneId) &&
                        zones.TryGetValue(desc.SpawnZoneId, out SpawnZone zone) &&
                        zone.TryGetNextSpawnPoint(out Vector3 point))
                    {
                        desc.Generate(_location, point, RandomRotation(random));
                    }
                }
            }

            foreach (SpawnZone zone in zones.Values)
            {
                zone.Release();
            }
        }

        // PORTED_RVA: 0x4c6be3c
        private Dictionary<string, SpawnZone> CalcSpawnZones(
            IEnumerable<ValueTuple<string, SpawnZoneDescription, string>> spawnZoneDescriptions,
            System.Random random)
        {
            Dictionary<string, SpawnZone> zones = new Dictionary<string, SpawnZone>(_location.Description.SpawnZones.Count);
            List<Vector3> points = new List<Vector3>();
            foreach ((string zoneId, SpawnZoneDescription zoneDesc, string pointOfInterestId) in spawnZoneDescriptions)
            {
                points.Clear();
                Vector3 adjustedCenter = _location.AdjustPositionRelativeToPointOfInterest(zoneDesc.Center, pointOfInterestId);
                points.AddRange(GetPointsOnGridInCircle(adjustedCenter, zoneDesc.Radius, zoneDesc.GridStep));
                zones.Add(zoneId, BuildSpawnZone(_location, points, random, true));
            }
            return zones;
        }

        // PORTED_RVA: 0x4c6c3e8
        public static SpawnZone BuildSpawnZone(LocationModel location, List<Vector3> potentialSpawnPoints, System.Random random, bool filterByNavMesh = true)
        {
            List<Vector3> spawnPoints = SpawnZone.Rent();
            foreach (Vector3 point in potentialSpawnPoints)
            {
                if (!filterByNavMesh || location.CheckPointOnNavMesh(point))
                {
                    spawnPoints.Add(point);
                }
            }
            spawnPoints.Shuffle(random);
            return new SpawnZone(spawnPoints);
        }

        // PORTED_RVA: 0x4c6c314
        public static float RandomRotation(System.Random random)
        {
            return (float)random.NextDouble() * 360f;
        }

        // PORTED_RVA: 0x4c6c344
        public static IEnumerable<Vector3> GetPointsOnGridInCircle(Vector3 center, float radius, float gridStep)
        {
            if (gridStep <= 0f)
            {
                gridStep = _fallbackGridStep;
            }
            float radiusSq = radius * radius;
            for (float x = -radius; x <= radius; x += gridStep)
            {
                for (float z = -radius; z <= radius; z += gridStep)
                {
                    if (x * x + z * z <= radiusSq)
                    {
                        yield return new Vector3(center.x + x, center.y, center.z + z);
                    }
                }
            }
        }

        // PORTED_RVA: 0x4c6c6a0
        public static void AddPointsOnGridInRect(Vector3 center, Vector2 size, float gridStep, List<Vector3> points)
        {
            if (gridStep <= 0f)
            {
                gridStep = _fallbackGridStep;
            }
            if (size.x < 0f || size.y < 0f)
            {
                return;
            }
            int countX = GridCellCount(size.x, gridStep);
            int countZ = GridCellCount(size.y, gridStep);
            for (int ix = 0; ix < countX; ix++)
            {
                float x = center.x - gridStep * (countX - 1) * 0.5f + gridStep * ix;
                for (int iz = 0; iz < countZ; iz++)
                {
                    float z = center.z - gridStep * (countZ - 1) * 0.5f + gridStep * iz;
                    points.Add(new Vector3(x, center.y, z));
                }
            }
        }

        // PORTED_RVA: 0x4c6c834
        private static int GridCellCount(float length, float gridStep)
        {
            int count = (int)(length / gridStep + _gridEpsilon);
            return count < 2 ? 1 : count;
        }

        // PORTED_RVA: 0x4c6c8b8
        public static IEnumerable<string> GetCampfires(IEnumerable<KeyValuePair<string, List<int>>> campfires)
        {
            foreach (KeyValuePair<string, List<int>> kvp in campfires)
            {
                int count = UnityEngine.Random.Range(kvp.Value[0], kvp.Value[1]);
                for (int i = 0; i < count; i++)
                {
                    yield return kvp.Key;
                }
            }
        }

        // PORTED_RVA: 0x4c6c96c
        public void SpawnEvents(IEnumerable<KeyValuePair<string, ILocationEventDescription>> events, IDictionary<string, ILocationEvent> eventsCollection)
        {
            foreach (KeyValuePair<string, ILocationEventDescription> kvp in events)
            {
                ILocationEvent ev = FactoryManager.Factory.Build<ILocationEvent>(
                    kvp.Value.Type,
                    _location.Context.Player,
                    _location,
                    kvp.Value);
                eventsCollection.Add(kvp.Key, ev);
            }
        }
    }
}

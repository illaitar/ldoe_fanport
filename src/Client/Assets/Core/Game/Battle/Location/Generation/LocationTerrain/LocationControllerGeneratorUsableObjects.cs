// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerGeneratorUsableObjects
using System;
using System.Collections.Generic;
using Assets.Core.Any.Addressable;
using Assets.Core.Factory;
using Assets.Core.Game.Battle.Location.Campfires;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers;
using Assets.Core.Game.Battle.Location.MiniMap;
using Assets.Core.Manager;
using Assets.Core.Models.DecorObjects;
using Assets.Core.Models.DecorObjects.Views;
using Assets.Core.Models.DragBoxObjects;
using Assets.Core.Models.DragBoxObjects.Views;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Location;
using Assets.Core.Models.LocationCampfires;
using Assets.Core.Models.LootObjects;
using Assets.Core.Models.LootObjects.Views;
using Assets.Core.Models.Property;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.LocationObject.View;
using UnityEngine;
using UnityEngine.Pool;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace Assets.Core.Game.Battle.Location.Generation.LocationTerrain
{
    public class LocationControllerGeneratorUsableObjects
    {
        private readonly struct DecorPlace
        {
            // PORTED_RVA: 0x4b5d570
            public global::Assets.Core.Models.DecorObjects.Views.LocationDecorObjectView View { get; }

            // PORTED_RVA: 0x4b5d578
            public global::Assets.Core.Models.DecorObjects.DecorObjectModel Model { get; }

            // PORTED_RVA: 0x4b5d580
            public global::UnityEngine.Vector3 Position { get; }

            // PORTED_RVA: 0x4b5d58c
            public global::UnityEngine.Quaternion Rotation { get; }

            // PORTED_RVA: 0x4b5d598
            public global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerChunk Chunk { get; }

            // PORTED_RVA: 0x4b5d360
            public DecorPlace(global::Assets.Core.Models.DecorObjects.Views.LocationDecorObjectView decorView, global::Assets.Core.Models.DecorObjects.DecorObjectModel model, global::UnityEngine.Vector3 position, global::UnityEngine.Quaternion rotation, global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerChunk chunk)
            {
                View = decorView;
                Model = model;
                Position = position;
                Rotation = rotation;
                Chunk = chunk;
            }
        }

        private readonly struct DecorGameObject
        {
            // PORTED_RVA: 0x4b5d5a0
            public global::UnityEngine.GameObject GameObject { get; }

            // PORTED_RVA: 0x4b5d5a8
            public global::UnityEngine.Material Material { get; }

            // PORTED_RVA: 0x4b5d5b0
            public global::Assets.Core.Models.DecorObjects.Views.LocationDecorObjectView View { get; }

            // PORTED_RVA: 0x4b5d5b8
            public global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerChunk Chunk { get; }

            // PORTED_RVA: 0x4b5d0b4
            public DecorGameObject(global::UnityEngine.GameObject gameObject, global::UnityEngine.Material material, global::Assets.Core.Models.DecorObjects.Views.LocationDecorObjectView view, global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerChunk chunk)
            {
                GameObject = gameObject;
                Material = material;
                View = view;
                Chunk = chunk;
            }
        }

        private global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerChunk> _usablePlacesList = new List<LocationControllerChunk>();
        private global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerChunk> _decorPlacesList = new List<LocationControllerChunk>();
        private readonly global::System.Collections.Generic.Dictionary<global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerChunk, int> _usablePlacesIndices = new Dictionary<LocationControllerChunk, int>();
        private readonly global::System.Collections.Generic.Dictionary<global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerChunk, int> _decorPlacesIndices = new Dictionary<LocationControllerChunk, int>();
        private readonly global::System.Collections.Generic.Dictionary<global::Assets.Core.Models.DecorObjects.DecorObjectModel, global::System.ValueTuple<global::UnityEngine.GameObject, global::Assets.Core.Game.Battle.Location.Generation.LocationDecorController>> _decorsByModel = new Dictionary<DecorObjectModel, ValueTuple<GameObject, LocationDecorController>>();
        private readonly global::Assets.Core.Models.Users.LocationObject.BattleContext _context;
        private readonly global::Assets.Core.Manager.IViewContext _viewContext;
        private readonly global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController _locationController;
        private readonly global::Assets.Core.Manager.LoadManager _loadManager;
        private global::Assets.Core.Any.Addressable.BundleLoader _equipLoader;
        private global::System.Collections.Generic.List<string> _equipPrefabBundleIds = new List<string>();

        // PORTED_RVA: 0x4b56e80
        // PORTED_RVA: 0x4b56f30
        public event global::System.Action<global::UnityEngine.GameObject> OnSpawned;

        // PORTED_RVA: 0x4b4c2fc
        public LocationControllerGeneratorUsableObjects(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController locationController)
        {
            _locationController = locationController;
            _loadManager = _locationController.Manager.LoadManager;
            _context = locationController.BattleController.BattleContext;
            _viewContext = locationController.BattleController.Manager.Context.ViewContext;

            GenerateChunkPlaces(locationController);
            GenerateLocationObjects();
            GenerateDecorations(locationController);
            GenerateCampfires(locationController);
            GenerateLootObjects();
            GenerateDragBoxes(locationController);
        }

        // PORTED_RVA: 0x4b56fe0
        private void GenerateChunkPlaces(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController locationController)
        {
            int capacity = locationController.Description.ChunksCountZ * locationController.Description.ChunksCountX;
            _usablePlacesList = new List<LocationControllerChunk>(capacity);
            _decorPlacesList = new List<LocationControllerChunk>(capacity);
            _usablePlacesIndices.Clear();
            _decorPlacesIndices.Clear();

            foreach (LocationControllerChunk chunk in locationController.Chunks)
            {
                if (!chunk.IsBorder && !locationController.Generator.Zones.EmptyZonesContains(chunk.Position) && !ClearSlotsContains(locationController, chunk.Position))
                {
                    if (locationController.Generator.Zones.LootZonesContains(chunk.Position))
                    {
                        AddUsableChunk(chunk);
                    }

                    if (locationController.Generator.Zones.DecorZonesContains(chunk.Position))
                    {
                        AddDecorChunk(chunk);
                    }
                }
            }
        }

        // PORTED_RVA: 0x4b58fd8
        private static global::System.Nullable<global::UnityEngine.Vector4> UsablePlaceInLocation(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController locationController, string viewId, int index, global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.List<global::UnityEngine.Vector4>> places)
        {
            if (!places.TryGetValue(viewId, out List<Vector4> list) || index >= list.Count)
            {
                return null;
            }

            int idx = (locationController.LocationModel.Seed + index) % list.Count;
            return list[idx];
        }

        // PORTED_RVA: 0x4b590e8
        private global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerChunk GetRandomChunk()
        {
            int count = _usablePlacesList.Count;
            if (count < 1)
            {
                return null;
            }

            int index = Random.Range(0, count);
            LocationControllerChunk chunk = _usablePlacesList[index];
            RemoveUsableChunkAt(index);
            RemoveChunkFromDecor(chunk);
            return chunk;
        }

        // PORTED_RVA: 0x4b57eb4
        private void GenerateCampfires(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController locationController)
        {
            if (locationController.LocationModel.LocationCampfires.Count < 1)
            {
                return;
            }

            GameObject prefab = _loadManager.GetLoader(LoaderType.Other).GetLoadedOrGet<GameObject>("prefab_Firepit_Winter");
            foreach (LocationCampfire campfire in locationController.LocationModel.LocationCampfires)
            {
                GenerateCampfire(locationController, campfire, prefab);
            }
        }

        // PORTED_RVA: 0x4b5937c
        private void GenerateCampfire(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController locationController, global::Assets.Core.Models.LocationCampfires.LocationCampfire campfire, global::UnityEngine.GameObject prefab)
        {
            LocationControllerChunk chunk = GetRandomChunk();
            if (chunk == null)
            {
                return;
            }

            GameObject go = Object.Instantiate(prefab, Vector3.zero, Quaternion.Euler(Vector3.zero), locationController.LocationContainer.LocationTransform);
            CampfireController controller = go.GetComponent<CampfireController>();
            controller.Init(locationController.BattleController.BattleContext, locationController.Manager, campfire);

            Vector3 chunkPos = chunk.Position;
            Vector3 bestOffset = Vector3.zero;
            float bestVal = float.MinValue;
            bool hasBest = false;

            for (int z = 0; z < 10; z++)
            {
                for (int x = 0; x < 10; x++)
                {
                    float chunkScale = locationController.Description.ChunkScale;
                    LocationModel locationModel = locationController.LocationModel;
                    Vector3 offset = new Vector3((x - 5 + 0.5f) / 10f, 0f, (z - 5 + 0.5f) / 10f) * chunkScale;
                    Vector2 noise = LocationControllerGeneratorNoise.GetRiggedBillowValue(
                        chunkPos + offset,
                        locationModel.NoiseShiftA,
                        locationModel.NoiseScaleA,
                        locationModel.NoiseShiftB,
                        locationModel.NoiseScaleB);

                    if (!hasBest || noise.y > bestVal)
                    {
                        bestVal = noise.y;
                        bestOffset = offset;
                    }
                    hasBest = true;
                }
            }

            Vector3 finalPos = locationController.TryPutOnTheGround(chunkPos + bestOffset);
            Quaternion finalRot = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
            controller.SetPosition(finalPos);
            controller.SetRotaion(finalRot);
            locationController.ObjectsCollection.LocationCampfires.Add(campfire, controller);
            locationController.ObjectsCollection.AddToMain(campfire, controller);
        }

        // PORTED_RVA: 0x4b581a8
        private void GenerateLootObjects()
        {
            _locationController.LocationModel.LootObjects.Added += LootObjectsOnAdded;
            Dictionary<string, List<LootObjectModel>> byId = new Dictionary<string, List<LootObjectModel>>();
            foreach (LootObjectModel loot in _locationController.LocationModel.LootObjects)
            {
                string lootId = loot.LootDescription.Id;
                if (!byId.TryGetValue(lootId, out List<LootObjectModel> list))
                {
                    list = new List<LootObjectModel>();
                    byId[lootId] = list;
                }
                list.Add(loot);
            }

            foreach (KeyValuePair<string, List<LootObjectModel>> kv in byId)
            {
                GenerateLootObjects(_locationController, kv.Key, kv.Value);
            }
        }

        // PORTED_RVA: 0x4b59a1c
        private void LootObjectsOnAdded(global::Assets.Core.Models.SerializableModels.IndexedCollection<global::Assets.Core.Models.LootObjects.LootObjectModel, global::Assets.Core.Models.LootObjects.LootObjectsContext> collection, global::Assets.Core.Models.LootObjects.LootObjectModel item)
        {
            LootObjectView view = _context.References.LootObjectViews[item.LootDescription.Id];
            SpawnLootModel(item, view, _locationController);
        }

        // PORTED_RVA: 0x4b59830
        private void GenerateLootObjects(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController locationController, string lootId, global::System.Collections.Generic.IReadOnlyList<global::Assets.Core.Models.LootObjects.LootObjectModel> lootModels)
        {
            LootObjectView view = _context.References.LootObjectViews[lootId];
            List<string> prefabs = view.Addressables;
            int unplacedIndex = 0;

            for (int i = 0; i < lootModels.Count; i++)
            {
                LocationControllerChunk chunk = GetRandomChunk();
                if (chunk == null)
                {
                    return;
                }

                LootObjectModel lootModel = lootModels[i];
                if (!lootModel.IsPlaced)
                {
                    PlaceLootObject(locationController, lootModel, view, chunk, unplacedIndex);
                    unplacedIndex++;
                }

                CreateLootController(locationController, lootModel, prefabs, chunk.ChunkTransform);
            }
        }

        // PORTED_RVA: 0x4b59aa4
        private void SpawnLootModel(global::Assets.Core.Models.LootObjects.LootObjectModel lootModel, global::Assets.Core.Models.LootObjects.Views.LootObjectView view, global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController locationController)
        {
            int unplacedCount = 0;
            foreach (LootObjectModel model in locationController.LocationModel.LootObjects[view.Id])
            {
                if (!model.IsPlaced)
                {
                    unplacedCount++;
                }
            }

            LocationControllerChunk chunk = GetRandomChunk();
            if (chunk != null)
            {
                if (!lootModel.IsPlaced)
                {
                    int index = unplacedCount - 1;
                    if (index < 0)
                    {
                        index = 0;
                    }
                    PlaceLootObject(locationController, lootModel, view, chunk, index);
                }

                CreateLootController(locationController, lootModel, view.Addressables, chunk.ChunkTransform);
            }
        }

        // PORTED_RVA: 0x4b59e00
        private static void PlaceLootObject(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController locationController, global::Assets.Core.Models.LootObjects.LootObjectModel lootModel, global::Assets.Core.Models.LootObjects.Views.LootObjectView view, global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerChunk randomChunk, int index)
        {
            Vector4? place = UsablePlaceInLocation(locationController, view.Id, index, locationController.ViewDescription.LootObjectsPlaces);
            Vector3 position;
            float rotationY;
            if (place.HasValue)
            {
                Vector4 v = place.Value;
                position = new Vector3(v.x, v.w, v.z);
                rotationY = v.y;
            }
            else
            {
                Vector3 dir = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f) * Vector3.forward;
                position = randomChunk.Position + dir * Random.value * view.TranslateRandom;
                rotationY = Random.Range(view.RotationRandom.x, view.RotationRandom.y);
            }

            if (!place.HasValue || Mathf.Approximately(0f, place.Value.w))
            {
                position = locationController.TryPutOnTheGround(position);
            }

            lootModel.Place(position, new Vector3(0f, rotationY, 0f));
        }

        // PORTED_RVA: 0x4b5a0b4
        private void CreateLootController(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController locationController, global::Assets.Core.Models.LootObjects.LootObjectModel lootModel, global::System.Collections.Generic.List<string> chestPrefabs, global::UnityEngine.Transform chunkTransform)
        {
            Vector3 position = lootModel.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
            Vector3 rotation = lootModel.GetProperty<IPrimitiveProperty<Vector3>>("rotation").Value;
            Quaternion quat = Quaternion.Euler(rotation);

            BundleLoader loader = _loadManager.GetLoader(LoaderType.Other);
            string prefabId = chestPrefabs[lootModel.PrefabIndex];
            GameObject prefab = loader.GetLoadedOrGet<GameObject>(prefabId);
            GameObject go = Object.Instantiate(prefab, chunkTransform);
            LocationChestController controller = go.GetComponent<LocationChestController>();
            controller.Init(null, lootModel, _context, _viewContext);
            controller.SetPosition(position, quat, Vector3.one);
            lootModel.SetPosition(position);
            controller.InitMiniMapIcon();
            locationController.ObjectsCollection.LocationLoots.Add(lootModel, controller);
            locationController.ObjectsCollection.AddToMain(lootModel, controller);
            OnSpawned?.Invoke(go);
        }

        // PORTED_RVA: 0x4b58740
        private void GenerateDragBoxes(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController locationController)
        {
            Dictionary<string, List<DragBoxObjectModel>> byId = new Dictionary<string, List<DragBoxObjectModel>>();
            foreach (DragBoxObjectModel model in locationController.LocationModel.DragBoxObjects)
            {
                if (!byId.TryGetValue(model.Id, out List<DragBoxObjectModel> list))
                {
                    list = new List<DragBoxObjectModel>();
                    byId[model.Id] = list;
                }
                list.Add(model);
            }

            foreach (KeyValuePair<string, DragBoxObjectView> kv in locationController.Manager.References.DragBoxObjectViews)
            {
                DragBoxObjectView view = kv.Value;
                if (byId.TryGetValue(view.Id, out List<DragBoxObjectModel> models))
                {
                    GenerateDragBox(locationController, view, models);
                }
            }
        }

        // PORTED_RVA: 0x4b5a4b8
        private void GenerateDragBox(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController locationController, global::Assets.Core.Models.DragBoxObjects.Views.DragBoxObjectView view, global::System.Collections.Generic.IReadOnlyList<global::Assets.Core.Models.DragBoxObjects.DragBoxObjectModel> boxObjectModels)
        {
            _equipLoader = _loadManager.GetLoader(LoaderType.Equip);
            _equipPrefabBundleIds.Add(view.PrefabBundle);
            GameObject prefab = _equipLoader.Get<GameObject>(view.PrefabBundle);
            int placeIndex = 0;

            for (int i = 0; i < boxObjectModels.Count; i++)
            {
                DragBoxObjectModel model = boxObjectModels[i];
                DragBoxController controller;
                Vector3 pos;

                if (model.PositionWasSet)
                {
                    GameObject go = Object.Instantiate(prefab, locationController.LocationContainer.LocationTransform);
                    controller = go.GetComponent<DragBoxController>();
                    controller.Init(locationController.Manager, locationController.BattleController, model, true, false);
                    model.RecalculateDurability();

                    LocationDescription desc = locationController.Description;
                    float x = Mathf.Clamp(model.Position.x, desc.MinBorderX - 2f, desc.MaxBorderX + 2f);
                    float z = Mathf.Clamp(model.Position.z, desc.MinBorderZ - 2f, desc.MaxBorderZ + 2f);
                    pos = locationController.TryPutOnTheGround(new Vector3(x, model.Position.y, z));
                }
                else
                {
                    LocationControllerChunk chunk = GetRandomChunk();
                    if (chunk == null)
                    {
                        continue;
                    }

                    Vector4? place = UsablePlaceInLocation(locationController, view.Id, placeIndex, locationController.ViewDescription.LootObjectsPlaces);
                    Quaternion rot;
                    if (place.HasValue)
                    {
                        Vector4 v = place.Value;
                        pos = new Vector3(v.x, 0f, v.z);
                        rot = Quaternion.Euler(0f, v.y, 0f);
                        placeIndex++;
                    }
                    else
                    {
                        rot = Quaternion.Euler(0f, Random.Range(view.RotationRandom.x, view.RotationRandom.y), 0f);
                        LocationDescription desc = locationController.Description;
                        float x = Mathf.Clamp(model.Position.x, desc.MinBorderX - 1f, desc.MaxBorderX + 1f);
                        float z = Mathf.Clamp(model.Position.z, desc.MinBorderZ - 1f, desc.MaxBorderZ + 1f);
                        pos = new Vector3(x, model.Position.y, z);
                    }

                    pos = locationController.TryPutOnTheGround(pos);
                    GameObject go = Object.Instantiate(prefab, chunk.ChunkTransform);
                    controller = go.GetComponent<DragBoxController>();
                    controller.Init(locationController.Manager, locationController.BattleController, model, true, false);
                    model.RecalculateDurability();
                    model.SetPosition(pos, rot.eulerAngles);
                }

                controller.SetPosition(pos, Quaternion.Euler(model.Rotation), Vector3.one);
                locationController.ObjectsCollection.LocationDragBoxes.Add(model, controller);
                locationController.ObjectsCollection.AddToMain(model, controller);
            }
        }

        // PORTED_RVA: 0x4b57250
        private void GenerateLocationObjects()
        {
            _locationController.LocationModel.LocationObjects.Added += LocationObjectsOnAdded;
            _locationController.LocationModel.LocationObjects.Removed += LocationObjectsOnRemoved;

            using (CollectionPool<List<LocationObjectModel>, LocationObjectModel>.Get(out List<LocationObjectModel> models))
            {
                models.AddRange(_locationController.LocationModel.LocationObjects);
                foreach (LocationObjectModel model in models)
                {
                    GenerateLocationObject(model);
                }
            }
        }

        // PORTED_RVA: 0x4b5b274
        private void LocationObjectsOnAdded(global::Assets.Core.Models.SerializableModels.IndexedCollection<global::Assets.Core.Models.Users.LocationObject.LocationObjectModel, global::Assets.Core.Models.Entity.EntityContext> collection, global::Assets.Core.Models.Users.LocationObject.LocationObjectModel item)
        {
            GenerateLocationObject(item);
        }

        // PORTED_RVA: 0x4b5b27c
        private void LocationObjectsOnRemoved(global::Assets.Core.Models.SerializableModels.IndexedCollection<global::Assets.Core.Models.Users.LocationObject.LocationObjectModel, global::Assets.Core.Models.Entity.EntityContext> collection, global::Assets.Core.Models.Users.LocationObject.LocationObjectModel item)
        {
            KeyValuePair<GameObject, ILocationObjectController> pair = _locationController.ObjectsCollection.GetLyingLocationObjectPair(item);
            _locationController.ObjectsCollection.RemoveLyingLocationObject(item);
            pair.Value.Dispose();
            Object.Destroy(pair.Key);
        }

        // PORTED_RVA: 0x4b5ab6c
        private void GenerateLocationObject(global::Assets.Core.Models.Users.LocationObject.LocationObjectModel locationObjectModel)
        {
            GameObject go;
            ILocationObjectController controller;

            if (locationObjectModel.Description.Type == "loot")
            {
                LootObjectModel lootModel = (LootObjectModel)locationObjectModel;
                LootObjectView lootView = _locationController.Manager.References.LootObjectViews[lootModel.LootDescription.Id];
                BundleLoader loader = _loadManager.GetLoader(LoaderType.Other);
                GameObject prefab = loader.GetLoadedOrGet<GameObject>(lootView.Addressables[lootModel.PrefabIndex]);
                go = Object.Instantiate(prefab, _locationController.LocationContainer.LocationTransform);
                LocationChestController chestController = go.GetComponent<LocationChestController>();
                controller = new LootLocationObjectController(chestController, lootModel, _context, _viewContext);
            }
            else
            {
                LyingObjectViewDescription viewDesc = (LyingObjectViewDescription)_locationController.Manager.References.LocationObjectsViews[locationObjectModel.Id];
                BundleLoader loader = _loadManager.GetLoader(LoaderType.Other);
                GameObject prefab = loader.GetLoadedOrGet<GameObject>(viewDesc.Addressable);
                if (prefab == null)
                {
                    AnalyticsManager.TrackClientError("error_id_58_reason_null_prefab_" + viewDesc.Addressable, "");
                }

                go = Object.Instantiate(prefab, _locationController.LocationContainer.LocationTransform);
                ILocationObjectContainer container = go.GetComponent<ILocationObjectContainer>();
                controller = FactoryManager.Factory.Build<ILocationObjectController>(locationObjectModel.Description.Type, container, locationObjectModel, _context, _viewContext);
            }

            controller.Init();
            KeyValuePair<GameObject, ILocationObjectController> pair = new KeyValuePair<GameObject, ILocationObjectController>(go, controller);
            _locationController.ObjectsCollection.AddLyingLocationObject(locationObjectModel, pair);

            int i = 0;
            while (i < _usablePlacesList.Count)
            {
                LocationControllerChunk chunk = _usablePlacesList[i];
                if (IntersectsAnyResourceChecker(controller, chunk))
                {
                    RemoveUsableChunkAt(i);
                    RemoveChunkFromDecor(chunk);
                }
                else
                {
                    i++;
                }
            }
        }

        // PORTED_RVA: 0x4b57598
        private void GenerateDecorations(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController locationController)
        {
            _locationController.LocationModel.DecorObjects.Added += DecorObjectOnAdded;
            _locationController.LocationModel.DecorObjects.Removed += DecorObjectOnRemoved;

            Dictionary<int, List<DecorPlace>> decors = new Dictionary<int, List<DecorPlace>>();
            using (CollectionPool<List<DecorObjectModel>, DecorObjectModel>.Get(out List<DecorObjectModel> places))
            {
                foreach (IReadOnlyList<DecorObjectModel> group in _locationController.LocationModel.DecorObjects)
                {
                    if (group.Count == 0)
                    {
                        continue;
                    }

                    LocationDecorObjectView view = group[0].Description;
                    foreach (DecorObjectModel item in group)
                    {
                        if (item.Data.HasValue)
                        {
                            places.Add(item);
                        }
                    }

                    CreateDecorPlaces(decors, locationController, view, group.Count, places);
                    places.Clear();
                }

                CreateDecor(locationController, decors);
            }
        }

        // PORTED_RVA: 0x4b5c880
        private void DecorObjectOnAdded(global::Assets.Core.Models.DecorObjects.DecorObjectModel decorObjectModel)
        {
            Dictionary<int, List<DecorPlace>> decors = new Dictionary<int, List<DecorPlace>>();
            using (CollectionPool<List<DecorObjectModel>, DecorObjectModel>.Get(out List<DecorObjectModel> places))
            {
                LocationDecorObjectView view = decorObjectModel.Description;
                if (decorObjectModel.Data.HasValue)
                {
                    places.Add(decorObjectModel);
                }

                CreateDecorPlaces(decors, _locationController, view, 1, places);
                CreateDecor(_locationController, decors);
            }
        }

        // PORTED_RVA: 0x4b5caa0
        private void DecorObjectOnRemoved(global::Assets.Core.Models.DecorObjects.DecorObjectModel decorObjectModel)
        {
            if (!_decorsByModel.Remove(decorObjectModel, out (GameObject go, LocationDecorController controller) pair))
            {
                return;
            }

            if (decorObjectModel.Description.UseCombine)
            {
                return;
            }

            _locationController.ObjectsCollection.LocationDecors.Remove(pair.controller.LocationObject);
            _locationController.ObjectsCollection.RemoveFromMain(pair.controller.LocationObject);
            pair.controller.Dispose();
            Object.Destroy(pair.go);
        }

        // PORTED_RVA: 0x4b5bfb8
        private void CreateDecor(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController locationController, global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerGeneratorUsableObjects.DecorPlace>> decors)
        {
            foreach (KeyValuePair<int, List<DecorPlace>> kv in decors)
            {
                Dictionary<int, List<DecorGameObject>> byMaterial = new Dictionary<int, List<DecorGameObject>>();
                foreach (DecorPlace place in kv.Value)
                {
                    GameObject go = CreateDecorObject(locationController, place);
                    Material material = GetDecorMaterial(go);
                    if (material == null)
                    {
                        continue;
                    }

                    int matId = material.GetInstanceID();
                    if (!byMaterial.TryGetValue(matId, out List<DecorGameObject> list))
                    {
                        list = new List<DecorGameObject>();
                        byMaterial[matId] = list;
                    }

                    list.Add(new DecorGameObject(go, material, place.View, place.Chunk));
                }

                foreach (KeyValuePair<int, List<DecorGameObject>> matKv in byMaterial)
                {
                    LocationControllerChunkResource chunkResource = null;
                    foreach (DecorGameObject dgo in matKv.Value)
                    {
                        if (dgo.View.UseCombine)
                        {
                            if (!dgo.Chunk.ChunkDecors.TryGetValue(matKv.Key, out chunkResource))
                            {
                                chunkResource = new LocationControllerChunkResource(dgo.Chunk, dgo.Material.name, "");
                                dgo.Chunk.ChunkDecors[matKv.Key] = chunkResource;
                            }

                            chunkResource.Attach(dgo.GameObject);
                            chunkResource.SetMaterial(dgo.Material);
                        }
                    }

                    if (chunkResource != null)
                    {
                        chunkResource.Combine();
                    }
                }
            }
        }

        // PORTED_RVA: 0x4b5b810
        private void CreateDecorPlaces(global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerGeneratorUsableObjects.DecorPlace>> decors, global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController locationController, global::Assets.Core.Models.DecorObjects.Views.LocationDecorObjectView view, int amount, global::System.Collections.Generic.List<global::Assets.Core.Models.DecorObjects.DecorObjectModel> places)
        {
            for (int i = 0; i < amount; i++)
            {
                Vector3 pos = Vector3.zero;
                Quaternion rot = Quaternion.identity;
                DecorObjectModel model = null;
                bool hasPlace = false;

                if (i < places.Count)
                {
                    model = places[i];
                    Vector4 v = model.DataToPosition();
                    pos = new Vector3(v.x, v.w, v.z);
                    rot = Quaternion.Euler(0f, v.y, 0f);
                    hasPlace = true;
                }
                else if (_decorPlacesList.Count > 0)
                {
                    int idx = locationController.DecorationsRandom.FromRange(0, _decorPlacesList.Count, true);
                    LocationControllerChunk chunk = _decorPlacesList[idx];
                    RemoveDecorChunkAt(idx);
                    RemoveChunkFromUsable(chunk);
                    if (chunk != null)
                    {
                        float dist = locationController.DecorationsRandom.GetValue01() * view.TranslateRandom;
                        Vector3 dir = Quaternion.Euler(0f, locationController.DecorationsRandom.FromRange(0f, 360f, true), 0f) * Vector3.forward;
                        pos = chunk.Position + dir * dist;
                        rot = Quaternion.Euler(0f, locationController.DecorationsRandom.FromRange(view.RotationRandom.x, view.RotationRandom.y, true), 0f);
                        hasPlace = true;
                    }
                }

                if (Mathf.Approximately(0f, pos.y))
                {
                    pos = locationController.TryPutOnTheGround(pos);
                }

                if (hasPlace)
                {
                    LocationControllerChunk chunk = GetChunkByPosition(locationController, pos);
                    DecorPlace decorPlace = new DecorPlace(view, model, pos, rot, chunk);
                    int hash = GetChunkPositionHash(chunk);
                    if (!decors.TryGetValue(hash, out List<DecorPlace> list))
                    {
                        list = new List<DecorPlace>();
                        decors[hash] = list;
                    }
                    list.Add(decorPlace);
                }
            }
        }

        // PORTED_RVA: 0x4b5cc50
        private global::UnityEngine.GameObject CreateDecorObject(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController locationController, global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerGeneratorUsableObjects.DecorPlace place)
        {
            BundleLoader loader = _loadManager.GetLoader(LoaderType.Other);
            GameObject prefab = loader.GetLoadedOrGet<GameObject>(place.View.Addressable);
            GameObject go = Object.Instantiate(prefab, place.Chunk.ChunkTransform);
            LocationDecorController controller = go.GetComponent<LocationDecorController>();
            controller.Init(locationController.Manager, locationController.BattleController, locationController.LocationModel, place.View);
            controller.SetPosition(place.Position, place.Rotation, Vector3.one);

            if (controller.Container.MiniMapIconLive != null)
            {
                MinimapIconController icon = controller.Container.MiniMapIconLive.GetComponent<MinimapIconController>();
                if (icon != null)
                {
                    icon.Init();
                }
            }

            if (controller.Container.MiniMapIconLoot != null)
            {
                MinimapIconController icon = controller.Container.MiniMapIconLoot.GetComponent<MinimapIconController>();
                if (icon != null)
                {
                    icon.Init();
                }
            }

            locationController.ObjectsCollection.LocationDecors[controller.LocationObject] = controller;
            locationController.ObjectsCollection.AddToMain(controller.LocationObject, controller);
            if (place.Model != null)
            {
                _decorsByModel[place.Model] = (go, controller);
            }

            return go;
        }

        // PORTED_RVA: 0x4b5d004
        private static global::UnityEngine.Material GetDecorMaterial(global::UnityEngine.GameObject gameObject)
        {
            Renderer renderer = gameObject.GetComponentInChildren<Renderer>();
            if (renderer == null)
            {
                return null;
            }

            return renderer.sharedMaterial;
        }

        // PORTED_RVA: 0x4b5d2f4
        private static global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerChunk GetChunkByPosition(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController locationController, global::UnityEngine.Vector3 position)
        {
            TryGetChunkIndicesByPosition(locationController, position, out int x, out int z);
            return locationController.Chunks[x, z];
        }

        // PORTED_RVA: 0x4b5d3f0
        private static int GetChunkPositionHash(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerChunk chunk)
        {
            return (chunk.X * 397) ^ chunk.Z;
        }

        // PORTED_RVA: 0x4b5d410
        public static bool TryGetChunkIndicesByPosition(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController locationController, global::UnityEngine.Vector3 position, out int x, out int z)
        {
            int countX = locationController.Description.ChunksCountX;
            int countZ = locationController.Description.ChunksCountZ;
            float chunkScale = locationController.Description.ChunkScale;
            x = Mathf.FloorToInt((position.x + chunkScale * countX * 0.5f) / chunkScale);
            z = Mathf.FloorToInt((position.z + chunkScale * countZ * 0.5f) / chunkScale);
            return x >= 0 && x < countX && z >= 0 && z < countZ;
        }

        // PORTED_RVA: 0x4b58c8c
        private static bool ClearSlotsContains(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController locationController, global::UnityEngine.Vector3 position)
        {
            foreach (LocationSlot slot in locationController.ClearSlots)
            {
                if ((position - slot.Position).sqrMagnitude <= slot.Radius * slot.Radius)
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x4b5b5f8
        private static bool IntersectsAnyResourceChecker(global::Assets.Core.Models.Users.LocationObject.ILocationObjectController locationObjectController, global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerChunk chunk)
        {
            Collider[] checkers = locationObjectController.Container.ObjectResourceCheckers;
            for (int i = 0; i < checkers.Length; i++)
            {
                if (checkers[i].bounds.Intersects(chunk.Bounds))
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x4b58e00
        private void AddUsableChunk(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerChunk chunk)
        {
            _usablePlacesIndices[chunk] = _usablePlacesList.Count;
            _usablePlacesList.Add(chunk);
        }

        // PORTED_RVA: 0x4b58eec
        private void AddDecorChunk(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerChunk chunk)
        {
            _decorPlacesIndices[chunk] = _decorPlacesList.Count;
            _decorPlacesList.Add(chunk);
        }

        // PORTED_RVA: 0x4b5d278
        private void RemoveChunkFromUsable(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerChunk chunk)
        {
            if (_usablePlacesIndices.TryGetValue(chunk, out int index))
            {
                RemoveUsableChunkAt(index);
            }
        }

        // PORTED_RVA: 0x4b59300
        private void RemoveChunkFromDecor(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerChunk chunk)
        {
            if (_decorPlacesIndices.TryGetValue(chunk, out int index))
            {
                RemoveDecorChunkAt(index);
            }
        }

        // PORTED_RVA: 0x4b5919c
        private void RemoveUsableChunkAt(int index)
        {
            LocationControllerChunk removed = _usablePlacesList[index];
            int lastIndex = _usablePlacesList.Count - 1;
            LocationControllerChunk last = _usablePlacesList[lastIndex];
            _usablePlacesList[index] = last;
            _usablePlacesList.RemoveAt(lastIndex);
            _usablePlacesIndices.Remove(removed);
            if (index < _usablePlacesList.Count)
            {
                _usablePlacesIndices[last] = index;
            }
        }

        // PORTED_RVA: 0x4b5d114
        private void RemoveDecorChunkAt(int index)
        {
            LocationControllerChunk removed = _decorPlacesList[index];
            int lastIndex = _decorPlacesList.Count - 1;
            LocationControllerChunk last = _decorPlacesList[lastIndex];
            _decorPlacesList[index] = last;
            _decorPlacesList.RemoveAt(lastIndex);
            _decorPlacesIndices.Remove(removed);
            if (index < _decorPlacesList.Count)
            {
                _decorPlacesIndices[last] = index;
            }
        }

        // PORTED_RVA: 0x4b4d09c
        public void Dispose()
        {
            foreach (string bundleId in _equipPrefabBundleIds)
            {
                _equipLoader?.ReleaseAsset(bundleId);
            }
            _equipPrefabBundleIds.Clear();
            _decorsByModel.Clear();

            if (_locationController != null)
            {
                _locationController.LocationModel.LocationObjects.Added -= LocationObjectsOnAdded;
                _locationController.LocationModel.LocationObjects.Removed -= LocationObjectsOnRemoved;
                _locationController.LocationModel.LootObjects.Added -= LootObjectsOnAdded;
                _locationController.LocationModel.DecorObjects.Added -= DecorObjectOnAdded;
                _locationController.LocationModel.DecorObjects.Removed -= DecorObjectOnRemoved;
            }
        }
    }
}

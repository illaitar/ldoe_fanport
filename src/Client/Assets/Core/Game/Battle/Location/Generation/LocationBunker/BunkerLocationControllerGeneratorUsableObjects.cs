// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LocationBunker.BunkerLocationControllerGeneratorUsableObjects
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Game.Battle.Location.Bunker;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers;
using Assets.Core.Manager;
using Assets.Core.Models.DragBoxObjects;
using Assets.Core.Models.DragBoxObjects.Views;
using Assets.Core.Models.LootObjects;
using Assets.Core.Models.LootObjects.Views;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.LocationObject.View;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LocationBunker
{
    public class BunkerLocationControllerGeneratorUsableObjects
    {
        private readonly global::Assets.Core.Models.Users.LocationObject.BattleContext _context;
        private readonly global::Assets.Core.Manager.IViewContext _viewContext;
        private readonly global::Assets.Core.Game.Battle.Location.Generation.LocationBunker.BunkerLocationController _locationController;
        private readonly global::Assets.Core.Manager.LoadManager _loadManager;
        private global::Assets.Core.Any.Addressable.BundleLoader _equipLoader;
        private global::System.Collections.Generic.List<string> _equipPrefabId = new global::System.Collections.Generic.List<string>();

        // PORTED_RVA: 0x4b689f0
        public BunkerLocationControllerGeneratorUsableObjects(global::Assets.Core.Game.Battle.Location.Generation.LocationBunker.BunkerLocationController bunkerLocationController)
        {
            _locationController = bunkerLocationController;
            _loadManager = _locationController.Manager.LoadManager;
            _context = _locationController.BattleController.BattleContext;
            _viewContext = _locationController.BattleController.Manager.Context.ViewContext;
            BunkerSceneContainer container = ((BunkerBattleController)bunkerLocationController.BattleController).BunkerSceneController.Container;
            foreach (BunkerSceneObjectController pointOfInterest in container.PointsOfInterest)
            {
                pointOfInterest.Controller.gameObject.SetActive(false);
            }
            GenerateChests(bunkerLocationController, container);
            GenerateEntrance(bunkerLocationController, container);
            GeneratePositionDragBoxes(bunkerLocationController, container);
            GenerateDragBoxes(bunkerLocationController);
            GenerateLocationObjects();
        }

        // PORTED_RVA: 0x4b68f8c
        private void GenerateChests(global::Assets.Core.Game.Battle.Location.Generation.LocationBunker.BunkerLocationController bunkerLocationController, global::Assets.Core.Game.Battle.Location.Bunker.BunkerSceneContainer itemContainer)
        {
            Dictionary<string, Queue<LocationChestController>> chestsById = new Dictionary<string, Queue<LocationChestController>>();
            foreach (BunkerSceneObjectController item in itemContainer.Containers)
            {
                if (!chestsById.TryGetValue(item.Id, out Queue<LocationChestController> queue))
                {
                    queue = new Queue<LocationChestController>();
                    chestsById.Add(item.Id, queue);
                }
                LocationChestController chest = item.Controller as LocationChestController;
                if (chest != null)
                {
                    queue.Enqueue(chest);
                }
            }
            foreach (LootObjectModel lootModel in bunkerLocationController.LocationModel.LootObjects)
            {
                if (chestsById.TryGetValue(lootModel.Id, out Queue<LocationChestController> queue) && queue.Count > 0)
                {
                    LocationChestController chest = queue.Dequeue();
                    Vector3 position = chest.Container.Transform.position;
                    Vector3 rotation = chest.Container.Transform.rotation.eulerAngles;
                    lootModel.Place(position, rotation);
                    lootModel.SetPosition(position);
                    chest.Init(null, lootModel, _context, _viewContext);
                    chest.InitMiniMapIcon();
                    bunkerLocationController.ObjectsCollection.LocationLoots.Add(lootModel, chest);
                }
            }
        }

        // PORTED_RVA: 0x4b696ac
        private void GenerateEntrance(global::Assets.Core.Game.Battle.Location.Generation.LocationBunker.BunkerLocationController bunkerLocationController, global::Assets.Core.Game.Battle.Location.Bunker.BunkerSceneContainer itemContainer)
        {
            Dictionary<string, Queue<ControllerBase>> spawnsById = new Dictionary<string, Queue<ControllerBase>>();
            foreach (BunkerSceneObjectController item in itemContainer.Spawns)
            {
                if (!spawnsById.TryGetValue(item.Id, out Queue<ControllerBase> queue))
                {
                    queue = new Queue<ControllerBase>();
                    spawnsById.Add(item.Id, queue);
                }
                queue.Enqueue(item.Controller);
            }
            foreach (ControllerBase controller in spawnsById["player_spawn"])
            {
                BunkerSceneMarkerController marker = (BunkerSceneMarkerController)controller;
                Transform transform = marker.transform;
                Vector3 position = transform.position;
                Vector3 eulerAngles = transform.rotation.eulerAngles;
                LocationSlot slot = new LocationSlot
                {
                    Id = marker.EntrancePointId,
                    Position = new Vector3(position.x, 0f, position.z),
                    Position2D = new Vector2(position.x, position.z),
                    Rotation = eulerAngles
                };
                bunkerLocationController.FixedEntranceSlots.Add(slot);
            }
            if (bunkerLocationController.FixedEntranceSlots.Count > 0)
            {
                bunkerLocationController.PlayerSpawnSlot = bunkerLocationController.FixedEntranceSlots[0];
            }
        }

        // PORTED_RVA: 0x4b69d24
        private void GeneratePositionDragBoxes(global::Assets.Core.Game.Battle.Location.Generation.LocationBunker.BunkerLocationController bunkerLocationController, global::Assets.Core.Game.Battle.Location.Bunker.BunkerSceneContainer itemContainer)
        {
            Dictionary<string, Queue<ControllerBase>> spawnsById = new Dictionary<string, Queue<ControllerBase>>();
            foreach (BunkerSceneObjectController item in itemContainer.Spawns)
            {
                if (!spawnsById.TryGetValue(item.Id, out Queue<ControllerBase> queue))
                {
                    queue = new Queue<ControllerBase>();
                    spawnsById.Add(item.Id, queue);
                }
                queue.Enqueue(item.Controller);
            }
            foreach (DragBoxObjectModel dragBox in bunkerLocationController.LocationModel.DragBoxObjects)
            {
                if (!dragBox.PositionWasSet && spawnsById.TryGetValue(dragBox.Id, out Queue<ControllerBase> queue) && queue.Count > 0)
                {
                    Transform transform = queue.Dequeue().transform;
                    dragBox.SetPosition(transform.position, transform.rotation.eulerAngles);
                }
            }
        }

        // PORTED_RVA: 0x4b6a2e8
        private void GenerateDragBoxes(global::Assets.Core.Game.Battle.Location.Generation.LocationBunker.BunkerLocationController bunkerLocationController)
        {
            foreach (KeyValuePair<string, DragBoxObjectView> pair in bunkerLocationController.Manager.References.DragBoxObjectViews)
            {
                GenerateDragBox(bunkerLocationController, pair.Value);
            }
        }

        // PORTED_RVA: 0x4b6a7a8
        private void GenerateDragBox(global::Assets.Core.Game.Battle.Location.Generation.LocationBunker.BunkerLocationController bunkerLocationController, global::Assets.Core.Models.DragBoxObjects.Views.DragBoxObjectView view)
        {
            DragBoxObjects dragBoxObjects = bunkerLocationController.LocationModel.DragBoxObjects;
            if (!dragBoxObjects.ContainsKey(view.Id))
            {
                return;
            }
            Queue<DragBoxObjectModel> queue = new Queue<DragBoxObjectModel>(dragBoxObjects[view.Id]);
            int count = queue.Count;
            _equipLoader = bunkerLocationController.Manager.LoadManager.GetLoader(LoaderType.Equip);
            _equipPrefabId.Add(view.PrefabBundle);
            GameObject prefab = _equipLoader.Get<GameObject>(view.PrefabBundle);
            for (int i = 0; i < count; i++)
            {
                DragBoxObjectModel dragBoxModel = queue.Dequeue();
                DragBoxController dragBoxController;
                Vector3 position;
                if (dragBoxModel.PositionWasSet)
                {
                    GameObject go = Object.Instantiate(prefab, bunkerLocationController.LocationContainer.LocationTransform);
                    dragBoxController = go.GetComponent<DragBoxController>();
                    position = dragBoxModel.Position;
                    dragBoxController.Init(bunkerLocationController.Manager, bunkerLocationController.BattleController, dragBoxModel, true, false);
                    dragBoxModel.RecalculateDurability();
                }
                else
                {
                    Vector3? place = UsablePlaceInLocation(view.Id, i, bunkerLocationController.ViewDescription.LootObjectsPlaces);
                    float rotY = place.HasValue ? place.Value.y : Random.Range(view.RotationRandom.x, view.RotationRandom.y);
                    Quaternion rotation = Quaternion.Euler(0f, rotY, 0f);
                    GameObject go = Object.Instantiate(prefab);
                    dragBoxController = go.GetComponent<DragBoxController>();
                    dragBoxController.Init(bunkerLocationController.Manager, bunkerLocationController.BattleController, dragBoxModel, true, false);
                    dragBoxModel.RecalculateDurability();
                    position = new Vector3(
                        Mathf.Clamp(dragBoxModel.Position.x, bunkerLocationController.Description.MinBorderX - 1f, bunkerLocationController.Description.MaxBorderX + 1f),
                        dragBoxModel.Position.y,
                        Mathf.Clamp(dragBoxModel.Position.z, bunkerLocationController.Description.MinBorderZ - 1f, bunkerLocationController.Description.MaxBorderZ + 1f));
                    dragBoxModel.SetPosition(position, rotation.eulerAngles);
                }
                dragBoxController.SetPosition(position, Quaternion.Euler(dragBoxModel.Rotation), Vector3.one);
                bunkerLocationController.ObjectsCollection.LocationDragBoxes.Add(dragBoxModel, dragBoxController);
            }
        }

        // PORTED_RVA: 0x4b6adb0
        private global::System.Nullable<global::UnityEngine.Vector3> UsablePlaceInLocation(string viewId, int index, global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.List<global::UnityEngine.Vector4>> places)
        {
            if (places.ContainsKey(viewId) && places[viewId].Count > index)
            {
                return (Vector3)places[viewId][index];
            }
            return null;
        }

        // PORTED_RVA: 0x4b6a444
        private void GenerateLocationObjects()
        {
            foreach (LocationObjectModel locationObjectModel in _locationController.LocationModel.LocationObjects)
            {
                GenerateLocationObject(locationObjectModel);
            }
            _locationController.LocationModel.LocationObjects.Added += LocationObjectsOnAdded;
            _locationController.LocationModel.LocationObjects.Removed += LocationObjectsOnRemoved;
        }

        // PORTED_RVA: 0x4b6b534
        private void LocationObjectsOnAdded(global::Assets.Core.Models.SerializableModels.IndexedCollection<global::Assets.Core.Models.Users.LocationObject.LocationObjectModel, global::Assets.Core.Models.Entity.EntityContext> collection, global::Assets.Core.Models.Users.LocationObject.LocationObjectModel item)
        {
            GenerateLocationObject(item);
        }

        // PORTED_RVA: 0x4b6b53c
        private void LocationObjectsOnRemoved(global::Assets.Core.Models.SerializableModels.IndexedCollection<global::Assets.Core.Models.Users.LocationObject.LocationObjectModel, global::Assets.Core.Models.Entity.EntityContext> collection, global::Assets.Core.Models.Users.LocationObject.LocationObjectModel item)
        {
            KeyValuePair<GameObject, ILocationObjectController> pair = _locationController.ObjectsCollection.GetLyingLocationObjectPair(item);
            _locationController.ObjectsCollection.RemoveLyingLocationObject(item);
            pair.Value.Dispose();
            Object.Destroy(pair.Key);
        }

        // PORTED_RVA: 0x4b6aeb4
        private void GenerateLocationObject(global::Assets.Core.Models.Users.LocationObject.LocationObjectModel locationObjectModel)
        {
            GameObject go;
            ILocationObjectController controller;
            if (locationObjectModel.Description.Type == "loot")
            {
                LootObjectModel lootModel = (LootObjectModel)locationObjectModel;
                LootObjectView lootView = _locationController.Manager.References.LootObjectViews[lootModel.LootDescription.Id];
                GameObject prefab = _loadManager.GetLoader(LoaderType.Other).GetLoadedOrGet<GameObject>(lootView.Addressables[lootModel.PrefabIndex]);
                go = Object.Instantiate(prefab, _locationController.LocationContainer.LocationTransform);
                LocationChestController chestController = go.GetComponent<LocationChestController>();
                controller = new LootLocationObjectController(chestController, lootModel, _context, _viewContext);
            }
            else
            {
                LyingObjectViewDescription viewDescription = (LyingObjectViewDescription)_locationController.Manager.References.LocationObjectsViews[locationObjectModel.Id];
                GameObject prefab = _loadManager.GetLoader(LoaderType.Other).GetLoadedOrGet<GameObject>(viewDescription.Addressable);
                if (prefab == null)
                {
                    AnalyticsManager.TrackClientError("error_id_58_reason_null_prefab_" + viewDescription.Addressable, "");
                }
                go = Object.Instantiate(prefab, _locationController.LocationContainer.LocationTransform);
                ILocationObjectContainer container = go.GetComponent<ILocationObjectContainer>();
                controller = FactoryManager.Factory.Build<ILocationObjectController>(locationObjectModel.Description.Type, container, locationObjectModel, _context, _viewContext);
            }
            controller.Init();
            _locationController.ObjectsCollection.AddLyingLocationObject(locationObjectModel, new KeyValuePair<GameObject, ILocationObjectController>(go, controller));
        }

        // PORTED_RVA: 0x4b68cd4
        public void Dispose()
        {
            foreach (string prefabId in _equipPrefabId)
            {
                _equipLoader?.ReleaseAsset(prefabId);
            }
            _equipPrefabId.Clear();
            _equipLoader = null;
            if (_locationController != null)
            {
                _locationController.LocationModel.LocationObjects.Added -= LocationObjectsOnAdded;
                _locationController.LocationModel.LocationObjects.Removed -= LocationObjectsOnRemoved;
            }
        }
    }
}

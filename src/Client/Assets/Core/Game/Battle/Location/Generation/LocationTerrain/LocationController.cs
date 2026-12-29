// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Any.Addressable;
using Assets.Core.Factory;
using Assets.Core.Game.Battle.CameraSystem;
using Assets.Core.Game.Battle.Location.CoverageSystem;
using Assets.Core.Game.Battle.Location.Sounds;
using Assets.Core.Game.Battle.Location.ThrowableItems;
using Assets.Core.Manager;
using Assets.Core.Manager.GameEvents.Data;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.BuilderCategories.Descriptions;
using Assets.Core.Models.DragBoxObjects;
using Assets.Core.Models.DragBoxObjects.Views;
using Assets.Core.Models.Location;
using Assets.Core.Models.LootObjects;
using Assets.Core.Models.Minigames;
using Assets.Core.Models.Minigames.Views;
using Assets.Core.Models.Randoms;
using Assets.Core.Models.ResourceObjects;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Client.Game.Battle.Location.Roads;
using Common.ReactCore;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Models.Unit;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Assets.Core.Game.Battle.Location.Generation.LocationTerrain
{
    public class LocationController : global::Assets.Core.Game.ControllerBase
    {
        private static readonly int WorldSize;
        private static readonly int WorldSizeHalf;
        private static readonly int LocationSize;
        private static readonly int BorderOffset;
        private static readonly int GreenzoneWidth;
        private static readonly int BorderColor;
        private const string DisableXRayKeyword = "DISABLE_XRAY";
        public global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationContainer LocationContainer;
        private const float EntranceDepthShift = 1f;
        public float LocationScaleX;
        public float LocationScaleZ;
        public readonly global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Location.Generation.LocationSlot> CharactersSlots = new List<LocationSlot>();
        public readonly global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Location.Generation.LocationSlot> FixedEntranceSlots = new List<LocationSlot>();
        public readonly global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Location.Generation.LocationSlot> RandomEntranceSlots = new List<LocationSlot>();
        public readonly global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Location.Generation.LocationSlot> ClearSlots = new List<LocationSlot>();
        public global::System.Nullable<global::Assets.Core.Game.Battle.Location.Generation.LocationSlot> PlayerSpawnSlot;
        public global::System.Collections.Generic.HashSet<global::Assets.Core.Models.ResourceObjects.ResourceObjectModel> ResourcesDamage;
        private readonly global::System.Collections.Generic.Dictionary<global::Assets.Core.Models.Minigames.IMinigame, global::Assets.Core.Models.Minigames.Views.IMinigameView> _minigameViews = new Dictionary<IMinigame, IMinigameView>();
        private global::Assets.Core.Game.Battle.CameraSystem.CameraSystemController _cameraSystemController;
        private global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationWeatherController _locationWeatherController;
        private global::Assets.Core.Models.Arguments.Arguments _args;
        private readonly global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.HidingObjectsController _hidingObjectsController = new HidingObjectsController();
        private global::Common.ReactCore.IController _locationMusicThemeController = BaseEmptyController.Instance;
        private global::Assets.Core.Game.Battle.Location.Sounds.LocationSoundsController _locationSoundsController;
        private bool _isAttached;
        private bool _isDisposed;
        private global::Assets.Core.Any.Addressable.BundleLoader _equipLoader;
        private global::System.Collections.Generic.List<string> _equipPrefabId = new List<string>();

        // PORTED_RVA: 0x4b20d74
        // PORTED_RVA: 0x4b20d7c
        public global::Assets.Core.Manager.GameManager Manager { get; private set; }

        // PORTED_RVA: 0x4b20d84
        // PORTED_RVA: 0x4b20d8c
        public global::Assets.Core.Models.Users.LocationModel LocationModel { get; private set; }

        // PORTED_RVA: 0x4b20d94
        // PORTED_RVA: 0x4b20d9c
        public global::Assets.Core.Game.Battle.BattleController BattleController { get; private set; }

        // PORTED_RVA: 0x4b20da4
        // PORTED_RVA: 0x4b20dac
        public global::Assets.Core.Models.Location.LocationDescription Description { get; private set; }

        // PORTED_RVA: 0x4b20db4
        // PORTED_RVA: 0x4b20dbc
        public global::Assets.Core.Models.Location.LocationViewDescription ViewDescription { get; private set; }

        // PORTED_RVA: 0x4b20dc4
        // PORTED_RVA: 0x4b20dcc
        public global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerChunk[,] Chunks { get; private set; }

        // PORTED_RVA: 0x4b20dd4
        // PORTED_RVA: 0x4b20ddc
        public global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerGenerator Generator { get; private set; }

        // PORTED_RVA: 0x4b20de4
        // PORTED_RVA: 0x4b20dec
        public global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerObjectsCollection ObjectsCollection { get; private set; }

        // PORTED_RVA: 0x4b20df4
        // PORTED_RVA: 0x4b20dfc
        public global::Assets.Core.Game.Battle.Location.ThrowableItems.DestroySfxPool DestroySfxPool { get; private set; }

        // PORTED_RVA: 0x4b20e04
        // PORTED_RVA: 0x4b20e0c
        public global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerStreaming Streaming { get; private set; }

        // PORTED_RVA: 0x4b20e14
        // PORTED_RVA: 0x4b20e1c
        public global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerBlockedSlots BlockedSlots { get; private set; }

        // PORTED_RVA: 0x4b20e24
        // PORTED_RVA: 0x4b20e2c
        public global::Assets.Core.Models.Users.LocationObject.DynamicLoadingObjectsController DynamicLoadingObjectsController { get; private set; }

        // PORTED_RVA: 0x4b20e3c
        // PORTED_RVA: 0x4b20e44
        public global::Client.Game.Battle.Location.Roads.IRoadsController RoadsController { get; private set; }

        // PORTED_RVA: 0x4b20e54
        // PORTED_RVA: 0x4b20e5c
        public global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.PointsOfInterestsController PointsOfInterestsController { get; private set; }

        // PORTED_RVA: 0x4b20e6c
        // PORTED_RVA: 0x4b20e74
        public bool ShowRoadsGizmo { get; set; }

        // PORTED_RVA: 0x4b20e7c
        // PORTED_RVA: 0x4b20e84
        public global::Assets.Core.Models.Randoms.IRandomModel DecorationsRandom { get; private set; }

        // PORTED_RVA: 0x4b20e94
        // PORTED_RVA: 0x4b20e9c
        public global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerActions ActionControllers { get; private set; }

        // PORTED_RVA: 0x4b25378
        static LocationController()
        {
            WorldSize = Shader.PropertyToID("_WorldSize");
            WorldSizeHalf = Shader.PropertyToID("_WorldSizeHalf");
            LocationSize = Shader.PropertyToID("_LocationSize");
            BorderOffset = Shader.PropertyToID("_BorderOffset");
            GreenzoneWidth = Shader.PropertyToID("_LocationChunkSize");
            BorderColor = Shader.PropertyToID("_BorderColor");
        }

        // PORTED_RVA: 0x4b25138
        public LocationController()
        {
        }

        // PORTED_RVA: 0x4b20eac
        // PORTED_RVA: 0x4b254e8
        public async global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Models.Unit.Unit> Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Models.Users.LocationModel locationModel, global::Assets.Core.Game.Battle.CameraSystem.CameraSystemController cameraSystemController)
        {
            if (_isAttached)
            {
                Detach();
            }

            Manager = manager;
            _isAttached = false;
            _isDisposed = false;
            LocationModel = locationModel;
            BattleController = battleController;
            Description = locationModel.Description;
            ViewDescription = Manager.References.LocationsView[Description.Id];
            await LocationModel.RoomsModel.BuildRooms();

            _cameraSystemController = cameraSystemController;
            _locationWeatherController = new LocationWeatherController(manager, locationModel, battleController.CameraSystemController.WeatherSfx, battleController.SunLightController);
            _locationMusicThemeController.Activate();

            if (LocationModel.Description.HidingObjectsSettings.Active)
            {
                _hidingObjectsController.Init(LocationModel, Manager.LoadManager, ViewDescription);
            }

            _args = new Arguments(Manager.Player.Context.Arguments);
            _args.Set("location", LocationModel);

            _locationSoundsController = new LocationSoundsController();
            _locationSoundsController.Init(Manager, LocationModel);

            _locationMusicThemeController.Deactivate();
            _locationMusicThemeController = new LocationMusicThemeController(Manager.EntityContext, _locationSoundsController, ViewDescription);
            _locationMusicThemeController.Activate();

            DecorationsRandom = new SinRandomModel("decor", LocationModel.Seed);
            InitLocationScale();
            SetShadersGlobals(locationModel);
            ApplyXRaySettings();
            CreateChunks();

            ObjectsCollection = new LocationControllerObjectsCollection(LocationContainer.ReflectionController);
            DestroySfxPool = new DestroySfxPool(LocationContainer.LocationTransform);
            Streaming?.Dispose();
            Streaming = new LocationControllerStreaming(this);
            PointsOfInterestsController = new PointsOfInterestsController(this);
            PointsOfInterestsController.Activate();
            InitRoadsController();

            await GenerateLocation();

            BlockedSlots = new LocationControllerBlockedSlots(this);
            ActionControllers?.Deactivate();
            ActionControllers = new LocationControllerActions(this);
            ActionControllers.Activate();

            DynamicLoadingObjectsController = new DynamicLoadingObjectsController(LocationModel, LocationContainer.ReflectionController);
            DynamicLoadingObjectsController.Init();

            InitSunLightSystemData();
            InitReflections(Manager);
            InitLocationSfx();
            InitSnowEffects();
            InitCameras(BattleController.CameraSystemController);
            Streaming.FillImmediate();
            LocationContainer.ReflectionController?.RefreshReflectionObjects();
            Attach();
            Manager.GameEventsManager?.TriggerEvent(new LocationEnteredEventData(Description.Id));
            return Unit.unit;
        }

        // PORTED_RVA: 0x4b20fd8
        public override void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            foreach (string prefabId in _equipPrefabId)
            {
                _equipLoader?.ReleaseAsset(prefabId);
            }
            _equipPrefabId.Clear();

            _isDisposed = true;
            Manager?.GameEventsManager?.TriggerEvent(new LocationLeftEventData(Description?.Id));
            Detach();
            LocationModel?.Minigames?.Clear();

            foreach (IMinigameView view in _minigameViews.Values)
            {
                view.Dispose();
            }
            _minigameViews.Clear();

            _locationMusicThemeController?.Deactivate();
            _locationSoundsController?.Dispose();
            _locationWeatherController?.Deactivate();
            LocationContainer?.ReflectionController?.Dispose();
            ActionControllers?.Deactivate();
            BlockedSlots?.Dispose();
            Generator?.Dispose();
            ObjectsCollection?.Dispose();
            DestroySfxPool?.Dispose();
            Streaming?.Dispose();
            DynamicLoadingObjectsController?.Dispose();

            if (Chunks != null)
            {
                foreach (LocationControllerChunk chunk in Chunks)
                {
                    chunk?.Dispose();
                }
            }

            CharactersSlots.Clear();
            FixedEntranceSlots.Clear();
            RandomEntranceSlots.Clear();
            ClearSlots.Clear();
            ResourcesDamage?.Clear();
            PlayerSpawnSlot = null;
            _hidingObjectsController.Dispose();
            RoadsController?.Deactivate();
            PointsOfInterestsController?.Deactivate();

            DynamicLoadingObjectsController = null;
            ActionControllers = null;
            BlockedSlots = null;
            Generator = null;
            ObjectsCollection = null;
            DestroySfxPool = null;
            Streaming = null;
            RoadsController = null;
            PointsOfInterestsController = null;
            DecorationsRandom = null;
            Chunks = null;
            ResourcesDamage = null;
            _cameraSystemController = null;
            _locationWeatherController = null;
            _args = null;
            _locationMusicThemeController = null;
            _locationSoundsController = null;
            Description = null;
            ViewDescription = null;
            BattleController = null;
            LocationModel = null;
            Manager = null;
            LocationContainer = null;
        }

        // PORTED_RVA: 0x4b21bac
        private void Attach()
        {
            if (_isAttached || LocationModel == null)
            {
                return;
            }

            LocationModel.NewDragBox += LocationModelOnNewDragBox;
            LocationModel.DragBoxObjects.Removed += DragBoxObjectsOnRemoved;
            LocationModel.Minigames.OnAddMinigame += OnAddMinigame;
            LocationModel.Minigames.OnRemoveMinigame += OnRemoveMinigame;
            _isAttached = true;
        }

        // PORTED_RVA: 0x4b218ac
        private void Detach()
        {
            if (!_isAttached || LocationModel == null)
            {
                return;
            }

            LocationModel.DragBoxObjects.Removed -= DragBoxObjectsOnRemoved;
            LocationModel.NewDragBox -= LocationModelOnNewDragBox;
            LocationModel.Minigames.OnAddMinigame -= OnAddMinigame;
            LocationModel.Minigames.OnRemoveMinigame -= OnRemoveMinigame;
            _isAttached = false;
        }

        // PORTED_RVA: 0x4b21d7c
        private void OnRemoveMinigame(global::Assets.Core.Models.Minigames.IMinigame minigame)
        {
            if (_minigameViews.TryGetValue(minigame, out IMinigameView view))
            {
                view.Dispose();
                _minigameViews.Remove(minigame);
            }
        }

        // PORTED_RVA: 0x4b21e8c
        private void OnAddMinigame(global::Assets.Core.Models.Minigames.IMinigame minigame)
        {
            if (_isDisposed)
            {
                return;
            }

            MinigameViewDescription viewDescription = Manager.References.MinigameViews[minigame.Id];
            IMinigameView view = FactoryManager.Factory.Build<IMinigameView>(viewDescription.Type, Manager, BattleController, minigame, viewDescription);
            view.Init();
            _minigameViews.Add(minigame, view);
        }

        // PORTED_RVA: 0x4b221a8
        private void LocationModelOnNewDragBox(global::Assets.Core.Models.DragBoxObjects.DragBoxObjectModel dragBoxObjectModel, bool isCreated)
        {
            if (_isDisposed || ObjectsCollection == null)
            {
                return;
            }

            DragBoxObjectView view = Manager.References.DragBoxObjectViews[dragBoxObjectModel.Id];
            _equipLoader = Manager.LoadManager.GetLoader(LoaderType.Equip);
            _equipPrefabId.Add(view.PrefabBundle);
            GameObject prefab = _equipLoader.Get<GameObject>(view.PrefabBundle);
            GameObject go = Object.Instantiate(prefab, LocationContainer.LocationTransform);
            DragBoxController controller = go.GetComponent<DragBoxController>();
            controller.Init(Manager, BattleController, dragBoxObjectModel, false, isCreated);
            dragBoxObjectModel.RecalculateDurability();
            controller.SetPosition(dragBoxObjectModel.Position, Quaternion.Euler(dragBoxObjectModel.Rotation), Vector3.one);
            ObjectsCollection.LocationDragBoxes.Add(dragBoxObjectModel, controller);
            LocationContainer.ReflectionController?.RegisterReflectionObjects(go);
        }

        // PORTED_RVA: 0x4b224e8
        public void RegroundDragBoxes()
        {
            if (ObjectsCollection == null)
            {
                return;
            }

            foreach (KeyValuePair<DragBoxObjectModel, DragBoxController> kv in ObjectsCollection.LocationDragBoxes)
            {
                if (kv.Value != null)
                {
                    kv.Value.Reground();
                }
            }
        }

        // PORTED_RVA: 0x4b2267c
        private void DragBoxObjectsOnRemoved(global::Assets.Core.Models.SerializableModels.IndexedCollection<global::Assets.Core.Models.DragBoxObjects.DragBoxObjectModel, global::Assets.Core.Models.DragBoxObjects.DragBoxObjectsContext> collection, global::Assets.Core.Models.DragBoxObjects.DragBoxObjectModel item)
        {
            if (ObjectsCollection == null)
            {
                return;
            }

            if (ObjectsCollection.LocationDragBoxes.TryGetValue(item, out DragBoxController controller))
            {
                if (controller != null)
                {
                    LocationContainer.ReflectionController?.UnregisterReflectionObjects(controller.gameObject);
                    controller.Dispose();
                }
                ObjectsCollection.LocationDragBoxes.Remove(item);
            }
        }

        // PORTED_RVA: 0x4b227a4
        protected virtual global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Models.Unit.Unit> GenerateLocation()
        {
            Generator = new LocationControllerGenerator(this);
            return Generator.Generate();
        }

        // PORTED_RVA: 0x4b2281c
        private void InitLocationScale()
        {
            LocationScaleX = (Description.ChunksCountX - 2 * Description.ChunkBorder) * Description.ChunkScale * 0.5f - EntranceDepthShift;
            LocationScaleZ = (Description.ChunksCountZ - 2 * Description.ChunkBorder) * Description.ChunkScale * 0.5f - EntranceDepthShift;
        }

        // PORTED_RVA: 0x4b22864
        private void CreateChunks()
        {
            Chunks = new LocationControllerChunk[Description.ChunksCountX, Description.ChunksCountZ];
            for (int z = 0; z < Description.ChunksCountZ; z++)
            {
                for (int x = 0; x < Description.ChunksCountX; x++)
                {
                    Chunks[x, z] = new LocationControllerChunk(Description, x, z, LocationContainer.LocationTransform, LocationContainer.ReflectionController);
                }
            }
        }

        // PORTED_RVA: 0x4b23290
        private void InitSunLightSystemData()
        {
            int maxChunks = Description.ChunksCountX > Description.ChunksCountZ ? Description.ChunksCountX : Description.ChunksCountZ;
            BattleController.SunLightController.LocationSize = Description.ChunkScale * maxChunks;
            BundleLoader loader = Manager.LoadManager.GetLoader(LoaderType.Other);
            string customAsset = ViewDescription.GetCustomSunLightSystemDataAddressables(Manager.Player, _args);
            BattleController.SunLightController.SunLightSystemData = loader.GetLoadedOrGet<SunLightSystemData>(customAsset);
            string fixedAsset = ViewDescription.GetFixedSunLightSystemDataAddressables(Manager.Player, _args);
            BattleController.SunLightController.Init(Manager, _cameraSystemController.Transform, LocationContainer.LocationObject, BattleController.SunLightController.LocationSize, ViewDescription.NeedAO, fixedAsset);
        }

        // PORTED_RVA: 0x4b233fc
        protected virtual void InitReflections(global::Assets.Core.Manager.GameManager manager)
        {
            if (LocationContainer.ReflectionController == null)
            {
                return;
            }

            LocationContainer.ReflectionController.Init(manager, ViewDescription.HeightFogReflection, LocationContainer.LocationTransform);
        }

        // PORTED_RVA: 0x4b2343c
        private void InitRoadsController()
        {
            RoadsController = ViewDescription.RoadsDescription.CreateRoadsController(Manager, Description, BattleController.CameraSystemController.LocationCamera, transform);
            RoadsController.Activate();
        }

        // PORTED_RVA: 0x4b235bc
        private void ApplyXRaySettings()
        {
            if (ViewDescription.DisableXrayCamera)
            {
                Shader.EnableKeyword(DisableXRayKeyword);
            }
            else
            {
                Shader.DisableKeyword(DisableXRayKeyword);
            }
        }

        // PORTED_RVA: 0x4b23624
        private static void SetShadersGlobals(global::Assets.Core.Models.Users.LocationModel locationModel)
        {
            SetShadersGlobals(new Vector2Int(locationModel.Description.ChunksCountX, locationModel.Description.ChunksCountZ), locationModel.Description.ChunkScale, locationModel.Description.ChunkBorder, locationModel.GetActiveGroundSettings().BorderColor);
        }

        // PORTED_RVA: 0x4b236c0
        public static void SetShadersGlobals(global::UnityEngine.Vector2Int locationSize, float chunkSize, int chunkBorder, global::UnityEngine.Color32 borderColor)
        {
            int maxDim = locationSize.x > locationSize.y ? locationSize.x : locationSize.y;
            float worldSize = maxDim * chunkSize;
            float halfChunk = chunkSize * 0.5f;
            Shader.SetGlobalFloat(WorldSize, worldSize);
            Shader.SetGlobalFloat(WorldSizeHalf, worldSize * 0.5f);
            if (global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.IsEnabled)
            {
                Shader.SetGlobalVector(LocationSize, new Vector4(100000f, 100000f, 0f, 0f));
                Shader.SetGlobalVector(BorderOffset, new Vector4(100000f, 100000f, 0f, 0f));
                Shader.SetGlobalFloat(GreenzoneWidth, 0f);
                Shader.SetGlobalColor(BorderColor, new Color(1f, 1f, 1f, 0f));
            }
            else
            {
                Shader.SetGlobalVector(LocationSize, new Vector4((locationSize.x - 2) * halfChunk, (locationSize.y - 2) * halfChunk, 0f, 0f));
                Shader.SetGlobalVector(BorderOffset, new Vector4(locationSize.x * halfChunk, locationSize.y * halfChunk, 0f, 0f));
                Shader.SetGlobalFloat(GreenzoneWidth, chunkBorder * chunkSize);
                Shader.SetGlobalColor(BorderColor, borderColor);
            }
        }

        // PORTED_RVA: 0x4b23854
        private void InitLocationSfx()
        {
            if (ViewDescription.Snowfall)
            {
                BattleController.CameraSystemController.WeatherSnowSfx.Play();
            }

            _locationWeatherController.Activate();
        }

        // PORTED_RVA: 0x4b238ac
        private void InitCameras(global::Assets.Core.Game.Battle.CameraSystem.CameraSystemController cameraSystemController)
        {
            string cameraMode = ViewDescription.CameraModeId.GetLabel(Manager.Player, Manager.EntityContext.Arguments);
            Manager.Player.Context.ModelView.CameraModelView.SetCameraMode(cameraMode);
        }

        // PORTED_RVA: 0x4b239dc
        private void InitSnowEffects()
        {
            if (string.IsNullOrEmpty(ViewDescription.SnowConfigAddressable))
            {
                return;
            }

            Manager.LoadManager.GetLoader(LoaderType.Other).GetLoadedOrGet<global::Assets.Core.Game.Battle.Location.CoverageSystem.CoverageSystem>(ViewDescription.SnowConfigAddressable).Apply();
        }

        // PORTED_RVA: 0x4b23a80
        public global::UnityEngine.Vector3 TryPutOnTheGround(global::UnityEngine.Vector3 position)
        {
            return LocationGrounding.TryPutOnTheGround(ViewDescription, position);
        }

        // PORTED_RVA: 0x4b23b04
        public global::UnityEngine.Vector3 TryPutOnTheGroundAfterStep(global::UnityEngine.Vector3 position, global::UnityEngine.Vector3 currentPosition, float maxRise)
        {
            return LocationGrounding.TryPutOnTheGroundAfterStep(ViewDescription, position, currentPosition, maxRise);
        }

        // PORTED_RVA: 0x4b23bb8
        public void FlexGrass(global::UnityEngine.Rect flexZone, bool flex, float heightModifier = 0.15f)
        {
            LocationControllerChunk chunk = GetChunk(flexZone.center);
            if (chunk != null && chunk.ChunkTerrain != null)
            {
                chunk.ChunkTerrain.FlexGrass(flexZone, flex, heightModifier);
            }
        }

        // PORTED_RVA: 0x4b240e8
        public void EnableGrass(bool state)
        {
            if (Chunks == null)
            {
                return;
            }

            foreach (LocationControllerChunk chunk in Chunks)
            {
                chunk.ChunkTerrain?.EnableGrass(state);
            }
        }

        // PORTED_RVA: 0x4b23c88
        public global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerChunk GetChunk(global::UnityEngine.Vector2 groundPosition)
        {
            int x = Mathf.RoundToInt(groundPosition.x / Description.ChunkScale + Description.ChunksCountX * 0.5f - 0.5f);
            int z = Mathf.RoundToInt(groundPosition.y / Description.ChunkScale + Description.ChunksCountZ * 0.5f - 0.5f);
            if (x > 0 && x < Chunks.GetLength(0) - 1 && z > 0 && z < Chunks.GetLength(1) - 1)
            {
                return Chunks[x, z];
            }

            return null;
        }

        // PORTED_RVA: 0x4b24268
        public void SetResourcesAndDecorsLocationObjectsVisible(bool defaultState, global::System.Func<string, global::Assets.Core.Models.Builder.BuilderCategories.Descriptions.SelectableType> rules)
        {
            if (Chunks == null)
            {
                return;
            }

            foreach (LocationControllerChunk chunk in Chunks)
            {
                chunk.SetLocationObjectsVisible(defaultState);
            }

            foreach (KeyValuePair<ILocationObject, LocationDecorController> kv in ObjectsCollection.LocationDecors)
            {
                LocationDecorController decor = kv.Value;
                if (!decor.View.UseCombine)
                {
                    decor.Container.GameObject.SetSafeActive(rules(decor.View.Id) == SelectableType.Show);
                }
            }

            foreach (KeyValuePair<ResourceObjectModel, LocationResourceController> kv in ObjectsCollection.LocationResources)
            {
                LocationResourceController resource = kv.Value;
                if (resource.Container.ResourceRenderer.CompareTag("IgnoreMeshCombine"))
                {
                    resource.Container.GameObject.SetSafeActive(rules(resource.ResourceModel.Id) == SelectableType.Show);
                }
            }
        }

        // PORTED_RVA: 0x4b2490c
        public void SetLyingLocationObjectsVisible(global::System.Func<string, global::Assets.Core.Models.Builder.BuilderCategories.Descriptions.SelectableType> rules)
        {
            if (ObjectsCollection == null)
            {
                return;
            }

            foreach (KeyValuePair<LocationObjectModel, KeyValuePair<GameObject, ILocationObjectController>> kv in ObjectsCollection.LyingObjectValuesCollection)
            {
                SelectableType state = rules(kv.Key.Description.Id);
                kv.Value.Value.Container.SetVisible(state == SelectableType.Show);
            }
        }

        // PORTED_RVA: 0x4b24d2c
        public void SetLootLocationObjectsVisible(global::System.Func<string, global::Assets.Core.Models.Builder.BuilderCategories.Descriptions.SelectableType> rules)
        {
            if (ObjectsCollection == null)
            {
                return;
            }

            foreach (KeyValuePair<LootObjectModel, LocationChestController> kv in ObjectsCollection.LocationLoots)
            {
                SelectableType state = rules(kv.Key.Description.Id);
                kv.Value.CachedGo.SetSafeActive(state == SelectableType.Show);
            }
        }

        // PORTED_RVA: 0x4b24f2c
        public void OnDrawGizmos()
        {
            if (ShowRoadsGizmo)
            {
                RoadsController?.DrawGizmos();
            }
        }

        // PORTED_RVA: 0x4b24fe0
        public void OnUpdate()
        {
            float deltaTime = Time.deltaTime;
            _hidingObjectsController.Update();
            RoadsController?.Update(deltaTime);
            PointsOfInterestsController?.Update(deltaTime);
            Streaming?.Update();
        }

        // PORTED_RVA: 0x4b250e8
        public float GetClampedSunPower()
        {
            float sunPower = ViewDescription.OverrideSunPower;
            if (sunPower < 0f)
            {
                sunPower = 1f - Mathf.Abs(Manager.DayNightTimeManager.CurrentTime - 12f) / 12f;
            }
            return sunPower;
        }
    }
}

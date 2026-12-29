using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Any.Addressable;
using Assets.Core.Ecs.Engine;
using Assets.Core.Ecs.System;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Game.Battle.CameraSystem;
using Assets.Core.Game.Battle.Cats;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Game.Battle.Equipment;
using Assets.Core.Game.Battle.Gui.MainUI;
using Assets.Core.Game.Battle.Gui.TaskTip;
using Assets.Core.Game.Battle.Gui.UIHighlightTips;
using Assets.Core.Game.Battle.InputModule;
using Assets.Core.Game.Battle.Location.Generation;
using Assets.Core.Game.Battle.Location.Generation.LocationTerrain;
using Assets.Core.Game.Battle.Location.SunLight;
using Assets.Core.Game.Battle.Target;
using Assets.Core.Game.Dialogs;
using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Game.Dialogs.OverlayDialogs.Raids;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Game.Scenes;
using Assets.Core.Game.Shop;
using Assets.Core.GameCache;
using Assets.Core.Game.Battle.Utils;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Manager;
using Assets.Core.Manager.Audio;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Avatar.View;
using Assets.Core.Models.Builder;
using Assets.Core.Models.Builder.Rooms;
using Assets.Core.Models.CharacterImpacts;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Characters.Views;
using Assets.Core.Models.Dialogs;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.GlobalMapMovementModel;
using Assets.Core.Models.Horde;
using Assets.Core.Models.Horde.View;
using Assets.Core.Models.Location;
using Assets.Core.Models.LocationEvent;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Rfm;
using Assets.Core.Models.Scene;
using Assets.Core.Models.Subscriptions;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Assets.Core.Sync.Controllers;
using Assets.Core.Sync.Controllers.Battle;
using Assets.Core.Sync.Controllers.Furniture;
using Assets.Core.Sync.Controllers.QuickTournament;
using Assets.Core.Sync.Controllers.Skins;
using Assets.Core.Sync.Controllers.Social.Invites;
using Assets.Core.Sync.Controllers.Ui.Chat;
using Assets.Core.Sync.PoolInitializer;
using Client.Models.Common;
using Client.Models.Users.EventModel;
using Framework.Legacy.Core.Either;
using LdoeClient.Models.Friends;
using Models.Unit;
using UnityEngine;
using UnityEngine.Rendering;
using Utils;

namespace Assets.Core.Game.Battle
{
    public class BattleController : SceneControllerBase, IMainSceneController, ISceneController, ILazyDialogDependenciesSceneController
    {
        private const int DeferredShopInitializationFrames = 2;
        private const int DeferredStatsDialogInitializationFrames = 2;

        public AudioListener AudioListener;
        public BattleUiController BattleUiController;
        public TaskTipsViewContainer TaskTipsViewContainer;
        public ObjectsCacheItem ObjectPool;
        public DialogsController DialogsController;
        public LocationController LocationController;
        public CameraSystemController CameraSystemController;
        public TargetController UseTargetController;
        public TargetController EnemyTargetController;
        public SunLightSystem SunLightController;
        public CharacterGenerationController CharacterGenerationController;
        public WeaponGenerationController WeaponGenerationController;
        public BuilderController BuilderController;
        public RoomsController RoomsController;
        public bool FromRevive;

        protected List<LocationObjectController> _locationObjectControllers = new List<LocationObjectController>();
        protected readonly LocationCharactersController _locationCharactersController = new LocationCharactersController();
        protected IEngine _engine;

        private GlobalMapMovement _globalMapMovement;
        private HealerController _healerController;
        private InvitesController _invitesController;
        private DormitoryRentNotificationController _rentNotificationController;
        private LocationBehavioursManager _locationBehavioursManager;
        private LocationViewBehavioursManager _locationViewBehavioursManager;
        private string _hordId;
        private const float AmbientSoundFadeTime = 1f;
        private ISoundUnit _ambientSound;
        private List<string> _currentAmbientSounds;
        private QuickRatingFinishedNotificationController _quickRatingFinishedNotificationController;
        private SyncFindBattleController _syncFindBattleController;
        private IAddressableLoader _loader;
        private GlobalMapLocationDescription _globalMapLocationDescription;
        private OkNotifyDialog _builderTutorialDialog;
        private bool _isDay;
        private EffectSystem _effectSystem;
        private StatsBehaviourSystem _statsBehaviourSystem;
        private UseDurabilitySystem _useDurabilitySystem;
        private DragBoxPenaltySystem _dragBoxPenaltySystem;
        private AiSystem _aiSystem;
        private ConsumableSystem _consumableSystem;
        private LocationEventSystem _locationEventSystem;
        private SystemContainer<CharacterModel> _impactSystems;
        private SystemContainer<CharacterModel> _roadsImpactSystems;
        private SurfaceCharacterImpactSystem _surfaceImpactSystems;
        private LocationActionsSystem _locationActionsSystem;
        private SecondsRateSystem _secondsRateSystem;
        private MinigamesSystem _minigamesSystem;
        private TimeStackSystem _timeStackSystem;
        private StackBehavioursSystem _stackBehavioursSystem;
        private BaitSystem _baitSystem;
        private ObjectsRemoveSystem _objectsRemoveSystem;
        private CommonRateSystem<IUpdated> _questTipsSystem;
        private SystemContainer<IEventModel> _eventModelSystems;
        private SkinObserver _skinObserver;
        private RecipeUnlockObserver _recipeUnlockObserver;
        private SyncObjectsCacheItem _syncPool;
        private SyncQueueNotifyController _syncQueueNotifyController;
        private SyncStallSkinsNotifyController _stallSkinsNotifyController;
        private SyncFurnitureNotificationController _furnitureNotificationController;
        private SyncRoomSkinGroupNotifyController _roomSkinGroupNotifyController;
        private TaskTipsManagerSystem _taskTipsManagerSystem;
        private UIHighlightTipsSystem _uiHighlightTipsSystem;
        private StructureHighlightTipsSystem _structureHighlightTipsSystem;
        private SpawnPrefabHighlightTipsSystem _spawnPrefabHighlightTipsSystem;
        private ManualEnemyTargetingController _manualEnemyTargetingController;
        private SimpleCancellationToken _initWaitingCancellationToken;
        private ChatsController _chatsController;
        private ICatsBattleDecor _catsBattleDecorController;
        private bool _asyncInitCompleted;

        public event Action<string> SideChatClosed;

        public IReadOnlyDictionary<CharacterModel, Character.CharacterController> Characters => _locationCharactersController.Characters;
        public AiSystem AiSystem => _aiSystem;
        public StackBehavioursSystem StackBehavioursSystem => _stackBehavioursSystem;
        public IEngine Engine => _engine;
        public LocationCharactersController LocationCharactersController => _locationCharactersController;
        public PlayerBodyPartsController PlayerBodyPartsController { get; } = new PlayerBodyPartsController();
        public LocationModel Location { get; private set; }
        public CharacterModel Character { get; private set; }
        public BattleContext BattleContext { get; private set; }
        public Dictionary<CharacterModel, BattleContext> BattleContexts { get; private set; }
        public bool IsHome { get; private set; }
        public bool IsSystemsWorking { get; private set; }
        public LocationMinimapComponentsManager LocationMinimapComponentsManager { get; private set; }
        public IUiController UiController => BattleUiController;
        public CharacterGenerationController CharacterGeneration => CharacterGenerationController;
        public WeaponGenerationController WeaponGeneration => WeaponGenerationController;
        public BattleTransportsController BattleTransportsController { get; private set; }
        public LocationModelView LocationModelView { get; private set; }
        public GlobalMapMovement GlobalMapMovement => _globalMapMovement;
        public PlayerAndTransportPositionCalculator PositionsCalculator { get; set; }
        public GameManager Manager => _manager;
        public CharacterModelView CharacterModelView => _locationCharactersController.Characters[Character].ModelView;
        public BattleUiModelView BattleUiModelView => BattleContext.ManagerModelView.BattleUiModelView;
        public RequirementClientChatController ChatController { get; private set; }

        protected override void OnInit(GameManager manager)
        {
            _manager.Context.InputModel.StateMachine.SetState(InputState.Battle);
            StartCoroutine(InitRoutine());
        }

        private IEnumerator InitRoutine()
        {
            BattleUiController.RegisterCanvasScalers(_manager);
            SwitchCamerasOff();
            _initWaitingCancellationToken = new SimpleCancellationToken();
            yield return null;

            CreateDynamicPool();
            yield return OnInit();

            while (!_initWaitingCancellationToken.IsCancelled &&
                   (!_locationEventSystem.Started || LocationController.DynamicLoadingObjectsController.IsWaitingForLoad))
            {
                yield return null;
            }

            TsNowSynchronization.SyncTsNow(_manager);
            _manager.ModelView.ShopModelView.ResetShop();
            PrewarmLocationShaderVariants();
            SwitchCamerasOn();

            CameraPrewarmShaders prewarmShaders = UiController.MainCamera.GetComponent<CameraPrewarmShaders>();
            yield return BattleTransportsController.PrewarmPlayerTransportRuntimeShaders(prewarmShaders);
            yield return prewarmShaders.StartPrewarm(LocationModelView.ViewDescription.ExtraLargeLocation);

            CallInited();
            CallInitCompleted();
            _asyncInitCompleted = true;
            global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.Instance?.OnBattleEntered(this);
        }

        private void PrewarmLocationShaderVariants()
        {
            BundleLoader shaderLoader = _manager.LoadManager.GetLoader(LoaderType.Shaders);
            PrewarmShaderVariantsCollection(shaderLoader, LocationModelView.ViewDescription.ShaderVariantsCollection);
            PrewarmLocationOverrideShaderVariants(shaderLoader, LocationModelView.ViewDescription.OverrideShaderVariants);
        }

        private static void PrewarmShaderVariantsCollection(BundleLoader shaderLoader, string shaderVariantsCollectionAddress)
        {
            if (string.IsNullOrEmpty(shaderVariantsCollectionAddress))
            {
                return;
            }

            var locHandle = global::UnityEngine.AddressableAssets.Addressables.LoadResourceLocationsAsync(shaderVariantsCollectionAddress, typeof(ShaderVariantCollection));
            var locations = locHandle.WaitForCompletion();
            bool exists = locations != null && locations.Count > 0;
            global::UnityEngine.AddressableAssets.Addressables.Release(locHandle);
            if (!exists)
            {
                return;
            }

            ShaderVariantCollection collection = shaderLoader.Get<ShaderVariantCollection>(shaderVariantsCollectionAddress);
            if (collection != null)
            {
                collection.WarmUp();
            }

            shaderLoader.ReleaseAsset(shaderVariantsCollectionAddress, false);
        }

        private static void PrewarmLocationOverrideShaderVariants(BundleLoader shaderLoader, List<LocationShaderVariantOverrideDescription> overrideShaderVariants)
        {
            if (overrideShaderVariants == null || overrideShaderVariants.Count == 0)
            {
                return;
            }

            Dictionary<string, Shader> loadedShaders = new Dictionary<string, Shader>(overrideShaderVariants.Count);
            ShaderVariantCollection collection = new ShaderVariantCollection();
            for (int i = 0; i < overrideShaderVariants.Count; i++)
            {
                LocationShaderVariantOverrideDescription desc = overrideShaderVariants[i];
                if (desc == null || string.IsNullOrEmpty(desc.Shader))
                {
                    continue;
                }

                if (!loadedShaders.TryGetValue(desc.Shader, out Shader shader))
                {
                    shader = shaderLoader.Get<Shader>(desc.Shader);
                    loadedShaders.Add(desc.Shader, shader);
                }

                if (shader == null)
                {
                    continue;
                }

                string[] keywords = desc.Keywords ?? Array.Empty<string>();
                try
                {
                    collection.Add(new ShaderVariantCollection.ShaderVariant(shader, (PassType)desc.PassType, keywords));
                }
                catch (ArgumentException)
                {
                }
            }

            collection.WarmUp();
            foreach (string shaderKey in loadedShaders.Keys)
            {
                shaderLoader.ReleaseAsset(shaderKey, false);
            }

            UnityEngine.Object.Destroy(collection);
        }

        public List<SkinnedMeshRenderer> GetEquipRenderers()
        {
            List<SkinnedMeshRenderer> list = new List<SkinnedMeshRenderer>();
            list.Add(_locationCharactersController.Characters[Character].CharacterContainer.MeshRenderer);
            return list;
        }

        public override IEither<Unit, ISceneController> GetChildSceneController(string id)
        {
            IEither<Unit, ISceneController> result = base.GetChildSceneController(id);
            if (result.IsRight)
            {
                EnsureChildSceneInitialized(id);
            }

            return result;
        }

        public void EnsureDialogDependencies(string dialogId)
        {
            DialogDescription dialogDescription = _manager.References.GetDialogDescription(dialogId);
            if (dialogDescription.IsForSubScene)
            {
                _childScenes[dialogDescription.SubScene].Init(_manager);
            }

            ShopSceneController shopScene = (ShopSceneController)_childScenes["shop"];
            if (shopScene.ContainsDialog(dialogId))
            {
                if (shopScene.EnsureInitialized(_manager))
                {
                    _manager.ModelView.ShopModelView.ResetShop();
                }

                return;
            }

            InventorySceneController inventoryScene = (InventorySceneController)_childScenes["inventory"];
            if (inventoryScene.ContainsDialog(dialogId))
            {
                inventoryScene.Init(_manager);
            }
        }

        public void SetEnableFog(bool enable)
        {
            SunLightController.SetFogEnabled(enable);
        }

        private void EnsureChildSceneInitialized(string id)
        {
            if (id == "shop")
            {
                ShopSceneController shopScene = (ShopSceneController)_childScenes[id];
                if (shopScene.EnsureInitialized(_manager))
                {
                    _manager.ModelView.ShopModelView.ResetShop();
                }
            }
            else if (id == "inventory")
            {
                _childScenes[id].Init(_manager);
            }
        }

        public void CancelInitWaiting()
        {
            _initWaitingCancellationToken.Cancel();
        }

        private void CreateDynamicPool()
        {
            // DISABLED_SCOPE: SyncSinglePoolInitializer excluded
            _syncPool = new SyncObjectsCacheItem(ObjectPool.CachedTransform, _manager.ViewDescriptions.PoolViewDescriptions, _sceneName);
        }

        protected virtual IEnumerator OnInit()
        {
            (Location, _globalMapLocationDescription) = GetLocation();
            if (Location.GenerationState == LocationGenerationState.Created)
            {
                Location.GenerationState = LocationGenerationState.GenerationInProcess;
            }

            Location.UpdateActiveGroundSettings();
            try
            {
                yield return LoadAssets(Location);
                yield return InitControllers();
            }
            finally
            {
                ReleaseLocationPreloader();
            }

            Location.GenerationState = LocationGenerationState.GenerationCompleted;
        }

        private IEnumerator LoadAssets(LocationModel location)
        {
            _loader = new LocationAddressablePreLoader(_manager.LoadManager.GetLoader(LoaderType.Other));
            IEnumerable<string> addressables = LocationAddressableLoaderFiller.GetLocationAddressables(_manager, location)
                .Where(address => !string.IsNullOrEmpty(address));
            _loader.AddRange(addressables);
            yield return _loader.LoadAsync();
        }

        private IEnumerator InitControllers()
        {
            Player player = _manager.Player;
            double imitationRaidNextTs = player.Resources.Get<IResource>("imitation_raid_next_ts").GetAmount();
            double imitationRaidEndTs = player.Resources.Get<IResource>("imitation_raid_end_ts").GetAmount();

            _engine = _manager.Engine;
            CharacterGenerationController.Init(_manager, false);
            WeaponGenerationController.Init(_manager);

            Character = player.Character;
            _globalMapMovement = player.GlobalMapMovement;
            _globalMapMovement.ReturnedHome += OnReturnedHome;

            if (Character.Stats["health"].GetAmount() <= 0.0 && player.IsNeedRevive)
            {
                player.ReviveCharacter();
                Character = player.Character;
                FromRevive = true;
            }

            ObjectPool.FillScreenPool();
            _manager.CacheManager.Add(CacheType.Object, ObjectPool);
            _syncPool.FillScreenPool();
            _manager.CacheManager.Add(CacheType.SyncObject, _syncPool);

            player.PlayerBuilderModel.Attacked += PlayerBuilderModelOnAttacked;
            GlobalMapMovement globalMapMovement = player.GlobalMapMovement;

            BattleContext = new BattleContext(
                _manager.Player,
                _manager.SyncContext,
                Location,
                _manager.References,
                _manager.AnalyticsManager,
                _manager.TsNow,
                _manager.ModelView,
                _engine,
                _manager.SyncGameManager.UserNow,
                _manager.LocationsManager);

            _manager.LocationsManager.EnterLocation(Location, _globalMapLocationDescription);
            bool owOutpostBuildable = global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.IsEnabled
                && global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.Instance.ActiveBlueprintAllowsOutpost();
            IsHome = _globalMapLocationDescription.Id == globalMapMovement.HomeLocationId || owOutpostBuildable;
            BattleUiModelView.LocationSelection.Item = IsHome ? LocationState.HomeLocationState : LocationState.AnyLocationState;

            BattleContexts = new Dictionary<CharacterModel, BattleContext>
            {
                { Character, BattleContext }
            };

            LocationModelView = new LocationModelView(Location);
            _locationBehavioursManager = new LocationBehavioursManager(this);
            _locationBehavioursManager.CreateBehaviours();

            HysteresisZoneLocationObjectController hysteresisController = new HysteresisZoneLocationObjectController(
                Location.HysteresisZoneLocationObject,
                BattleContext,
                LocationController.Generator);
            hysteresisController.Init();
            _locationObjectControllers.Add(hysteresisController);

            LocationDescription locationDescription = Location.Description;
            LocationViewDescription viewDescription = _manager.References.LocationsView[locationDescription.Id];
            CreateSystems(player);

            Location.ControlActions.OnChanged += OnLocationsActionsChanged;
            Character.ResetConsumableRunningState();
            LocationMinimapComponentsManager = new LocationMinimapComponentsManager();

            yield return LocationController.Init(_manager, this, Location, CameraSystemController).WaitByRoutine();

            _manager.SoundManager.SetListener(AudioListener);
            yield return BuilderController.Init(_manager, this, Location, LocationController);

            LocationController.RegroundDragBoxes();
            if (RoomsController != null)
            {
                RoomsController.Init(this, Location.RoomsModel);
            }

            PositionsCalculator = new PlayerAndTransportPositionCalculator(player, Location, viewDescription, LocationController, _manager);
            _manager.Player.Transport.ResetDrivers();
            BattleTransportsController = new BattleTransportsController(
                _manager,
                this,
                LocationController.ObjectsCollection.LocationTransports,
                LocationController);

            PlayerAndTransportPositionCalculator.Data positionsData = PositionsCalculator.CalculatePositions();
            Vector3 playerPosition = positionsData.PlayerPosition;
            Vector3 playerRotation = positionsData.PlayerRotation;
            if (global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.IsEnabled
                && global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.Instance.TryConsumePendingSpawn(out Vector3 owSpawnPos, out Vector3 owSpawnRot))
            {
                playerPosition = owSpawnPos;
                playerRotation = owSpawnRot;
            }

            if (!Character.DragBox.IsEmpty())
            {
                if (globalMapMovement.PrevLevel != globalMapMovement.CurrentLevel)
                {
                    Vector3 dropPos = playerPosition + Quaternion.Euler(playerRotation) * Vector3.forward * 0.6f;
                    Character.DragBoxDrop(_manager.Player, Location, dropPos, playerRotation);
                }
                else
                {
                    Character.DragBoxDrop(_manager.Player, Location, Character.Position, Character.Rotation);
                }
            }

            Character.SetPosition(playerPosition, true, false, true);
            Character.SetRotation(playerRotation, true);
            Character.InitPosition();
            Character.UpdateSurface(LocationController.RoadsController);
            LocationController.PointsOfInterestsController.AllowHandling();

            yield return _locationCharactersController.Init(this).WaitByRoutine();

            _healerController = new HealerController(_manager);
            CameraSystemController.Init(
                _manager,
                _locationCharactersController.Characters[Character].CharacterContainer.Transfrom,
                false);
            BattleUiController.Init(_manager, this);

            _manualEnemyTargetingController = new ManualEnemyTargetingController();
            _manualEnemyTargetingController.Init(this);
            CreateHighlightSystem();

            GameSceneAdditionalModel currentScene = (GameSceneAdditionalModel)_manager.GameSceneManager.CurrentScene;
            _manager.ModelView.DialogsModel.SetDialogs(DialogsController);
            yield return DialogsController.Init(_manager, this, currentScene.AdditiveView.PreloadDialogsId).WaitByRoutine();

            if (Platform.CurrentLdoePlatform == LdoePlatform.Pc)
            {
                DialogsController.AddExternalDialogs(new List<DialogController>
                {
                    BattleUiController.Container.PcPauseMenuController.PauseMenuDialog
                });
            }

            yield return DialogsController.Warmup().WaitByRoutine();

            StartCoroutine(LoadShopSceneDeferred());
            StartCoroutine(LoadStatsDialogDeferred());

            yield return SpawnLocationCharacters();

            SpawnStashedCorpses();
            _manager.ProducerService.OnLocationEntered(Location);
            player.RegularReward();

            BattleUiModelView.UiSelection.Item = UiState.Main;
            BattleUiController.EnableUi(true);

            _currentAmbientSounds = viewDescription.AmbientSounds;
            UpdateAmbientSound();

            if (viewDescription.HasCustomTime)
            {
                _manager.DayNightTimeManager.SetCurrentTime((float)viewDescription.CustomTime.Generate(Location, Location.Context.Arguments));
                _manager.DayNightTimeManager.EnableTimer(false);
            }

            _manager.DayNightTimeManager.OnChangeDay += OnChangeDay;
            OnChangeDay(_manager.DayNightTimeManager.CurrentState != DayNightState.Night);

            OverlayDialogsController overlayDialogs = _manager.ModelView.DialogsModel.OverlayDialogs;
            if (!string.IsNullOrEmpty(_hordId))
            {
                ShowHordeAttackDialog(overlayDialogs, _hordId);
                _hordId = null;
            }

            if (FromRevive)
            {
                ShowReviveDialogs(overlayDialogs);
            }

            _globalMapMovement.SetCurrentLevelAsPrev();

            SelfRaidRewardResult raidResult = Location.PopRaidResult();
            if (raidResult != null)
            {
                if (_manager.Player.Resources.Get<IResource>("raid_pvp_resource").GetAmount() > 0.0)
                {
                    _manager.AnalyticsManager.SendPvpRaid(raidResult.OverallCost);
                }

                YouWereRaidedDialog dialog = overlayDialogs.Get<YouWereRaidedDialog>("you_were_raided");
                dialog.Setup(raidResult, imitationRaidNextTs, imitationRaidEndTs);
                dialog.Show();
            }

            UiController.SunLightSystem.SetUiLight(false);

            SyncGameManager syncGameManager = _manager.SyncGameManager;
            if (syncGameManager.IsInited)
            {
                _invitesController = new InvitesController(_manager);
                _invitesController.Activate();

                _rentNotificationController = new DormitoryRentNotificationController(
                    syncGameManager.Models.DormitoryNotificationModel,
                    _manager.Player.SideNotifications);
                _rentNotificationController.Activate();

                _quickRatingFinishedNotificationController = new QuickRatingFinishedNotificationController(
                    syncGameManager.Models.QuickRatingModel,
                    _manager.ModalDialogsManager.SystemNotificationDialog);
                _quickRatingFinishedNotificationController.Activate();

                _syncFindBattleController = new SyncFindBattleController(
                    syncGameManager.Models.FindBattleModel,
                    syncGameManager.Senders.FindBattleSender,
                    syncGameManager.Senders.FindMetroBattleSender,
                    syncGameManager.Senders.FindApartmentBattleSender,
                    syncGameManager.Senders.FindBuilderShopBattleSender,
                    syncGameManager.Senders.PvpBattleSender);
                _syncFindBattleController.Activate();

                syncGameManager.Models.ChatsModel.MarkReaded(syncGameManager.Models.ChatsModel.GetLocalChat());
                syncGameManager.Models.ChatsModel.SetCurrentLocalChat(null);

                string defaultChatTab = _manager.Player.BoolFlags["sync_has_visited"].IsActive ? "clan" : "private";
                _chatsController = new ChatsController(
                    _manager,
                    _manager.ViewDescriptions.ChatColorsViewDescription,
                    BattleUiController.Container.SideChatView,
                    BattleUiController.Container.MiniChatView,
                    defaultChatTab,
                    null,
                    this);
                ChatController = new RequirementClientChatController(_manager.EntityContext, Location, _chatsController);
                ChatController.Activate();
                _chatsController.SideChatClosed += OnSideChatClosed;
            }

            ActivateLoadResolver();
            PlayerBodyPartsController.Init(_manager, CharacterGenerationController, CharacterModelView, GetEquipRenderers());

            _locationViewBehavioursManager = new LocationViewBehavioursManager(this);
            _locationViewBehavioursManager.Init();

            _skinObserver = new SkinObserver(_manager);
            _skinObserver.Activate();

            _recipeUnlockObserver = new RecipeUnlockObserver(_manager);
            _recipeUnlockObserver.Activate();

            // DISABLED_SCOPE: Sync skin/furniture/room notification controllers, RFM, Subscriptions, Coop skipped in offline mode
            _manager.AnalyticsManager.EnterLocation(locationDescription.Id);
            _manager.SyncGameManager.MusicPreserver.Clear();

            _catsBattleDecorController = viewDescription.BuildCatsBattleDecorController(_manager, this);
            _catsBattleDecorController.Activate();

            StartSystems(viewDescription);
            BattleTransportsController.Init(positionsData);

            yield return null;
            yield return _locationCharactersController.AllCharactersSpawnedTask.WaitByRoutine();

            _manager.Player.DogsModel.TrySpawnPlayerDogs(Location);
            _manager.Player.RobodogModel.OnEnterLocation(Location);
            _manager.Player.Companions.Spawner.OnEnterLocation(Location);
            _manager.Player.DailyLogin.TryToAutoOpenDialog();
        }

        private void OnSubscriptionLastChanceUpdated(List<string> lastChanceUpdatedIdList)
        {
            SubscriptionsHelper.OpenLastChanceDialog(_manager, lastChanceUpdatedIdList);
        }

        private IEnumerator LoadShopSceneDeferred()
        {
            for (int i = 0; i < DeferredShopInitializationFrames; i++)
            {
                yield return null;
            }

            ShopSceneController shopScene = (ShopSceneController)_childScenes["shop"];
            if (shopScene.EnsureInitialized(_manager))
            {
                _manager.ModelView.ShopModelView.ResetShop();
            }
        }

        private IEnumerator LoadStatsDialogDeferred()
        {
            for (int i = 0; i < DeferredStatsDialogInitializationFrames; i++)
            {
                yield return null;
            }

            InventorySceneController inventoryScene = (InventorySceneController)_childScenes["inventory"];
            inventoryScene.Init(_manager);
            inventoryScene.EnsureStatsDialogInitialized();
        }

        private void StartSystems(LocationViewDescription locationViewDescription)
        {
            if (locationViewDescription.IsUserConsumer)
            {
                _consumableSystem.Add(Character);
            }

            _impactSystems.Add(Character);
            _roadsImpactSystems.Add(Character);
            _surfaceImpactSystems.Add(Character);
            _effectSystem.Add(Character);
            _effectSystem.Add(_manager.Player);
            _statsBehaviourSystem.Add(Character);
            _useDurabilitySystem.Add(Character);
            _timeStackSystem.Add(Character.Equip);
            _timeStackSystem.Add(Character.Inventories);
            _stackBehavioursSystem.Add(Character);
            _dragBoxPenaltySystem.Add(Location);

            InitLocationEventSystem(Location);

            _secondsRateSystem.Add(_manager.ModelView.SecondsRate);
            Location.Actions.Start();
            Location.ControlActions.Start();
            _locationActionsSystem.Add(Location);
            _minigamesSystem.Add(Location);

            _engine.Unpause();
            _engine.Update(1.1f);
            IsSystemsWorking = true;
        }

        private void CreateSystems(Player player)
        {
            _effectSystem = new EffectSystem();
            _statsBehaviourSystem = new StatsBehaviourSystem();
            _useDurabilitySystem = new UseDurabilitySystem(new HashSet<string> { "weapon" });
            _aiSystem = new AiSystem(player, Location, BattleContexts);
            _consumableSystem = new ConsumableSystem(4);
            _locationEventSystem = new LocationEventSystem();
            _locationActionsSystem = new LocationActionsSystem();
            _dragBoxPenaltySystem = new DragBoxPenaltySystem();
            _minigamesSystem = new MinigamesSystem();
            _timeStackSystem = new TimeStackSystem(_manager.TsNow);
            _stackBehavioursSystem = new StackBehavioursSystem(_manager.EntityContext);
            _stackBehavioursSystem.Init();
            _baitSystem = new BaitSystem(BattleContext);
            _objectsRemoveSystem = new ObjectsRemoveSystem(Location);
            _taskTipsManagerSystem = new TaskTipsManagerSystem(_manager, this);
            _secondsRateSystem = new SecondsRateSystem(_manager.TsNow);
            _questTipsSystem = new CommonRateSystem<IUpdated>("quest_tips", 10f);
            _questTipsSystem.Add(_manager.ModelView.TaskTipsModelView);

            _impactSystems = Location.Description.BuildImpactSystems(player.References);
            _surfaceImpactSystems = new SurfaceCharacterImpactSystem();
            _roadsImpactSystems = Location.Description.BuildRoadsImpactSystems(LocationController, player.References);
            _eventModelSystems = player.EventModelSystemProvider.GetEventModelSystem();

            _engine.Add(_effectSystem);
            _engine.Add(_statsBehaviourSystem);
            _engine.Add(_useDurabilitySystem);
            _engine.Add(_locationEventSystem);
            _engine.Add(_aiSystem);
            _engine.Add(_consumableSystem);
            _engine.Add(_dragBoxPenaltySystem);
            _engine.Add(_impactSystems);
            _engine.Add(_surfaceImpactSystems);
            _engine.Add(_roadsImpactSystems);
            _engine.Add(_locationActionsSystem);
            _engine.Add(_secondsRateSystem);
            _engine.Add(_minigamesSystem);
            _engine.Add(_timeStackSystem);
            _engine.Add(_stackBehavioursSystem);
            _engine.Add(_baitSystem);
            _engine.Add(_objectsRemoveSystem);
            _engine.Add(_taskTipsManagerSystem);
            _engine.Add(_questTipsSystem);
            _engine.Add(_eventModelSystems);

            CommonRateSystem<IUpdated> shopModelsSystem = new CommonRateSystem<IUpdated>("shop_models", 1f);
            if (_manager.Player.ShopModel != null)
            {
                shopModelsSystem.Add(_manager.Player.ShopModel);
            }
            if (_manager.Player.RfmOffer != null)
            {
                shopModelsSystem.Add(_manager.Player.RfmOffer);
            }
            _engine.Add(shopModelsSystem);
        }

        private void CreateHighlightSystem()
        {
            _uiHighlightTipsSystem = new UIHighlightTipsSystem(_manager);
            _structureHighlightTipsSystem = new StructureHighlightTipsSystem(_manager);
            _spawnPrefabHighlightTipsSystem = new SpawnPrefabHighlightTipsSystem(_manager);
            _engine.Add(_uiHighlightTipsSystem);
            _engine.Add(_structureHighlightTipsSystem);
            _engine.Add(_spawnPrefabHighlightTipsSystem);
        }

        private void ShowReviveDialogs(OverlayDialogsController overlayDialogsController)
        {
            int deathCount = LdoePlayerPrefs.GetInt("death_count", 1);
            if (deathCount != 2 && (deathCount < 5 || deathCount % 5 != 0))
            {
                return;
            }

            int deathReason = LdoePlayerPrefs.GetInt("death_reason", 0);
            switch (deathReason)
            {
                case 0:
                    ShowOverlayDialog(MakeAction("gift_hungry") ? "go_to_shop_gift_food" : "go_to_shop_hunger");
                    break;
                case 1:
                    if (MakeAction("revive_rfm_offer"))
                    {
                        return;
                    }

                    if (MakeAction("gift_enemy"))
                    {
                        ShowGoToShopGiftWeaponDialog();
                        return;
                    }

                    ShowOverlayDialog("go_to_shop_bot");
                    break;
                case 2:
                    if (MakeAction("revive_rfm_offer"))
                    {
                        return;
                    }

                    if (MakeAction("gift_enemy"))
                    {
                        ShowGoToShopGiftWeaponDialog();
                        return;
                    }

                    ShowOverlayDialog("go_to_shop_wolf");
                    break;
                case 3:
                    if (MakeAction("revive_rfm_offer"))
                    {
                        return;
                    }

                    if (MakeAction("gift_enemy"))
                    {
                        ShowGoToShopGiftWeaponDialog();
                        return;
                    }

                    ShowOverlayDialog("go_to_shop_zombie");
                    break;
            }
        }

        private void ShowOverlayDialog(string overlayDialogId)
        {
            _manager.ModelView.DialogsModel.ShowOverlayDialogDeferred(new DialogParams(overlayDialogId));
        }

        private async void ShowHordeAttackDialog(OverlayDialogsController overlayDialogsController, string hordId)
        {
            if (await _manager.ModelView.DialogsModel.WaitUntilAllDialogsClosed())
            {
                HordeView hordeView = _manager.References.HordeViews[hordId];
                if (hordeView.IsHuman)
                {
                    CustomNotifyDialog dialog = overlayDialogsController.Get<CustomNotifyDialog>("custom_notify");
                    dialog.Setup("human_attack_notify_dialog");
                    dialog.Show();
                }
                else
                {
                    OkNotifyDialog dialog = overlayDialogsController.Get<OkNotifyDialog>("zombie_attack");
                    dialog.Show();
                }
            }
        }

        private void Update()
        {
            if (!InitedController)
            {
                return;
            }

            _syncQueueNotifyController?.MonoUpdate();
            _manualEnemyTargetingController?.Update();
            LocationController.OnUpdate();
        }

        private void InitLocationEventSystem(LocationModel location)
        {
            foreach (ILocationEvent locationEvent in location.Events.Values)
            {
                locationEvent.Activate();
                _locationEventSystem.Add(locationEvent);
            }

            _locationEventSystem.Start();
        }

        private (LocationModel, GlobalMapLocationDescription) GetLocation()
        {
            GlobalMapMovement globalMapMovement = _manager.Player.GlobalMapMovement;
            LocationModel location = _manager.LocationsManager.GetLocation(
                globalMapMovement.GlobalMapLocationDescription.Id,
                globalMapMovement.CurrentLevel);
            return (location, globalMapMovement.GlobalMapLocationDescription);
        }

        private void ActivateLoadResolver()
        {
            if (Location == null || BattleContext == null)
            {
                return;
            }

            string resolverId = Location.Description.LoadLocationResolver;
            if (string.IsNullOrEmpty(resolverId))
            {
                return;
            }

            ILocationActionResolver resolver = _manager.References.LocationActionResolversDescriptions[resolverId];
            if (resolver.Check(BattleContext, _manager.Player.Character, null, EmptyReasoner.Default))
            {
                resolver.Resolve(BattleContext, _manager.Player.Character, null);
            }
        }

        private void OnLocationsActionsChanged(LocationEntityActionsState locationEntityActionsState)
        {
            if (locationEntityActionsState == LocationEntityActionsState.Stopped)
            {
                Location.ControlActions.OnChanged -= OnLocationsActionsChanged;
                LeaveLocation();
            }
        }

        public LocationSlot? GetEnterSlot(string entranceSlot, bool entranceOnly = false)
        {
            return PositionsCalculator.GetEnterSlot(entranceSlot, entranceOnly);
        }

        private bool MakeAction(string giftHungry)
        {
            global::Assets.Core.Models.Actions.IActionDescription action = _manager.References.Actions[giftHungry];
            bool canMake = action.Check(_manager.Player, null);
            if (canMake)
            {
                action.Make(_manager.Player, null);
            }

            return canMake;
        }

        private void PlayerBuilderModelOnAttacked(IPlayerBuilderModel playerBuilderModel, IHordeDescription hordeDescription)
        {
            _hordId = hordeDescription.Id;
        }

        private void OnReturnedHome(GlobalMapMovement globalMapMovement, GlobalMapLocationDescription lastLocation)
        {
            _manager.LocationsManager.FreeMapLocations(lastLocation);
        }

        private void OnChangeDay(bool isDay)
        {
            if (_isDay != isDay)
            {
                _isDay = isDay;
                UpdateAmbientSound();
            }
        }

        public void SetAmbientSounds(List<string> ambientSounds)
        {
            _currentAmbientSounds = ambientSounds;
            UpdateAmbientSound();
        }

        private void UpdateAmbientSound()
        {
            StopAmbientSound();
            string soundName = _currentAmbientSounds[_isDay ? 0 : 1];
            _ambientSound = _manager.SoundManager.PlaySound(soundName, true, AmbientSoundFadeTime);
        }

        private void StopAmbientSound()
        {
            if (_ambientSound != null)
            {
                _ambientSound.Stop(AmbientSoundFadeTime);
                _ambientSound = null;
            }
        }

        private void LeftOnlyOnePlayerCharacter()
        {
            CharacterModel corpse = _manager.Player.GetEmptyCharacterCopy();
            corpse.Stats["health"].SetAmount(0.0);

            CharacterModel playerCharacter = _manager.Player.Character;
            Arguments args = Arguments.GetFromPool();
            args.AddEntity("character", playerCharacter);
            args.AddEntity("location", Location);
            playerCharacter.AvatarDescription.DeathReward.Award(_manager.Player, args);
            args.Release();

            corpse.SetPosition(playerCharacter.Position, false, false, true);
            corpse.SetRotation(playerCharacter.Rotation, true);
            playerCharacter.MakeInventoryDrop(_manager.Player, playerCharacter.Inventories, playerCharacter.Equip, corpse.Inventories);

            StashModel stash = _manager.Player.Stash;
            string locationId = Location.Id;
            foreach (CharacterModel existingCorpse in stash.GetCorpses(locationId))
            {
                _locationCharactersController.RemoveCharacter(existingCorpse);
                stash.Remove(locationId, existingCorpse);
                existingCorpse.Dispose();
            }

            Location.Characters.TryRemoveAllCharactersWithAvatar(playerCharacter.AvatarDescription.Id);
            stash.Add(locationId, corpse);
        }

        public void OnCharacterDead(CharacterModel character)
        {
            UnregisterFromSystems(character);
        }

        public void OnPlayerDead(CharacterModel character)
        {
            global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.Instance?.OnPlayerDiedInBattle(this);
            LeftOnlyOnePlayerCharacter();
            UnregisterFromSystems(character);

            DialogsController.HideDialog();
            DialogsController.Dispose();
            _childScenes["inventory"].Dispose();
            _childScenes["dialogs_sub_scene"].Dispose();

            _manager.ModelView.DecorativeNotifyQueue.Clear();
            _manager.ModelView.DialogsModel.HideAllOverlayDialogs(true);

            BuilderController.ChangeBuilderMode(false);
            BattleUiModelView.UiSelection.Item = UiState.Main;
            BattleUiController.EnableUi(false);
            BattleUiController.Container.MainUiController.OnPlayerDead();
            BattleUiController.Container.DamageVignetteController.ShowInstant();

            OnCharacterDeadStopSystem();

            int deathCount = LdoePlayerPrefs.GetInt("death_count", 0);
            LdoePlayerPrefs.SetInt("death_count", deathCount < 1001 ? deathCount + 1 : 10);

            int deathReason = 0;
            if (character.LastHitCharacter != null)
            {
                AvatarViewDescription avatarView = _manager.References.AvatarsView[character.LastHitCharacter.AvatarDescription.Id];
                deathReason = avatarView.IsBot ? 1 : (avatarView.IsAnimal ? 2 : 3);
            }

            LdoePlayerPrefs.SetInt("death_reason", deathReason);
        }

        public void CharacterLeaveLocation(CharacterModel character)
        {
            Location.Characters.RemoveItem(Location.Characters.GetIndex(character));
        }

        private void LeaveLocation()
        {
            if (global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.IsEnabled
                && global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.Instance.TryHandleBorderExit(this))
            {
                return;
            }

            DetachBattleSystems();
            _manager.AnalyticsManager.ExitLocation(Location.Description.Id);

            if (Character.Stats["health"].GetAmount() <= 0.0)
            {
                _manager.Player.SetRevive();
                _manager.Player.GlobalMapMovement.SetLocationToHome();
            }

            if (_globalMapMovement.NextLocation == NextLocation.SyncLocation &&
                !_manager.SyncGameManager.Models.BattleModel.InBattle)
            {
                _globalMapMovement.SetToGlobalMap();
            }

            switch (_globalMapMovement.NextLocation)
            {
                case NextLocation.GlobalMap:
                    _manager.LocationsManager.LeaveLocations();
                    _manager.LoadingScreensManager.SetLocationScreen(false);
                    _manager.GameSceneManager.SwitchLevel("global_map");
                    break;
                case NextLocation.SyncGlobalMap:
                    _manager.Player.Character.States["is_sync"].Activate(_manager.Player.Character);
                    _manager.LoadingScreensManager.SetSingleSyncSwitchScreen();
                    _manager.GameSceneManager.SwitchLevel("sync_global_map");
                    break;
                case NextLocation.SyncLocation:
                    _manager.Player.Character.States["is_sync"].Activate(_manager.Player.Character);
                    _manager.LoadingScreensManager.SetSingleSyncSwitchScreen();
                    SyncBattleLoader.Load(_manager);
                    break;
                default:
                    _manager.LoadingScreensManager.SetLocationScreen(true);
                    GlobalMapMovement globalMapMovement = _manager.Player.GlobalMapMovement;
                    LocationModel nextLocation = _manager.LocationsManager.GetLocation(
                        globalMapMovement.GlobalMapLocationDescription.Id,
                        globalMapMovement.CurrentLevel);
                    LocationViewDescription nextView = _manager.References.LocationsView[nextLocation.Description.Id];
                    _manager.GameSceneManager.SwitchLevel(nextView.Scene);
                    break;
            }
        }

        private void DetachBattleSystems()
        {
            IsSystemsWorking = false;
            StopSystem();
            if (Character != null)
            {
                Character.ForceDisableConsumableRunning();
                Character.ClearSpeedTrapState();
            }
        }

        private void RemoveFromAiSystem(CharacterModel characterModel)
        {
            characterModel.Behaviour.Dispose(characterModel);
            _aiSystem.Remove(characterModel);
        }

        private void StopSystem()
        {
            _engine.Remove(_dragBoxPenaltySystem);
            _engine.Remove(_secondsRateSystem);
            _engine.Remove(_baitSystem);
            _engine.Remove(_objectsRemoveSystem);
            _engine.Remove(_taskTipsManagerSystem);
            _engine.Remove(_uiHighlightTipsSystem);
            _engine.Remove(_structureHighlightTipsSystem);
            _engine.Remove(_spawnPrefabHighlightTipsSystem);
            _engine.Remove(_impactSystems);
            _engine.Remove(_surfaceImpactSystems);
            _engine.Remove(_locationActionsSystem);
            _engine.Remove(_minigamesSystem);
            _engine.Remove(_useDurabilitySystem);
            _engine.Remove(_timeStackSystem);
            _stackBehavioursSystem?.Dispose();
            _engine.Remove(_stackBehavioursSystem);
            _engine.Remove(_effectSystem);
            _engine.Remove(_statsBehaviourSystem);
            _engine.Remove(_eventModelSystems);
            _engine.Remove(_roadsImpactSystems);
            _engine.Remove(_locationEventSystem);
            _engine.Remove(_aiSystem);
            _engine.Remove("shop_models");
            DisposeLocationEvents();
            DisposeAiBehaviours();
            DetachQuestTipsSystem();
        }

        private void DisposeLocationEvents()
        {
            if (_locationEventSystem == null)
            {
                return;
            }

            foreach (ILocationEvent locationEvent in _locationEventSystem.Items)
            {
                locationEvent.Deactivate();
            }
        }

        private void DisposeAiBehaviours()
        {
            if (_aiSystem == null)
            {
                return;
            }

            using (_aiSystem.Items.ToListFromPool(out List<CharacterModel> characters))
            {
                foreach (CharacterModel character in characters)
                {
                    RemoveFromAiSystem(character);
                }
            }
        }

        private void DetachQuestTipsSystem()
        {
            _manager.ModelView.TaskTipsModelView.Clear();
            _engine.Remove(_questTipsSystem);
        }

        private void OnCharacterDeadStopSystem()
        {
            _engine.Remove(_dragBoxPenaltySystem);
            _engine.Remove(_effectSystem);
            _engine.Remove(_statsBehaviourSystem);
            _engine.Remove(_locationEventSystem);
            DisposeLocationEvents();
        }

        protected virtual IEnumerator SpawnLocationCharacters()
        {
            Dictionary<string, int[]> uniquePositions = FindUniquePositions();
            Dictionary<string, int> uniqueOffsets = new Dictionary<string, int>(uniquePositions.Count);
            List<LocationSlot> charactersSlots = LocationController.CharactersSlots;
            Characters locationCharacters = Location.Characters;
            LocationDescription locationDescription = Location.Description;
            List<CharacterModel> unplacedCharacters = new List<CharacterModel>();
            HashSet<int> usedSlots = new HashSet<int>();

            foreach (CharacterModel character in locationCharacters)
            {
                if (uniquePositions.TryGetValue(character.AvatarDescription.Id, out int[] slotOrder))
                {
                    uniqueOffsets.TryGetValue(character.AvatarDescription.Id, out int offset);
                    int initialOffset = offset;
                    while (offset < slotOrder.Length)
                    {
                        int slotIndex = slotOrder[offset];
                        if (!usedSlots.Contains(slotIndex))
                        {
                            usedSlots.Add(slotIndex);
                            _locationCharactersController.SpawnCharacter(
                                character,
                                charactersSlots[slotIndex],
                                locationDescription.IsUnique(character.AvatarDescription.Id));
                            offset++;
                            break;
                        }

                        offset++;
                    }

                    uniqueOffsets[character.AvatarDescription.Id] = offset;
                    if (initialOffset >= slotOrder.Length)
                    {
                        unplacedCharacters.Add(character);
                    }
                }
                else
                {
                    unplacedCharacters.Add(character);
                }
            }

            int nextSlot = 0;
            foreach (CharacterModel character in unplacedCharacters)
            {
                bool spawned = false;
                while (nextSlot < charactersSlots.Count)
                {
                    if (!usedSlots.Contains(nextSlot))
                    {
                        _locationCharactersController.SpawnCharacter(
                            character,
                            charactersSlots[nextSlot],
                            locationDescription.IsUnique(character.AvatarDescription.Id));
                        spawned = true;
                        nextSlot++;
                        break;
                    }

                    nextSlot++;
                }

                if (!spawned)
                {
                    _locationCharactersController.SpawnCharacter(
                        character,
                        Vector3.zero,
                        Vector3.zero,
                        locationDescription.IsUnique(character.AvatarDescription.Id));
                }
            }

            Location.SpawnAvatarsInZones();
            Location.RunSpawners();
            LocationController.CharactersSlots.Clear();
            LocationController.CharactersSlots.TrimExcess();
            yield break;
        }

        private void SpawnStashedCorpses()
        {
            foreach (CharacterModel corpse in _manager.Player.Stash.GetCorpses(Location.Id))
            {
                _locationCharactersController.SpawnCharacter(corpse, corpse.Position, corpse.Rotation, true);
            }
        }

        private Dictionary<string, int[]> FindUniquePositions()
        {
            LocationViewDescription viewDescription = _manager.References.LocationsView[Location.Description.Id];
            List<LocationSlot> slots = LocationController.CharactersSlots;
            Dictionary<string, Vector2> avatarsSpawn = viewDescription.AvatarsSpawn;
            Dictionary<string, int[]> result = new Dictionary<string, int[]>(avatarsSpawn.Count);

            if (slots.Count == 0 || avatarsSpawn.Count == 0)
            {
                return result;
            }

            float[] distances = new float[slots.Count];
            int[] indices = new int[slots.Count];

            foreach (KeyValuePair<string, Vector2> pair in avatarsSpawn)
            {
                Vector2 target = pair.Value;
                for (int i = 0; i < slots.Count; i++)
                {
                    Vector2 slotPos = slots[i].Position2D;
                    float dx = target.x - slotPos.x;
                    float dy = target.y - slotPos.y;
                    distances[i] = dx * dx + dy * dy;
                    indices[i] = i;
                }

                Array.Sort(distances, indices);
                int[] sortedIndices = new int[slots.Count];
                Array.Copy(indices, sortedIndices, slots.Count);
                result.Add(pair.Key, sortedIndices);
            }

            return result;
        }

        public void RegisterInSystems(CharacterModel character)
        {
            if (character.IsDead)
            {
                return;
            }

            character.InitBehaviour();
            character.Behaviour.Reset();
            _aiSystem.Add(character);
            _useDurabilitySystem.Add(character);
            _effectSystem.Add(character);
            _statsBehaviourSystem.Add(character);
            _impactSystems.Add(character);
            _roadsImpactSystems.Add(character);

            if (character.IsPlayerCreated)
            {
                _timeStackSystem.Add(character.Equip);
                _timeStackSystem.Add(character.Inventories);
                _stackBehavioursSystem.Add(character);
            }
        }

        public void UnregisterFromSystems(CharacterModel character)
        {
            character.Effects.ClearAllEffects();
            RemoveFromAiSystem(character);
            _useDurabilitySystem.Remove(character);
            _effectSystem.Remove(character);
            _statsBehaviourSystem.Remove(character);
            _impactSystems.Remove(character);
            _surfaceImpactSystems.Remove(character);
            _roadsImpactSystems.Remove(character);

            if (character.IsPlayerCreated)
            {
                _timeStackSystem.Remove(character.Equip);
                _timeStackSystem.Remove(character.Inventories);
                _stackBehavioursSystem.Remove(character);
            }
        }

        public void OpenPrivateMessage(IFriendModel friendModel)
        {
            ChatController?.OpenPrivateMessage(friendModel);
        }

        public void OpenPartyMessage()
        {
            ChatController?.OpenCoopPartyMessage();
        }

        public void CloseSideChat()
        {
            ChatController?.CloseSideChat();
        }

        public virtual bool CanBuild()
        {
            if (global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.IsEnabled
                && global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.Instance.ActiveBlueprintAllowsOutpost())
            {
                return true;
            }

            return LocationController.ViewDescription.CanBuildOnLocation &&
                   LocationController.ViewDescription.BuildRequirement.Check(_manager.Player, null);
        }

        public void Stop()
        {
            StopAllCoroutines();
            DetachBattleSystems();
        }

        private async void ShowGoToShopGiftWeaponDialog()
        {
            if (await _manager.ModelView.DialogsModel.WaitUntilAllDialogsClosed())
            {
                GoToShopDialog dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<GoToShopDialog>("go_to_shop_gift_weapon");
                dialog.SetContent("gift_weapon");
                dialog.Show();
            }
        }

        public override void Dispose()
        {
            DisposeLongLivedSubscriptions();
            if (!InitedController || !_asyncInitCompleted)
            {
                ReleaseLocationPreloader();
                CallDisposed();
                return;
            }

            SwitchCamerasOff();
            DisposeControllers();
        }

        private void DisposeLongLivedSubscriptions()
        {
            if (BattleUiController != null &&
                BattleUiController.Container != null &&
                BattleUiController.Container.MainUiController is MainUiController mainUiController)
            {
                mainUiController.DisposeLongLivedSubscriptions();
            }

            _taskTipsManagerSystem?.Dispose();
            _manualEnemyTargetingController?.Dispose();

            if (_chatsController != null)
            {
                _chatsController.SideChatClosed -= OnSideChatClosed;
            }

            ChatController?.Deactivate();
        }

        private void SwitchCamerasOff()
        {
            if (UiController.MainCanvas != null)
            {
                UiController.MainCanvas.enabled = false;
            }

            if (UiController.MainCamera != null)
            {
                UiController.MainCamera.enabled = false;
            }
        }

        private void SwitchCamerasOn()
        {
            UiController.MainCanvas.enabled = true;
            UiController.MainCamera.enabled = true;
        }

        private void UnloadAssets()
        {
            ReleaseLocationPreloader();
        }

        private void ReleaseLocationPreloader()
        {
            _loader?.ReleaseAndUnload();
            _loader = null;
        }

        private void OnSideChatClosed(string input)
        {
            SideChatClosed?.Invoke(input);
        }

        private void DisposeControllers()
        {
            if (_manager.Player.SubscriptionsModel != null)
            {
                _manager.Player.SubscriptionsModel.LastChanceUpdated -= OnSubscriptionLastChanceUpdated;
            }

            _childScenes["shop"].Dispose();
            _childScenes["inventory"].Dispose();
            _childScenes["dialogs_sub_scene"].Dispose();

            _locationViewBehavioursManager?.Dispose();
            _locationBehavioursManager?.Dispose();
            LocationMinimapComponentsManager?.Dispose();

            _manager.Player.Character.ClearRotationClamp();
            _catsBattleDecorController.Deactivate();

            if (_invitesController != null)
            {
                _invitesController.Deactivate();
                _invitesController.Dispose();
            }

            _rentNotificationController?.Deactivate();
            _quickRatingFinishedNotificationController?.Deactivate();
            _syncFindBattleController?.Deactivate();
            ChatController?.Deactivate();

            if (_chatsController != null)
            {
                _chatsController.SideChatClosed -= OnSideChatClosed;
            }

            UiController.SunLightSystem.SetUiLight(true);
            StopAmbientSound();
            _manager.SoundManager.StopAllSound(0f);
            _manager.SoundManager.SetListener(null);

            _manager.Player.PlayerBuilderModel.Attacked -= PlayerBuilderModelOnAttacked;
            _manager.DayNightTimeManager.OnChangeDay -= OnChangeDay;
            _manager.DayNightTimeManager.EnableTimer(true);

            global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.Instance?.OnBattleDisposing(this);
            DetachBattleSystems();

            _globalMapMovement.ReturnedHome -= OnReturnedHome;
            Location.ControlActions.OnChanged -= OnLocationsActionsChanged;
            Location.StopOnLeave();
            Location.Actions.DisposeActions();
            Location.ControlActions.DisposeActions();
            Location.HysteresisZoneLocationObject.Clear();

            foreach (LocationObjectController controller in _locationObjectControllers)
            {
                controller.Dispose();
            }

            _locationObjectControllers.Clear();

            _consumableSystem.Remove(_manager.Player.Character);
            _engine.Remove(_consumableSystem);

            _manager.ModelView.DecorativeNotifyQueue.Clear();
            _manager.ModelView.DialogsModel.ClearDialogs();

            DialogsController.Dispose();
            BuilderController.Dispose();
            _manager.ModelView.BuilderModeModelView.HideCurrentHighlight();
            BattleUiController.Dispose();
            CameraSystemController.Dispose();
            LocationController.Dispose();
            SunLightController.Dispose();

            if (RoomsController != null)
            {
                RoomsController.Dispose();
            }

            WeaponGenerationController.Dispose();
            BattleTransportsController.Dispose();

            if (_healerController != null)
            {
                _healerController.Dispose();
                _healerController = null;
            }

            UseTargetController.Dispose();
            EnemyTargetController.Dispose();
            _locationCharactersController.Dispose();
            PlayerBodyPartsController.Dispose();

            _manager.LocationsManager.LeaveLocation(_globalMapLocationDescription);
            _manager.CacheManager.Remove(CacheType.Object);
            _manager.CacheManager.Remove(CacheType.SyncObject);

            _engine.Unpause();

            _skinObserver.Deactivate();
            _recipeUnlockObserver.Deactivate();

            _syncQueueNotifyController?.Deactivate();
            _syncQueueNotifyController = null;

            _stallSkinsNotifyController?.Deactivate();
            _furnitureNotificationController?.Deactivate();
            _roomSkinGroupNotifyController?.Deactivate();

            _uiHighlightTipsSystem.Dispose();
            _structureHighlightTipsSystem.Dispose();
            _spawnPrefabHighlightTipsSystem.Dispose();

            ReleaseLocationPreloader();
            LocationController = null;
            CallDisposed();
        }
    }
}

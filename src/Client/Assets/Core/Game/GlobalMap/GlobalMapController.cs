// PORTED_CLASS: Assets.Core.Game.GlobalMap.GlobalMapController
using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Ecs.System;
using Assets.Core.Extensions;
using Assets.Core.Factory;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Game.Battle.Equipment;
using Assets.Core.Game.Battle.Gui.UIHighlightTips;
using Assets.Core.Game.Dialogs;
using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Game.GlobalMap.Models.EnterAction;
using Assets.Core.Game.GlobalMap.Models.GlobalMapEvent;
using Assets.Core.Game.Scenes;
using Assets.Core.Game.Shop;
using Assets.Core.GameCache;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Characters.Views;
using Assets.Core.Models.GlobalMapMovementModel;
using Assets.Core.Models.Rfm;
using Assets.Core.Models.Scene;
using Assets.Core.Models.Subscriptions;
using Assets.Core.Models.Sync.Notifications;
using Assets.Core.Models.Users;
using Assets.Core.Sync.Controllers;
using Assets.Core.Sync.Controllers.Battle;
using Assets.Core.Sync.Controllers.Furniture;
using Assets.Core.Sync.Controllers.QuickTournament;
using Assets.Core.Sync.Controllers.SideNotifications;
using Assets.Core.Sync.Controllers.Skins;
using Assets.Core.Sync.Controllers.Social.Invites;
using Assets.Core.Sync.Controllers.Ui.Chat;
using Assets.Core.Sync.PoolInitializer;
using Assets.Core.Game.Battle.Utils;
using Client.Models.Common;
using Client.Models.Users.EventModel;
using Framework.Legacy.Core.Either;
using Assets.Core.Game.Battle.InputModule;
using LdoeClient.Models.Friends;
using Models.Unit;
using UnityEngine;

namespace Assets.Core.Game.GlobalMap
{
    public class GlobalMapController : SceneControllerBase, IMainSceneController, ISceneController
    {
        public GlobalMapContainer Container;

        public GlobalMapUiController GlobalMapUiController;

        public ObjectsCacheItem ObjectPool;

        public DialogsController DialogsController;

        public CharacterGenerationController CharacterGenerationController;

        public WeaponGenerationController WeaponGenerationController;

        private GlobalMapDescription _description;

        private GlobalMapPlayerModelView _playerModelView;

        private CharacterModelView _modelView;

        private GlobalMapPointsController _pointsController;

        private GlobalMapPlayerController _playerController;

        private GlobalMapMovement _globalMapMovemenet;

        private Player _player;

        private GlobalMapLocationDescription _eventLocation;

        private InvitesController _invitesController;

        private DormitoryRentNotificationController _rentNotificationController;

        private QuickRatingFinishedNotificationController _quickRatingFinishedNotificationController;

        private SideChatContainerController _sideContainerController;

        private SyncPlayerDeadNotifier _playerDeadNotifier;

        private SideNotificationsController _notificationsController;

        private GlobalMapDragDisableController _globalMapDragDisableController;

        private IEnterAction _enterAction;

        private readonly GlobalMapActionsController _globalMapActionsController = new GlobalMapActionsController();

        private List<PvpLocationLoader> _pvpLocationLoaders;

        private SecondsRateSystem _secondsRateSystem;

        private TimeStackSystem _timeStackSystem;

        private StackBehavioursSystem _stackBehavioursSystem;

        private GlobalMapEffectSystem _globalMapEffectSystem;

        private AutoPassingMonitorController _autoPassingMonitorController;

        private UIHighlightTipsSystem _uiHighlightTipsSystem;

        private CommonRateSystem<IUpdated> _questTipsSystem;

        private SystemContainer<IEventModel> _eventModelSystems;

        private SkinObserver _skinObserver;

        private RecipeUnlockObserver _recipeUnlockObserver;

        private SyncObjectsCacheItem _syncPool;

        private SyncQueueNotifyController _syncQueueNotifyController;

        private SyncStallSkinsNotifyController _stallSkinsNotifyController;

        private SyncFurnitureNotificationController _furnitureNotificationController;

        private SyncRoomSkinGroupNotifyController _roomSkinGroupNotifyController;

        private List<KeyValuePair<string, string>> _eventsList;

        private EmergenceDialogBase _emergenceDialog;

        private readonly float _newEventTimeGap = 30f;

        private bool _asyncInitCompleted;
        private bool _isAdditiveOverlay;

        private CharacterWeaponBreakController _characterWeaponBreakController;

        private SyncBattleEnterController _syncBattleEnterController;

        // PORTED_RVA: 0x482de78
        public event Action<string> SideChatClosed;

        // PORTED_RVA: 0x482dfd8
        public SideChatContainerController SideContainerController => _sideContainerController;

        // PORTED_RVA: 0x482dfe0
        public GlobalMapPlayerModelView PlayerModelView => _playerModelView;

        // PORTED_RVA: 0x482dfe8
        public IUiController UiController => GlobalMapUiController;

        // PORTED_RVA: 0x482dff0
        public CharacterGenerationController CharacterGeneration => CharacterGenerationController;

        // PORTED_RVA: 0x482dff8
        public WeaponGenerationController WeaponGeneration => WeaponGenerationController;

        // PORTED_RVA: 0x482e000
        public CharacterModelView CharacterModelView => _modelView;

        // PORTED_RVA: 0x482e008
        public bool IsHome => false;

        // PORTED_RVA: 0x482e010
        public bool TrySelectLocation(string locationId)
        {
            if (_pointsController == null)
            {
                return false;
            }
            return _pointsController.TrySelectLocation(locationId);
        }

        // PORTED_RVA: 0x482e024
        protected override void OnInit(GameManager manager)
        {
            _manager.Player.GlobalMapMovement.Update();
            _manager.Context.InputModel.StateMachine.SetState(InputState.GlobalMap);
            StartCoroutine(InitRoutine());
        }

        // PORTED_RVA: 0x482e09c
        private IEnumerator InitRoutine()
        {
            GlobalMapUiController.RegisterCanvasScalers(_manager);
            SwitchCamerasOff();
            CreateDynamicPool();
            yield return OnInit();
            yield return new WaitUntil(() => _pvpLocationLoaders.Count == 0);
            yield return InitCompleted();
            SwitchCamerasOn();
            CallInited();
            CallInitCompleted();
            global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.Instance?.OnGlobalMapEntered(this);
            EventNotify();
            _asyncInitCompleted = true;
        }

        // PORTED_RVA: 0x482e110
        private IEnumerator OnInit()
        {
            _player = _manager.Player;
            CharacterGenerationController.Init(_manager, false);
            WeaponGenerationController.Init(_manager);
            _description = _player.GlobalMapMovement.GlobalMapDescription;
            _globalMapMovemenet = _player.GlobalMapMovement;
            _player.Transport.StoreAll();
            ObjectPool.FillScreenPool();
            _manager.CacheManager.Add(CacheType.Object, ObjectPool);
            _syncPool.FillScreenPool();
            _manager.CacheManager.Add(CacheType.SyncObject, _syncPool);
            _modelView = new CharacterModelView(_player.Context, _player.Character);
            _playerModelView = new GlobalMapPlayerModelView(_manager.ModelView, GlobalMapUiController);
            _playerController = new GlobalMapPlayerController(_manager, this);
            _pointsController = new GlobalMapPointsController(_manager, GlobalMapUiController, _player, _playerModelView, _description.Locations, Container);
            GlobalMapUiController.Init(_manager, this);
            GameSceneAdditionalModel sceneModel = (GameSceneAdditionalModel)_manager.GameSceneManager.CurrentScene;
            yield return DialogsController.Init(_manager, this, sceneModel.AdditiveView.PreloadDialogsId).WaitByRoutine();
            _manager.ModelView.DialogsModel.SetDialogs(DialogsController);
            if (global::Assets.Core.Any.Platform.CurrentLdoePlatform == LdoePlatform.Pc)
            {
                DialogsController.AddExternalDialogs(new List<DialogController>
                {
                    GlobalMapUiController.Container.PcPauseMenuController.PauseMenuDialog
                });
            }
            yield return DialogsController.Warmup().WaitByRoutine();
            _player.RegularReward();
            _description.InitReward.Award(_player);
            _playerModelView.EnteredLocation += OnEnterLocation;
            _globalMapMovemenet.MoveStarted += OnMoveStarted;
            Vector3 cameraPos = GlobalMapUiController.Container.CameraSystemTransform.position;
            Vector2 playerPos = _manager.Player.GlobalMapMovement.MapPoints.GetPosition(_manager.References, _player.GlobalMapMovement.GlobalMapPointId);
            GlobalMapUiController.Container.CameraSystemTransform.position = new Vector3(playerPos.x, cameraPos.y, playerPos.y);
            GlobalMapUiController.Container.MapCameraDrag.Init(_manager);
            GlobalMapUiController.Container.MapCameraDrag.SetEnable(true);
            _manager.SoundManager.StopAllMusic(2f);
            _manager.SoundManager.PlayMusic("music_map", null, false, 2f);
            Container.GraphicsController.Init(_manager);
            _pvpLocationLoaders = new List<PvpLocationLoader>();
            if (!global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.IsEnabled)
            {
                foreach (GlobalMapSiegeViewDescription siege in _player.References.GlobalMapsView[_manager.LocationsManager.GlobalMap.Id].Sieges)
                {
                    PvpLocationLoader loader = new PvpLocationLoader(_manager, siege);
                    if (loader.CheckLoad())
                    {
                        _pvpLocationLoaders.Add(loader);
                    }
                }
            }
            if (_pvpLocationLoaders.Count > 0)
            {
                foreach (PvpLocationLoader loader in _pvpLocationLoaders)
                {
                    loader.Completed += OnPvpLocationLoadCompleted;
                    loader.Failed += OnPvpLocationLoadFailed;
                    loader.Load();
                }
            }
            AttachSystems();
            // DISABLED_SCOPE: Crater multiplayer invites/chat/sync battle notifications excluded in offline mode
            Container.GlobalMapCanvasController.Init(_manager);
            StartCoroutine(LoadShopScene());
            InventorySceneController inventorySceneController = (InventorySceneController)_childScenes["inventory"];
            inventorySceneController.Init(_manager);
            inventorySceneController.EnsureStatsDialogInitialized();
            _childScenes["dialogs_sub_scene"].Init(_manager);
            _globalMapActionsController.Init(_manager);
            _manager.Player.GlobalMapMovement?.SpawnEventsBehaviour();
            _skinObserver = new SkinObserver(_manager);
            _skinObserver.Activate();
            _recipeUnlockObserver = new RecipeUnlockObserver(_manager);
            _recipeUnlockObserver.Activate();
            // DISABLED_SCOPE: Sync skin/furniture/room notification controllers excluded
            _manager.SyncGameManager.MusicPreserver?.Clear();
            _player.Character.ForceDisableConsumableRunning();
            // DISABLED_SCOPE: RFM / Subscriptions / DailyLogin / Coop excluded in offline mode
            _characterWeaponBreakController = new CharacterWeaponBreakController(_player.Character, _player.Character.TaggedEquip["weapon"]);
            _characterWeaponBreakController.Activate();
            yield return null;
        }

        // PORTED_RVA: 0x482e184
        private void AttachSystems()
        {
            _secondsRateSystem = new SecondsRateSystem(_manager.TsNow);
            _secondsRateSystem.Add(_manager.ModelView.SecondsRate);
            _timeStackSystem = new TimeStackSystem(_manager.TsNow);
            _timeStackSystem.Add(_player.Character.Equip);
            _timeStackSystem.Add(_player.Character.Inventories);
            _stackBehavioursSystem = new StackBehavioursSystem(_manager.EntityContext);
            _stackBehavioursSystem.Init();
            _stackBehavioursSystem.Add(_player.Character);
            _globalMapEffectSystem = new GlobalMapEffectSystem();
            _globalMapEffectSystem.Add(_manager.Player.Character);
            _globalMapEffectSystem.Add(_manager.Player);
            _uiHighlightTipsSystem = new UIHighlightTipsSystem(_manager);
            _questTipsSystem = new CommonRateSystem<IUpdated>("quest_tips", 10f);
            _questTipsSystem.Add(_manager.ModelView.TaskTipsModelView);
            _eventModelSystems = _manager.Player.EventModelSystemProvider.GetEventModelSystem();
            _manager.Engine.Add(_secondsRateSystem);
            _manager.Engine.Add(_timeStackSystem);
            _manager.Engine.Add(_stackBehavioursSystem);
            _manager.Engine.Add(_globalMapEffectSystem);
            _manager.Engine.Add(_uiHighlightTipsSystem);
            _manager.Engine.Add(_questTipsSystem);
            _manager.Engine.Add(_eventModelSystems);
            CommonRateSystem<IUpdated> shopModelsSystem = new CommonRateSystem<IUpdated>("shop_models", 1f);
            if (_manager.Player.ShopModel != null)
            {
                shopModelsSystem.Add(_manager.Player.ShopModel);
            }
            if (_manager.Player.RfmOffer != null)
            {
                shopModelsSystem.Add(_manager.Player.RfmOffer);
            }
            _manager.Engine.Add(shopModelsSystem);
        }

        // PORTED_RVA: 0x482e990
        private void OnSubscriptionLastChanceUpdated(List<string> lastChanceUpdatedIdList)
        {
            SubscriptionsHelper.OpenLastChanceDialog(_manager, lastChanceUpdatedIdList);
        }

        // PORTED_RVA: 0x482e9fc
        private IEnumerator LoadShopScene()
        {
            ShopSceneController shopSceneController = (ShopSceneController)_childScenes["shop"];
            yield return shopSceneController.LoadPool();
            shopSceneController.Init(_manager);
        }

        // PORTED_RVA: 0x482ea70
        public void SetEnableFog(bool enable)
        {
            Container.GraphicsController.SetEnableFog(enable);
        }

        // PORTED_RVA: 0x482ea98
        private void CreateDynamicPool()
        {
            // DISABLED_SCOPE: SyncSinglePoolInitializer excluded
            _syncPool = new SyncObjectsCacheItem(ObjectPool.CachedTransform, _manager.ViewDescriptions.PoolViewDescriptions, "GlobalMap");
        }

        // PORTED_RVA: 0x482ebcc
        private IEnumerator InitCompleted()
        {
            yield return new WaitForSeconds(0.1f);
            ShowMap();
            // DISABLED_SCOPE: Shop scene disabled offline, do not wait for IsShopInited
            _manager.ModelView.ShopModelView.ResetShop();
            _autoPassingMonitorController = new AutoPassingMonitorController(_manager);
            _autoPassingMonitorController.Init();
            TsNowSynchronization.SyncTsNow(_manager);
        }

        // PORTED_RVA: 0x482ec40
        private void OnPvpLocationLoadCompleted(PvpLocationLoader loader)
        {
            loader.Completed -= OnPvpLocationLoadCompleted;
            loader.Failed -= OnPvpLocationLoadFailed;
            _pvpLocationLoaders.Remove(loader);
        }

        // PORTED_RVA: 0x482ed38
        private void OnPvpLocationLoadFailed(PvpLocationLoader loader)
        {
            loader.Load();
        }

        // PORTED_RVA: 0x482ed50
        private void EventNotify()
        {
            _eventsList = new List<KeyValuePair<string, string>>();
            foreach (IGlobalMapEvent globalMapEvent in _globalMapMovemenet.Events.Values)
            {
                if (globalMapEvent.StartTs != 0.0 && globalMapEvent.CanShow() && _manager.TsNow.Now - globalMapEvent.StartTs <= _newEventTimeGap)
                {
                    _eventsList.Add(new KeyValuePair<string, string>(globalMapEvent.Id, globalMapEvent.MapLocationId));
                }
            }
            CrashlyticsManager.GlobalMapEventsLog(_eventsList);
            CallNotifyDialog();
        }

        // PORTED_RVA: 0x482f494
        private void CallNotifyDialog()
        {
            if (_eventsList.Count <= 0)
            {
                return;
            }
            OverlayDialogsController overlayDialogs = _manager.ModelView.DialogsModel.OverlayDialogs;
            GlobalMapEventViewDescription eventView = _manager.References.GlobalMapsView["0"].Events[_eventsList[0].Key];
            if (_emergenceDialog != null && _emergenceDialog.IsShow && !_emergenceDialog.Id.Equals(eventView.DialogId))
            {
                _emergenceDialog.Hide();
            }
            _emergenceDialog = overlayDialogs.Get<EmergenceDialogBase>(eventView.DialogId);
            _emergenceDialog.AddOnNextCallback(CallNotifyDialog);
            _emergenceDialog.Process(_globalMapMovemenet, GlobalMapUiController.Container.MapCameraDrag, _eventsList);
        }

        // PORTED_RVA: 0x482f75c
        private void Update()
        {
            if (_isAdditiveOverlay)
            {
                return;
            }
            _playerController?.Update();
            _pointsController?.Update();
            _globalMapActionsController?.Update(Time.deltaTime);
            _syncQueueNotifyController?.MonoUpdate();
        }

        public void InitAsAdditiveOverlay(GameManager manager)
        {
            _isAdditiveOverlay = true;
            _manager = manager;
            StartCoroutine(InitAdditiveOverlayRoutine());
        }

        private IEnumerator InitAdditiveOverlayRoutine()
        {
            GlobalMapUiController.RegisterCanvasScalers(_manager);
            SwitchCamerasOff();
            _player = _manager.Player;
            _description = _player.GlobalMapMovement.GlobalMapDescription;
            _globalMapMovemenet = _player.GlobalMapMovement;
            _modelView = new CharacterModelView(_player.Context, _player.Character);
            _playerModelView = new GlobalMapPlayerModelView(_manager.ModelView, GlobalMapUiController);
            _playerController = new GlobalMapPlayerController(_manager, this);
            GlobalMapUiController.Init(_manager, this);
            yield return DialogsController.Init(_manager, this, string.Empty).WaitByRoutine();
            _manager.ModelView.DialogsModel.SetDialogs(DialogsController);
            yield return DialogsController.Warmup().WaitByRoutine();
            GlobalMapUiController.Container.MapCameraDrag.Init(_manager);
            GlobalMapUiController.Container.MapCameraDrag.SetEnable(false);
            Container.GraphicsController.Init(_manager);
            Container.GlobalMapCanvasController.Init(_manager);
            _playerController.Attach();
            SwitchCamerasOn();
            _asyncInitCompleted = true;
            global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.Instance?.OnAdditiveGlobalMapEntered(this);
        }

        public void DisposeAdditiveOverlay()
        {
            if (!_isAdditiveOverlay) return;
            _isAdditiveOverlay = false;
            global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.Instance?.OnGlobalMapDisposing(this);
            if (!_asyncInitCompleted) return;
            _asyncInitCompleted = false;
            try { SwitchCamerasOff(); } catch { }
            try { GlobalMapUiController.Container.MapCameraDrag.Dispose(); } catch { }
            try { _playerController?.Detach(); } catch { }
            try { _modelView?.Dispose(); } catch { }
            try { _playerModelView?.Dispose(); } catch { }
            try { DialogsController?.HideDialogImmediate(); DialogsController?.DisposeAdditive(gameObject.scene); } catch { }
            try { GlobalMapUiController?.Dispose(); } catch { }
            try { Container?.GraphicsController?.Dispose(); } catch { }
            try { Container?.GlobalMapCanvasController?.Dispose(); } catch { }
        }

        // PORTED_RVA: 0x482f7c4
        private void OnMoveStarted(GlobalMapMovement globalMapMovement, double timeToEnd)
        {
            _manager.LocationsManager.FreeMapLocations(globalMapMovement.LastGlobalMapLocationDescription);
            _manager.LocationsManager.FreeNonSerializableLocations();
        }

        // PORTED_RVA: 0x482f80c
        private void ShowMap()
        {
            _playerController.Attach();
            _pointsController.Attach();
        }

        // PORTED_RVA: 0x482f83c
        private async void OnEnterLocation()
        {
            _playerModelView.SetEnteringLocationStatus(true);
            GlobalMapMovement globalMapMovement = _manager.Player.GlobalMapMovement;
            if (globalMapMovement.IsLocked)
            {
                _playerModelView.SetEnteringLocationStatus(false);
                return;
            }
            IEither<string, Unit> result = await globalMapMovement.GlobalMapLocationDescription.ServerLocationAdapter.EnterLocation(_manager.RequestManager);
            if (result.IsLeft)
            {
                _playerModelView.SetEnteringLocationStatus(false);
                ShowMessageNotifyDialog notifyDialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<ShowMessageNotifyDialog>("show_message_notify");
                notifyDialog.Setup("enter_location_server_error");
                notifyDialog.Show();
                return;
            }
            _enterAction?.Dispose();
            _enterAction = FactoryManager.Factory.Build<IEnterAction>(globalMapMovement.GlobalMapLocationDescription.EnterAction, _manager);
            _enterAction.Do();
            globalMapMovement.EnterLocation();
            _playerModelView.SetEnteringLocationStatus(false);
        }

        // PORTED_RVA: 0x482f8e0
        public List<SkinnedMeshRenderer> GetEquipRenderers()
        {
            return new List<SkinnedMeshRenderer>();
        }

        // PORTED_RVA: 0x482f948
        public void OpenPrivateMessage(IFriendModel friendModel)
        {
            _sideContainerController.Activate();
            _sideContainerController.OpenPrivateMessage(friendModel);
        }

        // PORTED_RVA: 0x482f98c
        public void OpenPartyMessage()
        {
            _sideContainerController.Activate();
            _sideContainerController.OpenTab("coop_party");
        }

        // PORTED_RVA: 0x482f9f4
        public void CloseSideChat()
        {
            _sideContainerController?.Hide(string.Empty);
        }

        // PORTED_RVA: 0x482fa50
        public bool CanBuild()
        {
            return false;
        }

        // PORTED_RVA: 0x482fa58
        private void OnSideContainerClosed(string input)
        {
            _sideContainerController.Deactivate();
        }

        // PORTED_RVA: 0x482fa74
        private void SwitchCamerasOff()
        {
            UiController.MainCanvas.enabled = false;
            UiController.MainCamera.enabled = false;
        }

        // PORTED_RVA: 0x482fb9c
        private void SwitchCamerasOn()
        {
            UiController.MainCanvas.enabled = true;
            UiController.MainCamera.enabled = true;
        }

        // PORTED_RVA: 0x482fcc4
        public override void Dispose()
        {
            if (_isAdditiveOverlay)
            {
                DisposeAdditiveOverlay();
                return;
            }
            global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.Instance?.OnGlobalMapDisposing(this);
            if (!InitedController || !_asyncInitCompleted)
            {
                return;
            }
            if (_manager.Player.SubscriptionsModel != null)
            {
                _manager.Player.SubscriptionsModel.LastChanceUpdated -= OnSubscriptionLastChanceUpdated;
            }
            SwitchCamerasOff();
            _characterWeaponBreakController?.Deactivate();
            _childScenes["shop"].Dispose();
            _childScenes["inventory"].Dispose();
            _childScenes["dialogs_sub_scene"].Dispose();
            GlobalMapUiController.Container.MapCameraDrag.Dispose();
            if (_emergenceDialog != null)
            {
                _emergenceDialog.Dispose();
            }
            if (_enterAction != null)
            {
                _enterAction.Dispose();
                _enterAction = null;
            }
            if (_invitesController != null)
            {
                _invitesController.Deactivate();
                _invitesController.Dispose();
            }
            _rentNotificationController?.Deactivate();
            _quickRatingFinishedNotificationController?.Deactivate();
            if (_sideContainerController != null)
            {
                _sideContainerController.Deactivate();
                _sideContainerController.Closed -= OnSideContainerClosed;
            }
            _notificationsController?.Deactivate();
            _globalMapDragDisableController?.Deactivate();
            _manager.ModelView.TaskTipsModelView.Clear();
            _uiHighlightTipsSystem.Dispose();
            DetachSystems();
            _modelView.Dispose();
            _globalMapMovemenet.MoveStarted -= OnMoveStarted;
            _playerModelView.EnteredLocation -= OnEnterLocation;
            _playerModelView.Dispose();
            _pointsController.Detach();
            _playerController.Detach();
            _manager.ModelView.DecorativeNotifyQueue.Clear();
            _manager.ModelView.DialogsModel.ClearDialogs();
            DialogsController.Dispose();
            GlobalMapUiController.Dispose();
            _manager.SoundManager.StopAllSound(0f);
            _manager.SoundManager.SetListener(null);
            Container.GraphicsController.Dispose();
            _manager.CacheManager.Remove(CacheType.Object);
            _manager.CacheManager.Remove(CacheType.SyncObject);
            Container.GlobalMapCanvasController.Dispose();
            _player.Transport.RestoreAll();
            WeaponGenerationController.Dispose();
            _autoPassingMonitorController?.Dispose();
            _globalMapActionsController.Dispose();
            _skinObserver.Deactivate();
            _recipeUnlockObserver.Deactivate();
            _syncQueueNotifyController?.Deactivate();
            _syncQueueNotifyController = null;
            _stallSkinsNotifyController?.Deactivate();
            _furnitureNotificationController?.Deactivate();
            _roomSkinGroupNotifyController?.Deactivate();
            _syncBattleEnterController?.Deactivate();
            CallDisposed();
        }

        // PORTED_RVA: 0x48304c0
        private void DetachSystems()
        {
            _manager.Engine.Remove(_questTipsSystem);
            _manager.Engine.Remove(_uiHighlightTipsSystem);
            _manager.Engine.Remove(_eventModelSystems);
            _manager.Engine.Remove(_secondsRateSystem);
            _manager.Engine.Remove(_timeStackSystem);
            _stackBehavioursSystem?.Dispose();
            _manager.Engine.Remove(_stackBehavioursSystem);
            _manager.Engine.Remove(_globalMapEffectSystem);
            _manager.Engine.Remove("shop_models");
        }

        // PORTED_RVA: 0x483090c
        public GlobalMapController()
        {
        }
    }
}

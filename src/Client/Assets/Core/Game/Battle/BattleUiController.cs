using System;
using Assets.Core.Any;
using Assets.Core.Any.Addressable;
using Assets.Core.Any.NotifyHud;
using Assets.Core.Any.SpeechHud;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle.BattlePassQuests;
using Assets.Core.Game.Battle.Challenges;
using Assets.Core.Game.Battle.Gui;
using Assets.Core.Game.Battle.Gui.LocationNotifications;
using Assets.Core.Game.Battle.Gui.MainUI;
using Assets.Core.Game.Battle.Gui.MainUI.Dpad;
using Assets.Core.Game.Battle.Gui.MainUI.Minimap;
using Assets.Core.Game.Battle.Gui.MainUI.StatusBar;
using Assets.Core.Game.Battle.Gui.Tooltip;
using Assets.Core.Game.Battle.Location.MiniMap;
using Assets.Core.Game.Battle.Location.SunLight;
using Assets.Core.Game.Dialogs;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Dialogs.PcVersion;
using Assets.Core.Game.UI;
using Assets.Core.Manager;
using Assets.Core.Models.Characters.Views;
using Assets.Core.Models.QuestsNew.Notifications;
using Assets.Core.Models.Resources;
using Framework.Legacy.Core.Either;
using UnityEngine;
using UnityEngine.UI;
using Extensions;

namespace Assets.Core.Game.Battle
{
    public class BattleUiController : ControllerBase, IUiController
    {
        public BattleUiContainer Container;
        private GameManager _manager;
        private BattleController _battleController;
        private LimitedResource _health;
        private bool _isEnabled = true;
        private CharacterModelView _characterModelView;
        private TooltipManager _tooltipManager;
        private LocationNotificationManager _locationNotificationManager;
        private BattlePassQuestMonitor _battlePassQuestMonitor;
        private ChallengesMonitor _challengesMonitor;
        private SunLightSystem _sunLightController;
        private PlayerNotificationContorller _playerNotificationController;
        private QuestsNotificationsController _questsNotificationController;
        private MiniChatFitController _miniChatFit;

        public event Action<bool> UiEnableChanged;

        public BlackVignetteController Vignette => Container.BlackVignetteController;
        public DamageVignetteController DamageVignette => Container.DamageVignetteController;
        public Camera MainCamera => Container.MainCamera;
        public Canvas MainCanvas => Container.MainCanvas;
        public SunLightSystem SunLightSystem => _sunLightController;
        public UiLightController UiLightController => Container.UiLightController;
        public TooltipManager TooltipManager => _tooltipManager;
        public FollowStatsController FollowStats { get; private set; }

        public void Init(GameManager manager, BattleController battleController)
        {
            _battleController = battleController;
            _sunLightController = _battleController.SunLightController;
            _manager = manager;

            _manager.ModelView.CameraModelView.SetWorldCamera(Container.MainCanvas.worldCamera);
            RegisterCanvasScalers(_manager);

            _manager.ModelView.DialogsModel.SetOverlayDialogs(Container.OverlayDialogsController);
            Container.OverlayDialogsController.Init(_manager, _battleController);

            Container.MainUiController = Container.MainUiControllerVariantSelector.Select<UiController>(_manager.EntityContext);
            Container.MainUiController.Init(_manager, _battleController);
            if (Container.MainUiController is MainUiController mainUiController)
            {
                _miniChatFit = new MiniChatFitController(Container.MiniChatView, mainUiController.Container.SecondaryButtonsPanel);
            }

            Container.SpeechController.Init(_manager, Container.HudCanvas, Container.MainCamera);
            Container.BuilderUiController.Init(_manager, _battleController);
            Container.BuildButtonsController.Init(_manager, _battleController);
            Container.EmotionsController.Init(_manager, _battleController);
            Container.NotificationController.Init(_manager);
            Container.DeathScreenController.Init(_manager, battleController);
            Container.FollowPointer.Init(Container.MainCanvas, Container.MainCamera);
            Container.UiLightController.Init();
            Container.ConnectionController.Init(_manager);
            if (Container.HealerFollowPointer != null)
            {
                Container.HealerFollowPointer.Init(Container.MainCanvas, Container.MainCamera);
            }

            Canvas mainCanvas = _battleController.BattleUiController.Container.MainCanvas;
            Camera mainCamera = _battleController.BattleUiController.Container.MainCamera;
            Transform playerTransform = _battleController.LocationCharactersController.Characters[_battleController.Character].CachedTransform;
            SpeechController speechController = _battleController.BattleUiController.Container.SpeechController;
            FollowStats = new FollowStatsController(
                Container.FollowStatsContainer,
                _manager,
                playerTransform,
                speechController,
                mainCanvas,
                mainCamera);
            FollowStats.Activate();

            Container.CharacterSpeechController.Init(_manager, _battleController);
            _battleController.BattleUiModelView.UiSelection.Selected += OnUiSelectionChanged;
            _battleController.BattleUiModelView.OnGetCanvasEffectTransform += OnGetCanvasEffectTransform;

            _health = _battleController.Character.Stats.Get<LimitedResource>("health");
            _health.AmountChanged += OnHealthChanged;

            _tooltipManager = new TooltipManager(_manager, Container.TooltipViewContainer);
            _tooltipManager.Init();

            _locationNotificationManager = new LocationNotificationManager(_manager, Container);
            _locationNotificationManager.Init();

            _battlePassQuestMonitor = new BattlePassQuestMonitor(_manager, this);
            _challengesMonitor = new ChallengesMonitor(_manager, this);

            _playerNotificationController = new PlayerNotificationContorller(_manager, this);
            _playerNotificationController.Init();

            _questsNotificationController = new QuestsNotificationsController(_manager.EntityContext);
            _questsNotificationController.Activate();

            Container.ImpactVignetteController.Init(_manager);

            if (Platform.CurrentLdoePlatform == LdoePlatform.Pc)
            {
                LoadPcVersionUi(Container, manager, mainCanvas.transform, battleController.DialogsController);
            }

            CallInited();
        }

        private RectTransform OnGetCanvasEffectTransform()
        {
            return Container.EffectTransform;
        }

        private void OnHealthChanged(IResource resource, double oldvalue, double newvalue)
        {
            double current = _health.GetAmount();
            float max = (float)_health.Maximum;
            if (_isEnabled)
            {
                if (oldvalue <= newvalue || current / max >= 0.2f)
                {
                    return;
                }
            }
            else if (oldvalue <= newvalue)
            {
                return;
            }

            Container.DamageVignetteController.Show();
        }

        private void OnUiSelectionChanged(Selection<UiState> self, UiState oldItem, UiState newItem)
        {
            bool isMain = newItem == UiState.Main;
            _battleController.LocationCharactersController.Characters[_battleController.Character].UseTargetChecker.SetEnabled(isMain);
            EnableUi(isMain);
            if (!isMain)
            {
                _manager.SoundManager.PlaySound("sounds_builder_open_plan");
            }

            Container.BuilderUiController.Enable(!isMain);
        }

        private void LoadPcVersionUi(BattleUiContainer container, GameManager manager, Transform root, DialogsController dialogsController)
        {
            GameObject prefab = manager.LoadManager.GetLoader(LoaderType.Dialogs).Get<GameObject>("prefab_UI_PCPauseMenu");
            GameObject instance = UnityEngine.Object.Instantiate(prefab, root);
            instance.name = prefab.name;
            PcPauseMenuController controller = instance.GetComponent<PcPauseMenuController>();
            controller.Init(manager, dialogsController);
            container.PcPauseMenuController = controller;
        }

        public void FollowNotify(string text, NotifyHudType type, bool islLimited = false, string icon = null)
        {
            Notify notify = new Notify
            {
                Text = text,
                HudType = type,
                Icon = icon,
                IconColor = Color.white
            };
            FollowNotify(notify, islLimited);
        }

        public void FollowNotify(Notify notify, bool islLimited = false)
        {
            FollowStats.Notify(notify, islLimited);
        }

        public void FishingFollowNotify(string text, string icon, float mass, bool isRecord, int grade, float points, bool isFullNotification = true)
        {
            FollowStats.NotifyFish(text, icon, mass, isRecord, grade, points, isFullNotification);
        }

        public void ChestFishingFollowNotify(string text, string icon, float delay)
        {
            FollowStats.NotifyChest(text, icon, delay);
        }

        public void Notify(string text, NotifyHudType type, bool islLimited = false)
        {
            Container.NotificationController.Notify(text, type, islLimited);
        }

        public void Speech(Transform target, NotifyHudType type, NotifyHudPriority priority, string text, float duration = 2f, float offset = 2f, bool doTranslateTerm = true)
        {
            Container.SpeechController.ShowSpeech(target, type, priority, text, duration, offset, doTranslateTerm);
        }

        public void EnableUi(bool state)
        {
            _manager.ModelView.TooltipModelView.HideTooltip();
            if (state && _manager.Player.Character.IsDead)
            {
                return;
            }

            if (Container.MainUiController.IsInitialized)
            {
                Container.MainUiController.SetActiveState(state);
            }

            EnableUiParts(state);
        }

        public void EnableUiAnimate(bool state, float time)
        {
            if (Container.MainUiController.IsInitialized)
            {
                if (state)
                {
                    Container.MainUiController.AnimateShow(time);
                }
                else
                {
                    Container.MainUiController.AnimateHide(time);
                }
            }

            EnableUiParts(state);
        }

        public void EnableUiAnimate(bool state, float time, float delay)
        {
            if (Container.MainUiController.IsInitialized)
            {
                if (state)
                {
                    Container.MainUiController.AnimateShow(time, delay);
                }
                else
                {
                    Container.MainUiController.AnimateHide(time, delay);
                }
            }

            EnableUiParts(state);
        }

        private void EnableUiParts(bool state)
        {
            bool enabled = _battleController.BattleUiModelView.UiSelection.Item == UiState.Main && state;
            _isEnabled = enabled;

            IEither<bool, DpadController> dpad = Container.MainUiController.TryGetUiItem<DpadController>("dpad");
            if (dpad.IsRight)
            {
                dpad.AsRight.SetUiEnabled(enabled);
                dpad.AsRight.SetEnabled(enabled);
            }

            Container.EmotionsController.Container.Root.SetSafeActive(enabled);

            IEither<bool, MiniMapRenderer> miniMapRenderer = Container.MainUiController.TryGetUiItem<MiniMapRenderer>("mini_map_renderer");
            if (miniMapRenderer.IsRight)
            {
                miniMapRenderer.AsRight.FollowCharacter = enabled;
            }

            MiniMapEnabled(enabled);

            if (_battleController.ChatController != null)
            {
                _battleController.ChatController.UpdateViewState(enabled);
            }

            FollowStats.SetVisible(enabled);

            if (Container.HealerFollowPointer != null)
            {
                Container.HealerFollowPointer.SetEnable(enabled);
            }

            UiEnableChanged?.Invoke(enabled);
        }

        private void MiniMapEnabled(bool state)
        {
            IEither<bool, MinimapController> minimap = Container.MainUiController.TryGetUiItem<MinimapController>("mini_map_controller");
            if (minimap.IsRight)
            {
                minimap.AsRight.CachedGo.SetSafeActive(state);
            }
        }

        public void Update()
        {
            if (!InitedController)
            {
                return;
            }

            if (Container.MainUiController)
            {
                Container.MainUiController.CallUpdate();
            }

            FollowStats.Update(Time.deltaTime);
        }

        public void RegisterCanvasScalers(GameManager manager)
        {
            manager.ScreenResolutionScaler.Register(Container.MainCanvasScaler);
            manager.ScreenResolutionScaler.Register(Container.OverlayCanvasScaler);
            if (Container.HudCanvas != null)
            {
                manager.ScreenResolutionScaler.Register(Container.HudCanvas.GetComponent<CanvasScaler>());
            }
        }

        public override void Dispose()
        {
            _miniChatFit?.Dispose();
            _miniChatFit = null;

            _manager.ScreenResolutionScaler.Unregister(Container.MainCanvasScaler);
            _manager.ScreenResolutionScaler.Unregister(Container.OverlayCanvasScaler);
            if (Container.HudCanvas != null)
            {
                _manager.ScreenResolutionScaler.Unregister(Container.HudCanvas.GetComponent<CanvasScaler>());
            }

            if (_health != null)
            {
                _health.AmountChanged -= OnHealthChanged;
            }

            _manager.ModelView.CameraModelView.SetWorldCamera(null);

            _battlePassQuestMonitor?.Dispose();
            _battlePassQuestMonitor = null;

            _challengesMonitor?.Dispose();
            _challengesMonitor = null;

            _playerNotificationController.Dispose();
            _questsNotificationController.Deactivate();

            _battleController.BattleUiModelView.UiSelection.Selected -= OnUiSelectionChanged;
            _battleController.BattleUiModelView.OnGetCanvasEffectTransform -= OnGetCanvasEffectTransform;

            _manager.ModelView.DialogsModel.ClearOverlayDialogs();
            Container.OverlayDialogsController.Dispose();
            Container.EmotionsController.Dispose();
            Container.MainUiController.Dispose();
            Container.BuilderUiController.Dispose();
            Container.BuildButtonsController.Dispose();
            Container.NotificationController.Dispose();
            Container.SpeechController.Dispose();
            Container.DeathScreenController.Dispose();
            Container.FollowPointer.Dispose();
            Container.UiLightController.Dispose();
            if (Container.HealerFollowPointer != null)
            {
                Container.HealerFollowPointer.Dispose();
            }

            FollowStats.Deactivate();
            Container.CharacterSpeechController.Dispose();
            _manager.ModelView.DialogsModel.SetOverlayDialogs(null);
            Container.ConnectionController.Dispose();
            _tooltipManager.Dispose();
            _locationNotificationManager.Dispose();
            Container.TooltipViewContainer.Dispose();
            Container.ImpactVignetteController.Dispose();

            if (Platform.CurrentLdoePlatform == LdoePlatform.Pc)
            {
                Container.PcPauseMenuController.Dispose();
            }

            CallDisposed();
        }
    }
}

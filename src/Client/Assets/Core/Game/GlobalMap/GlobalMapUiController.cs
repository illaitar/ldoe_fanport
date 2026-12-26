// PORTED_CLASS: Assets.Core.Game.GlobalMap.GlobalMapUiController
using System;
using Assets.Core.Any;
using Assets.Core.Any.NotifyHud;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui;
using Assets.Core.Game.Battle.Gui.Tooltip;
using Assets.Core.Game.Battle.Location.SunLight;
using Assets.Core.Game.Dialogs;
using Assets.Core.Game.Dialogs.PcVersion;
using Assets.Core.Manager;
using Assets.Core.Models.QuestsNew.Notifications;
using Assets.Core.Models.Resources;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.GlobalMap
{
    public sealed class GlobalMapUiController : ControllerBase, IUiController
    {
        public GlobalMapUiContainer Container;

        private GameManager _manager;

        private TooltipManager _tooltipManager;

        private IExperienceResource _playerExperienceResource;

        private QuestsNotificationsController _questsNotificationController;

        // PORTED_RVA: 0x483cd8c
        public event Action<bool> UiEnableChanged;

        // PORTED_RVA: 0x483ceec
        public BlackVignetteController Vignette => null;

        // PORTED_RVA: 0x483cef4
        public DamageVignetteController DamageVignette => null;

        // PORTED_RVA: 0x4838800
        public Camera MapCamera => Container.MapCamera;

        // PORTED_RVA: 0x483cefc
        public Camera MainCamera => Container.MapCamera;

        // PORTED_RVA: 0x48387e8
        public Canvas MainCanvas => Container.MainCanvas;

        // PORTED_RVA: 0x483cf14
        public SunLightSystem SunLightSystem => null;

        // PORTED_RVA: 0x483cf1c
        public UiLightController UiLightController => Container.UiLightController;

        // PORTED_RVA: 0x483cf34
        public TooltipManager TooltipManager => _tooltipManager;

        // PORTED_RVA: 0x483417c
        public void Init(GameManager manager, GlobalMapController mapController)
        {
            _manager = manager;
            _manager.ModelView.CameraModelView.GlobalMapUiCamera = Container.MainCanvas.worldCamera;
            RegisterCanvasScalers(_manager);
            _manager.ModelView.DialogsModel.SetOverlayDialogs(Container.OverlayDialogsController);
            Container.OverlayDialogsController.Init(_manager, mapController);
            Container.NotificationController.Init(_manager);
            Container.MainUiController = Container.MainUiControllerSelector.Select<GlobalMainUiController>(_manager.EntityContext);
            Container.MainUiController.Init(_manager, mapController);
            Container.MapPointersController.Init(_manager, Container);
            _tooltipManager = new TooltipManager(_manager, Container.TooltipViewContainer);
            _tooltipManager.Init();
            Container.GoInButtonController.Init(_manager, null);
            Container.GoInButtonController.Setup(mapController, Container.MainCanvas, Container.MapCamera);
            Container.SpeedUpButtonController.Init(_manager, mapController, Container.MainCanvas, Container.MapCamera);
            Container.ConnectionController.Init(_manager);
            _questsNotificationController = new QuestsNotificationsController(_manager.EntityContext);
            _questsNotificationController.Activate();
            _playerExperienceResource = _manager.Player.Resources.Get<IExperienceResource>("experience");
            _playerExperienceResource.LevelChanged += OnPlayerLevelChanged;
            if (Platform.CurrentLdoePlatform == LdoePlatform.Pc)
            {
                LoadPcVersionUi(Container, _manager, Container.MainCanvas.transform, mapController.DialogsController);
            }
            SunLightSystem.SetEnvironmentColors(FixedSunLightSystemData.FixedSkyColor, FixedSunLightSystemData.FixedEquatorColor, FixedSunLightSystemData.FixedGroundColor);
        }

        // PORTED_RVA: 0x483cf3c
        private static void LoadPcVersionUi(GlobalMapUiContainer container, GameManager manager, Transform root, DialogsController dialogsController)
        {
            GameObject prefab = manager.LoadManager.GetLoader(LoaderType.Dialogs).Get<GameObject>("prefab_UI_PCPauseMenu");
            GameObject instance = UnityEngine.Object.Instantiate(prefab, root);
            instance.name = prefab.name;
            PcPauseMenuController controller = instance.GetComponent<PcPauseMenuController>();
            controller.Init(manager, dialogsController);
            container.PcPauseMenuController = controller;
        }

        // PORTED_RVA: 0x483d098
        public void FollowNotify(string text, NotifyHudType type, bool islLimited = false, string icon = null)
        {
            Container.NotificationController.Notify(text, type, islLimited);
        }

        // PORTED_RVA: 0x483d0c0
        public void Notify(string text, NotifyHudType type, bool islLimited = false)
        {
            Container.NotificationController.Notify(text, type, islLimited);
        }

        // PORTED_RVA: 0x483d0e8
        public void EnableUi(bool state)
        {
            _manager.ModelView.TooltipModelView.HideTooltip();
            UiEnableChanged?.Invoke(state);
        }

        // PORTED_RVA: 0x483d14c
        public void EnableUiAnimate(bool enable, float time)
        {
            EnableUi(enable);
        }

        // PORTED_RVA: 0x483d150
        private void OnPlayerLevelChanged(IResource resource, int oldvalue, int newvalue)
        {
            _manager.SoundManager.PlaySound("sounds_character_level_up");
        }

        // PORTED_RVA: 0x4831178
        public void RegisterCanvasScalers(GameManager manager)
        {
            manager.ScreenResolutionScaler.Register(Container.MainCanvasScaler);
            manager.ScreenResolutionScaler.Register(Container.PointsCanvasScaler);
            manager.ScreenResolutionScaler.Register(Container.OverlayCanvasScaler);
            if (Container.HudCanvas != null)
            {
                manager.ScreenResolutionScaler.Register(Container.HudCanvas.GetComponent<CanvasScaler>());
            }
        }

        // PORTED_RVA: 0x483d1ac
        public override void Dispose()
        {
            _manager.ScreenResolutionScaler.Unregister(Container.MainCanvasScaler);
            _manager.ScreenResolutionScaler.Unregister(Container.PointsCanvasScaler);
            _manager.ScreenResolutionScaler.Unregister(Container.OverlayCanvasScaler);
            if (Container.HudCanvas != null)
            {
                _manager.ScreenResolutionScaler.Unregister(Container.HudCanvas.GetComponent<CanvasScaler>());
            }
            _manager.ModelView.CameraModelView.GlobalMapUiCamera = null;
            _playerExperienceResource.LevelChanged -= OnPlayerLevelChanged;
            Container.MapPointersController.Dispose();
            Container.NotificationController.Dispose();
            Container.MainUiController.Dispose();
            Container.GoInButtonController.Dispose();
            Container.SpeedUpButtonController.Dispose();
            _manager.ModelView.DialogsModel.ClearOverlayDialogs();
            Container.OverlayDialogsController.Dispose();
            _manager.ModelView.DialogsModel.SetOverlayDialogs(null);
            Container.ConnectionController.Dispose();
            _tooltipManager.Dispose();
            Container.TooltipViewContainer.Dispose();
            _questsNotificationController.Deactivate();
            if (Platform.CurrentLdoePlatform == LdoePlatform.Pc)
            {
                Container.PcPauseMenuController.Dispose();
            }
        }

        // PORTED_RVA: 0x483d560
        public GlobalMapUiController()
        {
        }
    }
}

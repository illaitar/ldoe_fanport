// PORTED_CLASS: Assets.Core.Game.GlobalMap.GlobalMapUiContainer
using Assets.Core.Any.NotifyHud;
using Assets.Core.Any.PrefabInstanceVariantSelector;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons.Settings;
using Assets.Core.Game.Battle.Gui.Tooltips;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Game.Dialogs.PcVersion;
using Assets.Core.Game.GlobalMap.MapUI.Buttons.GoInButton;
using Assets.Core.Game.GlobalMap.MapUI.Buttons.SpeedUpButton;
using Assets.Core.Game.GlobalMap.MapUI.Pointers;
using Assets.Core.Sync.Views;
using Core.Sync.Views.Chat;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.GlobalMap
{
    public class GlobalMapUiContainer : MonoBehaviour
    {
        [Space]
        public Camera MapCamera;

        public Transform CameraSystemTransform;

        public CameraDrag MapCameraDrag;

        [Space]
        public Canvas HudCanvas;

        public Canvas MainCanvas;

        public Canvas OverlayCanvas;

        [Space]
        public CanvasScaler MainCanvasScaler;

        public CanvasScaler PointsCanvasScaler;

        public CanvasScaler OverlayCanvasScaler;

        [Space]
        public NotificationController NotificationController;

        [Space]
        public OverlayDialogsController OverlayDialogsController;

        public GlobalMainUiController MainUiController;

        public PrefabVariantSelector MainUiControllerSelector;

        [Space]
        public TooltipViewContainer TooltipViewContainer;

        [Space]
        public MapPointersController MapPointersController;

        [Space]
        public SpeedUpButtonController SpeedUpButtonController;

        [Space]
        public GoInButtonController GoInButtonController;

        public UiLightController UiLightController;

        public ConnectionController ConnectionController;

        [Space]
        [Header("Chat")]
        public SideChatView SideChatView;

        [Space]
        [Header(null)]
        public SideNotificationView NotificationView;

        public PcPauseMenuController PcPauseMenuController;

        // PORTED_RVA: 0x483cd84
        public GlobalMapUiContainer()
        {
        }
    }
}

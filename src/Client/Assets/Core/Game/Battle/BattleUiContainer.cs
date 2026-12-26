// PORTED_CLASS: Assets.Core.Game.Battle.BattleUiContainer
using Assets.Core.Any;
using Assets.Core.Any.NotifyHud;
using Assets.Core.Any.PrefabInstanceVariantSelector;
using Assets.Core.Any.SpeechHud;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Game.Battle.Gui;
using Assets.Core.Game.Battle.Gui.BuilderUI;
using Assets.Core.Game.Battle.Gui.BuilderUI.BuildButtons;
using Assets.Core.Game.Battle.Gui.Fishing;
using Assets.Core.Game.Battle.Gui.MainUI;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons.Settings;
using Assets.Core.Game.Battle.Gui.MainUI.DeathScreen;
using Assets.Core.Game.Battle.Gui.MainUI.Emotions;
using Assets.Core.Game.Battle.Gui.MainUI.StatusBar;
using Assets.Core.Game.Battle.Gui.Tooltips;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Game.Dialogs.PcVersion;
using Core.Sync.Views.Chat;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Battle
{
    public class BattleUiContainer : MonoBehaviour
    {
        [Space]
        public Camera MainCamera;

        [Space]
        public Canvas HudCanvas;
        public Canvas MainCanvas;
        public Canvas OverlayCanvas;

        [Space]
        public CanvasScaler MainCanvasScaler;
        public CanvasScaler OverlayCanvasScaler;

        [Space]
        public UiController MainUiController;
        public PrefabVariantSelector MainUiControllerVariantSelector;

        [Space]
        public Transform WallMainScreenRoot;

        [Space]
        public CharacterSpeechController CharacterSpeechController;
        public BuilderUiController BuilderUiController;
        public BuildButtonsController BuildButtonsController;
        public EmotionsController EmotionsController;
        public TooltipViewContainer TooltipViewContainer;
        public NotificationController NotificationController;
        public SpeechController SpeechController;
        public DeathScreenController DeathScreenController;

        [Space]
        public BlackVignetteController BlackVignetteController;
        public DamageVignetteController DamageVignetteController;
        public ImpactVignetteController ImpactVignetteController;

        [Space]
        public OverlayDialogsController OverlayDialogsController;

        [Space]
        public FollowPointer FollowPointer;
        public FollowPointer HealerFollowPointer;

        [Space]
        public StatusContainer FollowStatsContainer;

        [Space]
        public UiLightController UiLightController;
        public ConnectionController ConnectionController;
        public FishingUiController FishingUiController;
        public PcPauseMenuController PcPauseMenuController;

        [Space]
        [Header("Sync")]
        public SideChatView SideChatView;
        public MiniChatView MiniChatView;

        public RectTransform EffectTransform;

        // PORTED_RVA: 0x4a09f44
        public BattleUiContainer()
        {
        }
    }
}

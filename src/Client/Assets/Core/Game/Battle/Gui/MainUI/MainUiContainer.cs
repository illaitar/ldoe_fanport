// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.MainUiContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any.Tween;
using Assets.Core.Game.Battle.Gui.MainUI.Buffs;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons.CalendarButton;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons.SeasonButton;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons.Settings;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons.StoreButton;
using Assets.Core.Game.Battle.Gui.MainUI.CalendarEvents;
using Assets.Core.Game.Battle.Gui.MainUI.DangerLevelBar;
using Assets.Core.Game.Battle.Gui.MainUI.Dpad;
using Assets.Core.Game.Battle.Gui.MainUI.Durability;
using Assets.Core.Game.Battle.Gui.MainUI.EventTimer;
using Assets.Core.Game.Battle.Gui.MainUI.ExperienceBar;
using Assets.Core.Game.Battle.Gui.MainUI.HealthBar;
using Assets.Core.Game.Battle.Gui.MainUI.Minimap;
using Assets.Core.Game.Battle.Gui.MainUI.QuestScore;
using Assets.Core.Game.Battle.Location.MiniMap;
using Assets.Core.Game.Dialogs;
using Assets.Core.Game.Dialogs.Challenges;
using Assets.Core.Game.Dialogs.Coop;
using Assets.Core.Game.Dialogs.Inbox;
using Assets.Core.Game.Dialogs.OverlayDialogs.DailyLogin.DialogButton;
using Assets.Core.Game.Dialogs.Raids;
using Assets.Core.Game.Dialogs.Subscriptions;
using Assets.Core.Game.Dialogs.TrophyRoad;
using Assets.Core.Game.UI.State;
using Assets.Core.Models.Dialogs;
using Assets.Core.Models.QuestsNew.View;
using Assets.Core.Sync.Views;
using Assets.Core.Sync.Views.Party;
using Assets.Core.Sync.Views.Social;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.MainUI
{
    public class MainUiContainer : MonoBehaviour
    {
        public GameObject RootGo;
        public CanvasGroup MainUiCanvasGroup;
        [SpaceAttribute]
        public AlphaAnimation RootAnimation;
        [SpaceAttribute]
        public AutoUseController AutoUseContoller;
        public BuilderButtonContoller BuilderButtonContoller;
        public QuickButtonController QuickButtonController;
        public QuickButtonController SecondQuickButtonController;
        public UseController UseController;
        public SneakController SneakController;
        public AttackController AttackController;
        public WeaponPerkController WeaponPerkController;
        public SkillButtonController SkillButtonController;
        public RobodogModeButtonController RobodogModeButtonController;
        public CompanionModeButtonController CompanionModeButtonController;
        public CompanionModeButtonController CompanionRidingModeButtonController;
        public CompanionAbilityButtonController CompanionAbilityButtonController;
        public CompanionUseButtonController CompanionUseButtonController;
        [SpaceAttribute]
        public CraftButtonController CraftButtonContoller;
        public InventoryButtonController InventoryButtonContoller;
        public StoreButtonController StoreButtonController;
        public SeasonButtonController SeasonButtonController;
        public CalendarButtonController CalendarButtonController;
        [SpaceAttribute]
        [HeaderAttribute("Divider")]
        public UiButtonControllerBase[] ButtonsToListen;
        public StateGroup VisibilityStateGroup;
        [SpaceAttribute]
        public UiButtonControllerBase[] EventsButtonsToListen;
        public StateElementBase EventsSeparatorVisibilityStateGroup;
        public GameObject EventsParentGo;
        [SpaceAttribute]
        public HealthController HealthController;
        public HealthController EnemyHealthController;
        public ExperienceController ExperienceController;
        public SettingsController SettingsController;
        public ChallengesButtonController ChallengesButtonController;
        public SocialButtonController SocialButtonController;
        public TournamentButtonController TournamentButtonController;
        public MinimapController MinimapController;
        public DangerLevelBarController DangerLevelBarController;
        public EventButtonController EventButtonController;
        public InboxButton InboxButton;
        public TrophyRoadButton TrophyRoadButton;
        public EndGameShopButtonController EndGameShopButton;
        public SwitchBaseButtonController SwitchBaseButtonController;
        public DailyLoginButtonController DailyLoginButton;
        public BestiaryButtonController BestiaryButton;
        public SubscriptionButtonController SubscriptionsButton;
        [SpaceAttribute]
        public DurabilityController DurabilityController;
        [SpaceAttribute]
        public QuestScoreController QuestScoreController;
        [SpaceAttribute]
        public GameObject NotificationsRoot;
        [SpaceAttribute]
        public BikeStatusController BikeStatusController;
        public LevelUpButtonController LevelUpButtonController;
        public DangerLevelButtonController DangerLevelButtonController;
        public BuffsStatusController BuffsStatusController;
        public BuffDescriptionsController BuffDescriptionsController;
        [SpaceAttribute]
        public MiniMapRenderer MiniMapRenderer;
        public MeshRenderer RadarRenderer;
        [SpaceAttribute]
        public GameObject RidingModeRootGo;
        public GameObject NormalModeRootGo;
        [SpaceAttribute]
        public UseController RidingModeUseButtonController;
        public TransportControlButtonsController TransportControlButtonsController;
        public BuilderEventPointsController BuilderEventPointsController;
        public EventTimerController EventTimerController;
        [SpaceAttribute]
        public RadiationAmountController RadiationAmountController;
        [SpaceAttribute]
        public QuestsListViewController QuestsListViewController;
        [SpaceAttribute]
        public CurrenciesUiContainer CurrenciesUiContainer;
        public DpadController DpadController;
        public RectTransform SecondaryButtonsPanel;
        [SpaceAttribute]
        public RfmOfferButtonController RfmButton;
        public StateElementBase NotificationPanelState;
        [SpaceAttribute]
        public CalendarEventsButtonsContainer CalendarEventsContainer;
        [SpaceAttribute]
        [HeaderAttribute("Sync")]
        public MainScreenPartyView PartyView;
        public SideNotificationView NotificationView;
        public CoopJoinPartyButtonContainer CoopPartyJoinButtonContainer;
        [SpaceAttribute]
        [HeaderAttribute("Grow Fund")]
        public GrowFundButtonController GrowFundButtonController;
        public Transform DungerLevelContainer;

        // PORTED_RVA: 0x4cc813c
        public MainUiContainer()
        {
        }
    }
}

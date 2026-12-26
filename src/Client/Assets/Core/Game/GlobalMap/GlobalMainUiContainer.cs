// PORTED_CLASS: Assets.Core.Game.GlobalMap.GlobalMainUiContainer
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons.CalendarButton;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons.SeasonButton;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons.Settings;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons.StoreButton;
using Assets.Core.Game.Battle.Gui.MainUI.CalendarEvents;
using Assets.Core.Game.Battle.Gui.MainUI.Currency;
using Assets.Core.Game.Dialogs;
using Assets.Core.Game.Dialogs.Challenges;
using Assets.Core.Game.Dialogs.Coop;
using Assets.Core.Game.Dialogs.Inbox;
using Assets.Core.Game.Dialogs.OverlayDialogs.DailyLogin.DialogButton;
using Assets.Core.Game.Dialogs.Raids;
using Assets.Core.Game.Dialogs.Subscriptions;
using Assets.Core.Game.Dialogs.TrophyRoad;
using Assets.Core.Game.GlobalMap.EnergyBar;
using Assets.Core.Game.GlobalMap.FuelBar;
using Assets.Core.Game.GlobalMap.MapUI.Buttons.DestinationInfo;
using Assets.Core.Game.GlobalMap.MapUI.Buttons.GuildButton;
using Assets.Core.Game.UI.State;
using Assets.Core.Models.Dialogs;
using Assets.Core.Models.QuestsNew.View;
using Assets.Core.Sync.Views.Social;
using UnityEngine;

namespace Assets.Core.Game.GlobalMap
{
    public class GlobalMainUiContainer : MonoBehaviour
    {
        [Space]
        public CraftButtonController CraftButtonContoller;

        public InventoryButtonController InventoryButtonContoller;

        public SettingsController SettingsController;

        public EnergyController EnergyController;

        public FuelBarController FuelBarController;

        public CurrencyController CurrencyController;

        public StoreButtonController StoreButtonController;

        public SeasonButtonController SeasonButtonController;

        public CalendarButtonController CalendarButtonController;

        public DestinationInfoController DestinationInfoController;

        public DangerLevelButtonController DangerLevelButtonController;

        public GuildButtonController GuildButtonController;

        public SocialButtonController SocialButtonController;

        public TournamentButtonController TournamentButtonController;

        public SwitchCharacterButtonController SwitchCharacterButtonController;

        public ChallengesButtonController ChallengesButtonController;

        public EventButtonController EventButtonController;

        public InboxButton InboxButton;

        public TrophyRoadButton TrophyRoadButton;

        public EndGameShopButtonController EndGameShopButton;

        public RfmOfferButtonController RfmButton;

        public DailyLoginButtonController DailyLoginButton;

        public BestiaryButtonController BestiaryButton;

        public SubscriptionButtonController SubscriptionsButton;

        public QuestsListViewController QuestsListViewController;

        public CoopJoinPartyButtonContainer CoopPartyJoinButtonContainer;

        [Space]
        public CalendarEventsButtonsContainer CalendarEventsContainer;

        [Space]
        [Header("Divider")]
        public UiButtonControllerBase[] EventsButtonsToListen;

        public StateElementBase EventsSeparatorVisibilityStateGroup;

        public GameObject EventsParentGo;

        [Space]
        [Header("Grow Fund")]
        public GrowFundButtonController GrowFundButtonController;

        public Transform DungerLevelContainer;

        // PORTED_RVA: 0x482b83c
        public GlobalMainUiContainer()
        {
        }
    }
}

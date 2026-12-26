// PORTED_CLASS: Assets.Core.Game.GlobalMap.GlobalMainUiController
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Game.Battle.Gui.MainUI.CalendarEvents;
using Assets.Core.Game.Battle.Utils;
using Assets.Core.Game.Dialogs.Coop;
using Assets.Core.Manager;
using Assets.Core.Models.QuestsNew.View;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Transport;
using Extensions;

namespace Assets.Core.Game.GlobalMap
{
    public class GlobalMainUiController : ControllerBase
    {
        public GlobalMainUiContainer Container;

        private GameManager _manager;

        private readonly List<IResource> _rideResources = new List<IResource>();

        private CoopJoinPartyButtonController _joinPartyButtonController;

        private CalendarEventsButtonsController _calendarPriorityEventsButtonsController;

        // PORTED_RVA: 0x482b844
        public void Init(GameManager manager, GlobalMapController globalMapController)
        {
            _manager = manager;
            Container.InventoryButtonContoller.Init(_manager, null);
            Container.CraftButtonContoller.Init(_manager, null);
            if (Container.SettingsController != null)
            {
                Container.SettingsController.Init(_manager, null);
            }
            Container.RfmButton.Init(_manager, null);
            Container.SocialButtonController.Init(_manager, null);
            Container.TournamentButtonController.Init(_manager, null);
            Container.EnergyController.Init(_manager);
            Container.FuelBarController.Init(_manager);
            Container.CurrencyController.Init(_manager, "auto_tokens", string.Empty, _manager.References.ContentViews["auto_tokens_shop_pack"].Name);
            Container.StoreButtonController.Init(_manager, null);
            Container.SeasonButtonController.Init(_manager, null);
            Container.CalendarButtonController.Init(_manager, null);
            Container.GuildButtonController.Init(_manager, null);
            Container.DestinationInfoController.Init(_manager, globalMapController.GlobalMapUiController.Container.MapCameraDrag);
            Container.DangerLevelButtonController.Init(_manager);
            Container.SwitchCharacterButtonController.Init(manager, null);
            Container.ChallengesButtonController.Init(manager);
            Container.EventButtonController.Init(_manager, null);
            ABTestUtility.CheckABTest(_manager, "inbox_button_ab_test", () =>
            {
                Container.InboxButton.gameObject.SetSafeActive(true);
                Container.InboxButton.Init(_manager, null);
            }, () =>
            {
                Container.InboxButton.gameObject.SetSafeActive(false);
            });
            ABTestUtility.CheckABTest(_manager, "grow_fund_button_ab_test", () =>
            {
                Container.GrowFundButtonController.Init(_manager, null);
                Container.DangerLevelButtonController.transform.SetParent(Container.DungerLevelContainer, false);
                Container.DangerLevelButtonController.transform.SetAsFirstSibling();
            });
            Container.TrophyRoadButton.Init(_manager, null);
            Container.EndGameShopButton.Init(_manager, null);
            Container.DailyLoginButton.Init(_manager, null);
            Container.BestiaryButton.Init(_manager, null);
            Container.SubscriptionsButton.Init(_manager, null);
            Container.QuestsListViewController.Init(_manager, QuestsListContext.GlobalMap);
            _joinPartyButtonController = new CoopJoinPartyButtonController(_manager, Container.CoopPartyJoinButtonContainer);
            _joinPartyButtonController.Activate();
            _calendarPriorityEventsButtonsController = new CalendarEventsButtonsController(_manager, Container.CalendarEventsContainer, string.Empty);
            _calendarPriorityEventsButtonsController.Activate();
            AttachGlobalMapTransportChanged();
            InitDividers();
        }

        // PORTED_RVA: 0x482c310
        private void InitDividers()
        {
            AttachDividers();
            CheckEventsDividerVisibility();
        }

        // PORTED_RVA: 0x482be1c
        private void AttachGlobalMapTransportChanged()
        {
            foreach (TransportModel transport in _manager.Player.Transport.GetAllTransport())
            {
                IResource rideResource = transport.Resources.Get<IResource>("motorcycle_ride");
                rideResource.AmountChanged += OnCurrentTransportChange;
                _rideResources.Add(rideResource);
            }
            Container.EnergyController.Attach();
        }

        // PORTED_RVA: 0x482c558
        private void DetachGlobalMapTransportChanged()
        {
            foreach (IResource rideResource in _rideResources)
            {
                rideResource.AmountChanged -= OnCurrentTransportChange;
            }
            _rideResources.Clear();
            Container.EnergyController.Detach();
        }

        // PORTED_RVA: 0x482c328
        private void AttachDividers()
        {
            UiButtonControllerBase[] eventsButtonsToListen = Container.EventsButtonsToListen;
            for (int i = 0; i < eventsButtonsToListen.Length; i++)
            {
                eventsButtonsToListen[i].OnVisibleChangeEvent += UIEventsButtonOnVisibleChangeEvent;
            }
        }

        // PORTED_RVA: 0x482c7b0
        private void DetachDividers()
        {
            UiButtonControllerBase[] eventsButtonsToListen = Container.EventsButtonsToListen;
            for (int i = 0; i < eventsButtonsToListen.Length; i++)
            {
                eventsButtonsToListen[i].OnVisibleChangeEvent -= UIEventsButtonOnVisibleChangeEvent;
            }
        }

        // PORTED_RVA: 0x482c894
        private void OnCurrentTransportChange(IResource resource, double oldvalue, double newvalue)
        {
            Container.FuelBarController.SetupModel();
        }

        // PORTED_RVA: 0x482c8b8
        private void UIEventsButtonOnVisibleChangeEvent(object sender, bool state)
        {
            CheckEventsDividerVisibility();
        }

        // PORTED_RVA: 0x482c40c
        private void CheckEventsDividerVisibility()
        {
            bool anyVisible = Container.EventsButtonsToListen.Any((UiButtonControllerBase uiButtonControllerBase) => uiButtonControllerBase.IsVisible);
            Container.EventsSeparatorVisibilityStateGroup.State = anyVisible ? 1 : 0;
            Container.EventsParentGo.SetSafeActive(anyVisible);
        }

        // PORTED_RVA: 0x482c8bc
        public override void Dispose()
        {
            Container.InboxButton.DetachLongLivedSubscriptions();
            Container.TrophyRoadButton.DetachLongLivedSubscriptions();
            Container.InboxButton.Dispose();
            Container.TrophyRoadButton.Dispose();
            Container.InventoryButtonContoller.Dispose();
            Container.CraftButtonContoller.Dispose();
            if (Container.SettingsController != null)
            {
                Container.SettingsController.Dispose();
            }
            Container.RfmButton.Dispose();
            Container.SocialButtonController.Dispose();
            Container.TournamentButtonController.Dispose();
            Container.EnergyController.Dispose();
            Container.FuelBarController.Dispose();
            Container.CurrencyController.Dispose();
            Container.StoreButtonController.Dispose();
            Container.SeasonButtonController.Dispose();
            Container.CalendarButtonController.Dispose();
            Container.GuildButtonController.Dispose();
            Container.DestinationInfoController.Dispose();
            Container.DangerLevelButtonController.Dispose();
            Container.SwitchCharacterButtonController.Dispose();
            Container.ChallengesButtonController.Dispose();
            Container.EventButtonController.Dispose();
            ABTestUtility.CheckABTest(_manager, "grow_fund_button_ab_test", () =>
            {
                Container.GrowFundButtonController.Dispose();
            });
            Container.EndGameShopButton.Dispose();
            Container.DailyLoginButton.Dispose();
            Container.BestiaryButton.Dispose();
            Container.SubscriptionsButton.Dispose();
            Container.QuestsListViewController.Dispose();
            _joinPartyButtonController.Deactivate();
            _calendarPriorityEventsButtonsController.Deactivate();
            DetachGlobalMapTransportChanged();
            Container.gameObject.SetSafeActive(false);
            DetachDividers();
        }

        // PORTED_RVA: 0x482cc9c
        public GlobalMainUiController()
        {
        }
    }
}

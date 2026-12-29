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
            // DISABLED_SCOPE: Shop, Seasons, Calendar, RFM, Subscriptions, Coop, Social, Challenges buttons hidden in offline mode
            Container.RfmButton?.gameObject.SetSafeActive(false);
            Container.SocialButtonController?.gameObject.SetSafeActive(false);
            Container.TournamentButtonController?.gameObject.SetSafeActive(false);
            Container.EnergyController.Init(_manager);
            Container.FuelBarController.Init(_manager);
            Container.CurrencyController.Init(_manager, "auto_tokens", string.Empty, _manager.References.ContentViews["auto_tokens_shop_pack"].Name);
            Container.StoreButtonController?.gameObject.SetSafeActive(false);
            Container.SeasonButtonController?.gameObject.SetSafeActive(false);
            Container.CalendarButtonController?.gameObject.SetSafeActive(false);
            Container.GuildButtonController?.gameObject.SetSafeActive(false);
            Container.DestinationInfoController.Init(_manager, globalMapController.GlobalMapUiController.Container.MapCameraDrag);
            Container.DangerLevelButtonController.Init(_manager);
            if (Container.SwitchCharacterButtonController != null)
            {
                UnityEngine.Transform swTr = Container.SwitchCharacterButtonController.transform;
                UnityEngine.GameObject swRoot = (swTr.parent != null && swTr.parent.name == "ButtonSwitchCharacters")
                    ? swTr.parent.gameObject
                    : swTr.gameObject;
                swRoot.SetSafeActive(false);
            }
            Container.ChallengesButtonController?.gameObject.SetSafeActive(false);
            Container.EventButtonController?.gameObject.SetSafeActive(false);
            Container.InboxButton?.gameObject.SetSafeActive(false);
            Container.GrowFundButtonController?.gameObject.SetSafeActive(false);
            Container.TrophyRoadButton?.gameObject.SetSafeActive(false);
            Container.EndGameShopButton?.gameObject.SetSafeActive(false);
            Container.DailyLoginButton?.gameObject.SetSafeActive(false);
            Container.CurrencyController?.gameObject.SetSafeActive(false);
            Container.BestiaryButton?.Init(_manager, null);
            Container.SubscriptionsButton?.gameObject.SetSafeActive(false);
            Container.QuestsListViewController.Init(_manager, QuestsListContext.GlobalMap);
            Container.CoopPartyJoinButtonContainer?.gameObject.SetSafeActive(false);
            Container.CalendarEventsContainer?.gameObject.SetSafeActive(false);
            HideOrphanBottomBarSeparators();
            AttachGlobalMapTransportChanged();
            InitDividers();
        }

        private void HideOrphanBottomBarSeparators()
        {
            UnityEngine.Transform buttonsRoot = Container.CraftButtonContoller != null
                ? Container.CraftButtonContoller.transform.parent
                : null;
            if (buttonsRoot == null)
            {
                return;
            }
            for (int i = 0; i < buttonsRoot.childCount; i++)
            {
                UnityEngine.Transform child = buttonsRoot.GetChild(i);
                if (child != null && (child.name == "Separator" || child.name.StartsWith("ImgSeparator")))
                {
                    child.gameObject.SetSafeActive(false);
                }
            }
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
            bool anyVisible = Container.EventsButtonsToListen != null
                && Container.EventsButtonsToListen.Any((UiButtonControllerBase uiButtonControllerBase) => uiButtonControllerBase != null && uiButtonControllerBase.IsVisible);
            if (Container.EventsSeparatorVisibilityStateGroup != null)
            {
                Container.EventsSeparatorVisibilityStateGroup.State = anyVisible ? 1 : 0;
            }
            if (Container.EventsParentGo != null)
            {
                Container.EventsParentGo.SetSafeActive(anyVisible);
            }
        }

        // PORTED_RVA: 0x482c8bc
        public override void Dispose()
        {
            Container.TrophyRoadButton?.DetachLongLivedSubscriptions();
            Container.TrophyRoadButton?.Dispose();
            Container.InventoryButtonContoller.Dispose();
            Container.CraftButtonContoller.Dispose();
            if (Container.SettingsController != null)
            {
                Container.SettingsController.Dispose();
            }
            Container.EnergyController.Dispose();
            Container.FuelBarController.Dispose();
            Container.CurrencyController.Dispose();
            Container.DestinationInfoController.Dispose();
            Container.DangerLevelButtonController.Dispose();
            if (Container.DailyLoginButton != null && Container.DailyLoginButton.InitedController)
            {
                Container.DailyLoginButton.Dispose();
            }
            Container.BestiaryButton?.Dispose();
            Container.QuestsListViewController.Dispose();
            _joinPartyButtonController?.Deactivate();
            _calendarPriorityEventsButtonsController?.Deactivate();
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

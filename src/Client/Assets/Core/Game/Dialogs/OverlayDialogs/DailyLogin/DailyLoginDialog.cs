// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.DailyLogin.DailyLoginDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.OverlayDialogs.DailyLogin
{
    public class DailyLoginDialog : global::Assets.Core.Game.Dialogs.ModalDialogController
    {
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Dialogs.OverlayDialogs.DailyLogin.DailyLoginDialogContainer _container;
        private global::Assets.Core.Game.Dialogs.EventCalendar.Events.CalendarPanel.AllEventsPanelDateConverter _dateConverter;
        private global::Assets.Core.Game.Dialogs.OverlayDialogs.DailyLogin.DailyLoginModel _model;
        private global::Assets.Core.Game.Dialogs.AdsButtonController _adsButtonController;
        private global::Assets.Core.Any.SimpleCancellationToken _adsButtonClickCancellationToken;
        private global::Assets.Core.Game.Shop.Payment.IPayment _skipDayPayment;
        private const int FewWeeksCount = 3;

        // PORTED_RVA: 0x4f97ad4
        protected override void OnInit()
        {
            base.OnInit();
            _model = _manager.Player.DailyLogin;
            _dateConverter = new global::Assets.Core.Game.Dialogs.EventCalendar.Events.CalendarPanel.AllEventsPanelDateConverter(_manager.References.ContentViews["date_format_description"].ParamsNode);
            InitAdsButton();
            UpdateHeader();
            UpdateDates();
            UpdateButtonsView();
            InitWeeks(_model.CurrentSetList);
            InitPayment(_model.CurrentSetList);
            _container.ClaimButton.onClick.AddListener(OnClaimButtonClick);
            _container.BuyForCoinsButton.onClick.AddListener(OnBuyForCoinsButtonClick);
            _model.CurrentSetListUpdated += OnRewardSetListUpdated;
            _model.CheckedDaysIncreased += OnCheckedDaysIncreased;
            _model.PeriodChanged += OnPeriodChanged;
        }

        // PORTED_RVA: 0x4f98a00
        private void OnPeriodChanged()
        {
            UpdateButtonsView();
        }

        // PORTED_RVA: 0x4f98a04
        private void OnCheckedDaysIncreased()
        {
            UpdateButtonsView();
        }

        // PORTED_RVA: 0x4f98a08
        private void OnRewardSetListUpdated()
        {
            Hide();
            ShowEndEventNotify();
        }

        // PORTED_RVA: 0x4f98a24
        private void ShowEndEventNotify()
        {
            global::Assets.Core.Game.Dialogs.OverlayDialogs.CustomNotifyDialog dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<global::Assets.Core.Game.Dialogs.OverlayDialogs.CustomNotifyDialog>("event_notify_dialog");
            dialog.Setup(_model.ViewDescription.ExpiredNotifyContentId);
            dialog.Show();
        }

        // PORTED_RVA: 0x4f9842c
        private void InitPayment(global::Assets.Core.Models.DailyLogin.IDailyLoginRewardsSetList currentRewardsSetList)
        {
            if (currentRewardsSetList.SkipDayPayment == null)
            {
                return;
            }
            _skipDayPayment = global::Assets.Core.Factory.FactoryManager.Factory.Build<global::Assets.Core.Game.Shop.Payment.IPayment>(
                currentRewardsSetList.SkipDayPayment.Type,
                new object[] { _manager, currentRewardsSetList.SkipDayPayment });
            _skipDayPayment.Init();
            _container.SkipDayPrice.text = ((int)_skipDayPayment.PriceAmount).ToString();
            _container.SkipDayPriceIcon.sprite = _manager.LoadManager.GetSprite(_skipDayPayment.PriceIcon);
        }

        // PORTED_RVA: 0x4f981d0
        private void InitWeeks(global::Assets.Core.Models.DailyLogin.IDailyLoginRewardsSetList currentSetList)
        {
            int count = global::System.Math.Min(currentSetList.Weeks.Count, _container.Weeks.Count);
            if (count < 0)
            {
                count = 0;
            }
            for (int i = 0; i < count; i++)
            {
                _container.Weeks[i].Init(_manager, currentSetList.Weeks[i]);
            }
            _container.SetBuyButtonsState(count > FewWeeksCount);
        }

        // PORTED_RVA: 0x4f97dbc
        private void InitAdsButton()
        {
            _adsButtonClickCancellationToken = new global::Assets.Core.Any.SimpleCancellationToken();
            _adsButtonController = new global::Assets.Core.Game.Dialogs.AdsButtonController(_manager, _container.AdsButtonContainer, "daily_login");
            _adsButtonController.Activate();
            _adsButtonController.Clicked += OnAdsClick;
        }

        // PORTED_RVA: 0x4f98b04
        private void DisposeAdsButton()
        {
            _adsButtonController.Clicked -= OnAdsClick;
            _adsButtonController.Deactivate();
            _adsButtonClickCancellationToken.Cancel();
        }

        // PORTED_RVA: 0x4f98bb4
        protected override void OnShow()
        {
            base.OnShow();
            _model.ViewDescription.OpenDialogReward.Award(_manager.Player, _manager.EntityContext.Arguments);
            _manager.AnalyticsManager.CustomTrack(true, true, "daily_login", "open", string.Empty, 1, _model.CurrentSetList.Id);
            _model.UpdateShowedDaysCount();
        }

        // PORTED_RVA: 0x4f98de4
        protected override void OnHide()
        {
            base.OnHide();
            _manager.ModelView.DialogsModel.OverlayDialogs?.Hide("confirm_donate");
        }

        // PORTED_RVA: 0x4f98dc8
        private void UpdateShowedRewardsResource()
        {
            _model.UpdateShowedDaysCount();
        }

        // PORTED_RVA: 0x4f980a0
        private void UpdateButtonsView()
        {
            bool adsAvailable = CheckAdsAvailable();
            bool hasFreeSkipped = HasFreeSkippedRewards();
            bool haveAdsSkip = _model.HaveAdsSkip();
            bool isSkipForAds = (adsAvailable && haveAdsSkip) || _model.CurrentSetList.SkipOnlyForAds;
            bool hasFreeSkippedRewards = hasFreeSkipped && (adsAvailable || !haveAdsSkip);
            _container.SetBuyButtonsState(isSkipForAds, hasFreeSkippedRewards);
            UpdateClaimButtonView();
            UpdateAdsButtonView();
        }

        // PORTED_RVA: 0x4f990ec
        private void UpdateClaimButtonView()
        {
            int unclaimedRewardsCount = _model.GetUnclaimedRewardsCount();
            _container.ClaimButton.interactable = unclaimedRewardsCount > 0;
            _container.SetClaimButtonAmount(unclaimedRewardsCount);
        }

        // PORTED_RVA: 0x4f99144
        private void UpdateAdsButtonView()
        {
            _adsButtonController.SetInteractable(CheckAdsAvailable());
        }

        // PORTED_RVA: 0x4f97fcc
        private void UpdateDates()
        {
            global::System.DateTime start = ConvertUnixTimeToDateTime(_model.CurrentPeriodStartTs);
            global::System.DateTime end = ConvertUnixTimeToDateTime(_model.CurrentPeriodEndTs);
            _container.SetDatesText(_dateConverter.ConvertToString(start) + " - " + _dateConverter.ConvertToString(end));
        }

        // PORTED_RVA: 0x4f97f04
        private void UpdateHeader()
        {
            _container.SetHeaderText(_model.CurrentSetList.HeaderTerm);
        }

        // PORTED_RVA: 0x4f99260
        private global::System.DateTime ConvertUnixTimeToDateTime(long timeAmount)
        {
            return global::System.DateTimeOffset.FromUnixTimeSeconds(timeAmount).UtcDateTime;
        }

        // PORTED_RVA: 0x4f99308
        protected override void OnNativeReturn()
        {
            if (IsShow)
            {
                CallBackgroundButtonClick();
            }
        }

        // PORTED_RVA: 0x4f99310
        private void OnClaimButtonClick()
        {
            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            _model.ClaimAllUnclaimedRewards(_manager);
            UpdateButtonsView();
            _container.PlayItemsToInboxAnimation();
        }

        // PORTED_RVA: 0x4f997e0
        private void OnBuyForCoinsButtonClick()
        {
            if (_skipDayPayment == null || _model.CurrentSetList is global::Assets.Core.Models.DailyLogin.EmptyDailyLoginRewardsSetList)
            {
                return;
            }
            if (!_skipDayPayment.CheckPrice(_manager.Player))
            {
                _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog(
                    "shop",
                    new global::System.Collections.Generic.Dictionary<string, object> { { "category", "money" } });
                return;
            }
            if (!_skipDayPayment.Check())
            {
                return;
            }
            global::Assets.Core.Game.Dialogs.Inventory.ConfirmDonateDialog dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<global::Assets.Core.Game.Dialogs.Inventory.ConfirmDonateDialog>("confirm_donate");
            int priceInt = (int)_skipDayPayment.PriceAmount;
            global::Assets.Core.Game.Shop.Views.Payment.SyncActionPaymentDescription syncPayment = (global::Assets.Core.Game.Shop.Views.Payment.SyncActionPaymentDescription)_model.CurrentSetList.SkipDayPayment;
            string currentListId = _model.CurrentSetList.Id;
            double priceAmount = _skipDayPayment.PriceAmount;
            string checkedDaysCount = _model.CheckedDaysCount.ToString();
            global::System.Threading.CancellationToken cancellationToken = _container.destroyCancellationToken;
            dialog.SetText(_manager.References.DailyLogin.ConfirmSkipDayContentViewId, priceInt.ToString());
            dialog.SetResource(syncPayment.PriceAction(_manager).SyncPrice.ResourceId);
            dialog.AddOnConfirm(result => OnSkipDayConfirm(result, currentListId, priceAmount, checkedDaysCount, cancellationToken));
            dialog.Show();
        }

        // PORTED_RVA: 0x4f99f3c
        private async void OnSkipDayConfirm(bool result, string currentListId, double priceAmount, string checkedDaysCount, global::System.Threading.CancellationToken cancellationToken)
        {
            if (!result || _skipDayPayment == null || !_skipDayPayment.Check() || !_skipDayPayment.CheckPrice(_manager.Player) || _model.CurrentSetList is global::Assets.Core.Models.DailyLogin.EmptyDailyLoginRewardsSetList)
            {
                return;
            }
            if (await global::Assets.Core.Game.Shop.Payment.PaymentExtension.PayAsync(_skipDayPayment, null, global::Assets.Core.Manager.IAPManagers.Models.EmptyPaymentSessionData.Instance, _manager.Player))
            {
                _manager.AnalyticsManager.CustomTrack(true, true, "coins", "daily_login", checkedDaysCount, (int)priceAmount, currentListId);
                _manager.SoundManager.PlaySound("audio_sounds_season12_genesis_token");
            }
            if (!cancellationToken.IsCancellationRequested)
            {
                UpdateButtonsView();
            }
        }

        // PORTED_RVA: 0x4f9a04c
        private void OnAdsClick()
        {
            _adsButtonClickCancellationToken = new global::Assets.Core.Any.SimpleCancellationToken();
            InnerAdsButtonClick(_manager, _adsButtonClickCancellationToken);
        }

        // PORTED_RVA: 0x4f9a0c0
        private async void InnerAdsButtonClick(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Any.SimpleCancellationToken cancellationToken)
        {
            manager.SoundManager.PlaySound("sounds_interface_main_click");
            if (!CheckAdsAvailable() || !HasFreeSkippedRewards())
            {
                return;
            }
            global::Assets.Core.Models.Actions.IActionDescription adsAction = manager.References.Actions[_model.ViewDescription.AdsActionId];
            global::Assets.Core.Models.Arguments.Arguments args = global::Assets.Core.Models.Arguments.Arguments.GetFromPool();
            args.AddString("sublabel", _model.CurrentSetList.Id);
            args.AddLong("analytics_value", _model.CheckedDaysCount + 1);
            await adsAction.MakeAsync(manager.Player, args);
            args.Release();
            if (!cancellationToken.IsCancelled)
            {
                UpdateButtonsView();
            }
        }

        // PORTED_RVA: 0x4f9a198
        private bool CanShowAds()
        {
            return CheckAdsAvailable() && _model.GetSkippedRewardsCount() > 0;
        }

        // PORTED_RVA: 0x4f98e60
        private bool CheckAdsAvailable()
        {
            if (!_manager.References.Actions.TryGetValue(_model.ViewDescription.AdsActionId, out global::Assets.Core.Models.Actions.IActionDescription action))
            {
                return false;
            }
            return action.Check(_manager.Player, null);
        }

        // PORTED_RVA: 0x4f98f88
        private bool HasFreeSkippedRewards()
        {
            return _model.GetSkippedRewardsCount() > 0;
        }

        // PORTED_RVA: 0x4f9a404
        protected override void OnDispose()
        {
            base.OnDispose();
            _container.ClaimButton.onClick.RemoveListener(OnClaimButtonClick);
            _container.BuyForCoinsButton.onClick.RemoveListener(OnBuyForCoinsButtonClick);
            _model.CurrentSetListUpdated -= OnRewardSetListUpdated;
            _model.CheckedDaysIncreased -= OnCheckedDaysIncreased;
            _model.PeriodChanged -= OnPeriodChanged;
            DisposeAdsButton();
            _skipDayPayment?.Dispose();
            foreach (global::Assets.Core.Game.Dialogs.OverlayDialogs.DailyLogin.Week.DailyLoginWeekController week in _container.Weeks)
            {
                week.Dispose();
            }
        }

        // PORTED_RVA: 0x4f9a94c
        protected override global::Framework.Legacy.Core.Awaiter.IAwaiter<global::System.ValueTuple<bool, object>> GetResult()
        {
            return global::Framework.Legacy.Core.Awaiter.CompletedAwaiter.Default<global::System.ValueTuple<bool, object>>();
        }

        // PORTED_RVA: 0x4f9a9e0
        public DailyLoginDialog()
        {
        }
    }
}

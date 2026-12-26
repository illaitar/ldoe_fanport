// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.ReputationDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Factory;
using Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.Description;
using Assets.Core.Game.Dialogs.Seasons.BattlePass.LineRewardsPanel;
using Assets.Core.Game.Shop.Payment;
using Assets.Core.Manager.IAPManagers.Models;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Actions;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Extensions;
using Assets.Core.UI.Common.TimerView;
using Assets.Core.UI.Common.TimerView.Formatters;
using Assets.Core.UI.Common.TimerView.Timers;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Models.Model.GlobalTimers;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.Reputation
{
    public sealed class ReputationDialog : ModalDialogController
    {
        [SerializeField]
        private ReputationDialogContainer _container;
        private ReputationModel _model;
        private ReputationDescription _description;
        private ReputationQuestPanelController _questPanelController;
        private ReputationLevelPanelController _levelPanelController;
        private RewardsScrollAnimationController _rewardsScrollAnimationController;
        private ReputationRewardsController _rewardsController;
        private ReputationNextBestRewardButtonController _nextBestRewardController;
        private ReputationButtonsController _buttonsController;
        private TimerViewController _seasonTimerController;
        private AdsButtonController _adsButtonController;
        private AdsActionPayment _adsRewardPayment;
        private bool _isAdsRewardInProgress;

        // PORTED_RVA: 0x4f5517c
        protected override void OnInit()
        {
            OpenDialogSoundId = "sounds/reputation_dialog";
        }

        // PORTED_RVA: 0x4f551c8
        protected override void OnShow()
        {
            string modelId = GetParam<string>("model_id");
            _model = _manager.Player.EventModelStorage.GetModel<ReputationModel>(modelId);
            _description = _model.Description;
            _questPanelController = new ReputationQuestPanelController(_manager.Player, _model, _description, _container, _model.ReputationLevelResource);
            _questPanelController.Activate();
            _levelPanelController = new ReputationLevelPanelController(_manager, _container, _model);
            _levelPanelController.Activate();
            _rewardsScrollAnimationController = new RewardsScrollAnimationController(_container.LineScrollAnimationController);
            _rewardsScrollAnimationController.Activate();
            _rewardsController = new ReputationRewardsController(_manager, _description, _container, _model, _rewardsScrollAnimationController);
            _rewardsController.Activate();
            _nextBestRewardController = new ReputationNextBestRewardButtonController(_container, _manager, _description, _rewardsController, _rewardsScrollAnimationController);
            _nextBestRewardController.Activate();
            _buttonsController = new ReputationButtonsController(_manager, _model, _description, _container, _rewardsController.UpdateRewards, Hide);
            _buttonsController.Activate();
            InitSeasonTimer();
            InitAdsRewardButton();
            UpdateView();
            UpdateAdsRewardButton();
            Attach();
            string analyticsAction = GetParam<string>("open_analytics_action", "window_open");
            _manager.AnalyticsManager.CustomTrack(true, true, _description.AnalyticsCategory, analyticsAction, modelId, 1, "");
        }

        // PORTED_RVA: 0x4f5642c
        private void Attach()
        {
            _container.CloseButton.onClick.AddListener(CallBackgroundButtonClick);
            _container.TutorialButton.onClick.AddListener(CallTutorialButtonClick);
            _manager.ModelView.SecondsRate.OnTick += OnSecondsRateTick;
            if (_adsButtonController != null)
            {
                _adsButtonController.Clicked += OnAdsRewardButtonClicked;
            }
        }

        // PORTED_RVA: 0x4f565e8
        private void Detach()
        {
            _container.CloseButton.onClick.RemoveListener(CallBackgroundButtonClick);
            _container.TutorialButton.onClick.RemoveListener(CallTutorialButtonClick);
            _manager.ModelView.SecondsRate.OnTick -= OnSecondsRateTick;
            if (_adsButtonController != null)
            {
                _adsButtonController.Clicked -= OnAdsRewardButtonClicked;
            }
        }

        // PORTED_RVA: 0x4f55878
        private void InitSeasonTimer()
        {
            if (!_model.Context.TryGetAvailabilityGlobalTimer(out IGlobalTimer timer) || !(timer is PeriodicGlobalTimer periodicGlobalTimer))
            {
                _container.SeasonTimerView.SetActive(false);
                return;
            }
            global::Assets.Core.UI.Common.TimerView.Timers.GlobalTimer globalTimer = new global::Assets.Core.UI.Common.TimerView.Timers.GlobalTimer(periodicGlobalTimer);
            _seasonTimerController = new TimerViewController(_manager, globalTimer, _container.SeasonTimerView, new SimpleTimerViewFormatter());
            _seasonTimerController.Activate();
        }

        // PORTED_RVA: 0x4f559ec
        private void InitAdsRewardButton()
        {
            if (!string.IsNullOrEmpty(_description.AdsRewardAdUnit) && _description.AdsRewardPayment != null)
            {
                _adsRewardPayment = FactoryManager.Factory.Build<IPayment>(_description.AdsRewardPayment.Id, _manager, _description.AdsRewardPayment) as AdsActionPayment;
                if (_adsRewardPayment != null)
                {
                    _adsRewardPayment.Init();
                    _adsButtonController = new AdsButtonController(_manager, _container.AdsButton, _description.AdsRewardAdUnit);
                    if (_description.AdsRewardDailyLimit > 0)
                    {
                        _adsButtonController.SetImpressionsAmountsModifier(impressions =>
                            (Math.Min(impressions.Item1, Math.Max(0, _description.AdsRewardDailyLimit - _model.AdsWatchedCount)),
                             Math.Min(impressions.Item2, _description.AdsRewardDailyLimit)));
                    }
                    _adsButtonController.Activate();
                    double? amount = ((ReputationAdsActionDescription)_adsRewardPayment.ActionDescription).Reward
                        .ExtractReward<IResourceReward>(_manager.References)
                        .FirstOrDefault()
                        ?.GetAmount(_manager.Player, _manager.EntityContext.Arguments);
                    _container.SetAdsCountText(amount.HasValue ? (int)amount.Value : 0);
                    _container.SetAdsIcon(_manager.LoadManager.GetSprite(_description.TitleIcon));
                    return;
                }
            }
            _container.AdsContainer.SetActive(false);
        }

        // PORTED_RVA: 0x4f56850
        private void OnSecondsRateTick()
        {
            UpdateAdsRewardButton();
        }

        // PORTED_RVA: 0x4f560a0
        private void UpdateAdsRewardButton()
        {
            if (_adsButtonController == null || _adsRewardPayment == null)
            {
                return;
            }
            (int remainingImpressions, _) = _manager.EntityContext.ModelView.AdsModelView.GetRemainingImpressions(_manager.EntityContext, _description.AdsRewardAdUnit);
            bool isCooldownExpired = _adsRewardPayment.IsCooldownExpired;
            bool interactable = remainingImpressions > 0
                && isCooldownExpired
                && _adsRewardPayment.CheckPrice(_manager.Player)
                && !_isAdsRewardInProgress
                && _model.CanWatchAds;
            _adsButtonController.SetVisibility(true);
            _adsButtonController.SetInteractable(interactable);
            bool showTimer;
            double timerSeconds;
            if (!_isAdsRewardInProgress && _description.AdsRewardDailyLimit > 0 && _model.AdsWatchedCount >= _description.AdsRewardDailyLimit)
            {
                showTimer = true;
                timerSeconds = _manager.EntityContext.GlobalTimersModelView.GlobalTimers["single_daily_reset_timer"].GetActivityInfo().Item2.TotalSeconds;
            }
            else
            {
                showTimer = !_isAdsRewardInProgress && isCooldownExpired && remainingImpressions <= 0;
                timerSeconds = _adsRewardPayment.CooldownRemainingTime.TotalSeconds;
            }
            _adsButtonController.SetTimer(showTimer, timerSeconds);
            _container.AdsCurrencyContainer.SetSafeActive(!showTimer);
        }

        // PORTED_RVA: 0x4f56888
        // PORTED_RVA: 0x4f56e5c
        // PORTED_RVA: 0x4f5728c
        private async void OnAdsRewardButtonClicked()
        {
            if (_adsRewardPayment == null || _isAdsRewardInProgress || !_adsRewardPayment.Check() || !_adsRewardPayment.CheckPrice(_manager.Player))
            {
                return;
            }
            _isAdsRewardInProgress = true;
            UpdateAdsRewardButton();
            global::Assets.Core.Models.Arguments.Arguments args = new global::Assets.Core.Models.Arguments.Arguments();
            args.AddString("analytics_label", "event_reputation");
            args.AddString("sublabel", _model.Id);
            args.AddLong("analytics_value", 1L);
            args.AddString("reputation_model_id", _model.Id);
            if (await _adsRewardPayment.PayAsync(args, EmptyPaymentSessionData.Instance, _manager.Player))
            {
                _model.IncrementAdsWatchedCount();
            }
            _isAdsRewardInProgress = false;
            UpdateAdsRewardButton();
        }

        // PORTED_RVA: 0x4f56930
        private void CallTutorialButtonClick()
        {
            if (!_description.TutorialDialogButtonActive)
            {
                return;
            }
            Dictionary<string, object> args = new Dictionary<string, object>
            {
                { "content_view", _description.TutorialDialogContentView },
                { "analytics_category", _description.AnalyticsCategory },
                { "analytics_action", _description.TutorialAnalyticsAction }
            };
            _manager.ModelView.DialogsModel.ShowOverlayDialog(new DialogParams("tutorial_dialog", args));
        }

        // PORTED_RVA: 0x4f55f98
        private void UpdateView()
        {
            _container.TutorialButton.gameObject.SetSafeActive(_description.TutorialDialogButtonActive);
            Sprite titleIcon = _manager.LoadManager.GetSprite(_description.TitleIcon);
            _container.SetTitle(_description.TitleTerm, titleIcon);
            Sprite portraitIcon = _manager.LoadManager.GetSprite(_description.PortraitIcon);
            Sprite backgroundIcon = _manager.LoadManager.GetSprite(_description.BackgroundIcon);
            _container.SetBackground(portraitIcon, backgroundIcon);
            _container.SetNextBestRewardCaption(_description.NextBestRewardCaptionTerm);
        }

        // PORTED_RVA: 0x4f56c8c
        protected override void OnNativeReturn()
        {
            CallBackgroundButtonClick();
        }

        // PORTED_RVA: 0x4f56c94
        protected override void OnHidden()
        {
            Detach();
            _questPanelController?.Deactivate();
            _levelPanelController?.Deactivate();
            _rewardsScrollAnimationController?.Deactivate();
            _rewardsController?.Deactivate();
            _nextBestRewardController?.Deactivate();
            _buttonsController?.Deactivate();
            _seasonTimerController?.Deactivate();
            _adsButtonController?.Deactivate();
            base.OnHidden();
        }

        // PORTED_RVA: 0x4f56d74
        protected override void OnDispose()
        {
        }

        // PORTED_RVA: 0x4f56d78
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x4f56e0c
        public ReputationDialog()
        {
        }
    }
}

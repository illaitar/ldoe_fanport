// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoadButtonsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Dialogs.OverlayDialogs.RewardExecutor;
using Assets.Core.Game.Dialogs.TrophyRoad.Models;
using Assets.Core.Game.Shop;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Dialogs;
using Common.ReactCore;
using Extensions;
using I2.Loc;
using UnityEngine;
using UnityEngine.UIElements;
using Utils;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class TrophyRoadButtonsController : IController, IDeferredCallHandler
    {
        private const string ClaimAllTerm = "ui_seasons_take_all";
        private const string PremiumTerm = "ui_buy_ultra_label";
        private const string CloseTerm = "ui_close_button";
        private const string RewardsQueueDialogId = "get_rewards_queue";
        private const string PremiumPackId = "trophy_road_premium";
        private const string PackSource = "from_section";

        private readonly GameManager _manager;
        private readonly ITrophyRoadModel _model;
        private readonly NewTrophyRoadDialogContainer _view;
        private readonly TrophyRoadPartsRewardsController _partsRewards;
        private bool _isActive;
        private bool _isClaimAllDirty;

        // PORTED_RVA: 0x4da710c
        public TrophyRoadButtonsController(GameManager manager, NewTrophyRoadDialogContainer view)
        {
            _manager = manager;
            _model = manager.Player.TrophyRoad;
            _view = view;
            _partsRewards = new TrophyRoadPartsRewardsController(_model.AllChapters, InvalidateClaimAll);
        }

        // PORTED_RVA: 0x4da729c
        public void Activate()
        {
            _isActive = true;
            _view.ClaimAllCall.Handler = this;
            if (_view.ClaimAllButton != null)
            {
                _view.ClaimAllButton.clicked += OnClaimAllClicked;
            }

            if (_view.PremiumButton != null)
            {
                _view.PremiumButton.clicked += OnPremiumClicked;
            }

            _manager.ModelView.SecondsRate.OnTick += OnSecondsTick;
            _model.PremiumStateChanged += OnPremiumStateChanged;
            _model.SyncRewardsChanged += InvalidateClaimAll;
            _model.Awarded += InvalidateClaimAll;
            _partsRewards.Activate();
            Refresh();
        }

        // PORTED_RVA: 0x4da7618
        public void Deactivate()
        {
            _isActive = false;
            if (_view.ClaimAllButton != null)
            {
                _view.ClaimAllButton.clicked -= OnClaimAllClicked;
            }

            if (_view.PremiumButton != null)
            {
                _view.PremiumButton.clicked -= OnPremiumClicked;
            }

            _manager.ModelView.SecondsRate.OnTick -= OnSecondsTick;
            _model.PremiumStateChanged -= OnPremiumStateChanged;
            _model.SyncRewardsChanged -= InvalidateClaimAll;
            _model.Awarded -= InvalidateClaimAll;
            _partsRewards.Deactivate();
            _isClaimAllDirty = false;
            _view.ClaimAllCall.Cancel();
            _view.ClaimAllCall.Handler = null;
        }

        // PORTED_RVA: 0x4da7988
        public void OnDeferredCall(DeferredCall call)
        {
            UpdateClaimAllDeferred();
        }

        // PORTED_RVA: 0x4da79b0
        private void InvalidateClaimAll()
        {
            if (_isActive && !_isClaimAllDirty)
            {
                _isClaimAllDirty = true;
                _view.ClaimAllCall.Request();
            }
        }

        // PORTED_RVA: 0x4da799c
        private void UpdateClaimAllDeferred()
        {
            _isClaimAllDirty = false;
            if (_isActive)
            {
                UpdateClaimAll();
            }
        }

        // PORTED_RVA: 0x4da7bac
        private void Localize()
        {
            UiToolkitViewUtils.SetText(
                _view.ClaimAllLabel,
                LocalizationManager.GetTermTranslation(ClaimAllTerm, true, 0, true, false, null, null, true).ToUpperInvariant());
            UiToolkitViewUtils.SetText(
                _view.CloseLabel,
                LocalizationManager.GetTermTranslation(CloseTerm, true, 0, true, false, null, null, true).ToUpperInvariant());
        }

        // PORTED_RVA: 0x4da75f8
        private void Refresh()
        {
            Localize();
            UpdateClaimAll();
            UpdatePremium();
        }

        // PORTED_RVA: 0x4da7ec8
        private void OnPremiumStateChanged()
        {
            UpdatePremium();
            InvalidateClaimAll();
        }

        // PORTED_RVA: 0x4da7ee0
        private void OnSecondsTick()
        {
            UpdatePremium();
        }

        // PORTED_RVA: 0x4da79f4
        private void UpdateClaimAll()
        {
            if (_view.ClaimAllButton == null)
            {
                return;
            }

            int unclaimedUnlockedRewardsCount = _model.GetUnclaimedUnlockedRewardsCount(_manager);
            _view.ClaimAllButton.SetEnabled(unclaimedUnlockedRewardsCount > 0);
            _view.ClaimAllButton.EnableInClassList("tr-button--disabled", unclaimedUnlockedRewardsCount <= 0);
            UiToolkitViewUtils.SetDisplayed(_view.ClaimAllAmount, unclaimedUnlockedRewardsCount > 0);
            if (unclaimedUnlockedRewardsCount > 0)
            {
                UiToolkitViewUtils.SetText(_view.ClaimAllAmount, "(" + unclaimedUnlockedRewardsCount.ToString() + ")");
            }
        }

        // PORTED_RVA: 0x4da7ccc
        private void UpdatePremium()
        {
            if (_view.PremiumButton == null)
            {
                return;
            }

            (bool isPremium, bool _, double remainingSeconds) = _model.GetPremiumInfo();
            _view.EnableInClassList("tr-button--timer", isPremium);
            SetPremiumIcon(isPremium ? _view.PremiumTimerIconSprite : _view.PremiumIconSprite);
            string text = isPremium
                ? TextHelper.ParsTime(remainingSeconds, false)
                : LocalizationManager.GetTermTranslation(PremiumTerm, true, 0, true, false, null, null, true).ToUpperInvariant();
            UiToolkitViewUtils.SetText(_view.PremiumLabel, text);
        }

        // PORTED_RVA: 0x4da7ee4
        private void SetPremiumIcon(Sprite sprite)
        {
            if (_view.PremiumIcon != null)
            {
                _view.PremiumIcon.style.backgroundImage = sprite != null ? new StyleBackground(sprite) : new StyleBackground(StyleKeyword.Null);
            }
        }

        // PORTED_RVA: 0x4da8058
        private void OnClaimAllClicked()
        {
            OverlayDialogDescription overlayDialogDescription = _manager.References.OverlayDialogs[RewardsQueueDialogId];
            Dictionary<string, object> param = new Dictionary<string, object>();
            int maxRewardsCount = overlayDialogDescription.Params.GetInt("max_rewards_count", 0);
            int maxBlueprintRewardsCount = overlayDialogDescription.Params.GetInt("max_blueprint_rewards_count", 0);
            param.Add("executor", new TrophyRoadRewardExecutorController(_manager, maxRewardsCount, maxBlueprintRewardsCount));
            param.Add("label", _model.Description.GetRewardsDialogCaption);
            _manager.ModelView.DialogsModel.ShowOverlayDialog(new DialogParams(RewardsQueueDialogId, param));
        }

        // PORTED_RVA: 0x4da8330
        private void OnPremiumClicked()
        {
            _manager.ModelView.DialogsModel.PreinitializedDialogsModelView
                .GetDialog<ShopDialogController>("shop")
                .OpenShopPackDialog(PremiumPackId, source: PackSource);
        }
    }
}

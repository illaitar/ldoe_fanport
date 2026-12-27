// PORTED_CLASS: Assets.Core.Game.Dialogs.Store.EndGame.EndGameShopItemController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Shop.Views;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users;
using Assets.Core.UI.Common.Preview;
using Extensions;

namespace Assets.Core.Game.Dialogs.Store.EndGame
{
    public class EndGameShopItemController : PlayerShopItemControllerBase<EndGameShopItemContainer>
    {
        private readonly IResource _currencyResource;
        private PreviewRewardController _previewController;
        private readonly EndGameShopDescription _shopDescription;
        private readonly EndGameShop _shopModel;
        private bool _buyCheck;
        private EndGameShopNewItemsTracker _newTracker;

        // PORTED_RVA: 0x4e1ab98
        public string ItemKey => _model.Id;

        // PORTED_RVA: 0x4e1abb0
        public string CategoryId => _model.CategoryId;

        // PORTED_RVA: 0x4e1abc8
        public EndGameShopItemController(
            GameManager manager,
            EndGameShopItem model,
            EndGameShopItemContainer container,
            float animationDelay)
            : base(manager, model, container)
        {
            _shopModel = (EndGameShop)_manager.Player.PlayerShops.GetShop("end_game_shop");
            _shopDescription = (EndGameShopDescription)_manager.References.PlayerShops["end_game_shop"];
            _currencyResource = _manager.Player.Resources.Get<IResource>(_shopDescription.CurrencyResource);
            _container.ShowAnimation.Delay = animationDelay;
        }

        // PORTED_RVA: 0x4e1ae7c
        public void SetNewTracker(EndGameShopNewItemsTracker newTracker)
        {
            _newTracker = newTracker;
        }

        // PORTED_RVA: 0x4e1ae84
        protected override void OnActivate()
        {
            ResetShowAnimation();
            base.OnActivate();
            InitPreviewController();
            _currencyResource.AmountChanged += OnCurrencyChanged;
            _shopModel.Changed += OnShopChanged;
        }

        // PORTED_RVA: 0x4e1b0f4
        private void UpdateModelAvailableToBuyState()
        {
            bool buyCheck = BuyCheck();
            _buyCheck = buyCheck;
            bool hideBuyState = !buyCheck || (_model.AvailableToBuySlotData.Item1 && _model.AvailableToBuySlotData.Item2);
            _model.UpdateSlotShowData(hideBuyState, buyCheck);
        }

        // PORTED_RVA: 0x4e1b024
        private void InitPreviewController()
        {
            _previewController = new PreviewRewardController(
                _manager,
                _container.Preview,
                _rewardInfo,
                _shopDescription.RewardsImages,
                "end_game_shop_list");
            _previewController.Activate();
        }

        // PORTED_RVA: 0x4e1b4bc
        private void OnCurrencyChanged(IResource resource, double oldvalue, double newvalue)
        {
            OnRedraw();
        }

        // PORTED_RVA: 0x4e1b4cc
        protected override void OnDraw()
        {
            _container.BlueprintState.State = _model.Description.IsBlueprint ? 1 : 0;
            PlayShowAnimation();
            UpdateLockState();
            UpdateNewStatus();
            UpdateRarity();
            UpdateModelAvailableToBuyState();
            UpdateCurrencyState();
            UpdateUpgradeStatus();
            UpdateLimits();
        }

        // PORTED_RVA: 0x4e1b000
        private void ResetShowAnimation()
        {
            _container.ShowAnimation.StopAndReset();
        }

        // PORTED_RVA: 0x4e1b54c
        private void PlayShowAnimation()
        {
            ResetShowAnimation();
            bool isComingSoonUnlocked = _model.Description.IsComingSoonUnlocked.Check(_manager.Player, _manager.EntityContext.Arguments);
            _container.ShowAnimation.Play(!isComingSoonUnlocked);
        }

        // PORTED_RVA: 0x4e1bd1c
        protected override void OnHide()
        {
            ResetShowAnimation();
            base.OnHide();
        }

        // PORTED_RVA: 0x4e1bc00
        private void UpdateLimits()
        {
            int maxCount = _model.Description.MaxAvailableItemsCount;
            if (maxCount == 1 || _model.AvailableAmount < 1)
            {
                _container.LimitGO.SetSafeActive(false);
            }
            else
            {
                _container.Limit.text = string.Format("{0}/{1}", _model.AvailableAmount, maxCount);
                _container.LimitGO.SetSafeActive(true);
            }
        }

        // PORTED_RVA: 0x4e1bbcc
        private void UpdateUpgradeStatus()
        {
            _container.Upgrade.SetSafeActive(_model.Description.IsUpgrade);
        }

        // PORTED_RVA: 0x4e1bd6c
        protected override void OnRedraw()
        {
            UpdateLockState();
            UpdateNewStatus();
            UpdateModelAvailableToBuyState();
            UpdateCurrencyState();
            UpdateLimits();
        }

        // PORTED_RVA: 0x4e1bb80
        private void UpdateCurrencyState()
        {
            _container.CurrencyEnoughState.State = !_buyCheck ? 1 : (_model.AvailableToBuySlotData.Item1 ? 1 : 0);
        }

        // PORTED_RVA: 0x4e1b148
        private bool BuyCheck()
        {
            EndGameShopCategoryDescription category = _shopDescription.Categories[_model.CategoryId];
            if (_model.IsSoldOut)
            {
                return false;
            }
            if (!_payment.CheckPrice(_manager.Player))
            {
                return false;
            }
            if (!_payment.ActionDescription.Requirement.Check(_manager.Player, _manager.EntityContext.Arguments))
            {
                return false;
            }
            return category.UnlockRequirement.Check(_manager.Player, _manager.EntityContext.Arguments);
        }

        // PORTED_RVA: 0x4e1bae8
        private void UpdateRarity()
        {
            _container.FrameRarity.State = _model.Description.RarityState;
            _container.BackgroundRarity.State = _model.IsSoldOut ? 4 : _model.Description.RarityState;
        }

        // PORTED_RVA: 0x4e1ba78
        private void UpdateNewStatus()
        {
            if (_newTracker == null)
            {
                return;
            }

            bool isNew = !_model.IsSoldOut && _newTracker.IsNew(_model.Id);
            _container.NewGO.SetSafeActive(isNew);
        }

        // PORTED_RVA: 0x4e1b68c
        private void UpdateLockState()
        {
            EndGameShopCategoryDescription category = _shopDescription.Categories[_model.CategoryId];
            bool isLocked = _model.IsSoldOut
                || !_payment.ActionDescription.Requirement.Check(_manager.Player, _manager.EntityContext.Arguments)
                || !category.UnlockRequirement.Check(_manager.Player, _manager.EntityContext.Arguments);
            bool isComingSoonUnlocked = _model.Description.IsComingSoonUnlocked.Check(_manager.Player, _manager.EntityContext.Arguments);
            _container.LockGO.SetSafeActive(isLocked && isComingSoonUnlocked);
            _container.LockState.State = _model.IsSoldOut ? 1 : 0;
        }

        // PORTED_RVA: 0x4e1be14
        protected override void OnButtonClicked()
        {
            if (_newTracker != null)
            {
                _newTracker.MarkItemSeen(_model.Id, _model.CategoryId);
                UpdateNewStatus();
            }

            Dictionary<string, object> param = new Dictionary<string, object>();
            param["slot_model"] = _model;
            param["payment"] = _payment;
            _model.UpdateSlotShowData(_buyCheck, _buyCheck);
            UpdateCurrencyState();
            _manager.ModelView.DialogsModel.ShowOverlayDialog(new DialogParams("end_game_shop_card_info", param));
        }

        // PORTED_RVA: 0x4e1c100
        private void OnShopChanged()
        {
            OnRedraw();
        }

        // PORTED_RVA: 0x4e1c110
        protected override void OnDeactivate()
        {
            _currencyResource.AmountChanged -= OnCurrencyChanged;
            _shopModel.Changed -= OnShopChanged;
            base.OnDeactivate();
            ResetShowAnimation();
            _previewController.Deactivate();
        }
    }
}

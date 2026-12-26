// PORTED_CLASS: Assets.Core.Game.Dialogs.EndGameShopSlotController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Game.Shop.Payment;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.Shop.Views;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users;
using Client.UI.Common.Preview.RewardPreviewViewDescription;
using UnityEngine;
using UnityEngine.UIElements;
using Utils;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class EndGameShopSlotController
    {
        private const int AvailableState = 0;
        private const int SoldState = 1;
        private const int ComingSoonLockedState = 2;
        private const int ExpiredState = 3;
        private const int SoldStateCount = 4;
        private const int SoldOutBackgroundState = 4;
        private const int BackgroundRarityStateCount = 5;
        private const int FrameRarityStateCount = 4;
        private const int BinaryStateCount = 2;
        private readonly GameManager _manager;
        private readonly EndGameShopDialogModel _dialogModel;
        private readonly EndGameShopSlotContainer _view;
        private readonly IResource _currencyResource;
        private readonly VisualElement _viewport;
        private readonly UiToolkitPreviewRigPool _rigPool;
        private EndGameShopItem _model;
        private IPayment _payment;
        private SingleRewardInfo _rewardInfo;
        private bool _buyCheck;
        private bool _isInteractable;
        private UiToolkitRewardPreviewController _preview;
        private double _timerEnd;
        private bool _isTimerShown;
        private IVisualElementScheduledItem _shownCheck;

        // PORTED_RVA: 0x4d6a7f4
        public VisualElement AppearingPreview => IsComingSoonUnlocked() ? _view.RewardPreview : null;

        // PORTED_RVA: 0x4d698cc
        public EndGameShopSlotController(GameManager manager, EndGameShopDialogModel dialogModel, EndGameShopSlotContainer view, VisualElement viewport, UiToolkitPreviewRigPool rigPool)
        {
            _manager = manager;
            _dialogModel = dialogModel;
            _view = view;
            _currencyResource = manager.Player.Resources.Get<IResource>(dialogModel.ShopDescription.CurrencyResource);
            _viewport = viewport;
            _rigPool = rigPool;
        }

        // PORTED_RVA: 0x4d69a3c
        public void Bind(EndGameShopItem model, IPayment payment, SingleRewardInfo rewardInfo)
        {
            _model = model;
            _payment = payment;
            _rewardInfo = rewardInfo;
            _timerEnd = 0.0;
            _isTimerShown = false;
            UiToolkitViewUtils.SetDisplayed(_view, true);
            _view.clicked += OnClicked;
            _model.OnClaimed += Redraw;
            _currencyResource.AmountChanged += OnCurrencyChanged;
            _dialogModel.Shop.Changed += Redraw;
            if (_model.Description.TimerEnd != null)
            {
                _manager.ModelView.SecondsRate.OnTick += UpdateTimer;
            }
            Draw();
            ActivatePreview();
            StartShownCheck();
        }

        // PORTED_RVA: 0x4d6a47c
        public void Unbind()
        {
            if (_model == null)
            {
                return;
            }
            _view.clicked -= OnClicked;
            _model.OnClaimed -= Redraw;
            _currencyResource.AmountChanged -= OnCurrencyChanged;
            _dialogModel.Shop.Changed -= Redraw;
            _manager.ModelView.SecondsRate.OnTick -= UpdateTimer;
            StopShownCheck();
            if (_preview != null)
            {
                _preview.Deactivate();
            }
            _preview = null;
            UiToolkitViewUtils.SetDisplayed(_view, false);
            _model = null;
            _payment = null;
            _rewardInfo = null;
        }

        // PORTED_RVA: 0x4d69cfc
        private void Draw()
        {
            UpdatePrice();
            UpdateSoldOrComingSoonState();
            UiToolkitViewUtils.SetStateClass(_view, EndGameShopViewNames.SlotBlueprintClassPrefix, _model.Description.IsBlueprint ? 1 : 0, BinaryStateCount);
            UpdateLockState();
            UpdateNewStatus();
            UpdateRarity();
            UpdateAvailableToBuyState();
            UpdateCurrencyState();
            UiToolkitViewUtils.SetDisplayed(_view.Upgrade, _model.Description.IsUpgrade);
            UiToolkitViewUtils.SetStateClass(_view, EndGameShopViewNames.SlotUpgradeClassPrefix, _model.Description.IsUpgrade ? 1 : 0, BinaryStateCount);
            UpdateLimits();
            UpdateTimer();
        }

        // PORTED_RVA: 0x4d6b590
        private void Redraw()
        {
            UpdateSoldOrComingSoonState();
            UpdateLockState();
            UpdateNewStatus();
            UpdateAvailableToBuyState();
            UpdateCurrencyState();
            UpdateLimits();
            UpdateTimer();
        }

        // PORTED_RVA: 0x4d6b5d0
        private void OnCurrencyChanged(IResource resource, double oldValue, double newValue)
        {
            Redraw();
        }

        // PORTED_RVA: 0x4d6a914
        private void UpdatePrice()
        {
            UiToolkitViewUtils.SetText(_view.PriceText, _payment.FormatPrice());
            string priceIcon = _payment.PriceIcon;
            bool isEmptyIcon = string.IsNullOrEmpty(priceIcon);
            UiToolkitViewUtils.SetDisplayed(_view.PriceIcon, !isEmptyIcon);
            if (!isEmptyIcon)
            {
                SetBackground(_view.PriceIcon, _payment.PriceIcon);
            }
        }

        // PORTED_RVA: 0x4d6ab08
        private void UpdateSoldOrComingSoonState()
        {
            bool unlocked = IsComingSoonUnlocked();
            bool expired = IsExpired();
            int soldState;
            if (!unlocked)
            {
                soldState = ComingSoonLockedState;
            }
            else if (_model.IsSoldOut)
            {
                soldState = SoldState;
            }
            else
            {
                soldState = expired ? ExpiredState : AvailableState;
            }
            UiToolkitViewUtils.SetStateClass(_view, EndGameShopViewNames.SlotSoldClassPrefix, soldState, SoldStateCount);
            if (_view.Title != null)
            {
                _view.Title.Term = unlocked ? _rewardInfo.Name : EndGameShopViewNames.UnknownItemTerm;
            }
            if (_view.Description != null)
            {
                _view.Description.Term = unlocked ? _rewardInfo.Description : EndGameShopViewNames.UnknownItemDescriptionTerm;
            }
            bool showDescription = !_view.HideSkinDescription || !unlocked || !(_rewardInfo.PreviewDescription3D is CharacterSkinRewardPreviewViewDescription);
            UiToolkitViewUtils.SetDisplayed(_view.Description, showDescription);
            _isInteractable = unlocked && !expired;
        }

        // PORTED_RVA: 0x4d6ace4
        private void UpdateLockState()
        {
            IArguments arguments = _manager.EntityContext.Arguments;
            bool locked = _model.IsSoldOut
                || !_payment.ActionDescription.Requirement.Check(_manager.Player, arguments)
                || !GetCategory().UnlockRequirement.Check(_manager.Player, arguments);
            UiToolkitViewUtils.SetDisplayed(_view.Lock, locked && IsComingSoonUnlocked() && !_model.IsSoldOut && !IsExpired());
            UiToolkitViewUtils.SetStateClass(_view, EndGameShopViewNames.SlotLockClassPrefix, _model.IsSoldOut ? 1 : 0, BinaryStateCount);
        }

        // PORTED_RVA: 0x4d6b008
        private void UpdateNewStatus()
        {
            bool isNew = !_model.IsSoldOut && _dialogModel.NewItems.IsNew(_model.Id);
            UiToolkitViewUtils.SetDisplayed(_view.New, isNew);
        }

        // PORTED_RVA: 0x4d6a238
        private void StartShownCheck()
        {
            if (!_dialogModel.NewItems.IsUnseen(_model.Id))
            {
                return;
            }
            if (_shownCheck == null)
            {
                _shownCheck = _view.schedule.Execute(CheckShown).Every(0);
            }
            _shownCheck.Resume();
        }

        // PORTED_RVA: 0x4d6a748
        private void StopShownCheck()
        {
            _shownCheck?.Pause();
        }

        // PORTED_RVA: 0x4d6b90c
        private void CheckShown()
        {
            if (_model == null || !_dialogModel.NewItems.IsUnseen(_model.Id))
            {
                StopShownCheck();
                return;
            }
            if (_view.panel == null)
            {
                return;
            }
            if (_viewport.worldBound.Contains(_view.worldBound.center))
            {
                StopShownCheck();
                _dialogModel.NewItems.MarkItemShown(_model.Id, _model.CategoryId);
            }
        }

        // PORTED_RVA: 0x4d6b084
        private void UpdateRarity()
        {
            int rarity = _model.Description.RarityState;
            UiToolkitViewUtils.SetStateClass(_view, EndGameShopViewNames.SlotFrameRarityClassPrefix, rarity, FrameRarityStateCount);
            int bgRarity = _model.IsSoldOut ? SoldOutBackgroundState : rarity;
            UiToolkitViewUtils.SetStateClass(_view, EndGameShopViewNames.SlotBackgroundRarityClassPrefix, bgRarity, BackgroundRarityStateCount);
        }

        // PORTED_RVA: 0x4d6b140
        private void UpdateAvailableToBuyState()
        {
            bool buyCheck = BuyCheck();
            _buyCheck = buyCheck;
            bool firstItem = buyCheck ? (_model.AvailableToBuySlotData.Item1 && _model.AvailableToBuySlotData.Item2) : true;
            _model.UpdateSlotShowData(firstItem, buyCheck);
        }

        // PORTED_RVA: 0x4d6b190
        private void UpdateCurrencyState()
        {
            int state = !_buyCheck || _model.AvailableToBuySlotData.Item1 ? 1 : 0;
            UiToolkitViewUtils.SetStateClass(_view, EndGameShopViewNames.SlotCurrencyEnoughClassPrefix, state, BinaryStateCount);
        }

        // PORTED_RVA: 0x4d6b204
        private void UpdateLimits()
        {
            int maxCount = _model.Description.MaxAvailableItemsCount;
            bool showLimit = maxCount != 1 && _model.AvailableAmount > 0 && IsComingSoonUnlocked() && !IsExpired();
            UiToolkitViewUtils.SetDisplayed(_view.LimitPanel, showLimit);
            if (showLimit)
            {
                UiToolkitViewUtils.SetText(_view.LimitValue, string.Format("{0}/{1}", _model.AvailableAmount, maxCount));
            }
        }

        // PORTED_RVA: 0x4d6b328
        private void UpdateTimer()
        {
            double timerEnd = _model.Description.TimerEnd != null ? _model.Description.TimerEnd.Generate(_manager.Player) : 0.0;
            double remaining = -1.0;
            bool showTimer = false;
            if (_model.Description.TimerEnd != null)
            {
                remaining = timerEnd - _manager.TsNow.Now;
                if (remaining >= 0.0 && !_model.IsSoldOut && !IsExpired())
                {
                    showTimer = true;
                }
            }
            UiToolkitViewUtils.SetDisplayed(_view.Timer, showTimer);
            if (showTimer)
            {
                UiToolkitViewUtils.SetText(_view.TimerText, TextHelper.ParsTime(remaining));
            }
            double prevEnd = _timerEnd;
            bool wasShown = _isTimerShown;
            _isTimerShown = showTimer;
            _timerEnd = timerEnd;
            if (wasShown && (!showTimer || timerEnd != prevEnd))
            {
                Redraw();
            }
        }

        // PORTED_RVA: 0x4d69e10
        private void ActivatePreview()
        {
            UiToolkitViewUtils.SetDisplayed(_view.Preview3d, false);
            UiToolkitViewUtils.SetDisplayed(_view.PreviewImageRoot, false);
            if (_view.RewardPreview != null)
            {
                _view.RewardPreview.style.scale = new Scale(Vector3.one);
            }
            string rewardId = _rewardInfo.Id;
            string settingsId = string.IsNullOrEmpty(_view.PreviewSettings) ? EndGameShopViewNames.SlotPreviewSettingsId : _view.PreviewSettings;
            _preview = new UiToolkitRewardPreviewController(
                _manager,
                _view.PreviewRig,
                _view.RewardPreview,
                _view.PreviewTexture,
                _view.PreviewImageRoot,
                _view.PreviewImage,
                _view.PreviewAmount,
                _rewardInfo,
                _dialogModel.ShopDescription.RewardsImages,
                settingsId,
                false,
                null,
                _viewport,
                state => UiToolkitViewUtils.SetStateClass(_view, EndGameShopViewNames.SlotPreviewStateClassPrefix, state, EndGameShopViewNames.SlotPreviewStateCount),
                state => _view.GetPreviewScale(state, rewardId),
                _rigPool,
                _view.PreviewLoading,
                state => _view.GetPreviewPosition(state, rewardId));
            _preview.Activate();
        }

        // PORTED_RVA: 0x4d6baf4
        private bool BuyCheck()
        {
            IArguments arguments = _manager.EntityContext.Arguments;
            if (_model.IsSoldOut || IsExpired())
            {
                return false;
            }
            if (!_payment.CheckPrice(_manager.Player))
            {
                return false;
            }
            if (!_payment.ActionDescription.Requirement.Check(_manager.Player, arguments))
            {
                return false;
            }
            return GetCategory().UnlockRequirement.Check(_manager.Player, arguments);
        }

        // PORTED_RVA: 0x4d6bdf4
        private void OnClicked()
        {
            if (!_isInteractable)
            {
                return;
            }
            if (_manager.ModelView.DialogsModel.IsDialogOpen(EndGameShopCardInfoDialogModel.DialogId))
            {
                return;
            }
            _dialogModel.NewItems.MarkItemSeen(_model.Id, _model.CategoryId);
            UpdateNewStatus();
            _model.UpdateSlotShowData(_buyCheck, _buyCheck);
            UpdateCurrencyState();
            Dictionary<string, object> dialogParams = new Dictionary<string, object>();
            dialogParams.Add(EndGameShopCardInfoDialogModel.SlotParam, _model);
            dialogParams.Add(EndGameShopCardInfoDialogModel.PaymentParam, _payment);
            _manager.ModelView.DialogsModel.ShowOverlayDialog(new DialogParams(EndGameShopCardInfoDialogModel.DialogId, dialogParams));
        }

        // PORTED_RVA: 0x4d6b7a0
        private bool IsExpired()
        {
            return _model.Description.IsExpired != null && _model.Description.IsExpired.Check(_manager.Player, _manager.EntityContext.Arguments);
        }

        // PORTED_RVA: 0x4d6a824
        private bool IsComingSoonUnlocked()
        {
            return _model.Description.IsComingSoonUnlocked.Check(_manager.Player, _manager.EntityContext.Arguments);
        }

        // PORTED_RVA: 0x4d6b8a0
        private EndGameShopCategoryDescription GetCategory()
        {
            return _dialogModel.ShopDescription.Categories[_model.CategoryId];
        }

        // PORTED_RVA: 0x4d6b5d4
        private void SetBackground(VisualElement element, string spriteId)
        {
            if (element == null)
            {
                return;
            }
            Sprite sprite = string.IsNullOrEmpty(spriteId) ? null : _manager.LoadManager.GetSprite(spriteId);
            element.style.backgroundImage = sprite != null
                ? new StyleBackground(Background.FromSprite(sprite))
                : new StyleBackground(StyleKeyword.Null);
        }
    }
}

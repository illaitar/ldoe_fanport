// PORTED_CLASS: Assets.Core.Game.Dialogs.EndGameShopCardInfoViewController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using System.Globalization;
using Assets.Core.Game.Dialogs.Base;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Game.Shop.Payment;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.Shop.Views;
using Assets.Core.Manager;
using Assets.Core.Manager.IAPManagers.Models;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.ElementalDamageRules;
using Common.ReactCore;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using UIToolkit.Library.Tweens;
using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class EndGameShopCardInfoViewController : IController, IElementalAttackModifierContainer
    {
        private const string ConfirmDialogId = "general_yes_no";
        private readonly GameManager _manager;
        private readonly EndGameShopCardInfoDialogModel _model;
        private readonly EndGameShopCardInfoContainer _view;
        private readonly SingleRewardInfo _rewardInfo;
        private bool _isActive;

        // PORTED_RVA: 0x4d572f8
        public EndGameShopCardInfoViewController(GameManager manager, EndGameShopCardInfoDialogModel model, EndGameShopCardInfoContainer view, SingleRewardInfo rewardInfo)
        {
            _manager = manager;
            _model = model;
            _view = view;
            _rewardInfo = rewardInfo;
        }

        // PORTED_RVA: 0x4d574f0
        public void Activate()
        {
            _isActive = true;
            UpdateView();
            _manager.AnalyticsManager.CustomTrack(true, true, "endgame_shop", "click", _rewardInfo.Id, (int)_rewardInfo.Amount, string.Empty);
            if (_view.Backdrop != null)
            {
                _view.Backdrop.RegisterCallback<ClickEvent>(OnBackdropClicked);
            }
            if (_view.BuyButton != null)
            {
                _view.BuyButton.clicked += OnBuyButtonClicked;
            }
            _model.Slot.OnClaimed += OnClaimed;
            TweenGroup mailGroup = GetMailGroup();
            if (mailGroup != null)
            {
                mailGroup.Complete += HideMailMessage;
            }
        }

        // PORTED_RVA: 0x4d57ae0
        public void Deactivate()
        {
            _isActive = false;
            if (_view.Backdrop != null)
            {
                _view.Backdrop.UnregisterCallback<ClickEvent>(OnBackdropClicked);
            }
            if (_view.BuyButton != null)
            {
                _view.BuyButton.clicked -= OnBuyButtonClicked;
            }
            _model.Slot.OnClaimed -= OnClaimed;
            TweenGroup mailGroup = GetMailGroup();
            if (mailGroup != null)
            {
                mailGroup.Complete -= HideMailMessage;
            }
            StopMailMessage();
            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x4d57d30
        public void SetElementalModifierActive(bool isActive)
        {
            UiToolkitViewUtils.SetDisplayed(_view.ElementalGroup, isActive);
        }

        // PORTED_RVA: 0x4d57d54
        public void SetElementalModifierSpriteItem(Sprite spriteItem)
        {
            if (_view.ElementalIcon != null && spriteItem != null)
            {
                _view.ElementalIcon.style.backgroundImage = new StyleBackground(Background.FromSprite(spriteItem));
            }
        }

        // PORTED_RVA: 0x4d57ebc
        public void SetElementalModifierDescription(string description)
        {
            if (_view.ElementalDescription != null)
            {
                _view.ElementalDescription.text = description ?? string.Empty;
            }
        }

        // PORTED_RVA: 0x4d57f10
        private void OnBackdropClicked(ClickEvent clickEvent)
        {
            if (clickEvent.target == _view.Backdrop)
            {
                _model.Hide();
            }
        }

        // PORTED_RVA: 0x4d5777c
        private void UpdateView()
        {
            EndGameShopItemDescription description = _model.Slot.Description;
            if (_view.Title != null)
            {
                _view.Title.text = LocalizationManager.GetTermTranslation(_rewardInfo.Name, true) ?? string.Empty;
            }
            if (_view.Description != null)
            {
                _view.Description.text = LocalizationManager.GetTermTranslation(_rewardInfo.Description, true) ?? string.Empty;
            }
            if (_view.Subtitle != null)
            {
                _view.Subtitle.text = LocalizationManager.GetTermTranslation(description.SubtitleTerm, true) ?? string.Empty;
            }
            if (_view.MailMessage != null)
            {
                _view.MailMessage.Term = description.BuyItemNotification;
            }
            UpdatePrice();
            UpdateSoldStatus();
            UpdateLockState();
            _view.EnableInClassList("egs-card-info--blueprint", description.IsBlueprint);
            _view.EnableInClassList("egs-card-info--upgrade", description.IsUpgrade);
            if (description.IsUpgrade)
            {
                SetBackground(_view.UpgradeImage, _rewardInfo.SpriteId);
            }
            UiToolkitViewUtils.SetStateClass(_view, "egs-card-info--rarity", description.RarityState, 4);
            UpdateButtonInteractable();
            UpdateElementalAttackView();
            UpdateLimits();
        }

        // PORTED_RVA: 0x4d57f70
        private void UpdatePrice()
        {
            int priceAmount = (int)_model.Payment.PriceAmount;
            UiToolkitViewUtils.SetDisplayed(_view.Price, priceAmount > 0);
            if (_view.Price != null)
            {
                _view.Price.text = priceAmount.ToString(CultureInfo.InvariantCulture) ?? string.Empty;
            }
            string priceIcon = _model.Payment.PriceIcon;
            bool isEmptyIcon = string.IsNullOrEmpty(priceIcon);
            UiToolkitViewUtils.SetDisplayed(_view.PriceIcon, !isEmptyIcon);
            if (!isEmptyIcon)
            {
                SetBackground(_view.PriceIcon, _model.Payment.PriceIcon);
            }
        }

        // PORTED_RVA: 0x4d58208
        private void UpdateSoldStatus()
        {
            _view.EnableInClassList("egs-card-info--sold-out", _model.Slot.IsSoldOut);
        }

        // PORTED_RVA: 0x4d5827c
        private void UpdateLockState()
        {
            bool paymentRequirement = _model.Payment.CheckRequirement();
            EndGameShopCategoryDescription category = _model.ShopDescription.Categories[_model.Slot.CategoryId];
            bool categoryUnlocked = category.UnlockRequirement.Check(_manager.Player, _manager.EntityContext.Arguments);
            _view.EnableInClassList("egs-card-info--locked", !(paymentRequirement && categoryUnlocked));
            if (_view.LockText != null)
            {
                string text = !categoryUnlocked
                    ? LocalizationManager.GetTermTranslation(category.LockTerm, true)
                    : _model.Slot.Description.UnlockTerm.GetLabel(_manager.Player, _manager.EntityContext.Arguments);
                _view.LockText.text = text ?? string.Empty;
            }
        }

        // PORTED_RVA: 0x4d587d8
        private void UpdateButtonInteractable()
        {
            if (_view.BuyButton != null)
            {
                _view.BuyButton.SetEnabled(CheckAvailable());
            }
        }

        // PORTED_RVA: 0x4d5882c
        private void UpdateElementalAttackView()
        {
            IElementalAttackViewDescription elementalView = _rewardInfo.RewardType == RewardType.BluePrint
                ? _rewardInfo.PreviewDescription3D.GetElementalAttackViewDescription(_manager.References)
                : _rewardInfo.GetElementalAttackViewDescription(_manager.References);
            elementalView.Draw(this, _manager.LoadManager.GetSprite);
        }

        // PORTED_RVA: 0x4d589f8
        private void UpdateLimits()
        {
            int available = _model.Slot.AvailableAmount;
            int max = _model.Slot.Description.MaxAvailableItemsCount;
            bool showLimit = available > 0 && max != 1;
            _view.EnableInClassList("egs-card-info--limit", showLimit);
            if (!showLimit)
            {
                return;
            }
            if (_view.Limit != null)
            {
                _view.Limit.text = string.Format("{0}/{1}", available, max) ?? string.Empty;
            }
        }

        // PORTED_RVA: 0x4d58b38
        private bool CheckAvailable()
        {
            EndGameShopCategoryDescription category = _model.ShopDescription.Categories[_model.Slot.CategoryId];
            if (_model.Slot.IsSoldOut)
            {
                return false;
            }
            if (_model.Slot.AvailableAmount <= 0)
            {
                return false;
            }
            if (!_model.Payment.Check())
            {
                return false;
            }
            if (!_model.Payment.CheckPrice(_manager.Player))
            {
                return false;
            }
            return category.UnlockRequirement.Check(_manager.Player, _manager.EntityContext.Arguments);
        }

        // PORTED_RVA: 0x4d58d6c
        private async void OnBuyButtonClicked()
        {
            if (_model.ShopDescription.NeedConfirmDialog)
            {
                ShowConfirmDialog();
            }
            else
            {
                await ProcessPayment();
            }
        }

        // PORTED_RVA: 0x4d58e14
        private void ShowConfirmDialog()
        {
            YesNoDialog dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<YesNoDialog>(ConfirmDialogId);
            Dictionary<string, object> param = new Dictionary<string, object>();
            param.Add("name", _rewardInfo.Name);
            param.Add("description", _model.ShopDescription.ConfirmBuyDialogDescription);
            param.Add("confirm_price", _model.Payment.FormatPrice());
            param.Add("confirm_icon", _model.Payment.PriceIcon);
            param.Add("confirm_button_state", 3);
            param.Add("buttons_state", 0);
            dialog.SetupParams(param);
            dialog.AddOnConfirm(OnConfirm);
            dialog.Show();
        }

        // PORTED_RVA: 0x4d591a8
        private async void OnConfirm(bool dialogResult)
        {
            if (dialogResult)
            {
                await ProcessPayment();
            }
        }

        // PORTED_RVA: 0x4d59260
        private async IAwaiter<bool> ProcessPayment()
        {
            if (!CheckAvailable())
            {
                return false;
            }
            Arguments arguments = new Arguments();
            arguments.AddString("sublabel", _rewardInfo.Id);
            arguments.AddString("reward_count", ((long)_rewardInfo.Amount).ToString());
            IAwaiter<bool> paymentAwaiter = _model.Payment.PayAsync(arguments, EmptyPaymentSessionData.Instance, _manager.Player);
            _model.Shop.SetSentSlotData(_model.Slot.Id);
            bool success = await paymentAwaiter;
            if (!success)
            {
                return false;
            }
            _model.Slot.Claim();
            _model.Shop.ClearSentSlotData();
            return true;
        }

        // PORTED_RVA: 0x4d59328
        private void OnClaimed()
        {
            if (!_isActive)
            {
                return;
            }
            UpdateButtonInteractable();
            UpdateSoldStatus();
            UpdateLimits();
            ShowMailMessage();
        }

        // PORTED_RVA: 0x4d5935c
        private void ShowMailMessage()
        {
            TweenGroup mailGroup = GetMailGroup();
            if (mailGroup == null)
            {
                return;
            }
            mailGroup.Stop();
            UiToolkitViewUtils.SetDisplayed(_view.MailMessageGroup, true);
            mailGroup.Play();
        }

        // PORTED_RVA: 0x4d57cdc
        private void StopMailMessage()
        {
            TweenGroup mailGroup = GetMailGroup();
            if (mailGroup == null)
            {
                return;
            }
            mailGroup.Stop();
            mailGroup.SetCurrentTime(mailGroup.Duration);
            UiToolkitViewUtils.SetDisplayed(_view.MailMessageGroup, false);
        }

        // PORTED_RVA: 0x4d593b8
        private void HideMailMessage()
        {
            UiToolkitViewUtils.SetDisplayed(_view.MailMessageGroup, false);
        }

        // PORTED_RVA: 0x4d57a54
        private TweenGroup GetMailGroup()
        {
            if (_view.Animations == null || _view.MailMessageGroup == null)
            {
                return null;
            }
            return _view.Animations.TryGetGroup("mail", out TweenGroup group) ? group : null;
        }

        // PORTED_RVA: 0x4d5860c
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

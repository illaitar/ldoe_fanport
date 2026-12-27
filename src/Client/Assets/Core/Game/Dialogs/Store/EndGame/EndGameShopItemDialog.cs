// PORTED_CLASS: Assets.Core.Game.Dialogs.Store.EndGame.EndGameShopItemDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Game.Shop.Payment;
using Assets.Core.Game.Shop.ResourceViewDescriptions;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.Shop.Views;
using Assets.Core.Manager.IAPManagers.Models;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.ElementalDamageRules;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users;
using Assets.Core.UI.Common.Preview;
using Assets.Core.UI.Common.ResourceView;
using Assets.Core.UI.Common.ResourceView.Formatters;
using Client.UI.Common.RewardCustomStats;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using UnityEngine;
using UnityEngine.EventSystems;

using Assets.Core.Extensions;

namespace Assets.Core.Game.Dialogs.Store.EndGame
{
    public class EndGameShopItemDialog : ModalDialogController
    {
        [SerializeField]
        private EndGameShopItemDialogContainer _container;
        private EndGameShop _shopModel;
        private EndGameShopItem _model;
        private IPayment _payment;
        private SingleRewardInfo _rewardInfo;
        private PreviewRewardController _previewController;
        private RewardCustomStatsController _statsController;
        private ResourceViewController _currencyViewController;
        private EndGameShopDescription _shopDescription;
        private TooltipModelView _tooltipModelView;
        private ResourceViewDescription _currencyResourceView;

        // PORTED_RVA: 0x4e1c298
        protected override string AppearAnimation => "EndgameShopCardInfoAppear";

        // PORTED_RVA: 0x4e1c2d8
        protected override string HideAnimation => "EndgameShopCardInfoHide";

        // PORTED_RVA: 0x4e1c318
        protected override void OnInit()
        {
            base.OnInit();
            _shopModel = (EndGameShop)_manager.Player.PlayerShops.GetShop("end_game_shop");
            _shopDescription = (EndGameShopDescription)_manager.References.PlayerShops["end_game_shop"];
            _currencyResourceView = _manager.References.ResourceViewDescriptions[_shopDescription.CurrencyResource];
            _tooltipModelView = _manager.ModelView.TooltipModelView;
        }

        // PORTED_RVA: 0x4e1c524
        protected override void OnShow()
        {
            base.OnShow();
            UpdateData();
            _container.SetInteractable(true);
            InitPreviewController();
            InitStatsController();
            InitCurrencyController();
            UpdateView();
            _manager.AnalyticsManager.CustomTrack(true, true, "endgame_shop", "click", _rewardInfo.Id, (int)_rewardInfo.Amount, string.Empty);
            Attach();
        }

        // PORTED_RVA: 0x4e1c7bc
        private void UpdateInteractable(bool active)
        {
            _container.SetInteractable(active);
        }

        // PORTED_RVA: 0x4e1c8ac
        private void InitStatsController()
        {
            _statsController = new RewardCustomStatsController(
                _manager,
                _container.CustomStatsView.StatList,
                _rewardInfo,
                _model.Description.Stats,
                new StatsViewSettings(true, true),
                _shopDescription.WeaponStatsToDraw);
            _statsController.Activate();
        }

        // PORTED_RVA: 0x4e1c7d4
        private void InitPreviewController()
        {
            _previewController = new PreviewRewardController(
                _manager,
                _container.Preview,
                _rewardInfo,
                _shopDescription.RewardsImages,
                "end_game_shop_card_info");
            _previewController.UsePopUpParams = true;
            _previewController.Activate();
        }

        // PORTED_RVA: 0x4e1c9a8
        private void InitCurrencyController()
        {
            IResource currencyResource = _manager.Player.Resources.Get<IResource>(_shopDescription.CurrencyResource);
            _currencyViewController = new ResourceViewController(
                _manager,
                _container.CurrencyResourceView,
                new LimitedResourceViewFormatter(),
                currencyResource.AsResourceProvider());
            _currencyViewController.Activate();
        }

        // PORTED_RVA: 0x4e1c634
        private void UpdateData()
        {
            _model = GetParam<EndGameShopItem>("slot_model");
            _payment = GetParam<IPayment>("payment");
            _rewardInfo = _payment.GetRewardInfo().GetInfo().FirstOrDefault();
        }

        // PORTED_RVA: 0x4e1cbb0
        private void Attach()
        {
            _container.BuyButton.onClick.AddListener(OnBuyButtonClick);
            _model.OnClaimed += OnClaimed;
            _container.CurrencyResourceGuiClickController.AddOnTapAction(OnResourceTap);
        }

        // PORTED_RVA: 0x4e1cd5c
        private void Detach()
        {
            _container.BuyButton.onClick.RemoveListener(OnBuyButtonClick);
            _model.OnClaimed -= OnClaimed;
            _container.CurrencyResourceGuiClickController.RemoveOnTapAction(OnResourceTap);
        }

        // PORTED_RVA: 0x4e1cebc
        private void OnResourceTap(PointerEventData eventData, bool state)
        {
            if (!state)
            {
                _tooltipModelView.HideTooltip();
            }
            else
            {
                _manager.AnalyticsManager.CustomTrack(true, true, "endgame_shop", "endgame_shop_currency_click", string.Empty, 1, string.Empty);
                ShowResourceTooltip();
            }
        }

        // PORTED_RVA: 0x4e1cf8c
        private void ShowResourceTooltip()
        {
            RectTransform rectTransform = (RectTransform)_container.CurrencyResourceGuiClickController.transform;
            Vector3 position = rectTransform.position;
            Vector3 offset = Vector3.up * rectTransform.rect.height * 0.5f;
            _tooltipModelView.ShowTooltip(_currencyResourceView.Name, _currencyResourceView.Description, position, offset);
        }

        // PORTED_RVA: 0x4e1d0fc
        private async IAwaiter<bool> ProcessPayment()
        {
            if (!CheckAvailable())
            {
                return false;
            }

            Arguments arguments = new Arguments();
            arguments.AddString("sublabel", _rewardInfo.Id);
            arguments.AddString("reward_count", ((long)_rewardInfo.Amount).ToString());
            IAwaiter<bool> awaiter = _payment.PayAsync(arguments, EmptyPaymentSessionData.Instance, _manager.Player);
            _shopModel.SetSentSlotData(_model.Id);
            bool success = await awaiter;
            if (!success)
            {
                return false;
            }

            _model.Claim();
            _shopModel.ClearSentSlotData();
            return true;
        }

        // PORTED_RVA: 0x4e1d1c4
        private void OnClaimed()
        {
            UpdateButtonInteractable();
            UpdateSoldStatus();
            UpdateLimits();
            _container.ItemsSendTextAnimation.StopAndReset();
            _container.ItemsSendTextAnimation.Play();
        }

        // PORTED_RVA: 0x4e1d2dc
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

        // PORTED_RVA: 0x4e1d3f8
        private async void OnBuyButtonClick()
        {
            if (_shopDescription.NeedConfirmDialog)
            {
                ShowConfirmDialog();
            }
            else
            {
                await ProcessPayment();
            }
        }

        // PORTED_RVA: 0x4e1d4a0
        private void ShowConfirmDialog()
        {
            OkNotifyDialog dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<OkNotifyDialog>("general_yes_no");
            Dictionary<string, object> param = new Dictionary<string, object>();
            param["name"] = _rewardInfo.Name;
            param["description"] = _shopDescription.ConfirmBuyDialogDescription;
            param["confirm_price"] = _payment.FormatPrice();
            param["confirm_icon"] = _payment.PriceIcon;
            param["confirm_button_state"] = 3;
            param["buttons_state"] = 0;
            dialog.SetupParams(param);
            dialog.AddOnConfirm(OnConfirm);
            dialog.Show();
        }

        // PORTED_RVA: 0x4e1d81c
        private async void OnConfirm(bool dialogResult)
        {
            if (dialogResult)
            {
                await ProcessPayment();
            }
        }

        // PORTED_RVA: 0x4e1cb58
        private void UpdateView()
        {
            UpdateText();
            UpdatePrice();
            UpdateSoldStatus();
            UpdateLockState();
            UpdateBlueprintStatus();
            UpdateUpgradeStatus();
            UpdateRarity();
            UpdateButtonInteractable();
            UpdateElementalAttackView();
            UpdateLimits();
        }

        // PORTED_RVA: 0x4e1df28
        private void UpdateUpgradeStatus()
        {
            _container.Upgrade.SetSafeActive(_model.Description.IsUpgrade);
            if (_model.Description.IsUpgrade)
            {
                _container.UpgradeImage.sprite = _manager.LoadManager.GetSprite(_rewardInfo.SpriteId);
            }
        }

        // PORTED_RVA: 0x4e1def4
        private void UpdateBlueprintStatus()
        {
            _container.Blueprint.SetSafeActive(_model.Description.IsBlueprint);
        }

        // PORTED_RVA: 0x4e1e000
        private void UpdateElementalAttackView()
        {
            IElementalAttackViewDescription elementalView = _rewardInfo.RewardType == RewardType.BluePrint
                ? _rewardInfo.PreviewDescription3D.GetElementalAttackViewDescription(_manager.References)
                : _rewardInfo.GetElementalAttackViewDescription(_manager.References);
            elementalView.Draw(_container, _manager.LoadManager.GetSprite);
        }

        // PORTED_RVA: 0x4e1d224
        private void UpdateButtonInteractable()
        {
            _container.BuyButton.interactable = CheckAvailable();
        }

        // PORTED_RVA: 0x4e1e24c
        private bool CheckAvailable()
        {
            EndGameShopCategoryDescription category = _shopDescription.Categories[_model.CategoryId];
            if (_model.IsSoldOut)
            {
                return false;
            }
            if (_model.AvailableAmount <= 0)
            {
                return false;
            }
            if (!_payment.Check())
            {
                return false;
            }
            if (!_payment.CheckPrice(_manager.Player))
            {
                return false;
            }
            return category.UnlockRequirement.Check(_manager.Player, _manager.EntityContext.Arguments);
        }

        // PORTED_RVA: 0x4e1d8d4
        private void UpdateText()
        {
            _container.HeaderText.text = LocalizationManager.GetTermTranslation(_rewardInfo.Name, true);
            _container.DescriptionText.text = LocalizationManager.GetTermTranslation(_rewardInfo.Description, true);
            _container.SubtitleText.text = LocalizationManager.GetTermTranslation(_model.Description.SubtitleTerm, true);
            _container.BuyItemNotificationLocalize.Term = _model.Description.BuyItemNotification;
        }

        // PORTED_RVA: 0x4e1da54
        private void UpdatePrice()
        {
            _container.PriceView.Draw((int)_payment.PriceAmount, _manager.LoadManager.GetSprite(_payment.PriceIcon));
        }

        // PORTED_RVA: 0x4e1d254
        private void UpdateSoldStatus()
        {
            _container.SoldGO.SetSafeActive(_model.IsSoldOut);
            _container.BuyButton.gameObject.SetSafeActive(!_model.IsSoldOut);
        }

        // PORTED_RVA: 0x4e1dbd0
        private void UpdateLockState()
        {
            bool paymentRequirement = _payment.CheckRequirement();
            EndGameShopCategoryDescription category = _shopDescription.Categories[_model.CategoryId];
            bool categoryUnlocked = category.UnlockRequirement.Check(_manager.Player, _manager.EntityContext.Arguments);
            _container.LockGO.SetSafeActive(!(paymentRequirement && categoryUnlocked));
            _container.LockText.text = !categoryUnlocked
                ? LocalizationManager.GetTermTranslation(category.LockTerm, true)
                : _model.Description.UnlockTerm.GetLabel(_manager.Player, _manager.EntityContext.Arguments);
        }

        // PORTED_RVA: 0x4e1dfc4
        private void UpdateRarity()
        {
            _container.RarityState.State = _model.Description.RarityState;
        }

        // PORTED_RVA: 0x4e1e464
        protected override void OnNativeReturn()
        {
            if (IsShow)
            {
                OnBackgroundButtonClick();
            }
        }

        // PORTED_RVA: 0x4e1e46c
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x4e1e500
        private void InnerDispose()
        {
            Detach();
            _previewController.Deactivate();
            _statsController.Deactivate();
            _currencyViewController.Deactivate();
        }

        // PORTED_RVA: 0x4e1e544
        protected override void OnHide()
        {
            base.OnHide();
            _container.SetInteractable(false);
            InnerDispose();
        }

        // PORTED_RVA: 0x4e1e574
        protected override void OnDispose()
        {
            base.OnDispose();
            InnerDispose();
        }

        // PORTED_RVA: 0x4e1e590
        public EndGameShopItemDialog()
        {
        }
    }
}

// PORTED_CLASS: Assets.Core.Game.Dialogs.ActionStacksPayDialogController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Game.Shop.Payment;
using Assets.Core.Game.Shop.ResourceViewDescriptions;
using Assets.Core.Game.Shop.Views.Payment;
using Assets.Core.Game.UI.State;
using Assets.Core.Manager.IAPManagers.Models;
using Assets.Core.Manager.LocalCommands;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Content;
using Assets.Core.Models.DomainSpecificLanguage.Price;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Assets.Core.Models.Resources;
using Client.Game.Dialogs;
using Extensions;
using I2.Loc;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Dialogs
{
    public sealed class ActionStacksPayDialogController : YesNowNotifyDialog
    {
        [Space]
        public CustomText CaptionLabel;
        public CustomText DescriptionLabel;
        public CustomText OkButtonLabel;
        [Space]
        public CustomText SubtitleLabel;
        public UIPopupInfoItemsView PopupItemsView;
        public UIPopupInfoParamsView PopupParamsView;
        public ActionStacksParameterRowView ParameterRowView;
        public GameObject ContentBlock;
        public StateGroup AdsStateGroup;
        public AdsButtonContainer AdsButton;
        [Space]
        public List<ActionStackPayItemController> PayItems;

        private const string RequirementFailed = "<color=#FF6060>{0}</color>";
        private const string AdsRewardAdUnitKey = "ads_reward_ad_unit";
        private const string AdsRewardPaymentKey = "ads_reward_payment";
        private const string AdsRewardButtonLabelKey = "ads_reward_button_label";
        private const string AdsRewardAnalyticsLabelKey = "analytics_label";
        private const string AdsRewardPlacementKey = "analytics_placement";

        private CharacterModel _character;
        private IPrice _price;
        private bool _requirementCheck;
        private bool _ignorePrice;
        private string _resourcesTextTerm = string.Empty;
        private string _resourcesNotEnoughTextTerm = string.Empty;
        private string _defaultParameterIconId = string.Empty;
        private IReadOnlyList<UpgradeNotifyParameterDescription> _parameters = Array.Empty<UpgradeNotifyParameterDescription>();
        private bool _layoutCached;
        private RectTransform _rootRect;
        private RectTransform _containerRect;
        private RectTransform _itemsRect;
        private RectTransform _notifyRect;
        private Vector2 _baseItemsPos;
        private Vector2 _baseNotifyPos;
        private float _baseRootHeight;
        private CustomText _subtitleLabel;
        private GameObject _paramsBlock;
        private RectTransform _paramsBlockRect;
        private readonly List<GameObject> _paramsRows = new List<GameObject>();
        private AdsButtonController _adsButtonController;
        private AdsActionPayment _adsRewardPayment;
        private string _adsRewardAdUnit = string.Empty;
        private string _adsRewardButtonLabel = string.Empty;
        private string _adsRewardAnalyticsLabel = string.Empty;
        private string _adsRewardPlacement = string.Empty;
        private string _adsRewardActionId = string.Empty;
        private string _locationId = string.Empty;
        private ILocalCommand _adsLocalCommand;
        private bool _isAdsRewardInProgress;
        private bool _isConfirmByAds;

        // PORTED_RVA: 0x4d1bab0
        public bool IsConfirmedByAds => _isConfirmByAds;

        // PORTED_RVA: 0x4d1bab8
        public void Setup(CharacterModel character, IActionDescription actionDescription, string contentId, bool requirementCheck = true, bool ignorePrice = false, string locationId = default)
        {
            Setup(character, actionDescription.Price, contentId, string.Empty, requirementCheck, ignorePrice, false);
            _adsRewardActionId = actionDescription.Id;
            _locationId = locationId ?? string.Empty;
        }

        // PORTED_RVA: 0x4d1bc6c
        public void Setup(CharacterModel character, IPrice price, string contentId, string overrideButtonLabel = "", bool requirementCheck = true, bool ignorePrice = false, bool useRealPriceForMessage = false)
        {
            ContentView contentView = _manager.References.ContentViews[contentId];
            UpgradeNotifyDescription upgradeNotifyDescription = new UpgradeNotifyDescription(
                contentView,
                requirementCheck ? ECheckBuilding.OK : ECheckBuilding.ERROR,
                overrideButtonLabel);
            Setup(character, price, upgradeNotifyDescription, requirementCheck, ignorePrice, contentView.ParamsNode, useRealPriceForMessage);
        }

        // PORTED_RVA: 0x4d1bdd8
        public void Setup(CharacterModel character, IPrice price, UpgradeNotifyDescription upgradeNotifyDescription, bool requirementCheck = true, bool ignorePrice = false)
        {
            Setup(character, price, upgradeNotifyDescription, requirementCheck, ignorePrice, null, false);
        }

        // PORTED_RVA: 0x4d1bd74
        private void Setup(CharacterModel character, IPrice price, UpgradeNotifyDescription upgradeNotifyDescription, bool requirementCheck, bool ignorePrice, IDictionary<string, object> dialogParamsNode, bool useRealPriceForMessage = false)
        {
            SetupInternal(
                character,
                price,
                upgradeNotifyDescription.CaptionTerm,
                upgradeNotifyDescription.DescriptionTerm,
                upgradeNotifyDescription.ResourcesTextTerm,
                upgradeNotifyDescription.NotEnoughResourcesTextTerm,
                upgradeNotifyDescription.ButtonLabelTerm,
                upgradeNotifyDescription.Parameters,
                upgradeNotifyDescription.DefaultParameterIconId,
                requirementCheck,
                ignorePrice,
                dialogParamsNode,
                useRealPriceForMessage);
        }

        // PORTED_RVA: 0x4d1bdf8
        private void SetupInternal(CharacterModel character, IPrice price, string captionTerm, string subtitleTerm, string resourcesTextTerm, string resourcesNotEnoughTextTerm, string buttonLabelTerm, IReadOnlyList<UpgradeNotifyParameterDescription> parameters, string defaultParameterIconId, bool requirementCheck = true, bool ignorePrice = false, IDictionary<string, object> dialogParamsNode = default, bool useRealPriceForMessage = false)
        {
            _character = character;
            _price = price;
            _requirementCheck = requirementCheck;
            _ignorePrice = ignorePrice;
            _resourcesTextTerm = resourcesTextTerm;
            _resourcesNotEnoughTextTerm = resourcesNotEnoughTextTerm;
            _defaultParameterIconId = defaultParameterIconId;
            _parameters = parameters ?? Array.Empty<UpgradeNotifyParameterDescription>();
            _isConfirmByAds = false;

            InitAdsFallback(dialogParamsNode);
            CacheDynamicLayoutData();

            CustomText subtitleLabel = GetSubtitleLabel();
            CaptionLabel.text = TranslateTerm(captionTerm);
            OkButtonLabel.text = TranslateTerm(buttonLabelTerm);

            bool isPriceEnough = !_ignorePrice || useRealPriceForMessage
                ? _price.Check(_manager.Player)
                : true;

            string resolvedTerm = ResolveResourcesTextTerm(subtitleTerm, isPriceEnough);
            string message = TranslateTerm(resolvedTerm);
            bool showMessage = !string.IsNullOrEmpty(message);
            bool markAsFailed = showMessage && (!_requirementCheck || !isPriceEnough);
            UpdateResourcesMessage(message, showMessage, markAsFailed);

            bool showSubtitle = subtitleLabel != null && !string.IsNullOrEmpty(subtitleTerm) && subtitleTerm != resolvedTerm;
            if (subtitleLabel != null)
            {
                subtitleLabel.gameObject.SetActive(showSubtitle);
                if (showSubtitle)
                {
                    subtitleLabel.text = TranslateTerm(subtitleTerm);
                }
            }

            UpdatePayItems(GetPayItemParams(_price));
            RenderParametersBlock();
            UpdateContentBlock();
            UpdateLayout();
            UpdateConfirmButtonInteractable();
        }

        // PORTED_RVA: 0x4d1dee8
        private void UpdateContentBlock()
        {
            bool active = PopupItemsView.gameObject.activeSelf
                || PopupParamsView.gameObject.activeSelf
                || PopupItemsView.MessageLabel.gameObject.activeSelf;
            ContentBlock.SetSafeActive(active);
        }

        // PORTED_RVA: 0x4d1ca9c
        private string ResolveResourcesTextTerm(string subtitleTerm, bool isPriceEnough)
        {
            if (!_requirementCheck)
            {
                if (string.IsNullOrEmpty(_resourcesTextTerm))
                {
                    return subtitleTerm;
                }
            }
            else if (!isPriceEnough && !string.IsNullOrEmpty(_resourcesNotEnoughTextTerm))
            {
                return _resourcesNotEnoughTextTerm;
            }

            return _resourcesTextTerm;
        }

        // PORTED_RVA: 0x4d1caf8
        private void UpdateResourcesMessage(string message, bool showMessage, bool markAsFailed)
        {
            if (!showMessage)
            {
                message = string.Empty;
            }
            else if (markAsFailed)
            {
                message = string.Format(RequirementFailed, message);
            }

            if (PopupItemsView != null && PopupItemsView.CanRenderMessage)
            {
                PopupItemsView.SetMessage(message);
                return;
            }

            if (DescriptionLabel != null)
            {
                DescriptionLabel.text = message;
            }

            if (_notifyRect != null)
            {
                _notifyRect.gameObject.SetSafeActive(showMessage);
            }
        }

        // PORTED_RVA: 0x4d1d808
        private void UpdatePayItems(IReadOnlyList<ActionPayItemParams> payItems)
        {
            if (PopupItemsView != null && PopupItemsView.CanRenderItems)
            {
                PopupItemsView.SetupItems(_manager, payItems);
                return;
            }

            if (PayItems == null)
            {
                return;
            }

            int i = 0;
            while (i < payItems.Count && i < PayItems.Count)
            {
                PayItems[i].Init(_manager, payItems[i]);
                i++;
            }

            for (; i < PayItems.Count; i++)
            {
                PayItems[i].Dispose();
            }

            UpdateConfirmButtonInteractable();
        }

        // PORTED_RVA: 0x4d1e07c
        private void UpdateConfirmButtonInteractable()
        {
            bool interactable = _requirementCheck && (_ignorePrice || _price.Check(_manager.Player));
            ConfirmButton.interactable = interactable;
            UpdateAdsFallbackState();
        }

        // PORTED_RVA: 0x4d1c1d0
        private void InitAdsFallback(IDictionary<string, object> dialogParamsNode)
        {
            DisposeAdsFallback();
            _adsRewardAdUnit = string.Empty;
            _adsRewardAnalyticsLabel = string.Empty;
            _adsRewardPlacement = string.Empty;
            _adsRewardButtonLabel = string.Empty;
            _isAdsRewardInProgress = false;
            CancelAdsLocalCommand();
            _adsRewardActionId = string.Empty;
            _locationId = string.Empty;
            AdsStateGroup.State = 0;

            if (dialogParamsNode == null)
            {
                return;
            }

            _adsRewardAdUnit = dialogParamsNode.GetString(AdsRewardAdUnitKey, string.Empty);
            _adsRewardAnalyticsLabel = dialogParamsNode.GetString(AdsRewardAnalyticsLabelKey, string.Empty);
            _adsRewardPlacement = dialogParamsNode.GetString(AdsRewardPlacementKey, string.Empty);
            _adsRewardButtonLabel = dialogParamsNode.GetString(AdsRewardButtonLabelKey, string.Empty);
            IDictionary<string, object> paymentNode = dialogParamsNode.TryGetNode(AdsRewardPaymentKey);

            if (string.IsNullOrEmpty(_adsRewardAdUnit) || !paymentNode.ContainsKey("action_id") || !paymentNode.ContainsKey("global_timer_id"))
            {
                return;
            }

            AdsActionPaymentDescription paymentDescription = new AdsActionPaymentDescription(paymentNode);
            _adsRewardPayment = new AdsActionPayment(_manager, paymentDescription);
            _adsRewardPayment.Init();
            _adsButtonController = new AdsButtonController(_manager, AdsButton, _adsRewardAdUnit);
            _adsButtonController.Activate();
            _adsButtonController.Clicked += OnAdsRewardButtonClicked;
            _manager.ModelView.SecondsRate.OnTick += OnSecondsRateTick;
            _adsButtonController.SetLabelTerm(_adsRewardButtonLabel);
        }

        // PORTED_RVA: 0x4d1e18c
        private void UpdateAdsFallbackState()
        {
            if (ConfirmButton.interactable)
            {
                AdsStateGroup.State = 0;
            }
            else
            {
                AdsStateGroup.State = _adsButtonController != null ? 1 : 0;
                if (_adsButtonController != null)
                {
                    UpdateAdsRewardButton();
                    return;
                }
            }

            if (_adsButtonController != null)
            {
                _adsButtonController.SetVisibility(false);
                _adsButtonController.SetInteractable(false);
                _adsButtonController.SetTimer(false, 0.0);
            }
        }

        // PORTED_RVA: 0x4d1e8b0
        private void OnSecondsRateTick()
        {
            UpdateAdsRewardButton();
        }

        // PORTED_RVA: 0x4d1e6a4
        private void UpdateAdsRewardButton()
        {
            if (_adsButtonController == null || AdsStateGroup.State != 1)
            {
                return;
            }

            (int remaining, int max) = _manager.EntityContext.ModelView.AdsModelView.GetRemainingImpressions(_manager.EntityContext, _adsRewardAdUnit);
            bool isCooldownExpired = _adsRewardPayment.IsCooldownExpired;
            bool interactable = remaining > 0 && isCooldownExpired && _adsRewardPayment.CheckPrice(_manager.Player) && !_isAdsRewardInProgress;

            _adsButtonController.SetVisibility(true);
            _adsButtonController.SetInteractable(interactable);

            bool showTimer = remaining <= 0 && isCooldownExpired && !_isAdsRewardInProgress;
            _adsButtonController.SetTimer(showTimer, _adsRewardPayment.CooldownRemainingTime.TotalSeconds);
        }

        // PORTED_RVA: 0x4d1e8b4
        private async void OnAdsRewardButtonClicked()
        {
            if (_adsButtonController == null || _isAdsRewardInProgress || ConfirmButton.interactable)
            {
                return;
            }

            if (!_adsRewardPayment.Check() || !_adsRewardPayment.CheckPrice(_manager.Player))
            {
                return;
            }

            _isAdsRewardInProgress = true;
            UpdateAdsRewardButton();

            if (!string.IsNullOrEmpty(_adsRewardActionId) && !string.IsNullOrEmpty(_locationId))
            {
                _adsLocalCommand = new LocationActionAdsLocalCommand(_manager.Player, _adsRewardActionId, _locationId);
                await _manager.LocalCommandModelController.AddAction(_adsLocalCommand);
            }

            Arguments arguments = new Arguments();
            arguments.AddString("analytics_label", _adsRewardAnalyticsLabel);
            arguments.AddString("sublabel", _adsRewardPlacement);
            arguments.AddLong("analytics_value", 1L);

            bool paid = await _adsRewardPayment.PayAsync(arguments, EmptyPaymentSessionData.Instance, _manager.Player);
            if (paid)
            {
                _isConfirmByAds = true;
                CallConfirmButtonClick();
                CancelAdsLocalCommand();
            }
            else
            {
                CancelAdsLocalCommand();
                _isAdsRewardInProgress = false;
                UpdateAdsRewardButton();
            }
        }

        // PORTED_RVA: 0x4d1e394
        private void CancelAdsLocalCommand()
        {
            if (_adsLocalCommand != null)
            {
                _manager.LocalCommandModelController.Cancel(_adsLocalCommand);
                _adsLocalCommand = null;
            }
        }

        // PORTED_RVA: 0x4d1e24c
        private void DisposeAdsFallback()
        {
            _manager.ModelView.SecondsRate.OnTick -= OnSecondsRateTick;
            if (_adsButtonController != null)
            {
                _adsButtonController.Clicked -= OnAdsRewardButtonClicked;
                _adsButtonController.SetVisibility(false);
                _adsButtonController.Deactivate();
            }

            _adsRewardPayment?.Dispose();
            _adsButtonController = null;
            _adsRewardPayment = null;
        }

        // PORTED_RVA: 0x4d1e988
        public void SetCaption(string caption)
        {
            CaptionLabel.text = caption;
        }

        // PORTED_RVA: 0x4d1cc84
        private List<ActionPayItemParams> GetPayItemParams(IPrice price)
        {
            List<ActionPayItemParams> result = new List<ActionPayItemParams>();
            if (price == null)
            {
                return result;
            }

            if (price is InventoryStacksPrice stacksPrice)
            {
                foreach (KeyValuePair<string, IntPrivate> kvp in stacksPrice.Stacks)
                {
                    string stackId = kvp.Key;
                    InventoryStackView stackView = _manager.References.InventoryStackViews[stackId];
                    int priceAmount = kvp.Value.GetValue();
                    int currentAmount = stacksPrice.GetInventories(_manager.Player)
                        .Sum(inventory => inventory.Inventories.GetStackAmount(stackId));
                    result.Add(new ActionPayItemParams(stackId, stackView.Sprite, stackView.Name, stackView.Description, priceAmount, currentAmount));
                }
            }
            else if (price is ResourcePrice resourcePrice)
            {
                ResourceViewDescription resourceView = _manager.References.ResourceViewDescriptions[resourcePrice.ResourceId];
                int priceAmount = resourcePrice.GetAmountValue(_manager.Player);
                int currentAmount = Convert.ToInt32(_manager.Player.Get<IResourceCollection>("resources").Get<IResource>(resourcePrice.ResourceId).GetAmount());
                result.Add(new ActionPayItemParams(resourcePrice.ResourceId, resourceView.Icon, resourceView.Name, resourceView.Description, priceAmount, currentAmount));
            }
            else if (price is CompositePrice compositePrice)
            {
                foreach (IPrice childPrice in compositePrice.Prices)
                {
                    result.AddRange(GetPayItemParams(childPrice));
                }
            }

            return result;
        }

        // PORTED_RVA: 0x4d1c6ec
        private void CacheDynamicLayoutData()
        {
            if (_layoutCached)
            {
                return;
            }

            _rootRect = Root.GetComponent<RectTransform>();
            _baseRootHeight = _rootRect != null ? _rootRect.sizeDelta.y : 0f;
            _itemsRect = ResolveItemsRectTransform();
            _notifyRect = ResolveNotifyRectTransform();

            _containerRect = _itemsRect != null ? _itemsRect.parent as RectTransform : null;
            if (_containerRect == null && _notifyRect != null)
            {
                _containerRect = _notifyRect.parent as RectTransform;
            }

            if (_itemsRect != null)
            {
                _baseItemsPos = _itemsRect.anchoredPosition;
            }

            if (_notifyRect != null)
            {
                _baseNotifyPos = _notifyRect.anchoredPosition;
            }

            _layoutCached = true;
        }

        // PORTED_RVA: 0x4d1e9a8
        private RectTransform ResolveItemsRectTransform()
        {
            if (PopupItemsView != null && PopupItemsView.ItemsRectTransform != null)
            {
                return PopupItemsView.ItemsRectTransform;
            }

            if (PayItems != null && PayItems.Count > 0 && PayItems[0] != null)
            {
                return PayItems[0].RootTransform.parent as RectTransform;
            }

            return null;
        }

        // PORTED_RVA: 0x4d1eb3c
        private RectTransform ResolveNotifyRectTransform()
        {
            if (PopupItemsView != null && PopupItemsView.MessageRectTransform != null)
            {
                return PopupItemsView.MessageRectTransform;
            }

            if (DescriptionLabel != null)
            {
                return DescriptionLabel.transform.parent as RectTransform;
            }

            return null;
        }

        // PORTED_RVA: 0x4d1c97c
        private CustomText GetSubtitleLabel()
        {
            return SubtitleLabel != null ? SubtitleLabel : _subtitleLabel;
        }

        // PORTED_RVA: 0x4d1db48
        private void RenderParametersBlock()
        {
            if (PopupParamsView != null)
            {
                RenderPopupParametersBlock();
                return;
            }

            ClearParameterRows();
            if (_parameters == null || _parameters.Count == 0 || _containerRect == null)
            {
                if (_paramsBlock != null)
                {
                    _paramsBlock.SetSafeActive(false);
                }
                return;
            }

            if (_paramsBlock == null || _paramsBlockRect == null)
            {
                return;
            }

            _paramsBlock.SetActive(true);
            foreach (UpgradeNotifyParameterDescription parameter in _parameters)
            {
                CreateParameterRow(parameter);
            }
        }

        // PORTED_RVA: 0x4d1ec70
        private void RenderPopupParametersBlock()
        {
            if (_parameters == null || _parameters.Count == 0)
            {
                PopupParamsView.Clear();
            }

            List<UIPopupInfoParamCellData> cells = new List<UIPopupInfoParamCellData>(_parameters.Count);
            foreach (UpgradeNotifyParameterDescription parameter in _parameters)
            {
                cells.Add(new UIPopupInfoParamCellData(
                    GetParameterSprite(parameter),
                    TranslateTerm(parameter.Term),
                    parameter.FirstAmount,
                    parameter.SecondAmount));
            }

            PopupParamsView.Setup(cells);
        }

        // PORTED_RVA: 0x4d1f314
        private void CreateParameterRow(UpgradeNotifyParameterDescription parameter)
        {
            if (_paramsBlock == null)
            {
                return;
            }

            ActionStacksParameterRowView row = Instantiate(ParameterRowView, _paramsBlock.transform);
            row.SetIcon(GetParameterSprite(parameter));
            row.SetText(GetParameterText(parameter));
            _paramsRows.Add(row.gameObject);
        }

        // PORTED_RVA: 0x4d1f4dc
        private Sprite GetParameterSprite(UpgradeNotifyParameterDescription parameter)
        {
            string iconId = string.IsNullOrEmpty(parameter.IconId) ? _defaultParameterIconId : parameter.IconId;
            if (string.IsNullOrEmpty(iconId))
            {
                return null;
            }

            return _manager.LoadManager.GetSprite(iconId);
        }

        // PORTED_RVA: 0x4d1f554
        private string GetParameterText(UpgradeNotifyParameterDescription parameter)
        {
            string text = TranslateTerm(parameter.Term);
            string first = TranslateTerm(parameter.FirstAmount);
            string second = TranslateTerm(parameter.SecondAmount);

            string valueText;
            if (!string.IsNullOrEmpty(first) && !string.IsNullOrEmpty(second))
            {
                valueText = first + " -> " + second;
            }
            else
            {
                valueText = !string.IsNullOrEmpty(first) ? first : second;
            }

            if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(valueText))
            {
                return !string.IsNullOrEmpty(text) ? text : valueText;
            }

            return text + ": " + valueText;
        }

        // PORTED_RVA: 0x4d1df78
        private void UpdateLayout()
        {
            if (!_layoutCached || _rootRect == null || _itemsRect == null || _notifyRect == null)
            {
                return;
            }

            if (GetParametersRectTransform() == null)
            {
                HideParametersBlock();
            }
        }

        // PORTED_RVA: 0x4d1f674
        private RectTransform GetParametersRectTransform()
        {
            if (PopupParamsView != null)
            {
                return PopupParamsView.ViewRectTransform;
            }

            return _paramsBlockRect;
        }

        // PORTED_RVA: 0x4d1f6fc
        private void HideParametersBlock()
        {
            if (PopupParamsView != null)
            {
                PopupParamsView.Clear();
            }
            else if (_paramsBlock != null)
            {
                _paramsBlock.SetSafeActive(false);
            }
        }

        // PORTED_RVA: 0x4d1f15c
        private void ClearParameterRows()
        {
            foreach (GameObject row in _paramsRows)
            {
                if (row != null)
                {
                    Destroy(row);
                }
            }

            _paramsRows.Clear();
        }

        // PORTED_RVA: 0x4d1f7c4
        private void ResetDynamicLayout()
        {
            if (!_layoutCached)
            {
                return;
            }

            CustomText subtitleLabel = GetSubtitleLabel();
            if (_rootRect != null)
            {
                _rootRect.sizeDelta = new Vector2(_rootRect.sizeDelta.x, _baseRootHeight);
            }

            if (_itemsRect != null)
            {
                _itemsRect.anchoredPosition = _baseItemsPos;
            }

            if (_notifyRect != null)
            {
                _notifyRect.anchoredPosition = _baseNotifyPos;
                _notifyRect.gameObject.SetActive(true);
            }

            if (subtitleLabel != null)
            {
                subtitleLabel.gameObject.SetActive(false);
            }

            HideParametersBlock();
            ClearParameterRows();
        }

        // PORTED_RVA: 0x4d1c9f4
        private static string TranslateTerm(string term)
        {
            return string.IsNullOrEmpty(term) ? string.Empty : LocalizationManager.GetTermTranslation(term);
        }

        // PORTED_RVA: 0x4d1f974
        private void DisposePayItems()
        {
            if (PopupItemsView != null && PopupItemsView.CanRenderItems)
            {
                PopupItemsView.DisposeItems();
                return;
            }

            if (PayItems != null)
            {
                foreach (ActionStackPayItemController item in PayItems)
                {
                    item.Dispose();
                }
            }
        }

        // PORTED_RVA: 0x4d1fb1c
        protected override void OnHidden()
        {
            _manager.ModelView.TooltipModelView.HideTooltip();
            DisposePayItems();
            ResetDynamicLayout();
            DisposeAdsFallback();
            _isAdsRewardInProgress = false;
            _isConfirmByAds = false;
            AdsStateGroup.State = 0;
        }

        // PORTED_RVA: 0x4d1fb84
        public override void Dispose()
        {
            DisposePayItems();
            ResetDynamicLayout();
            DisposeAdsFallback();
            _isAdsRewardInProgress = false;
            _isConfirmByAds = false;
            AdsStateGroup.State = 0;
            base.Dispose();
        }

        // PORTED_RVA: 0x4d1fbd0
        public ActionStacksPayDialogController()
        {
        }
    }
}

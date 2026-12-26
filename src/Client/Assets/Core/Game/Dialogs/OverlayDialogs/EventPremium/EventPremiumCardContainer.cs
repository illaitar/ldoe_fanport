// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.EventPremium.EventPremiumCardContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Game.Shop.Containers.Packs.Logic;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.UI.State;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.EventPremium
{
    public sealed class EventPremiumCardContainer : MonoBehaviour, IShopLogicContainer, IShopPackPriceTsContainer, IShopPackProfitTsContainer, IShopPackVipPointsLogicContainer, IShopPackExpiringContainer
    {
        private enum PriceLayoutState
        {
            WithoutOldPrice = 0,
            WithOldPrice = 1,
        }

        private enum DivideRewardsByAvailability
        {
            NoDivide = 0,
            Divide = 1,
        }

        private enum UnavailableRewardsState
        {
            Hide = 0,
            Show = 1,
        }

        [SerializeField]
        private CustomText _title;

        [SerializeField]
        private LayoutElement _layoutElement;

        [SerializeField]
        private StateElementBase _profitVisibilityState;

        [SerializeField]
        private StateElementBase _profitLayoutState;

        [Space]
        [SerializeField]
        private CustomText _profitPrimaryLabel;

        [SerializeField]
        private CustomText _profitSecondaryLabel;

        [Space]
        [SerializeField]
        private CustomText _profitRewardsLabel;

        [SerializeField]
        private List<RewardCell> _profitRewardCells;

        [SerializeField]
        private StateElementBase _rewardsVisibilityState;

        [SerializeField]
        private CustomText _rewardsLabel;

        [SerializeField]
        private Transform _rewardsRoot;

        [SerializeField]
        private Button _buyButton;

        [SerializeField]
        private CustomText _priceAmount;

        [SerializeField]
        private CustomText _oldPriceAmount;

        [SerializeField]
        private StateElementBase _priceLayoutState;

        [SerializeField]
        private GameObject _buyProfitRoot;

        [SerializeField]
        private CustomText _buyProfitLabel;

        [SerializeField]
        private GameObject _vipPointsRoot;

        [SerializeField]
        private CustomText _vipPointsAmount;

        [SerializeField]
        private StateElementBase _divideRewardsByAvailabilityState;

        [SerializeField]
        private StateElementBase _unavailableRewardsState;

        [SerializeField]
        private ScrollRect _rewardsScroll;

        [SerializeField]
        private RectTransform _singleScrollContent;

        [SerializeField]
        private RectTransform _doubleScrollContent;

        [SerializeField]
        private Transform _availableRewardsRoot;

        [SerializeField]
        private Transform _unavailableRewardsRoot;

        public LayoutElement LayoutElement
        {
            // PORTED_RVA: 0x4f8df00
            get => _layoutElement;
        }

        public IReadOnlyList<RewardCell> ProfitRewardCells
        {
            // PORTED_RVA: 0x4f8df08
            get => _profitRewardCells;
        }

        public Transform RewardsRoot
        {
            // PORTED_RVA: 0x4f8df10
            get => _rewardsRoot;
        }

        public Transform AvailableRewardsRoot
        {
            // PORTED_RVA: 0x4f8df18
            get => _availableRewardsRoot;
        }

        public Transform UnavailableRewardsRoot
        {
            // PORTED_RVA: 0x4f8df20
            get => _unavailableRewardsRoot;
        }

        public Button BuyButton
        {
            // PORTED_RVA: 0x4f8df28
            get => _buyButton;
        }

        // PORTED_RVA: 0x4f8df30
        public void SetTitle(string titleTerm)
        {
            _title.text = LocalizationManager.GetTermTranslation(titleTerm);
        }

        // PORTED_RVA: 0x4f8dfd4
        public void SetProfit(ProfitVisibilityState visibilityState, ProfitLayoutState layoutState)
        {
            _profitVisibilityState.State = (int)visibilityState;
            _profitLayoutState.State = (int)layoutState;
        }

        // PORTED_RVA: 0x4f8e01c
        public void SetProfitPrimaryText(string term)
        {
            _profitPrimaryLabel.text = LocalizationManager.GetTermTranslation(term);
        }

        // PORTED_RVA: 0x4f8e0c0
        public void SetProfitSecondaryText(string term)
        {
            _profitSecondaryLabel.text = LocalizationManager.GetTermTranslation(term);
        }

        // PORTED_RVA: 0x4f8e164
        public void SetRewardsVisibilityState(RewardsVisibilityState state)
        {
            _rewardsVisibilityState.State = (int)state;
        }

        // PORTED_RVA: 0x4f8e180
        public void SetProfitRewardsLabel(string labelTerm)
        {
            _profitRewardsLabel.text = LocalizationManager.GetTermTranslation(labelTerm);
        }

        // PORTED_RVA: 0x4f8e224
        public void SetRewardsLabel(string label)
        {
            _rewardsLabel.text = label;
        }

        // PORTED_RVA: 0x4f8e23c
        public void SetBuyButtonInteractable(bool interactable)
        {
            _buyButton.interactable = interactable;
        }

        // PORTED_RVA: 0x4f8e258
        public void SetDivideRewardsByAvailabilityState(bool divide)
        {
            _divideRewardsByAvailabilityState.State = (int)(divide ? DivideRewardsByAvailability.Divide : DivideRewardsByAvailability.NoDivide);
            _rewardsScroll.content = divide ? _doubleScrollContent : _singleScrollContent;
        }

        // PORTED_RVA: 0x4f8e2b0
        public void SetUnavailableRewardsState(bool show)
        {
            _unavailableRewardsState.State = (int)(show ? UnavailableRewardsState.Show : UnavailableRewardsState.Hide);
        }

        // PORTED_RVA: 0x4f8e2d0
        void IShopLogicContainer.HideAllLogicsObjects()
        {
        }

        // PORTED_RVA: 0x4f8e2d4
        public void SetPrice(string price, string oldPrice = default, string icon = default)
        {
            _priceAmount.text = price;
            bool hasOldPrice = !string.IsNullOrEmpty(oldPrice);
            _priceLayoutState.State = (int)(hasOldPrice ? PriceLayoutState.WithOldPrice : PriceLayoutState.WithoutOldPrice);
            if (hasOldPrice)
            {
                _oldPriceAmount.text = oldPrice;
            }
        }

        // PORTED_RVA: 0x4f8e368
        public void SetProfit(string profit)
        {
            _buyProfitRoot.SetSafeActive(true);
            _buyProfitLabel.text = profit;
        }

        // PORTED_RVA: 0x4f8e3a8
        public void HideProfit()
        {
            _buyProfitRoot.SetSafeActive(false);
        }

        // PORTED_RVA: 0x4f8e3b8
        void IShopPackVipPointsLogicContainer.UpdateVipPoints(int pointsAmount)
        {
            _vipPointsRoot.SetSafeActive(pointsAmount > 0);
            _vipPointsAmount.text = pointsAmount.ToString();
        }

        // PORTED_RVA: 0x4f8e410
        public void SetTimerState(bool state)
        {
        }

        // PORTED_RVA: 0x4f8e414
        public void SetTime(double time)
        {
        }

        // PORTED_RVA: 0x4f8e418
        public void SetExpiredState()
        {
        }

        // PORTED_RVA: 0x4f8e41c
        public EventPremiumCardContainer()
        {
        }
    }
}

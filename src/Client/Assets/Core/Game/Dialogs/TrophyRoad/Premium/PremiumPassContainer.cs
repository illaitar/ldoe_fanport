// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoad.Premium.PremiumPassContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Shop.Containers.Packs.Logic;
using Assets.Core.Game.UI.State;
using Extensions;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Utils;

namespace Assets.Core.Game.Dialogs.TrophyRoad.Premium
{
    public class PremiumPassContainer : MonoBehaviour, IShopLogicContainer, IShopPackProfitTsContainer, IShopPackVipPointsLogicContainer, IShopPackPriceTsContainer, IShopPackExpiringContainer
    {
        private enum PriceLayoutState
        {
            WithoutOldPrice = 0,
            WithOldPrice = 1,
        }

        [SerializeField]
        private CustomText _title;
        [SerializeField]
        private PremiumBonusContainer _premiumBonusPrefab;
        [SerializeField]
        private RectTransform _bonusesRoot;
        [SerializeField]
        private GameObject _vipPointsRoot;
        [SerializeField]
        private CustomText _vipPointsAmount;
        [SerializeField]
        private GameObject _profitRoot;
        [SerializeField]
        private CustomText _profitLabel;
        [SerializeField]
        private Button _buyButton;
        [SerializeField]
        private CustomText _priceAmount;
        [SerializeField]
        private CustomText _premiumDurationLabel;
        [SerializeField]
        private CustomText _oldPriceAmount;
        [SerializeField]
        private StateElementBase _priceLayoutState;
        [SerializeField]
        private CustomText _premiumTimerLabel;
        [SerializeField]
        private CustomText _remainingPremiumTimer;
        [SerializeField]
        private PremiumSpecialBonusContainer _specialBonusContainer;

        // PORTED_RVA: 0x4e0e4a4
        public Button BuyButton => _buyButton;

        // PORTED_RVA: 0x4e0e4ac
        public PremiumSpecialBonusContainer SpecialBonusContainer => _specialBonusContainer;

        // PORTED_RVA: 0x4e0e4b4
        public void SetTitle(string term)
        {
            _title.text = LocalizationManager.GetTermTranslation(term);
        }

        // PORTED_RVA: 0x4e0e558
        public PremiumBonusContainer CreateBonus(float horizontalOffset)
        {
            PremiumBonusContainer bonus = Instantiate(_premiumBonusPrefab, _bonusesRoot);
            bonus.SetLeftPadding(-horizontalOffset);
            return bonus;
        }

        // PORTED_RVA: 0x4e0e600
        public void RemoveBonus(PremiumBonusContainer container)
        {
            Destroy(container.gameObject);
        }

        // PORTED_RVA: 0x4e0e674
        public void SetPremiumDuration(double durationAmount, string durationTerm)
        {
            _premiumDurationLabel.text = "/ " + (durationAmount > 0.0 ? TextHelper.ParsTime(durationAmount) : LocalizationManager.GetTermTranslation(durationTerm));
        }

        // PORTED_RVA: 0x4e0e78c
        public void SetPremiumTimerLabel(string term)
        {
            _premiumTimerLabel.text = LocalizationManager.GetTermTranslation(term);
        }

        // PORTED_RVA: 0x4e0e830
        void IShopPackPriceTsContainer.SetPrice(string price, string oldPrice, string icon)
        {
            _priceAmount.text = price;
            _oldPriceAmount.text = string.IsNullOrEmpty(oldPrice) ? string.Empty : oldPrice;
            _priceLayoutState.State = (int)(string.IsNullOrEmpty(oldPrice) ? PriceLayoutState.WithoutOldPrice : PriceLayoutState.WithOldPrice);
        }

        // PORTED_RVA: 0x4e0e8c4
        public void SetBuyButtonActive(bool isInteractable)
        {
            _buyButton.interactable = isInteractable;
        }

        // PORTED_RVA: 0x4e0e8e0
        void IShopLogicContainer.HideAllLogicsObjects()
        {
            ((IShopPackProfitTsContainer)this).HideProfit();
        }

        // PORTED_RVA: 0x4e0e8f0
        void IShopPackProfitTsContainer.SetProfit(string profit)
        {
            _profitRoot.SetSafeActive(true);
            _profitLabel.text = profit;
        }

        // PORTED_RVA: 0x4e0e930
        void IShopPackProfitTsContainer.HideProfit()
        {
            _profitRoot.SetSafeActive(false);
        }

        // PORTED_RVA: 0x4e0e940
        void IShopPackVipPointsLogicContainer.UpdateVipPoints(int pointsAmount)
        {
            _vipPointsRoot.SetSafeActive(pointsAmount > 0);
            _vipPointsAmount.text = pointsAmount.ToString();
        }

        // PORTED_RVA: 0x4e0e998
        void IShopPackExpiringContainer.SetTimerState(bool state)
        {
        }

        // PORTED_RVA: 0x4e0e99c
        void IShopPackExpiringContainer.SetTime(double time)
        {
            _remainingPremiumTimer.text = TextHelper.ParsTime(time);
        }

        // PORTED_RVA: 0x4e0ea20
        void IShopPackExpiringContainer.SetExpiredState()
        {
        }

        // PORTED_RVA: 0x4e0ea24
        public PremiumPassContainer()
        {
        }
    }
}

// PORTED_CLASS: Assets.Core.Game.Dialogs.Store.EndGame.PlayerShopItemContainerBase
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Shop.Payment;
using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Store.EndGame
{
    public abstract class PlayerShopItemContainerBase : MonoBehaviour
    {
        private enum SoldStatus
        {
            Available = 0,
            Sold = 1,
            ComingSoonLocked = 2,
        }

        [SerializeField]
        private StateGroup _soldState;
        [SerializeField]
        private CustomText _priceAmount;
        [SerializeField]
        private Image _priceIcon;
        [SerializeField]
        private GameObject RootGO;
        [field: SerializeField]
        public Button SlotButton { get; private set; }

        // PORTED_RVA: 0x4e216b0
        public void SetActive(bool value)
        {
            RootGO.SetSafeActive(value);
        }

        // PORTED_RVA: 0x4e216bc
        public void UpdatePrice(GameManager manager, IPayment payment)
        {
            _priceAmount.text = payment.FormatPrice();
            UpdatePriceIcon(manager, payment);
        }

        // PORTED_RVA: 0x4e21918
        public void UpdateSoldOrComingSoonStatus(bool value, bool comingSoonUnlocked)
        {
            _soldState.State = comingSoonUnlocked
                ? (value ? (int)SoldStatus.Sold : (int)SoldStatus.Available)
                : (int)SoldStatus.ComingSoonLocked;
        }

        // PORTED_RVA: 0x4e21794
        private void UpdatePriceIcon(GameManager manager, IPayment payment)
        {
            bool hasIcon = !string.IsNullOrEmpty(payment.PriceIcon);
            _priceIcon.gameObject.SetSafeActive(hasIcon);
            if (hasIcon)
            {
                _priceIcon.sprite = manager.LoadManager.GetSprite(payment.PriceIcon);
            }
        }

        // PORTED_RVA: 0x4e1ab90
        protected PlayerShopItemContainerBase()
        {
        }
    }
}

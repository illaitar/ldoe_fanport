// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.ConfirmBuyDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Game.Shop.RewardInfo;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class ConfirmBuyDialog : YesNowNotifyDialog
    {
        [SerializeField]
        private ConfirmBuyDialogContainer _container;

        private AdsButtonController _adsButtonController;

        // PORTED_RVA: 0x502bf84
        protected override void OnShow()
        {
            base.OnShow();
            SingleRewardInfo rewardInfo = GetParam<SingleRewardInfo>("reward_info");
            double priceAmount = GetParam<double>("price_amount");
            string priceIcon = GetParam<string>("price_icon");
            string adUnit = GetParam<string>("ad_unit");
            bool isAdsBuyButton = GetParam<bool>("is_ads_buy_button");

            _container.RewardCell.Init(_manager, rewardInfo);
            _container.RewardCell.Draw();
            _container.Title.text = LocalizationManager.GetTermTranslation(rewardInfo.Name);
            _container.Description.text = LocalizationManager.GetTermTranslation(rewardInfo.Description);
            _container.PriceView.Draw(double.IsInfinity(priceAmount) ? int.MinValue : (int)priceAmount, _manager.LoadManager.GetSprite(priceIcon));
            _container.ButtonsState.State = isAdsBuyButton ? 1 : 0;

            _adsButtonController = new AdsButtonController(_manager, _container.AdsButton, adUnit);
            _adsButtonController.Activate();
            _adsButtonController.Clicked += OnAdsButtonClick;
        }

        // PORTED_RVA: 0x502c34c
        private void OnAdsButtonClick()
        {
            OnConfirmButtonClick();
        }

        // PORTED_RVA: 0x502c35c
        protected override void OnNativeReturn()
        {
            OnBackgroundButtonClick();
        }

        // PORTED_RVA: 0x502c36c
        protected override void OnHide()
        {
            base.OnHide();
            _adsButtonController.Clicked -= OnAdsButtonClick;
            _adsButtonController.Deactivate();
        }

        // PORTED_RVA: 0x502c418
        public override void Dispose()
        {
            if (_adsButtonController != null)
            {
                _adsButtonController.Clicked -= OnAdsButtonClick;
            }
            base.Dispose();
            _container.RewardCell.Dispose();
            _adsButtonController?.Deactivate();
        }

        // PORTED_RVA: 0x502c4e4
        public ConfirmBuyDialog()
        {
        }
    }
}

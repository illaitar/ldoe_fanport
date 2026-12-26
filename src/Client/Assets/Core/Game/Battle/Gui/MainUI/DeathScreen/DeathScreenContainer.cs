// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.DeathScreen.DeathScreenContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Gui.MainUI.DeathScreen
{
    public class DeathScreenContainer : global::UnityEngine.MonoBehaviour
    {
        private enum ButtonsLayout
        {
            FreeInsurance = 0,
            ReviveAndAdsInsurance = 1,
            Revive = 2,
        }

        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.GameObject Root;
        [global::UnityEngine.SpaceAttribute]
        public global::TMPro.CustomText CaptionLabel;
        public global::TMPro.CustomText ReasonLabel;
        public global::TMPro.CustomText TimeLife;
        [global::UnityEngine.SpaceAttribute]
        public global::Assets.Core.Game.Battle.Gui.MainUI.DeathScreen.DeathScreenItemsScrollAdapter ItemsScrollAdapter;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.UI.State.StateElementBase _scrollState;
        [global::UnityEngine.SpaceAttribute]
        public global::Assets.Core.Any.Tween.AlphaAnimation BackgrounAnimation;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.UI.Button _freeInsuranceReviveButton;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.UI.Button _reviveButton;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.UI.Button _coinReviveButton;
        [global::UnityEngine.SerializeField]
        private global::TMPro.CustomText _coinRevivePrice;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Dialogs.AdsButtonContainer _insuranceReviveButtonContainer;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.UI.State.StateElementBase _buttonsLayout;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.UI.State.StateElementBase _showState;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.UI.State.StateElementBase _reviveButtonTimerState;
        [global::UnityEngine.SerializeField]
        private global::TMPro.CustomText _reviveButtonTimerText;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.UI.Common.ResourceView.ResourceView _currencyResourceView;

        public global::UnityEngine.UI.Button FreeInsuranceReviveButton
        {
            // PORTED_RVA: 0x4cebac4
            get => _freeInsuranceReviveButton;
        }

        public global::UnityEngine.UI.Button ReviveButton
        {
            // PORTED_RVA: 0x4cebacc
            get => _reviveButton;
        }

        public global::UnityEngine.UI.Button CoinReviveButton
        {
            // PORTED_RVA: 0x4cebad4
            get => _coinReviveButton;
        }

        public global::TMPro.CustomText CoinRevivePrice
        {
            // PORTED_RVA: 0x4cebadc
            get => _coinRevivePrice;
        }

        public global::Assets.Core.Game.Dialogs.AdsButtonContainer InsuranceReviveButtonContainer
        {
            // PORTED_RVA: 0x4cebae4
            get => _insuranceReviveButtonContainer;
        }

        public global::Assets.Core.UI.Common.ResourceView.ResourceView CurrencyResourceView
        {
            // PORTED_RVA: 0x4cebaec
            get => _currencyResourceView;
        }

        public global::Assets.Core.Game.UI.State.StateElementBase ReviveButtonTimerState
        {
            // PORTED_RVA: 0x4cebaf4
            get => _reviveButtonTimerState;
        }

        public global::TMPro.CustomText ReviveButtonTimerText
        {
            // PORTED_RVA: 0x4cebafc
            get => _reviveButtonTimerText;
        }

        // PORTED_RVA: 0x4cebb04
        public void SetVisibleState(bool isVisible)
        {
            if (_showState != null)
            {
                _showState.State = isVisible ? 1 : 0;
            }
        }

        // PORTED_RVA: 0x4cebba0
        public void SetScrollState(bool isScrollable)
        {
            if (_scrollState != null)
            {
                _scrollState.State = isScrollable ? 0 : 1;
            }
        }

        // PORTED_RVA: 0x4cebc40
        public void SetButtonsLayout(bool isFreeInsuranceReviveAvailable, bool isAdsInsuranceReviveAvailable)
        {
            _buttonsLayout.State = (int)GetButtonsLayout(isFreeInsuranceReviveAvailable, isAdsInsuranceReviveAvailable);
        }

        // PORTED_RVA: 0x4cebc74
        private global::Assets.Core.Game.Battle.Gui.MainUI.DeathScreen.DeathScreenContainer.ButtonsLayout GetButtonsLayout(bool isFreeInsuranceReviveAvailable, bool isAdsInsuranceReviveAvailable)
        {
            if (isFreeInsuranceReviveAvailable)
            {
                return ButtonsLayout.FreeInsurance;
            }
            if (isAdsInsuranceReviveAvailable)
            {
                return ButtonsLayout.ReviveAndAdsInsurance;
            }
            return ButtonsLayout.Revive;
        }

        // PORTED_RVA: 0x4cebc90
        public DeathScreenContainer()
        {
        }
    }
}

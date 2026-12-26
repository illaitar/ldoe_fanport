// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.DailyLogin.DailyLoginDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.OverlayDialogs.DailyLogin
{
    public class DailyLoginDialogContainer : global::UnityEngine.MonoBehaviour
    {
        private enum BuyButtonsState
        {
            SkipForAds = 0,
            SkipForCoins = 1,
            NoBuyButtons = 2,
        }

        private enum DialogPaddingsState
        {
            BigPaddings = 0,
            SmallPaddings = 1,
        }

        [global::UnityEngine.SerializeField]
        private global::TMPro.CustomText _datesText;
        [global::UnityEngine.SerializeField]
        private global::I2.Loc.Localize _headerText;
        [global::UnityEngine.SerializeField]
        private global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.OverlayDialogs.DailyLogin.Week.DailyLoginWeekController> _weeks;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.UI.Button _claimButton;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.GameObject _claimButtonAmountGO;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Dialogs.AdsButtonContainer _adsButtonContainer;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Any.Tween.AlphaAnimation _itemsToInboxAnimation;
        [global::UnityEngine.SerializeField]
        private global::TMPro.CustomText _claimButtonAmount;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.UI.State.StateElementBase _buyButtonsState;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.UI.State.StateElementBase _dialogPaddingsState;

        [field: global::UnityEngine.SpaceAttribute]
        [field: global::UnityEngine.SerializeField]
        // PORTED_RVA: 0x4f9b724
        // PORTED_RVA: 0x4f9b72c
        public global::UnityEngine.UI.Image SkipDayPriceIcon { get; private set; }

        [field: global::UnityEngine.SerializeField]
        // PORTED_RVA: 0x4f9b734
        // PORTED_RVA: 0x4f9b73c
        public global::TMPro.CustomText SkipDayPrice { get; private set; }

        [field: global::UnityEngine.SerializeField]
        // PORTED_RVA: 0x4f9b744
        // PORTED_RVA: 0x4f9b74c
        public global::UnityEngine.UI.Button BuyForCoinsButton { get; private set; }

        public global::UnityEngine.UI.Button ClaimButton
        {
            // PORTED_RVA: 0x4f9b754
            get => _claimButton;
        }

        public global::Assets.Core.Game.Dialogs.AdsButtonContainer AdsButtonContainer
        {
            // PORTED_RVA: 0x4f9b75c
            get => _adsButtonContainer;
        }

        public global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.OverlayDialogs.DailyLogin.Week.DailyLoginWeekController> Weeks
        {
            // PORTED_RVA: 0x4f9b764
            get => _weeks;
        }

        // PORTED_RVA: 0x4f992d8
        public void SetDatesText(string text)
        {
            _datesText.text = text;
        }

        // PORTED_RVA: 0x4f992f0
        public void SetHeaderText(string headerTerm)
        {
            _headerText.Term = headerTerm;
        }

        // PORTED_RVA: 0x4f990b4
        public void SetBuyButtonsState(bool isSkipForAds, bool hasFreeSkippedRewards)
        {
            _buyButtonsState.State = hasFreeSkippedRewards ? (isSkipForAds ? 0 : 1) : 2;
        }

        // PORTED_RVA: 0x4f98ae0
        public void SetBuyButtonsState(bool isFewWeeks)
        {
            _dialogPaddingsState.State = isFewWeeks ? 0 : 1;
        }

        // PORTED_RVA: 0x4f991b8
        public void SetClaimButtonAmount(int value)
        {
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_claimButtonAmountGO, value > 0);
            _claimButtonAmount.SetText(string.Format("({0})", value));
        }

        // PORTED_RVA: 0x4f997bc
        public void PlayItemsToInboxAnimation()
        {
            _itemsToInboxAnimation.Play();
        }

        // PORTED_RVA: 0x4f9b76c
        public DailyLoginDialogContainer()
        {
        }
    }
}

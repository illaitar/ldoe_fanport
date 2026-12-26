// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.DailyLogin.Week.RewardCell.DailyLoginRewardContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.OverlayDialogs.DailyLogin.Week.RewardCell
{
    public class DailyLoginRewardContainer : global::UnityEngine.MonoBehaviour
    {
        private enum BuyIconState
        {
            Active = 0,
            Inactive = 1,
        }

        [global::UnityEngine.SerializeField]
        private global::UnityEngine.GameObject _root;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Shop.RewardInfo.RewardCell _rewardCell;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.UI.State.StateGroup _cellTypeState;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.UI.State.StateGroup _cellState;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.UI.State.StateElementBase _buyForCoinsActiveState;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.UI.State.StateElementBase _buyForAdsActiveState;
        [global::UnityEngine.SerializeField]
        private global::TMPro.CustomText _dayText;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Animation _claimAnimation;

        public global::Assets.Core.Game.Shop.RewardInfo.RewardCell RewardCell
        {
            // PORTED_RVA: 0x4f9e8b8
            get => _rewardCell;
        }

        public global::UnityEngine.Animation ClaimAnimation
        {
            // PORTED_RVA: 0x4f9e8c0
            get => _claimAnimation;
        }

        // PORTED_RVA: 0x4f9e8c8
        public void SetActive(bool value)
        {
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_root, value);
        }

        // PORTED_RVA: 0x4f9e8d4
        public void SetTypeState(int value)
        {
            _cellTypeState.State = value;
        }

        // PORTED_RVA: 0x4f9e8f0
        public void SetState(int state)
        {
            _cellState.State = state;
        }

        // PORTED_RVA: 0x4f9e90c
        public void SetDayText(string text)
        {
            _dayText.text = text;
        }

        // PORTED_RVA: 0x4f9e924
        public void SetBuyIconState(bool isNextDay)
        {
            _buyForAdsActiveState.State = isNextDay ? 0 : 1;
            _buyForCoinsActiveState.State = isNextDay ? 0 : 1;
        }

        // PORTED_RVA: 0x4f9e990
        public DailyLoginRewardContainer()
        {
        }
    }
}

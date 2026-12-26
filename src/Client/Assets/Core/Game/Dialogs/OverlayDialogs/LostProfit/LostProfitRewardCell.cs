// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.LostProfit.LostProfitRewardCell
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Shop.RewardInfo;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.LostProfit
{
    public sealed class LostProfitRewardCell : RewardCell
    {
        private LostProfitRewardCellContainer _offerCellContainer;

        // PORTED_RVA: 0x4f818ec
        protected override void OnInit()
        {
            base.OnInit();
            _offerCellContainer = _container as LostProfitRewardCellContainer;
        }

        // PORTED_RVA: 0x4f818a0
        public void SetPremiumState(bool isPremium)
        {
            _offerCellContainer.SetPremiumState(isPremium);
        }

        // PORTED_RVA: 0x4f818cc
        public void SetLockState(bool isRewardPremium, bool isPlayerPremium, bool isRewardClaimed)
        {
            _offerCellContainer.SetLockState(isRewardPremium, isPlayerPremium, isRewardClaimed);
        }
    }
}

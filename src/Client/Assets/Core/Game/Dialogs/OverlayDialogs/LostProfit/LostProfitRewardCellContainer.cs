// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.LostProfit.LostProfitRewardCellContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.UI.State;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.LostProfit
{
    public sealed class LostProfitRewardCellContainer : RewardCellContainer
    {
        [SerializeField]
        private StateImage _premiumState;

        [SerializeField]
        private StateImage _lockState;

        // PORTED_RVA: 0x4f81970
        public void SetPremiumState(bool isPremium)
        {
            _premiumState.State = isPremium ? 1 : 0;
        }

        // PORTED_RVA: 0x4f81990
        public void SetLockState(bool isRewardPremium, bool isPlayerPremium, bool isRewardClaimed)
        {
            int state = isRewardClaimed ? 1 : (!isRewardPremium || isPlayerPremium ? 0 : 2);
            _lockState.State = state;
        }
    }
}

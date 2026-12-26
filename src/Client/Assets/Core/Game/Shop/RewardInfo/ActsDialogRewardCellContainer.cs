// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.ActsDialogRewardCellContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.UI.State;
using UnityEngine;

namespace Assets.Core.Game.Shop.RewardInfo
{
    public class ActsDialogRewardCellContainer : RewardCellContainer
    {
        [SerializeField]
        private StateGroup _rewardStatusState;

        // PORTED_RVA: 0x48c3f60
        public StateGroup RewardStatusState => _rewardStatusState;

        // PORTED_RVA: 0x48c3f68
        public ActsDialogRewardCellContainer()
        {
        }
    }
}

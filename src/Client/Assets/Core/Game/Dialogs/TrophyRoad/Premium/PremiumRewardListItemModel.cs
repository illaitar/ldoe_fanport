// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoad.Premium.PremiumRewardListItemModel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Shop.RewardInfo;

namespace Assets.Core.Game.Dialogs.TrophyRoad.Premium
{
    public class PremiumRewardListItemModel
    {
        // PORTED_RVA: 0x4e102a0
        public SingleRewardInfo RewardInfo { get; }

        // PORTED_RVA: 0x4e102a8
        public TrophyRoadRewardCellState CellState { get; }

        // PORTED_RVA: 0x4e102b0
        public PremiumRewardListItemModel(SingleRewardInfo rewardInfo, TrophyRoadRewardCellState cellState)
        {
            RewardInfo = rewardInfo;
            CellState = cellState;
        }
    }
}

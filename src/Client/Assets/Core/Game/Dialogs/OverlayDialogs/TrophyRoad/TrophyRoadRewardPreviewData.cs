// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.TrophyRoad.TrophyRoadRewardPreviewData
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Shop.RewardInfo;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.TrophyRoad
{
    public readonly struct TrophyRoadRewardPreviewData
    {
        // PORTED_RVA: 0x4f2a680
        public IEnumerable<SingleRewardInfo> RewardsInfos { get; }

        // PORTED_RVA: 0x4f2a688
        public bool ClaimAvailable { get; }

        // PORTED_RVA: 0x4f2a690
        public bool IsClaimed { get; }

        // PORTED_RVA: 0x4f2a698
        public RewardType RewardType { get; }

        // PORTED_RVA: 0x4f2a6a0
        public TrophyRoadRewardPreviewData(IEnumerable<SingleRewardInfo> rewardsInfos, bool claimAvailable, bool isClaimed, RewardType rewardType)
        {
            RewardsInfos = rewardsInfos;
            ClaimAvailable = claimAvailable;
            IsClaimed = isClaimed;
            RewardType = rewardType;
        }
    }
}

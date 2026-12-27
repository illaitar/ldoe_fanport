// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoad.TrophyRoadHelper
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Game.Dialogs.OverlayDialogs.TrophyRoad;
using Assets.Core.Game.Dialogs.TrophyRoad.Models;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Models.Entity;

namespace Assets.Core.Game.Dialogs.TrophyRoad
{
    public static class TrophyRoadHelper
    {
        // PORTED_RVA: 0x4df32d8
        public static ValueTuple<TrophyRoadRewardCellState, TrophyRoadRewardCellState, TrophyRoadRewardCellState, TrophyRoadRewardCellState> GetRewardsState(IEntity entity, PartRewardsInfo partRewardsInfo)
        {
            TrophyRoadRewardCellState freeSyncState = partRewardsInfo.IsFreeSyncRewardsClaimed
                ? TrophyRoadRewardCellState.Claimed
                : (partRewardsInfo.ClaimAvailable ? TrophyRoadRewardCellState.ClaimAvailable : TrophyRoadRewardCellState.Unclaimed);
            TrophyRoadRewardCellState premiumSyncState = partRewardsInfo.IsPremiumSyncRewardsClaimed
                ? TrophyRoadRewardCellState.Claimed
                : (!IsPremiumUnlocked(entity) ? TrophyRoadRewardCellState.Locked : (partRewardsInfo.ClaimAvailable ? TrophyRoadRewardCellState.ClaimAvailable : TrophyRoadRewardCellState.Unclaimed));
            TrophyRoadRewardCellState freeState = partRewardsInfo.IsFreeRewardsClaimed
                ? TrophyRoadRewardCellState.Claimed
                : (partRewardsInfo.ClaimAvailable ? TrophyRoadRewardCellState.ClaimAvailable : TrophyRoadRewardCellState.Unclaimed);
            TrophyRoadRewardCellState premiumState = partRewardsInfo.IsPremiumRewardsClaimed
                ? TrophyRoadRewardCellState.Claimed
                : (!IsPremiumUnlocked(entity) ? TrophyRoadRewardCellState.Locked : (partRewardsInfo.ClaimAvailable ? TrophyRoadRewardCellState.ClaimAvailable : TrophyRoadRewardCellState.Unclaimed));
            return (freeState, premiumState, freeSyncState, premiumSyncState);
        }

        // PORTED_RVA: 0x4df33dc
        private static bool IsPremiumUnlocked(IEntity entity)
        {
            return entity.Context.Player.TrophyRoad.ThereIsAnyPremium();
        }

        // PORTED_RVA: 0x4df3504
        public static TrophyRoadRewardCellState GetRewardState(IEntity entity, TrophyRoadRewardPreviewData rewardInfo)
        {
            if (rewardInfo.IsClaimed)
            {
                return TrophyRoadRewardCellState.Claimed;
            }
            if (rewardInfo.RewardType == RewardType.Premium && !IsPremiumUnlocked(entity))
            {
                return TrophyRoadRewardCellState.Locked;
            }
            return rewardInfo.ClaimAvailable ? TrophyRoadRewardCellState.ClaimAvailable : TrophyRoadRewardCellState.Unclaimed;
        }
    }
}

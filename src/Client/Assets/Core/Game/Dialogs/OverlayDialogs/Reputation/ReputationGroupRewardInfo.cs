// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.ReputationGroupRewardInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Shop.RewardInfo;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.Reputation
{
    public readonly struct ReputationGroupRewardInfo
    {
        public readonly IReadOnlyList<SingleRewardInfo> RewardInfos;
        public readonly ReputationRewardViewType RewardType;
        public readonly int LevelIndex;
        public readonly bool IsPremium;

        // PORTED_RVA: 0x4f57e44
        public bool IsEmpty => RewardInfos == null || RewardInfos.Count == 0;

        // PORTED_RVA: 0x4f57e9c
        public ReputationGroupRewardInfo(
            IReadOnlyList<SingleRewardInfo> rewardInfos,
            ReputationRewardViewType rewardType,
            int levelIndex,
            bool isPremium)
        {
            RewardInfos = rewardInfos;
            RewardType = rewardType;
            LevelIndex = levelIndex;
            IsPremium = isPremium;
        }
    }
}

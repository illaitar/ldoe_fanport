// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.ReputationRewardInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Reward;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.Reputation
{
    public readonly struct ReputationRewardInfo
    {
        public enum Type
        {
            Regular = 0,
            Special = 1,
            Infinite = 2,
        }

        public readonly IReward Reward;
        public readonly bool IsPremium;
        public readonly int LevelIndex;
        public readonly Type TargetType;

        // PORTED_RVA: 0x4f4a678
        public ReputationRewardInfo(IReward reward, bool isPremium, int levelIndex, Type targetType)
        {
            Reward = reward;
            IsPremium = isPremium;
            LevelIndex = levelIndex;
            TargetType = targetType;
        }

        // PORTED_RVA: 0x4f4a6e8
        public IEnumerable<SingleRewardInfo> GetSingleRewardInfos(GameManager manager)
        {
            return Reward.GetInfo(manager);
        }
    }
}

// PORTED_CLASS: Models.RewardHelpers.RewardHelper
using System.Collections.Generic;
using Models.Rewards;

namespace Models.RewardHelpers
{
    public static class RewardHelper
    {
        // PORTED_RVA: 0x681e7c0
        public static IEnumerable<TSyncReward> ExtractConcreteRewards<TSyncReward>(ISyncReward reward) where TSyncReward : ISyncReward
        {
            return default(ConcreteRewardExtractor).Extract<TSyncReward>(reward);
        }
    }
}

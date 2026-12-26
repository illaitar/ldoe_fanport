// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult.CreateKittenBoxInboxRewardResult
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult
{
    public class CreateKittenBoxInboxRewardResult : RewardResult
    {
        // PORTED_RVA: 0x473b3ac
        public CreateKittenBoxInboxReward Reward { get; }

        // PORTED_RVA: 0x473b3b4
        public Dictionary<string, object> Data { get; }

        // PORTED_RVA: 0x473b3bc
        public CreateKittenBoxInboxRewardResult(CreateKittenBoxInboxReward reward, Dictionary<string, object> data)
            : base(reward.Type)
        {
            Reward = reward;
            Data = data;
        }
    }
}

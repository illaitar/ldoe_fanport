// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult.ReplaceableRewardResult
namespace Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult
{
    public class ReplaceableRewardResult : RewardResult
    {
        // PORTED_RVA: 0x473b754
        public IReward ReplaceableReward { get; }

        // PORTED_RVA: 0x473b75c
        public IRewardResult RewardResult { get; }

        // PORTED_RVA: 0x473b764
        public ReplaceableRewardResult(string type, IReward replaceableReward, IRewardResult rewardResult)
            : base(type)
        {
            ReplaceableReward = replaceableReward;
            RewardResult = rewardResult;
        }
    }
}

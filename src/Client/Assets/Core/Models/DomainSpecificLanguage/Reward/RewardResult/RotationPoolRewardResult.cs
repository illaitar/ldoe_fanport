// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult.RotationPoolRewardResult
namespace Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult
{
    public class RotationPoolRewardResult : RewardResult
    {
        // PORTED_RVA: 0x473b81c
        public IRewardResult RewardResult { get; }

        // PORTED_RVA: 0x471ccd8
        public RotationPoolRewardResult(string type, IRewardResult rewardResult)
            : base(type)
        {
            RewardResult = rewardResult;
        }
    }
}

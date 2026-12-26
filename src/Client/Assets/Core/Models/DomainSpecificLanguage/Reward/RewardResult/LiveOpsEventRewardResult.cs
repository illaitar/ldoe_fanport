// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult.LiveOpsEventRewardResult
namespace Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult
{
    public class LiveOpsEventRewardResult : RewardResult
    {
        // PORTED_RVA: 0x473b68c
        // PORTED_RVA: 0x473b694
        public string ResourceId { get; private set; }

        // PORTED_RVA: 0x473b69c
        // PORTED_RVA: 0x473b6a4
        public double Amount { get; private set; }

        // PORTED_RVA: 0x473b6ac
        public LiveOpsEventRewardResult(string type, string resourceId, double amount)
            : base(type)
        {
            ResourceId = resourceId;
            Amount = amount;
        }
    }
}

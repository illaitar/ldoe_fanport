// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult.StaticResourceRewardResult
namespace Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult
{
    public class StaticResourceRewardResult : RewardResult
    {
        // PORTED_RVA: 0x473b85c
        // PORTED_RVA: 0x473b864
        public string ResourceId { get; private set; }

        // PORTED_RVA: 0x473b86c
        // PORTED_RVA: 0x473b874
        public double Amount { get; private set; }

        // PORTED_RVA: 0x472528c
        public StaticResourceRewardResult(string type, string resourceId, double amount)
            : base(type)
        {
            ResourceId = resourceId;
            Amount = amount;
        }
    }
}

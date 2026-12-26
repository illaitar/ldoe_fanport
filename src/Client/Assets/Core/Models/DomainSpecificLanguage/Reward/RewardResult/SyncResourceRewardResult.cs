// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult.SyncResourceRewardResult
namespace Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult
{
    public class SyncResourceRewardResult : RewardResult
    {
        // PORTED_RVA: 0x473ba3c
        public string SyncResourceId { get; }

        // PORTED_RVA: 0x473ba44
        public int Amount { get; }

        // PORTED_RVA: 0x473ba4c
        public SyncResourceRewardResult(string type, string syncResourceId, int amount)
            : base(type)
        {
            SyncResourceId = syncResourceId;
            Amount = amount;
        }
    }
}

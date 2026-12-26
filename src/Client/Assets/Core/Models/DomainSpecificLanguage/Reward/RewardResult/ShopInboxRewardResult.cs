// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult.ShopInboxRewardResult
namespace Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult
{
    public class ShopInboxRewardResult : RewardResult
    {
        // PORTED_RVA: 0x473b83c
        // PORTED_RVA: 0x473b844
        public string ItemId { get; private set; }

        // PORTED_RVA: 0x473b84c
        // PORTED_RVA: 0x473b854
        public int Amount { get; private set; }

        // PORTED_RVA: 0x472a00c
        public ShopInboxRewardResult(string type, string stackId, int amount)
            : base(type)
        {
            ItemId = stackId;
            Amount = amount;
        }
    }
}

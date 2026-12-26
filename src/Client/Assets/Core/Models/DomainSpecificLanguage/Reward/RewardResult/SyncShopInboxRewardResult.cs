// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult.SyncShopInboxRewardResult
namespace Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult
{
    public class SyncShopInboxRewardResult : RewardResult
    {
        // PORTED_RVA: 0x473bad4
        public string ItemId { get; }

        // PORTED_RVA: 0x473badc
        public int Amount { get; }

        // PORTED_RVA: 0x473bae4
        public SyncShopInboxRewardResult(string itemId, int amount)
            : base("sync_shop_inbox")
        {
            ItemId = itemId;
            Amount = amount;
        }
    }
}

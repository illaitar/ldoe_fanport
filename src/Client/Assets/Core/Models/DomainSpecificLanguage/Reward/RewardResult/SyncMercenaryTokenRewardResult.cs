// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult.SyncMercenaryTokenRewardResult
namespace Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult
{
    public class SyncMercenaryTokenRewardResult : RewardResult
    {
        // PORTED_RVA: 0x473b994
        public string MercenaryTokenId { get; }

        // PORTED_RVA: 0x473b99c
        public int Amount { get; }

        // PORTED_RVA: 0x473b9a4
        public SyncMercenaryTokenRewardResult(string mercenaryTokenId, int amount)
            : base("sync_mercenary_token")
        {
            MercenaryTokenId = mercenaryTokenId;
            Amount = amount;
        }
    }
}

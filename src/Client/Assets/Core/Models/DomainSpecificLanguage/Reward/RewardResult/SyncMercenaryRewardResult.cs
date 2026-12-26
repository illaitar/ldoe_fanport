// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult.SyncMercenaryRewardResult
namespace Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult
{
    public class SyncMercenaryRewardResult : RewardResult
    {
        // PORTED_RVA: 0x473b908
        public string MercenaryId { get; }

        // PORTED_RVA: 0x473b910
        public SyncMercenaryRewardResult(string mercenaryId)
            : base("sync_mercenary")
        {
            MercenaryId = mercenaryId;
        }
    }
}

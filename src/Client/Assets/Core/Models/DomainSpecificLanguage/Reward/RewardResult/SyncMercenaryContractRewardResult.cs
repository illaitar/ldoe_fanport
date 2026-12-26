// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult.SyncMercenaryContractRewardResult
namespace Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult
{
    public class SyncMercenaryContractRewardResult : RewardResult
    {
        // PORTED_RVA: 0x473b87c
        public string MercenaryContractId { get; }

        // PORTED_RVA: 0x473b884
        public SyncMercenaryContractRewardResult(string mercenaryContractId)
            : base("sync_mercenary_contract")
        {
            MercenaryContractId = mercenaryContractId;
        }
    }
}

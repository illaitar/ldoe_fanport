// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult.VirtualRewardResult
namespace Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult
{
    public sealed class VirtualRewardResult : RewardResult
    {
        // PORTED_RVA: 0x473bc94
        public string Id { get; }

        // PORTED_RVA: 0x4739988
        public VirtualRewardResult(string type, string id, string viewId)
            : base(type, null, viewId)
        {
            Id = id;
        }
    }
}

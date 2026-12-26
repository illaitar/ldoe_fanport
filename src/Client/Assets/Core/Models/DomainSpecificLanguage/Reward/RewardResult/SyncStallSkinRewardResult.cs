// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult.SyncStallSkinRewardResult
using Models.Model.StallSkins;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult
{
    public class SyncStallSkinRewardResult : RewardResult
    {
        // PORTED_RVA: 0x473bc08
        public IStallSkinDescription StallSkin { get; }

        // PORTED_RVA: 0x473bc10
        public SyncStallSkinRewardResult(IStallSkinDescription stallSkin)
            : base("sync_stall_skin")
        {
            StallSkin = stallSkin;
        }
    }
}

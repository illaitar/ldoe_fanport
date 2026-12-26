// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult.SyncSkinRewardResult
using Models.Model.SkinReward;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult
{
    public class SyncSkinRewardResult : RewardResult
    {
        // PORTED_RVA: 0x473bb7c
        public ISkinRewardDescription RewardDescription { get; }

        // PORTED_RVA: 0x473bb84
        public SyncSkinRewardResult(ISkinRewardDescription rewardDescription)
            : base("sync_skin")
        {
            RewardDescription = rewardDescription;
        }
    }
}

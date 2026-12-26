// PORTED_CLASS: Assets.Core.Game.Shop.RewardResultInfo.EmptyRewardResultInfo
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;

namespace Assets.Core.Game.Shop.RewardResultInfo
{
    public class EmptyRewardResultInfo : RewardResultInfo<IRewardResult>
    {
        // PORTED_RVA: 0x48bff20
        public EmptyRewardResultInfo()
            : base(null, EmptyRewardResult.Instance)
        {
            _rewardResultInfo.Add(new SingleRewardResultInfo(null, null, 0.0, null, null));
        }

        // PORTED_RVA: 0x48c0064
        protected override void BuildRewardResultInfo()
        {
        }
    }
}

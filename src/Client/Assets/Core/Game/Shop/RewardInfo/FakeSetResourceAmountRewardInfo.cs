// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.FakeSetResourceAmountRewardInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward;

namespace Assets.Core.Game.Shop.RewardInfo
{
    public class FakeSetResourceAmountRewardInfo : SetResourceAmountRewardInfoBase<FakeSetResourceAmountReward>
    {
        // PORTED_RVA: 0x48c7784
        public FakeSetResourceAmountRewardInfo(GameManager manager, FakeSetResourceAmountReward reward)
            : base(manager, reward)
        {
        }

        // PORTED_RVA: 0x48c77e8
        protected override void BuildRewardInfo(IArguments innerArguments, bool unfold)
        {
            InnerBuildRewardInfo(_reward.ResourceId, _reward.Amount);
        }
    }
}

// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.SetResourceAmountRewardInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward;

namespace Assets.Core.Game.Shop.RewardInfo
{
    public class SetResourceAmountRewardInfo : SetResourceAmountRewardInfoBase<SetResourceAmountReward>
    {
        // PORTED_RVA: 0x48d2110
        public SetResourceAmountRewardInfo(GameManager manager, SetResourceAmountReward reward)
            : base(manager, reward)
        {
        }

        // PORTED_RVA: 0x48d2174
        protected override void BuildRewardInfo(IArguments innerArguments, bool unfold)
        {
            InnerBuildRewardInfo(_reward.ResourceId, _reward.Amount);
        }
    }
}

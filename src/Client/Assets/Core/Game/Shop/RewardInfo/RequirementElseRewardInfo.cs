// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.RequirementElseRewardInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Factory;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward;

namespace Assets.Core.Game.Shop.RewardInfo
{
    public class RequirementElseRewardInfo : RewardInfo<RequirementElseReward>
    {
        // PORTED_RVA: 0x48ce1b0
        public RequirementElseRewardInfo(GameManager manager, RequirementElseReward reward, IArguments innerArguments)
            : base(manager, reward, innerArguments)
        {
        }

        // PORTED_RVA: 0x48ce220
        protected override void BuildRewardInfo(IArguments innerArguments, bool unfold)
        {
            IReward targetReward = _reward.Requirement.Check(_manager.Player) ? _reward.Reward : _reward.ElseReward;
            IRewardInfo info = FactoryManager.Factory.Build<IRewardInfo>(targetReward.Type, _manager, targetReward, innerArguments);
            _rewardInfo.AddRange(info.ExctractInfo(unfold));
        }
    }
}

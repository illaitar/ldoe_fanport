// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.RequirementRewardInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Extensions;
using Assets.Core.Extensions;
using Assets.Core.Factory;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward;

namespace Assets.Core.Game.Shop.RewardInfo
{
    public class RequirementRewardInfo : RewardInfo<RequirementReward>
    {
        // PORTED_RVA: 0x48ce734
        public RequirementRewardInfo(GameManager manager, RequirementReward reward, IArguments arguments)
            : base(manager, reward, arguments)
        {
        }

        // PORTED_RVA: 0x48ce7a4
        protected override void BuildRewardInfo(IArguments innerArguments, bool unfold)
        {
            if (!_reward.AdditionalData.GetBool("always_show", false))
            {
                if (!_reward.Requirement.Check(_manager.Player))
                {
                    return;
                }
            }

            IRewardInfo info = FactoryManager.Factory.Build<IRewardInfo>(_reward.Reward.Type, _manager, _reward.Reward, innerArguments);
            _rewardInfo.AddRange(info.ExctractInfo(unfold));
        }
    }
}

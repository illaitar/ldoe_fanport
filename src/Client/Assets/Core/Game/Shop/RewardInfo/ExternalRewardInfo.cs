// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.ExternalRewardInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Factory;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward;

namespace Assets.Core.Game.Shop.RewardInfo
{
    public class ExternalRewardInfo : RewardInfo<ExternalReward>
    {
        // PORTED_RVA: 0x48c73c0
        public ExternalRewardInfo(GameManager manager, ExternalReward reward, IArguments arguments)
            : base(manager, reward, arguments)
        {
        }

        // PORTED_RVA: 0x48c7430
        protected override void BuildRewardInfo(IArguments innerArguments, bool unfold)
        {
            IReward externalReward = _manager.References.Rewards[_reward.Id].Reward;
            IRewardInfo info = FactoryManager.Factory.Build<IRewardInfo>(externalReward.Type, _manager, externalReward, innerArguments);
            _rewardInfo.AddRange(info.ExctractInfo(unfold));
        }
    }
}

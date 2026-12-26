// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.FrozenRewardInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Factory;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.FrozenRewards;

namespace Assets.Core.Game.Shop.RewardInfo
{
    public sealed class FrozenRewardInfo : RewardInfo<FrozenReward>
    {
        // PORTED_RVA: 0x48c87b4
        public FrozenRewardInfo(GameManager manager, FrozenReward reward, IArguments arguments)
            : base(manager, reward, arguments)
        {
        }

        // PORTED_RVA: 0x48c8824
        protected override void BuildRewardInfo(IArguments innerArguments, bool unfold)
        {
            FrozenRewardOutcomeDescription outcome = _reward.GetOutcome(_manager.Player);
            IRewardInfo info = FactoryManager.Factory.Build<IRewardInfo>(outcome.Reward.Type, _manager, outcome.Reward, innerArguments);
            _rewardInfo.AddRange(info.ExctractInfo(unfold));
        }
    }
}

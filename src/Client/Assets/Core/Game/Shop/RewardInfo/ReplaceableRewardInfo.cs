// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.ReplaceableRewardInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Factory;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward;

namespace Assets.Core.Game.Shop.RewardInfo
{
    public class ReplaceableRewardInfo : RewardInfo<ReplaceableReward>
    {
        // PORTED_RVA: 0x48cde8c
        public ReplaceableRewardInfo(GameManager manager, ReplaceableReward reward, IArguments innerArguments)
            : base(manager, reward, innerArguments)
        {
        }

        // PORTED_RVA: 0x48cdefc
        protected override void BuildRewardInfo(IArguments innerArguments, bool unfold)
        {
            IRewardInfo info = FactoryManager.Factory.Build<IRewardInfo>(_reward.MainReward.Type, _manager, _reward.MainReward, innerArguments);
            _rewardInfo.AddRange(info.ExctractInfo(unfold));
        }
    }
}

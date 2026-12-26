// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.CompositeRewardInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Game.Shop.RewardInfo
{
    public class CompositeRewardInfo : RewardInfo<CompositeReward>
    {
        private readonly IList<SingleRewardInfo> _additionalRewardsToShow;

        // PORTED_RVA: 0x48c43e0
        public CompositeRewardInfo(GameManager manager, CompositeReward reward, IArguments arguments)
            : base(manager, reward, arguments)
        {
        }

        // PORTED_RVA: 0x48c4450
        public CompositeRewardInfo(GameManager manager, IList<SingleRewardInfo> rewardsInfo)
            : base(manager, new CompositeReward(EmptyRaw.Default))
        {
            _additionalRewardsToShow = rewardsInfo;
        }

        // PORTED_RVA: 0x48c4558
        protected override void BuildRewardInfo(IArguments innerArguments, bool unfold)
        {
            BuildRewardsInfo(_reward.Rewards, innerArguments, unfold);
            if (_additionalRewardsToShow != null && _additionalRewardsToShow.Count > 0)
            {
                foreach (SingleRewardInfo rewardInfo in _additionalRewardsToShow)
                {
                    _rewardInfo.Add(rewardInfo);
                }
            }
        }

        // PORTED_RVA: 0x48c4908
        private void BuildRewardsInfo(IList<IReward> rewards, IArguments innerArguments, bool unfold)
        {
            foreach (IReward reward in rewards)
            {
                IRewardInfo info = FactoryManager.Factory.Build<IRewardInfo>(reward.Type, _manager, reward, innerArguments);
                _rewardInfo.AddRange(info.ExctractInfo(unfold));
            }
        }
    }
}

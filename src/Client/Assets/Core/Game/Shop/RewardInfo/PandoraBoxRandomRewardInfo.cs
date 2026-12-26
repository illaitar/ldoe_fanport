// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.PandoraBoxRandomRewardInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Factory;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.DomainSpecificLanguage.Reward.WeightReward;

namespace Assets.Core.Game.Shop.RewardInfo
{
    public class PandoraBoxRandomRewardInfo : RewardInfo<PandoraBoxRandomReward>
    {
        // PORTED_RVA: 0x48c96bc
        public PandoraBoxRandomRewardInfo(GameManager manager, PandoraBoxRandomReward reward)
            : base(manager, reward)
        {
        }

        // PORTED_RVA: 0x48c9720
        protected override void BuildRewardInfo(IArguments innerArguments, bool unfold)
        {
            for (int i = 0; i < _reward.Rewards.Count; i++)
            {
                IWeightReward weightReward = _reward.Rewards[i];
                IReward reward = weightReward.Reward;
                IRewardInfo rewardInfo = FactoryManager.Factory.Build<IRewardInfo>(reward.Type, _manager, weightReward.Reward);
                _rewardInfo.AddRange(rewardInfo.ExctractInfo(unfold));
            }
        }
    }
}

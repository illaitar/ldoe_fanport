// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.ProbabilityRewardInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Factory;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward;

namespace Assets.Core.Game.Shop.RewardInfo
{
    public class ProbabilityRewardInfo : RewardInfo<ProbabilityReward>
    {
        // PORTED_RVA: 0x48cb184
        public ProbabilityRewardInfo(GameManager manager, ProbabilityReward reward, IArguments arguments)
            : base(manager, reward, arguments)
        {
        }

        // PORTED_RVA: 0x48cb1f4
        protected override void BuildRewardInfo(IArguments innerArguments, bool unfold)
        {
            IReward randomReward = _reward.CalculateRandomReward<IReward>(_manager.Player, innerArguments);
            if (randomReward != null)
            {
                IRewardInfo info = FactoryManager.Factory.Build<IRewardInfo>(randomReward.Type, _manager, randomReward, innerArguments);
                _rewardInfo.AddRange(info.ExctractInfo(unfold));
            }
        }
    }
}

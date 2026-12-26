// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.RepeatedRewardInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Factory;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward;

namespace Assets.Core.Game.Shop.RewardInfo
{
    public sealed class RepeatedRewardInfo : RewardInfo<RepeatedReward>
    {
        // PORTED_RVA: 0x48cd634
        public RepeatedRewardInfo(GameManager manager, RepeatedReward reward, IArguments arguments)
            : base(manager, reward, arguments)
        {
        }

        // PORTED_RVA: 0x48cd6a4
        protected override void BuildRewardInfo(IArguments innerArguments, bool unfold)
        {
            int count = (int)_reward.Amount.Generate(_manager.Player, innerArguments);
            IRewardInfo rewardInfo = FactoryManager.Factory.Build<IRewardInfo>(_reward.Reward.Type, _manager, _reward.Reward, innerArguments);
            double additionalMultiplier = count - 1;
            foreach (SingleRewardInfo info in rewardInfo.ExctractInfo(unfold))
            {
                info.AddAmount(additionalMultiplier * info.Amount);
                _rewardInfo.Add(info);
            }
        }
    }
}

// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.RandomWeightRewardInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Extensions;
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.DomainSpecificLanguage.Reward.WeightReward;

namespace Assets.Core.Game.Shop.RewardInfo
{
    public class RandomWeightRewardInfo : RewardInfo<RandomWeightReward>
    {
        private const int _showDropChancesAmountValue = 1;

        // PORTED_RVA: 0x48cb520
        public RandomWeightRewardInfo(GameManager manager, RandomWeightReward reward, IArguments arguments)
            : base(manager, reward, arguments)
        {
        }

        // PORTED_RVA: 0x48cb590
        protected override void BuildRewardInfo(IArguments innerArguments, bool unfold)
        {
            if (unfold)
            {
                List<(IEnumerable<SingleRewardInfo>, double)> infoList = new List<(IEnumerable<SingleRewardInfo>, double)>();
                double sum = 0.0;
                foreach (IWeightReward weightReward in _reward.Rewards)
                {
                    double weight = weightReward.Weight.Generate(_manager.Player, innerArguments);
                    IRewardInfo rewardInfo = FactoryManager.Factory.Build<IRewardInfo>(weightReward.Reward.Type, _manager, weightReward.Reward, innerArguments);
                    infoList.Add((rewardInfo.ExctractInfo(true), weight));
                    sum += weight;
                }

                if (ShowDropChances(innerArguments))
                {
                    _rewardInfo.AddRange(SetDropChances(infoList, sum));
                }
                else
                {
                    foreach ((IEnumerable<SingleRewardInfo> infos, double _) in infoList)
                    {
                        _rewardInfo.AddRange(infos);
                    }
                }
            }
            else
            {
                IWeightReward randomWeightReward = _reward.CalculateRandomReward<IWeightReward>(_manager.Player, innerArguments);
                IRewardInfo rewardInfo = FactoryManager.Factory.Build<IRewardInfo>(randomWeightReward.Reward.Type, _manager, randomWeightReward.Reward, innerArguments);
                _rewardInfo.AddRange(rewardInfo.ExctractInfo(false));
            }
        }

        // PORTED_RVA: 0x48cc528
        private static IEnumerable<SingleRewardInfo> SetDropChances(List<(IEnumerable<SingleRewardInfo>, double)> infoList, double sum)
        {
            foreach ((IEnumerable<SingleRewardInfo> infos, double weight) in infoList)
            {
                foreach (SingleRewardInfo info in infos)
                {
                    double prevChance = info.DropChanceHasBeenSet ? info.DropChance : 1.0;
                    info.SetDropChance((float)(prevChance * weight / sum));
                    yield return info;
                }
            }
        }

        // PORTED_RVA: 0x48cc2b4
        private bool ShowDropChances(IArguments arguments)
        {
            double state = _manager.References.Amounts["gacha_rewards_probability_state"].Amount.Generate(_manager.Player, _manager.EntityContext.Arguments);
            if ((int)state == _showDropChancesAmountValue)
            {
                return true;
            }

            return arguments.GetBool("show_drop_chances", false);
        }
    }
}

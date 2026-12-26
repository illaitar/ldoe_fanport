// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RandomWeightRewardsPool
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.DomainSpecificLanguage.Reward.WeightReward;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Randoms;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class RandomWeightRewardsPool : Reward
    {
        private readonly int _rewardsPoolCount;
        private readonly string _random;
        private readonly IList<IWeightReward> _rewards = new List<IWeightReward>();

        // PORTED_RVA: 0x470f114
        public RandomWeightRewardsPool(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _rewardsPoolCount = descrNode.GetInt("rewards_pool_count", 1);
            _random = descrNode.GetString("random", "weight_reward");
            foreach (IDictionary<string, object> node in descrNode.GetNodeList("rewards"))
            {
                _rewards.Add(new WeightReward.WeightReward(node));
            }
        }

        // PORTED_RVA: 0x470f568
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            foreach (IWeightReward weightReward in GetRandomRewards(entity, arguments))
            {
                weightReward.Reward.Award(entity, arguments);
            }

            return new EmptyRewardResult(Type);
        }

        // PORTED_RVA: 0x470f808
        private List<IWeightReward> GetRandomRewards(IEntity entity, IArguments arguments)
        {
            IRandomModel randomModel = entity.Context.Player.Get<RandomModels>("randoms")[_random];
            List<IWeightReward> selected = new List<IWeightReward>();
            while (selected.Count < _rewardsPoolCount)
            {
                List<IWeightReward> validRewards = new List<IWeightReward>(_rewards.Count);
                List<double> weights = new List<double>(_rewards.Count);
                double totalWeight = 0.0;
                foreach (IWeightReward weightReward in _rewards)
                {
                    if (weightReward.Requirement.Check(entity, arguments) && !selected.Contains(weightReward))
                    {
                        validRewards.Add(weightReward);
                        double weight = weightReward.Weight.Generate(entity, arguments);
                        totalWeight += weight;
                        weights.Add(weight);
                    }
                }

                if (validRewards.Count == 0)
                {
                    return selected;
                }

                float roll = randomModel.FromRange(0f, 1f);
                double acc = 0.0;
                for (int i = 0; i < validRewards.Count; i++)
                {
                    double weight = weights[i];
                    if (i == validRewards.Count - 1 || totalWeight * roll <= (acc += weight))
                    {
                        selected.Add(validRewards[i]);
                        break;
                    }
                }
            }

            return selected;
        }
    }
}

// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RandomWeightAmountReward
using System;
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.DomainSpecificLanguage.Reward.WeightReward;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Randoms;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class RandomWeightAmountReward : Reward
    {
        private readonly List<IWeightReward> _rewards = new List<IWeightReward>();
        private readonly string _random;

        // PORTED_RVA: 0x470dde4
        public RandomWeightAmountReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            foreach (IDictionary<string, object> node in descrNode.GetNodeList("rewards"))
            {
                _rewards.Add(new WeightReward.WeightReward(node));
            }

            _random = descrNode.GetString("random", "weight_reward");
        }

        // PORTED_RVA: 0x470e214
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            List<IWeightReward> validRewards = new List<IWeightReward>(_rewards.Count);
            List<double> weights = new List<double>(_rewards.Count);
            double totalWeight = 0.0;
            foreach (IWeightReward weightReward in _rewards)
            {
                if (weightReward.Requirement.Check(entity, arguments))
                {
                    validRewards.Add(weightReward);
                    double weight = weightReward.Weight.Generate(entity, arguments);
                    totalWeight += weight;
                    weights.Add(weight);
                }
            }

            float roll = UnityEngine.Random.Range(0f, 1f);
            if (arguments != null && arguments.ContainsKey("player"))
            {
                roll = arguments.GetEntity("player").Get<RandomModels>("randoms")[_random].FromRange(0f, 1f);
            }

            double acc = 0.0;
            for (int i = 0; i < validRewards.Count; i++)
            {
                IWeightReward weightReward = validRewards[i];
                double weight = weights[i];
                if (i == validRewards.Count - 1 || totalWeight * roll <= (acc += weight))
                {
                    return weightReward.Reward.Award(entity, arguments);
                }
            }

            throw new Exception("Wrong reward settings");
        }
    }
}

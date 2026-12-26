// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RandomWeightReward
using System;
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.DomainSpecificLanguage.Reward.WeightReward;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Randoms;
using Extensions;
using UnityEngine.Pool;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class RandomWeightReward : Reward, IRandomReward
    {
        private readonly IList<IWeightReward> _rewards = new List<IWeightReward>();
        private readonly string _random;

        // PORTED_RVA: 0x470eb40
        public IList<IWeightReward> Rewards => _rewards;

        // PORTED_RVA: 0x470eb48
        public RandomWeightReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            foreach (IDictionary<string, object> node in descrNode.GetNodeList("rewards"))
            {
                _rewards.Add(new WeightReward.WeightReward(node));
            }

            _random = descrNode.GetString("random", "weight_reward");
        }

        // PORTED_RVA: 0x470ef78
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            IWeightReward weightReward = CalculateRandomReward<IWeightReward>(entity, arguments);
            if (weightReward == null)
            {
                throw new Exception();
            }

            return weightReward.Reward.Award(entity, arguments);
        }

        // PORTED_RVA: 0x6803048
        public T CalculateRandomReward<T>(IEntity entity, IArguments arguments = null) where T : class
        {
            if (arguments == null)
            {
                arguments = new Arguments.Arguments();
            }

            if (!arguments.ContainsKey("random"))
            {
                arguments.Set("random", _random);
            }

            using (CollectionPool<List<IWeightReward>, IWeightReward>.Get(out List<IWeightReward> validRewards))
            {
                using (CollectionPool<List<double>, double>.Get(out List<double> weights))
                {
                    foreach (IWeightReward weightReward in _rewards)
                    {
                        if (weightReward.Requirement.Check(entity, arguments))
                        {
                            validRewards.Add(weightReward);
                            weights.Add(weightReward.Weight.Generate(entity, arguments));
                        }
                    }

                    ModifyWeights(validRewards, weights, entity, arguments);
                    float totalWeight = 0f;
                    foreach (double weight in weights)
                    {
                        totalWeight += (float)weight;
                    }

                    float roll = entity.Context.Player.Get<RandomModels>("randoms")[GetRandomId(arguments)].FromRange(0f, 1f);
                    float acc = 0f;
                    for (int i = 0; i < validRewards.Count; i++)
                    {
                        IWeightReward weightReward = validRewards[i];
                        double weight = weights[i];
                        if (i == validRewards.Count - 1 || roll <= (acc += (float)weight) / totalWeight)
                        {
                            return weightReward as T;
                        }
                    }
                }
            }

            return null;
        }

        // PORTED_RVA: 0x470f108
        protected virtual void ModifyWeights(IList<IWeightReward> weightRewards, IList<double> weights, IEntity entity, IArguments arguments)
        {
        }

        // PORTED_RVA: 0x470f10c
        protected virtual string GetRandomId(IArguments arguments)
        {
            return _random;
        }
    }
}

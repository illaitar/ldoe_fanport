// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.ProbabilityReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Randoms;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class ProbabilityReward : Reward, IRandomReward
    {
        protected readonly IAmount _probability;
        protected readonly IReward _reward;
        private readonly string _random;

        // PORTED_RVA: 0x470b7a4
        public IReward Reward => _reward;

        // PORTED_RVA: 0x470b7ac
        public IAmount Probability => _probability;

        // PORTED_RVA: 0x470b7b4
        public ProbabilityReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _probability = BuildTyped<IAmount>(descrNode.GetValue("probability", 0));
            _reward = BuildTypedDescription<IReward>(descrNode.GetNode("reward"));
            _random = descrNode.GetString("random", "probability_reward");
        }

        // PORTED_RVA: 0x470b998
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            IReward reward = CalculateRandomReward<IReward>(entity, arguments);
            if (reward == null)
            {
                return new EmptyRewardResult(Type);
            }

            return reward.Award(entity, arguments);
        }

        // PORTED_RVA: 0x679f370
        public T CalculateRandomReward<T>(IEntity entity, IArguments arguments = null) where T : class
        {
            float roll = Random.Range(0f, 1f);
            if (entity.Context.Player.RandomModels.TryGetValue(_random, out IRandomModel randomModel))
            {
                roll = randomModel.FromRange(0f, 1f);
            }

            if (roll <= _probability.Generate(entity, arguments))
            {
                return _reward as T;
            }

            return null;
        }
    }
}

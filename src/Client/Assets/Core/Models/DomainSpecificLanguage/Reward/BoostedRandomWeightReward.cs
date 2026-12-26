// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.BoostedRandomWeightReward
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward.WeightReward;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class BoostedRandomWeightReward : RandomWeightReward
    {
        private readonly IAmount _boostChance;

        // PORTED_RVA: 0x46d5f94
        public BoostedRandomWeightReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _boostChance = FactoryManager.Factory.Build<IAmount>(descrNode.GetValue("boost_chance", 0));
        }

        // PORTED_RVA: 0x46d6100
        protected override void ModifyWeights(IList<IWeightReward> weightRewards, IList<double> weights, IEntity entity, IArguments arguments)
        {
            double boostChance = _boostChance.Generate(entity, arguments);
            if (boostChance <= 0.0)
            {
                return;
            }

            double boostedSum = 0.0;
            double regularSum = 0.0;
            for (int i = 0; i < weightRewards.Count; i++)
            {
                if (weightRewards[i].Boosted)
                {
                    boostedSum += weights[i];
                }
                else
                {
                    regularSum += weights[i];
                }
            }

            if (boostedSum <= 0.0)
            {
                return;
            }

            double targetChance = boostChance + boostedSum / (regularSum + boostedSum);
            if (targetChance >= 1.0)
            {
                for (int i = 0; i < weightRewards.Count; i++)
                {
                    if (!weightRewards[i].Boosted)
                    {
                        weights[i] = 0.0;
                    }
                }
                return;
            }

            for (int i = 0; i < weightRewards.Count; i++)
            {
                if (weightRewards[i].Boosted)
                {
                    weights[i] = regularSum * targetChance / (boostedSum * (1.0 - targetChance)) * weights[i];
                }
            }
        }
    }
}

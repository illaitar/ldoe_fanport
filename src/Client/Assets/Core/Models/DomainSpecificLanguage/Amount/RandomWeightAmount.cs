// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.RandomWeightAmount
using System;
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class RandomWeightAmount : Amount
    {
        public readonly IList<WeightAmount.WeightAmount> Amounts;
        private readonly string _random;
        private readonly Random _randomModel = new Random();

        // PORTED_RVA: 0x47e385c
        public RandomWeightAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Amounts = new List<WeightAmount.WeightAmount>();
            foreach (IDictionary<string, object> node in descrNode.GetNodeList("amounts"))
            {
                Amounts.Add(new WeightAmount.WeightAmount(node));
            }
            _random = descrNode.GetString("random", "random_weight_amount_random");
        }

        // PORTED_RVA: 0x47e3e28
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            float totalWeight = 0f;
            foreach (WeightAmount.WeightAmount weightAmount in Amounts)
            {
                totalWeight += weightAmount.Weight;
            }

            double randomValue = _randomModel.NextDouble();
            if (!string.IsNullOrEmpty(_random))
            {
                randomValue = entity.Context.Player.RandomModels[_random].FromRange(0f, 1f);
            }

            int count = Amounts.Count;
            if (count > 0)
            {
                double accumulated = 0.0;
                for (int i = 0; i < count; i++)
                {
                    WeightAmount.WeightAmount current = Amounts[i];
                    if (i == count - 1)
                    {
                        return current.Generate(entity, arguments);
                    }
                    accumulated += current.Weight;
                    if (randomValue <= accumulated / totalWeight)
                    {
                        return current.Generate(entity, arguments);
                    }
                }
            }

            throw new Exception();
        }
    }
}

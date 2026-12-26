// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.ProbabilityStepAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver;
using Assets.Core.Models.Entity;
using Core.Models.Typed;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class ProbabilityStepAmount : Amount, IMultipleProxyAmount, IAmount, ITyped
    {
        public IEnumerable<IAmount> Amounts
        {
            // PORTED_RVA: 0x47e2218
            get => GetAmounts();
        }

        public IAmount Count
        {
            // PORTED_RVA: 0x47e229c
            get;
        }

        public IAmount Probability
        {
            // PORTED_RVA: 0x47e22a4
            get;
        }

        public float ProbabilityStep
        {
            // PORTED_RVA: 0x47e22ac
            get;
        }

        // PORTED_RVA: 0x47e22b4
        public ProbabilityStepAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Count = BuildTyped<IAmount>(descrNode.GetNode("count"));
            Probability = BuildTyped<IAmount>(descrNode.GetNode("probability"));
            ProbabilityStep = descrNode.GetFloat("probability_step");
        }

        // PORTED_RVA: 0x47e23cc
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            double probability = Probability.Generate(entity, arguments);
            int count = (int)Count.Generate(entity, arguments);
            int successes = 0;
            for (int i = 0; i < count; i++)
            {
                if (Random.Range(0f, 1f) < probability * ProbabilityStep)
                {
                    successes++;
                }
            }
            return successes;
        }

        // PORTED_RVA: 0x47e221c
        private IEnumerable<IAmount> GetAmounts()
        {
            yield return Count;
            yield return Probability;
        }
    }
}

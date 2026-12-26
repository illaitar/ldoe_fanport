// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.SawAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver;
using Assets.Core.Models.Entity;
using Core.Models.Typed;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class SawAmount : Amount, IMultipleProxyAmount, IAmount, ITyped
    {
        public IEnumerable<IAmount> Amounts
        {
            // PORTED_RVA: 0x47e62b8
            get => GetAmounts();
        }

        public IAmount Operand
        {
            // PORTED_RVA: 0x47e633c
            get;
        }

        public IAmount Accuracy
        {
            // PORTED_RVA: 0x47e6344
            get;
        }

        // PORTED_RVA: 0x47e634c
        public SawAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Operand = BuildTyped<IAmount>(descrNode.GetValue("operand", (object)0));
            Accuracy = BuildTyped<IAmount>(descrNode.GetValue("accuracy", (object)0));
        }

        // PORTED_RVA: 0x47e6528
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            double operand = Operand.Generate(entity, arguments);
            double accuracy = Accuracy.Generate(entity, arguments);
            if (accuracy <= 1.0)
            {
                return 0.5;
            }

            float result = 0.5f;
            for (int i = 1; i < accuracy; i++)
            {
                result += (-1f / Mathf.PI / i) * Mathf.Sin(2 * i * Mathf.PI * (float)operand);
            }
            return result;
        }

        // PORTED_RVA: 0x47e62bc
        private IEnumerable<IAmount> GetAmounts()
        {
            yield return Operand;
            yield return Accuracy;
        }
    }
}

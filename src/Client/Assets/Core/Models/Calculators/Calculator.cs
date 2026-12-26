// PORTED_CLASS: Assets.Core.Models.Calculators.Calculator
using System.Collections.Generic;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.Calculators
{
    public abstract class Calculator : ICalculator, ITyped
    {
        // PORTED_RVA: 0x5e70f84
        // PORTED_RVA: 0x5e70f8c
        public string Type { get; private set; }

        // PORTED_RVA: 0x5e70a94
        protected Calculator(IDictionary<string, object> descrNode)
        {
            Type = descrNode.GetString("type", "");
        }

        public abstract double Number(double input);
    }
}

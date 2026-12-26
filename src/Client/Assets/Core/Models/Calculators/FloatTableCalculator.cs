// PORTED_CLASS: Assets.Core.Models.Calculators.FloatTableCalculator
using System.Collections.Generic;

namespace Assets.Core.Models.Calculators
{
    public class FloatTableCalculator : BaseTableCalculator
    {
        // PORTED_RVA: 0x5e70f94
        public FloatTableCalculator(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }

        // PORTED_RVA: 0x5e70f98
        public override double Number(double input)
        {
            return Calculate(input);
        }
    }
}

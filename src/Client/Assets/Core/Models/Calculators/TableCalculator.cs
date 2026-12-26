// PORTED_CLASS: Assets.Core.Models.Calculators.TableCalculator
using System.Collections.Generic;

namespace Assets.Core.Models.Calculators
{
    public class TableCalculator : BaseTableCalculator
    {
        // PORTED_RVA: 0x5e70f9c
        public TableCalculator(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }

        // PORTED_RVA: 0x5e70fa0
        public override double Number(double input)
        {
            return (int)Calculate(input);
        }
    }
}

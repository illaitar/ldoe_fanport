// PORTED_CLASS: Assets.Core.Models.Comprasion.GreaterOrEqualComparison
using System.Collections.Generic;

namespace Assets.Core.Models.Comprasion
{
    public class GreaterOrEqualComparison : Comparison
    {
        // PORTED_RVA: 0x5e36628
        public GreaterOrEqualComparison(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x5e3662c
        public override bool Check(double first, double second)
        {
            return first >= second;
        }
    }
}

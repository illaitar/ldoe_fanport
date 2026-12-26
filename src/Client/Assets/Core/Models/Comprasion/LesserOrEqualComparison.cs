// PORTED_CLASS: Assets.Core.Models.Comprasion.LesserOrEqualComparison
using System.Collections.Generic;

namespace Assets.Core.Models.Comprasion
{
    public class LesserOrEqualComparison : Comparison
    {
        // PORTED_RVA: 0x5e36648
        public LesserOrEqualComparison(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x5e3664c
        public override bool Check(double first, double second)
        {
            return first <= second;
        }
    }
}

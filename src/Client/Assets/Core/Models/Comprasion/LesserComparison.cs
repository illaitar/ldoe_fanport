// PORTED_CLASS: Assets.Core.Models.Comprasion.LesserComparison
using System.Collections.Generic;

namespace Assets.Core.Models.Comprasion
{
    public class LesserComparison : Comparison
    {
        // PORTED_RVA: 0x5e36638
        public LesserComparison(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x5e3663c
        public override bool Check(double first, double second)
        {
            return first < second;
        }
    }
}

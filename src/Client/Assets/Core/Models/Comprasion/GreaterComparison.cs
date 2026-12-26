// PORTED_CLASS: Assets.Core.Models.Comprasion.GreaterComparison
using System.Collections.Generic;

namespace Assets.Core.Models.Comprasion
{
    public class GreaterComparison : Comparison
    {
        // PORTED_RVA: 0x5e36618
        public GreaterComparison(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x5e3661c
        public override bool Check(double first, double second)
        {
            return first > second;
        }
    }
}

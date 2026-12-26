// PORTED_CLASS: Assets.Core.Models.Comprasion.EqualComparison
using System;
using System.Collections.Generic;

namespace Assets.Core.Models.Comprasion
{
    public class EqualComparison : Comparison
    {
        // PORTED_RVA: 0x5e365ac
        public EqualComparison(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x5e365b0
        public override bool Check(double first, double second)
        {
            return Math.Abs(first - second) == 0.0;
        }
    }
}

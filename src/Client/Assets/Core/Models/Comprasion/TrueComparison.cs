// PORTED_CLASS: Assets.Core.Models.Comprasion.TrueComparison
using System.Collections.Generic;

namespace Assets.Core.Models.Comprasion
{
    public class TrueComparison : Comparison
    {
        // PORTED_RVA: 0x5e36658
        public TrueComparison(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x5e3665c
        public override bool Check(double first, double second)
        {
            return true;
        }
    }
}

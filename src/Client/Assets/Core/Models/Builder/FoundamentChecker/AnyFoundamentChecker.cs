// PORTED_CLASS: Assets.Core.Models.Builder.FoundamentChecker.AnyFoundamentChecker
using System.Collections.Generic;
using Assets.Core.Models.Builder.Building;

namespace Assets.Core.Models.Builder.FoundamentChecker
{
    public class AnyFoundamentChecker : FoundamentChecker
    {
        // PORTED_RVA: 0x5ed94dc
        public AnyFoundamentChecker(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x5ed956c
        public override bool Check(IGradableBuilding foundament) => true;
    }
}

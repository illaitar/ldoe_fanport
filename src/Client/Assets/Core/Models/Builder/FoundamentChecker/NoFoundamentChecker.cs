// PORTED_CLASS: Assets.Core.Models.Builder.FoundamentChecker.NoFoundamentChecker
using System.Collections.Generic;
using Assets.Core.Models.Builder.Building;

namespace Assets.Core.Models.Builder.FoundamentChecker
{
    public class NoFoundamentChecker : FoundamentChecker
    {
        // PORTED_RVA: 0x5ed9780
        public NoFoundamentChecker(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x5ed9784
        public override bool Check(IGradableBuilding foundament) => foundament == null;
    }
}

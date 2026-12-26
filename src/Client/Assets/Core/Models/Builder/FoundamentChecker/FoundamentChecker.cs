// PORTED_CLASS: Assets.Core.Models.Builder.FoundamentChecker.FoundamentChecker
using System.Collections.Generic;
using Assets.Core.Models.Builder.Building;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.Builder.FoundamentChecker
{
    public abstract class FoundamentChecker : IFoundamentChecker, ITyped
    {
        private readonly string _type;

        // PORTED_RVA: 0x5ed9574
        public string Type => _type;

        // PORTED_RVA: 0x5ed94e0
        protected FoundamentChecker(IDictionary<string, object> descrNode)
        {
            _type = descrNode.GetString("type", string.Empty);
        }

        public abstract bool Check(IGradableBuilding foundament);
    }
}

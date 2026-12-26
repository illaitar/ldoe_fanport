// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.Range
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class Range : Description.Description
    {
        public IRequirement Requirement
        {
            // PORTED_RVA: 0x47e43d4
            get;
        }

        public IAmount Min
        {
            // PORTED_RVA: 0x47e43dc
            get;
        }

        public IAmount Max
        {
            // PORTED_RVA: 0x47e43e4
            get;
        }

        // PORTED_RVA: 0x47e43ec
        public Range(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            Requirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("requirement"));
            Min = BuildTypedDescription<IAmount>(descrNode.GetValue("min", (object)0));
            Max = BuildTypedDescription<IAmount>(descrNode.GetValue("max", (object)0));
        }
    }
}

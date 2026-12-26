// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.RequirementAmountWrapper
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class RequirementAmountWrapper : Description.Description
    {
        public IRequirement Requirement
        {
            // PORTED_RVA: 0x47e4864
            get;
        }

        public IAmount Amount
        {
            // PORTED_RVA: 0x47e486c
            get;
        }

        // PORTED_RVA: 0x47e4874
        public RequirementAmountWrapper(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            Requirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("requirement"));
            Amount = BuildTypedDescription<IAmount>(descrNode.GetValue("amount", (object)0));
        }
    }
}

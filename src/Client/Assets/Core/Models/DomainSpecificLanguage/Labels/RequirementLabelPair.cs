// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Labels.RequirementLabelPair
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Labels
{
    public class RequirementLabelPair : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x4673090
        public IRequirement Requirement { get; }

        // PORTED_RVA: 0x4673098
        public ILabel Label { get; }

        // PORTED_RVA: 0x46730a0
        public RequirementLabelPair(IDictionary<string, object> descrNode)
            : base("", descrNode)
        {
            Requirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("requirement"));
            Label = FactoryManager.Factory.Build<ILabel>(descrNode.GetValue("label"));
        }
    }
}

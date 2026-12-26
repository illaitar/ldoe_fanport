// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.TargetRequirementBehaviourNodeConditionDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class TargetRequirementBehaviourNodeConditionDescription : BehaviourNodeConditionDescription<TargetRequirementBehaviourNodeCondition>
    {
        // PORTED_RVA: 0x46ca88c
        // PORTED_RVA: 0x46ca894
        public IRequirement Requirement { get; private set; }

        // PORTED_RVA: 0x46ca89c
        public TargetRequirementBehaviourNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Requirement = BuildTypedDescription<IRequirement>(descrNode.GetNode("requirement"));
        }
    }
}

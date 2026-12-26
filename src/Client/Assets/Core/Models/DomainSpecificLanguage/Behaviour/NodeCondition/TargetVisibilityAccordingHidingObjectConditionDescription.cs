// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.TargetVisibilityAccordingHidingObjectConditionDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class TargetVisibilityAccordingHidingObjectConditionDescription : BehaviourNodeConditionDescription<TargetVisibilityAccordingHidingObjectCondition>
    {
        // PORTED_RVA: 0x46cae70
        // PORTED_RVA: 0x46cae78
        public IRequirement StandardRequirement { get; set; }

        // PORTED_RVA: 0x46cae80
        // PORTED_RVA: 0x46cae88
        public IRequirement StealthRequirement { get; set; }

        // PORTED_RVA: 0x46cae90
        public TargetVisibilityAccordingHidingObjectConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            StandardRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("standard_requirement"));
            StealthRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("stealth_requirement"));
        }
    }
}

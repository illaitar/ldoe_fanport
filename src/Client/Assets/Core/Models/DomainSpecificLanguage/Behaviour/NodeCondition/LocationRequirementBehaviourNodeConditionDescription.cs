// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.LocationRequirementBehaviourNodeConditionDescription
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class LocationRequirementBehaviourNodeConditionDescription : RequirementBehaviourNodeConditionDescription<LocationRequirementBehaviourNodeCondition>
    {
        // PORTED_RVA: 0x46c428c
        public LocationRequirementBehaviourNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }
    }
}

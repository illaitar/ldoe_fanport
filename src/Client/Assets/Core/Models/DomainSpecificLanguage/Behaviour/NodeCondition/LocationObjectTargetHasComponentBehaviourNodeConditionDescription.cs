// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.LocationObjectTargetHasComponentBehaviourNodeConditionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class LocationObjectTargetHasComponentBehaviourNodeConditionDescription : BehaviourNodeConditionDescription<LocationObjectTargetHasComponentBehaviourNodeCondition>
    {
        // PORTED_RVA: 0x46c3758
        public string ComponentId { get; }

        // PORTED_RVA: 0x46c3760
        public LocationObjectTargetHasComponentBehaviourNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ComponentId = descrNode.GetString("component_id", string.Empty);
        }
    }
}

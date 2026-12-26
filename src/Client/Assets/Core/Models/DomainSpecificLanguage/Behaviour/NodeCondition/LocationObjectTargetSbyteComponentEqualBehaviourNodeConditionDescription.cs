// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.LocationObjectTargetSbyteComponentEqualBehaviourNodeConditionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class LocationObjectTargetSbyteComponentEqualBehaviourNodeConditionDescription : BehaviourNodeConditionDescription<LocationObjectTargetSbyteComponentEqualBehaviourNodeCondition>
    {
        // PORTED_RVA: 0x46c411c
        public string ComponentId { get; }

        // PORTED_RVA: 0x46c4124
        public sbyte ComponentValue { get; }

        // PORTED_RVA: 0x46c412c
        public LocationObjectTargetSbyteComponentEqualBehaviourNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ComponentId = descrNode.GetString("component_id", string.Empty);
            ComponentValue = descrNode.GetSbyte("component_value", 0);
        }
    }
}

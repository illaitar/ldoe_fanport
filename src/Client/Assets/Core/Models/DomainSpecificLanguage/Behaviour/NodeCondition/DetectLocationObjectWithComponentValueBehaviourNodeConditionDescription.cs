// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.DetectLocationObjectWithComponentValueBehaviourNodeConditionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class DetectLocationObjectWithComponentValueBehaviourNodeConditionDescription : BehaviourNodeConditionDescription<DetectLocationObjectWithComponentValueBehaviourNodeCondition>
    {
        // PORTED_RVA: 0x46bd998
        public string LocationObjectType { get; }

        // PORTED_RVA: 0x46bd9a0
        public float Radius { get; }

        // PORTED_RVA: 0x46bd9a8
        public string ComponentId { get; }

        // PORTED_RVA: 0x46bd9b0
        public int ComponentValue { get; }

        // PORTED_RVA: 0x46bd9b8
        public DetectLocationObjectWithComponentValueBehaviourNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            LocationObjectType = descrNode.GetString("location_object_type", string.Empty);
            Radius = descrNode.GetFloat("radius", 0f);
            ComponentId = descrNode.GetString("component_id", string.Empty);
            ComponentValue = descrNode.GetInt("component_value", 0);
        }
    }
}

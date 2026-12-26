// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.DetectTransportDragBoxBehaviourNodeConditionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class DetectTransportDragBoxBehaviourNodeConditionDescription : BehaviourNodeConditionDescription<DetectTransportDragBoxBehaviourNodeCondition>
    {
        // PORTED_RVA: 0x46be848
        public string TransportType { get; }

        // PORTED_RVA: 0x46be850
        public float Radius { get; }

        // PORTED_RVA: 0x46be858
        public DetectTransportDragBoxBehaviourNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            TransportType = descrNode.GetString("transport_type", string.Empty);
            Radius = descrNode.GetFloat("radius", 0f);
        }
    }
}

// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.DetectResourceBehaviourNodeConditionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class DetectResourceBehaviourNodeConditionDescription : BehaviourNodeConditionDescription<DetectResourceBehaviourNodeCondition>
    {
        // PORTED_RVA: 0x46bde38
        public List<string> Resources { get; }

        // PORTED_RVA: 0x46bde40
        public DetectResourceBehaviourNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Resources = descrNode.GetStringList("resources");
        }
    }
}

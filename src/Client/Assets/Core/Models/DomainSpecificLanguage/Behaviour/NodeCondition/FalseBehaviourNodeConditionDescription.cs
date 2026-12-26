// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.FalseBehaviourNodeConditionDescription
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class FalseBehaviourNodeConditionDescription : BehaviourNodeConditionDescription<FalseBehaviourNodeCondition>
    {
        // PORTED_RVA: 0x46c0414
        public FalseBehaviourNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }
    }
}

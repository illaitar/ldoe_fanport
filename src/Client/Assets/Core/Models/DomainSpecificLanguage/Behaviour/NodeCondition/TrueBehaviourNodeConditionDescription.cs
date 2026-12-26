// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.TrueBehaviourNodeConditionDescription
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class TrueBehaviourNodeConditionDescription : BehaviourNodeConditionDescription<TrueBehaviourNodeCondition>
    {
        // PORTED_RVA: 0x46cb93c
        public TrueBehaviourNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }
    }
}

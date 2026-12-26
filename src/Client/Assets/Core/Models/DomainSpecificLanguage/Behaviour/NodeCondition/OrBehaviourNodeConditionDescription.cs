// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.OrBehaviourNodeConditionDescription
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class OrBehaviourNodeConditionDescription : CompositeBehaviourNodeConditionDescription<OrBehaviourNodeCondition>
    {
        // PORTED_RVA: 0x46c576c
        public OrBehaviourNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }
    }
}

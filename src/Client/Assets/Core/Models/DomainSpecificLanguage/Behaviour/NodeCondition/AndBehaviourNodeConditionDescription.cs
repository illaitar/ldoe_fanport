// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.AndBehaviourNodeConditionDescription
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class AndBehaviourNodeConditionDescription : CompositeBehaviourNodeConditionDescription<AndBehaviourNodeCondition>
    {
        // PORTED_RVA: 0x46b8770
        public AndBehaviourNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }
    }
}

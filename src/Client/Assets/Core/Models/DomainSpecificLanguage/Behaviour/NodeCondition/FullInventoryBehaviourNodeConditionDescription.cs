// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.FullInventoryBehaviourNodeConditionDescription
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class FullInventoryBehaviourNodeConditionDescription : BehaviourNodeConditionDescription<FullInventoryBehaviourNodeCondition>
    {
        // PORTED_RVA: 0x46c05e0
        public FullInventoryBehaviourNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }
    }
}

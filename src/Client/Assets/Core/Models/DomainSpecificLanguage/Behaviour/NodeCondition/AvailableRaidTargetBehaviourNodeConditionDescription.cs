// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.AvailableRaidTargetBehaviourNodeConditionDescription
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class AvailableRaidTargetBehaviourNodeConditionDescription : BehaviourNodeConditionDescription<AvailableRaidTargetBehaviourNodeCondition>
    {
        // PORTED_RVA: 0x46ba480
        public AvailableRaidTargetBehaviourNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }
    }
}

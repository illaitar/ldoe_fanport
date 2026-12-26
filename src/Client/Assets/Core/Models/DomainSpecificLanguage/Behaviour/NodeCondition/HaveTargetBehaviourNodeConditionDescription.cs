// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.HaveTargetBehaviourNodeConditionDescription
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class HaveTargetBehaviourNodeConditionDescription : BehaviourNodeConditionDescription<HaveTargetBehaviourNodeCondition>
    {
        // PORTED_RVA: 0x46c0f94
        public HaveTargetBehaviourNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }
    }
}

// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.BlackboardObjectTriggerNodeConditionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class BlackboardObjectTriggerNodeConditionDescription : PoolableBehaviourNodeConditionDescription<BlackboardObjectTriggerNodeCondition>
    {
        // PORTED_RVA: 0x46bb04c
        public string BlackboardKey { get; }

        // PORTED_RVA: 0x46bb054
        public BlackboardObjectTriggerNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            BlackboardKey = descrNode.GetString("blackboard_key", string.Empty);
        }
    }
}

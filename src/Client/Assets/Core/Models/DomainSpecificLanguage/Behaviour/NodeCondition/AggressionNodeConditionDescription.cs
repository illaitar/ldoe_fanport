// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.AggressionNodeConditionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class AggressionNodeConditionDescription : BehaviourNodeConditionDescription<AggressionNodeCondition>
    {
        // PORTED_RVA: 0x46b8494
        public int Amount { get; }

        // PORTED_RVA: 0x46b849c
        public AggressionNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Amount = descrNode.GetInt("amount", 0);
        }
    }
}

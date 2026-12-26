// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.BlackboardBoolNodeConditionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class BlackboardBoolNodeConditionDescription : PoolableBehaviourNodeConditionDescription<BlackboardBoolNodeCondition>
    {
        // PORTED_RVA: 0x46ba664
        public string Key { get; }

        // PORTED_RVA: 0x46ba66c
        public bool Value { get; }

        // PORTED_RVA: 0x46ba674
        public BlackboardBoolNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Key = descrNode.GetString("key", string.Empty);
            Value = descrNode.GetBool("value", true);
        }
    }
}

// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.BlackboardIntEqualNodeConditionDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class BlackboardIntEqualNodeConditionDescription : PoolableBehaviourNodeConditionDescription<BlackboardIntEqualNodeCondition>
    {
        // PORTED_RVA: 0x46babc0
        public string Key { get; }

        // PORTED_RVA: 0x46babc8
        public IAmount Value { get; }

        // PORTED_RVA: 0x46babd0
        public BlackboardIntEqualNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Key = descrNode.GetString("key", string.Empty);
            Value = BuildTypedDescription<IAmount>(descrNode.GetValue("value", (object)0));
        }
    }
}

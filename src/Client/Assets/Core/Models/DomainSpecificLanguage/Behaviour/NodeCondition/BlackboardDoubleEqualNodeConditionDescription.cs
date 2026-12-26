// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.BlackboardDoubleEqualNodeConditionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class BlackboardDoubleEqualNodeConditionDescription : PoolableBehaviourNodeConditionDescription<BlackboardDoubleEqualNodeCondition>
    {
        // PORTED_RVA: 0x46ba830
        public string Key { get; }

        // PORTED_RVA: 0x46ba838
        public double Value { get; }

        // PORTED_RVA: 0x46ba840
        public BlackboardDoubleEqualNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Key = descrNode.GetString("key", string.Empty);
            Value = descrNode.GetDouble("value", 0.0);
        }
    }
}

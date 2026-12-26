// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.BlackboardHasKeyNodeConditionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class BlackboardHasKeyNodeConditionDescription : PoolableBehaviourNodeConditionDescription<BlackboardHasKeyNodeCondition>
    {
        // PORTED_RVA: 0x46ba9a4
        public string Key { get; }

        // PORTED_RVA: 0x46ba9ac
        public BlackboardHasKeyNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Key = descrNode.GetString("key", string.Empty);
        }
    }
}

// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.ExternalNodeConditionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class ExternalNodeConditionDescription : PoolableBehaviourNodeConditionDescription<ExternalNodeCondition>
    {
        // PORTED_RVA: 0x46c0304
        public string Condition { get; }

        // PORTED_RVA: 0x46c030c
        public ExternalNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Condition = descrNode.GetString("condition", string.Empty);
        }
    }
}

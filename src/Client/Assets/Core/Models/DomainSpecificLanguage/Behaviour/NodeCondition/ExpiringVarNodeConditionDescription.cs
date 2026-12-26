// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.ExpiringVarNodeConditionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class ExpiringVarNodeConditionDescription : BehaviourNodeConditionDescription<ExpiringVarNodeCondition>
    {
        // PORTED_RVA: 0x46bfc70
        public string Var { get; }

        // PORTED_RVA: 0x46bfc78
        public ExpiringVarNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Var = descrNode.GetString("var", string.Empty);
        }
    }
}

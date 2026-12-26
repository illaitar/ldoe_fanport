// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.ResultSuccessNodeConditionDescription
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class ResultSuccessNodeConditionDescription : PoolableBehaviourNodeConditionDescription<ResultSuccessNodeCondition>
    {
        // PORTED_RVA: 0x46c7aa0
        public ResultSuccessNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }
    }
}

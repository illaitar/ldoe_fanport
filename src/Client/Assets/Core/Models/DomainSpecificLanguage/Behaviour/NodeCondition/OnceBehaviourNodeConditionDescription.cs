// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.OnceBehaviourNodeConditionDescription
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class OnceBehaviourNodeConditionDescription : WrappedBehaviourNodeConditionDescription<OnceBehaviourNodeCondition>
    {
        // PORTED_RVA: 0x46c54d0
        public OnceBehaviourNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }
    }
}

// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.NotBehaviourNodeConditionDescription
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class NotBehaviourNodeConditionDescription : WrappedBehaviourNodeConditionDescription<NotBehaviourNodeCondition>
    {
        // PORTED_RVA: 0x46c4f84
        public NotBehaviourNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }
    }
}

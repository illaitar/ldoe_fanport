// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.StateNodeConditionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class StateNodeConditionDescription : BehaviourNodeConditionDescription<StateNodeCondition>
    {
        // PORTED_RVA: 0x46c8d90
        public string State { get; }

        // PORTED_RVA: 0x46c8d98
        public StateNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            State = descrNode.GetString("state", string.Empty);
        }
    }
}

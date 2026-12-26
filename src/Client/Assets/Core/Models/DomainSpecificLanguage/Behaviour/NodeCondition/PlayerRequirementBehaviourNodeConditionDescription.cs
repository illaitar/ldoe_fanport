// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.PlayerRequirementBehaviourNodeConditionDescription
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class PlayerRequirementBehaviourNodeConditionDescription : RequirementBehaviourNodeConditionDescription<PlayerRequirementBehaviourNodeCondition>
    {
        // PORTED_RVA: 0x46c726c
        public PlayerRequirementBehaviourNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }
    }
}

// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.CharacterRequirementBehaviourNodeConditionDescription
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class CharacterRequirementBehaviourNodeConditionDescription : RequirementBehaviourNodeConditionDescription<CharacterRequirementBehaviourNodeCondition>
    {
        // PORTED_RVA: 0x46bb704
        public CharacterRequirementBehaviourNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }
    }
}

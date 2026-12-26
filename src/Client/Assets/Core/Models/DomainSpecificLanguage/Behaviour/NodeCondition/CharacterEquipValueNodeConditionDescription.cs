// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.CharacterEquipValueNodeConditionDescription
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class CharacterEquipValueNodeConditionDescription : ValueNodeConditionDescription<CharacterEquipValueNodeCondition>
    {
        // PORTED_RVA: 0x46bb630
        public CharacterEquipValueNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }
    }
}

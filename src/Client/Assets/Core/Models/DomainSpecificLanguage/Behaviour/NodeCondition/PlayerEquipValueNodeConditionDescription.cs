// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.PlayerEquipValueNodeConditionDescription
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class PlayerEquipValueNodeConditionDescription : ValueNodeConditionDescription<PlayerEquipValueNodeCondition>
    {
        // PORTED_RVA: 0x46c6e2c
        public PlayerEquipValueNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }
    }
}

// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.TargetEquipRatioNodeConditionDescription
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class TargetEquipRatioNodeConditionDescription : ValueNodeConditionDescription<TargetEquipRatioNodeCondition>
    {
        // PORTED_RVA: 0x46ca0b0
        public TargetEquipRatioNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }
    }
}

// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.TargetInWeaponRangeBehaviourNodeConditionDescription
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class TargetInWeaponRangeBehaviourNodeConditionDescription : BehaviourNodeConditionDescription<TargetInWeaponRangeBehaviourNodeCondition>
    {
        // PORTED_RVA: 0x46ca520
        public TargetInWeaponRangeBehaviourNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }
    }
}

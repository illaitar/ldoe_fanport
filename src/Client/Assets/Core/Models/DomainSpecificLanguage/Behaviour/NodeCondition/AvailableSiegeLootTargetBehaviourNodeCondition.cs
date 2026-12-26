// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.AvailableSiegeLootTargetBehaviourNodeCondition
using Assets.Core.Models.Characters;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class AvailableSiegeLootTargetBehaviourNodeCondition : AvailableLootTargetBehaviourNodeConditionBase<AvailableSiegeLootTargetBehaviourNodeConditionDescription>
    {
        // PORTED_RVA: 0x46ba4e0
        protected override TargetType GetActionType()
        {
            return TargetType.SiegeLootTarget;
        }

        // PORTED_RVA: 0x46ba4e8
        public AvailableSiegeLootTargetBehaviourNodeCondition()
        {
        }
    }
}

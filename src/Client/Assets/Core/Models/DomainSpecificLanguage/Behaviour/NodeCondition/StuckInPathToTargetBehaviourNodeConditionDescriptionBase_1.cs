// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.StuckInPathToTargetBehaviourNodeConditionDescriptionBase`1
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class StuckInPathToTargetBehaviourNodeConditionDescriptionBase<T> : BehaviourNodeConditionDescription<T>
        where T : class, IBehaviourNodeCondition, new()
    {
        // PORTED_RVA: 0x7b8a9ac
        public float Indent { get; }

        // PORTED_RVA: 0x7b8a918
        public StuckInPathToTargetBehaviourNodeConditionDescriptionBase(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Indent = descrNode.GetFloat("indent", 0.2f);
        }
    }
}

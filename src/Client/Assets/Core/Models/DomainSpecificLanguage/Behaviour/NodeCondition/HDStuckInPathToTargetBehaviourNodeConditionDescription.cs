// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.HDStuckInPathToTargetBehaviourNodeConditionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class HDStuckInPathToTargetBehaviourNodeConditionDescription : StuckInPathToTargetBehaviourNodeConditionDescriptionBase<HDStuckInPathToTargetBehaviourNodeCondition>
    {
        // PORTED_RVA: 0x46c0d7c
        public int Definition { get; }

        // PORTED_RVA: 0x46c0ce4
        public HDStuckInPathToTargetBehaviourNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Definition = descrNode.GetInt("definition", 10);
        }
    }
}

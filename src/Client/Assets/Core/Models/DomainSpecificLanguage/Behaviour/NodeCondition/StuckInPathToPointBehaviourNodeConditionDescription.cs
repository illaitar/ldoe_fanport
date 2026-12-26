// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.StuckInPathToPointBehaviourNodeConditionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class StuckInPathToPointBehaviourNodeConditionDescription : BehaviourNodeConditionDescription<StuckInPathToPointBehaviourNodeCondition>
    {
        // PORTED_RVA: 0x46c8f70
        public string Key { get; }

        // PORTED_RVA: 0x46c8f78
        public StuckInPathToPointBehaviourNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Key = descrNode.GetString("key", string.Empty);
        }
    }
}

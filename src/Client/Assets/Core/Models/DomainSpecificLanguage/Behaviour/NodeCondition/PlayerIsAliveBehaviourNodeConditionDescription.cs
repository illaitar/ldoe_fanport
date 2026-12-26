// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.PlayerIsAliveBehaviourNodeConditionDescription
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class PlayerIsAliveBehaviourNodeConditionDescription : BehaviourNodeConditionDescription<PlayerIsAliveBehaviourNodeCondition>
    {
        // PORTED_RVA: 0x46c7198
        public PlayerIsAliveBehaviourNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }
    }
}

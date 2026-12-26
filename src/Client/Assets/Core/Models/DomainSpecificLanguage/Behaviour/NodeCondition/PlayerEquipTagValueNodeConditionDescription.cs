// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.PlayerEquipTagValueNodeConditionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class PlayerEquipTagValueNodeConditionDescription : BehaviourNodeConditionDescription<PlayerEquipTagValueNodeCondition>
    {
        // PORTED_RVA: 0x46c6c9c
        public double Value { get; }

        // PORTED_RVA: 0x46c6ca4
        public HashSet<string> Tags { get; }

        // PORTED_RVA: 0x46c6cac
        public PlayerEquipTagValueNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Value = descrNode.GetDouble("value", 0.0);
            Tags = new HashSet<string>(descrNode.GetStringList("tags"));
        }
    }
}

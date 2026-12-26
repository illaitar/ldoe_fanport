// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.PlayerEquipConditionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class PlayerEquipConditionDescription : BehaviourNodeConditionDescription<PlayerEquipCondition>
    {
        // PORTED_RVA: 0x46c5c74
        public string Stack { get; }

        // PORTED_RVA: 0x46c5c7c
        public List<string> IgnoreTags { get; }

        // PORTED_RVA: 0x46c5c84
        public PlayerEquipConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Stack = descrNode.GetString("stack", string.Empty);
            IgnoreTags = descrNode.GetStringList("ignore_tags");
        }
    }
}

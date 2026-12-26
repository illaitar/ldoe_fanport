// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.PlayerEquipStackTagNodeConditionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class PlayerEquipStackTagNodeConditionDescription : BehaviourNodeConditionDescription<PlayerEquipStackTagNodeCondition>
    {
        // PORTED_RVA: 0x46c64cc
        public HashSet<string> CellsTags { get; }

        // PORTED_RVA: 0x46c64d4
        public HashSet<string> StackTags { get; }

        // PORTED_RVA: 0x46c64dc
        public PlayerEquipStackTagNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            CellsTags = new HashSet<string>(descrNode.GetStringList("cells_tags"));
            StackTags = new HashSet<string>(descrNode.GetStringList("stack_tags"));
        }
    }
}

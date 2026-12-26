// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.TaggedInventorySlotIsEmptyNodeConditionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class TaggedInventorySlotIsEmptyNodeConditionDescription : BehaviourNodeConditionDescription<TaggedInventorySlotIsEmptyNodeCondition>
    {
        // PORTED_RVA: 0x46c9888
        public string Inventories { get; }

        // PORTED_RVA: 0x46c9890
        public string CellTag { get; }

        // PORTED_RVA: 0x46c9898
        // PORTED_RVA: 0x46c98a0
        public string Inventory { get; set; }

        // PORTED_RVA: 0x46c98a8
        public TaggedInventorySlotIsEmptyNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Inventories = descrNode.GetString("inventories", string.Empty);
            Inventory = descrNode.GetString("inventory", string.Empty);
            CellTag = descrNode.GetString("cell_tag", string.Empty);
        }
    }
}

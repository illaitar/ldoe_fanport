// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.ContainTaggedStackNodeConditionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class ContainTaggedStackNodeConditionDescription : BehaviourNodeConditionDescription<ContainTaggedStackNodeCondition>
    {
        // PORTED_RVA: 0x46bbff4
        public string Inventories { get; }

        // PORTED_RVA: 0x46bbffc
        public HashSet<string> InventoryIds { get; }

        // PORTED_RVA: 0x46bc004
        public HashSet<string> StackTags { get; }

        // PORTED_RVA: 0x46bc00c
        public ContainTaggedStackNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Inventories = descrNode.GetString("inventories", string.Empty);
            InventoryIds = descrNode.GetHashSetString("inventory_ids");
            StackTags = descrNode.GetHashSetString("stack_tags");
        }
    }
}

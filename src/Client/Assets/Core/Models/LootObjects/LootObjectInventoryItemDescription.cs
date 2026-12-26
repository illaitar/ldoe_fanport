// PORTED_CLASS: Assets.Core.Models.LootObjects.LootObjectInventoryItemDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.LootObjects
{
    public class LootObjectInventoryItemDescription
    {
        public readonly string ItemId;
        public readonly float Probability;
        public readonly IDictionary<string, object> RawStack;

        // PORTED_RVA: 0x5ccf080
        public LootObjectInventoryItemDescription(IDictionary<string, object> descrNode)
        {
            ItemId = descrNode.GetString("stack_id", "");
            Probability = descrNode.GetFloat("probability", 1f);
            RawStack = RawNodeDetacher.DetachRawNode(descrNode.GetNode("stack"));
        }
    }
}

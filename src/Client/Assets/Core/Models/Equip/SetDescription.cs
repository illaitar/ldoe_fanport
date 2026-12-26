// PORTED_CLASS: Assets.Core.Models.Equip.SetDescription
using System.Collections.Generic;
using System.Linq;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.Equip
{
    public class SetDescription : global::Assets.Core.Models.Description.Description
    {
        public string Name { get; }
        public string WardrobeAddressable { get; }
        public List<string> InventoryStacks { get; }

        // PORTED_RVA: 0x5dda7ec
        public SetDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Name = descrNode.GetString("name");
            WardrobeAddressable = descrNode.GetString("wardrobe_addressable");
            InventoryStacks = descrNode.GetStringList("inventory_stacks");
        }

        // PORTED_RVA: 0x5dda900
        public string GetAppropriateStack(string tag)
        {
            return InventoryStacks.FirstOrDefault(stackId => References.Instance.InventoryStacks[stackId].Tags.Contains(tag));
        }
    }
}

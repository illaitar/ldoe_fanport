// PORTED_CLASS: Assets.Core.Models.PlayerInventories.PlayerInventoryDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.PlayerInventories
{
    public class PlayerInventoryDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x5c9d56c
        public string Inventory { get; }

        // PORTED_RVA: 0x5c9d574
        public bool Owned { get; }

        // PORTED_RVA: 0x5c9d57c
        public PlayerInventoryDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Inventory = descrNode.GetString("inventory", "");
            Owned = descrNode.GetBool("owned", true);
        }
    }
}

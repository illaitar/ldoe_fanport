using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.InventoryModels.Inventory
{
    public class InventoryBlackListDescription : global::Assets.Core.Models.Description.Description
    {
        public HashSet<string> Items { get; }

        public InventoryBlackListDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Items = descrNode.GetHashSetString("items");
        }
    }
}

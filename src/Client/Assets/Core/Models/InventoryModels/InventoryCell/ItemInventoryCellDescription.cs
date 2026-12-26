using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryCell
{
    public class ItemInventoryCellDescription : InventoryCellDescription
    {
        public string Item { get; }

        public ItemInventoryCellDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Item = descrNode.GetString("item", "");
        }
    }
}

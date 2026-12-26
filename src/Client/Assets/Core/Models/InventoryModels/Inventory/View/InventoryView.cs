using System.Collections.Generic;
using Assets.Core.Models.InventoryModels.InventoryCell.View;
using Extensions;

namespace Assets.Core.Models.InventoryModels.Inventory.View
{
    public class InventoryView
    {
        public string Id { get; }

        public InventoryCellViews Cells { get; }

        public InventoryView(string id, IDictionary<string, object> descrNode)
        {
            Id = id;
            Cells = new InventoryCellViews(descrNode.TryGetNode("cells"));
        }
    }
}

using System.Collections.Generic;
using Assets.Core.Models.Description;

namespace Assets.Core.Models.InventoryModels.InventoryCell.View
{
    public class InventoryCellViews : DebugDictionary<string, InventoryCellView>
    {
        public InventoryCellViews(IDictionary<string, object> descrNode)
        {
            foreach (KeyValuePair<string, object> item in descrNode)
            {
                Add(item.Key, new InventoryCellView(item.Key, (IDictionary<string, object>)item.Value));
            }
        }
    }
}

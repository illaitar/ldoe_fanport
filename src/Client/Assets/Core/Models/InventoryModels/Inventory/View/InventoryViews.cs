using System.Collections.Generic;
using Assets.Core.Models.Description;

namespace Assets.Core.Models.InventoryModels.Inventory.View
{
    public class InventoryViews : DebugDictionary<string, InventoryView>
    {
        public InventoryViews(IDictionary<string, object> descrNode)
        {
            foreach (KeyValuePair<string, object> item in descrNode)
            {
                Add(item.Key, new InventoryView(item.Key, (IDictionary<string, object>)item.Value));
            }
        }
    }
}

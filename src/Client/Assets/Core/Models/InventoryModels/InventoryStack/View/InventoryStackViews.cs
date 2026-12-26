// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.View.InventoryStackViews
using System.Collections.Generic;
using Assets.Core.Models.Description;

namespace Assets.Core.Models.InventoryModels.InventoryStack.View
{
    public class InventoryStackViews : DebugDictionary<string, InventoryStackView>
    {
        // PORTED_RVA: 0x5da9470
        public InventoryStackViews(IDictionary<string, object> descrNode)
        {
            foreach (KeyValuePair<string, object> entry in descrNode)
            {
                Add(entry.Key, new InventoryStackView(entry.Key, (IDictionary<string, object>)entry.Value));
            }
        }
    }
}

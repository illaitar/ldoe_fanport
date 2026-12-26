// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.DurabilityInventoryStack
using System.Collections.Generic;

namespace Assets.Core.Models.InventoryModels.InventoryStack
{
    public class DurabilityInventoryStack : BaseDurabilityInventoryStack<DurabilityInventoryStackDescription>
    {
        // PORTED_RVA: 0x5d7ba08
        public DurabilityInventoryStack(string id, DurabilityInventoryStackDescription description, IDictionary<string, object> initNode)
            : base(id, description, initNode)
        {
        }
    }
}

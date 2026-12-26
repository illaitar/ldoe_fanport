// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.DriveDurabilityInventoryStack
using System.Collections.Generic;

namespace Assets.Core.Models.InventoryModels.InventoryStack
{
    public class DriveDurabilityInventoryStack : BaseDriveDurabilityInventoryStack<DriveDurabilityInventoryStackDescription>
    {
        // PORTED_RVA: 0x5d7b304
        public DriveDurabilityInventoryStack(string id, DriveDurabilityInventoryStackDescription description, IDictionary<string, object> initNode)
            : base(id, description, initNode)
        {
        }
    }
}

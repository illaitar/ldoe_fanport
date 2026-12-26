// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.UseDurabilityInventoryStack
using System.Collections.Generic;

namespace Assets.Core.Models.InventoryModels.InventoryStack
{
    public class UseDurabilityInventoryStack : WeaponInventoryStack
    {
        // PORTED_RVA: 0x5da2dbc
        public UseDurabilityInventoryStack(string id, UseDurabilityInventoryStackDescription description, IDictionary<string, object> initNode)
            : base(id, description, initNode)
        {
        }
    }
}

// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.UseDurabilityInventoryStackDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryStack
{
    public class UseDurabilityInventoryStackDescription : WeaponInventoryStackDescription
    {
        // PORTED_RVA: 0x5da2e30, 0x5da2e38
        public int Dot { get; private set; }

        // PORTED_RVA: 0x5da2e40
        public UseDurabilityInventoryStackDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Dot = descrNode.GetInt("dot", 0);
        }
    }
}

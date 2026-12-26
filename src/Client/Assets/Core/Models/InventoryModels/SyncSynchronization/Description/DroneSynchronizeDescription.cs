// PORTED_CLASS: Assets.Core.Models.InventoryModels.SyncSynchronization.Description.DroneSynchronizeDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.InventoryModels.SyncSynchronization.Description
{
    public class DroneSynchronizeDescription
    {
        // PORTED_RVA: 0x5d77e58
        public HashSet<string> InventoriesToPut { get; }

        // PORTED_RVA: 0x5d77e60
        public HashSet<string> Stacks { get; }

        // PORTED_RVA: 0x5d77e68
        public DroneSynchronizeDescription(IDictionary<string, object> descrNode)
        {
            InventoriesToPut = descrNode.GetHashSet<string>("inventories_to_put");
            Stacks = descrNode.GetHashSet<string>("stacks");
        }
    }
}

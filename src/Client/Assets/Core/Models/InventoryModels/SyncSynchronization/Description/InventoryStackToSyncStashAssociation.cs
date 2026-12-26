// PORTED_CLASS: Assets.Core.Models.InventoryModels.SyncSynchronization.Description.InventoryStackToSyncStashAssociation
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.InventoryModels.SyncSynchronization.Description
{
    public class InventoryStackToSyncStashAssociation
    {
        // PORTED_RVA: 0x5d77f2c
        public string SyncStashId { get; }

        // PORTED_RVA: 0x5d77f34
        public string StackId { get; }

        // PORTED_RVA: 0x5d77f3c
        public InventoryStackToSyncStashAssociation(IDictionary<string, object> descrNode)
        {
            StackId = descrNode.GetString("stack", "");
            SyncStashId = descrNode.GetString("sync_stash", "");
        }
    }
}

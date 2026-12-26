// PORTED_CLASS: Assets.Core.Models.InventoryModels.SyncSynchronization.SyncSynchronizerContext
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.SyncSynchronization.Description;

namespace Assets.Core.Models.InventoryModels.SyncSynchronization
{
    public struct SyncSynchronizerContext : ISyncSynchronizerContext
    {
        // PORTED_RVA: 0x5d6bc88
        public EntityContext Context { get; }

        // PORTED_RVA: 0x5d6bc90
        public SyncSynchronizationDescription SyncSynchronizationDescription { get; }

        // PORTED_RVA: 0x5d6bc98
        public SyncSynchronizerContext(EntityContext context)
        {
            Context = context;
            SyncSynchronizationDescription = context.References.SyncSynchronizationDescription;
        }
    }
}

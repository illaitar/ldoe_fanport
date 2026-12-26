// PORTED_CLASS: Assets.Core.Models.InventoryModels.SyncSynchronization.PlayerCollectionStatusesSynchronizer
using Assets.Core.Models.Builder.Collections;
using Assets.Core.Models.InventoryModels.SyncSynchronization.Description;

namespace Assets.Core.Models.InventoryModels.SyncSynchronization
{
    public class PlayerCollectionStatusesSynchronizer : CollectionStatusesSynchronizer
    {
        // PORTED_RVA: 0x5d681e4
        public PlayerCollectionStatusesSynchronizer(ISyncSynchronizerContext synchronizerContext)
            : base(synchronizerContext)
        {
        }

        // PORTED_RVA: 0x5d681e8
        public override bool Synchronize()
        {
            foreach (PlayerCollectionStatusDescription description in _syncDescription.PlayerCollectionStatusDescriptions)
            {
                IBuildingCollection collection = _context.Player.Collections.TryGet<IBuildingCollection>(description.CollectionId);
                if (collection != null)
                {
                    SynchronizeCollection(collection, description, _context.Arguments);
                }
            }
            return true;
        }
    }
}

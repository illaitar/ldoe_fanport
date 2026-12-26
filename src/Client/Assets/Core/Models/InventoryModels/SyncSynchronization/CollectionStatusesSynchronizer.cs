// PORTED_CLASS: Assets.Core.Models.InventoryModels.SyncSynchronization.CollectionStatusesSynchronizer
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Collections;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.SyncSynchronization.Description;

namespace Assets.Core.Models.InventoryModels.SyncSynchronization
{
    public abstract class CollectionStatusesSynchronizer
    {
        protected readonly EntityContext _context;
        protected readonly SyncSynchronizationDescription _syncDescription;

        // PORTED_RVA: 0x5d67888
        protected CollectionStatusesSynchronizer(ISyncSynchronizerContext synchronizerContext)
        {
            _context = synchronizerContext.Context;
            _syncDescription = synchronizerContext.SyncSynchronizationDescription;
        }

        // PORTED_RVA: 0x5d67efc
        protected void SynchronizeCollection(IBuildingCollection collection, CollectionStatusDescription collectionStatusDescription, IArguments arguments)
        {
            bool shouldBeCompleted = collectionStatusDescription.CompleteRequirement.Check(_context.Player, _context.Arguments);
            if (shouldBeCompleted == collection.IsCompleted)
            {
                return;
            }
            IReward reward = shouldBeCompleted ? collectionStatusDescription.CompleteReward : collectionStatusDescription.IncompleteReward;
            reward.Award(_context.Player, arguments);
        }

        public abstract bool Synchronize();
    }
}

// PORTED_CLASS: Assets.Core.Models.InventoryModels.SyncSynchronization.SyncSynchronizer
using Assets.Core.Models.InventoryModels.SyncSynchronization.Description;

namespace Assets.Core.Models.InventoryModels.SyncSynchronization
{
    public class SyncSynchronizer
    {
        private readonly SyncStacksSynchronizer _syncStackSynchronizer;
        private readonly CollectionStatusesSynchronizer _playerCollectionStatusesSynchronizer;
        private readonly CollectionStatusesSynchronizer _buildingCollectionStatusesSynchronizer;
        private readonly ISyncSynchronizerContext _context;

        // PORTED_RVA: 0x5d6b88c, 0x5d6b8d4
        public static bool NeedToSync { get; private set; }

        // PORTED_RVA: 0x5d6b924
        public SyncSynchronizationDescription Description { get; }

        // PORTED_RVA: 0x5d6b92c
        public SyncSynchronizer(ISyncSynchronizerContext context)
        {
            _context = context;
            Description = context.SyncSynchronizationDescription;
            _syncStackSynchronizer = new SyncStacksSynchronizer(_context);
            _playerCollectionStatusesSynchronizer = new PlayerCollectionStatusesSynchronizer(_context);
            _buildingCollectionStatusesSynchronizer = new BuildingCollectionStatusesSynchronizer(_context);
        }

        // PORTED_RVA: 0x5d6bab8
        public bool Synchronize()
        {
            _context.Context.Player.BattlerBattlerMissionModels.SyncMissionsRewards();
            bool playerCollectionsSynced = _playerCollectionStatusesSynchronizer.Synchronize();
            bool buildingCollectionsSynced = _buildingCollectionStatusesSynchronizer.Synchronize();
            bool stacksSynced = _syncStackSynchronizer.Synchronize();
            bool allSynced = playerCollectionsSynced && buildingCollectionsSynced && stacksSynced;
            if (allSynced)
            {
                NeedToSync = false;
            }
            return allSynced;
        }

        // PORTED_RVA: 0x5d6bc04
        public static void MarkToSynchronize()
        {
            NeedToSync = true;
        }

        // PORTED_RVA: 0x5d6bc48
        private static void ResetStatics()
        {
            NeedToSync = false;
        }
    }
}

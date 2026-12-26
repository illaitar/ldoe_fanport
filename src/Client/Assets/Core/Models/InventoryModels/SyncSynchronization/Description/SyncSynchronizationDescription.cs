// PORTED_CLASS: Assets.Core.Models.InventoryModels.SyncSynchronization.Description.SyncSynchronizationDescription
using System.Collections.Generic;
using System.Linq;
using Extensions;

namespace Assets.Core.Models.InventoryModels.SyncSynchronization.Description
{
    public class SyncSynchronizationDescription : global::Assets.Core.Models.Description.Description
    {
        private readonly Dictionary<string, InventoryStackToSyncStashAssociation> _inventoryStackToSyncStashAssociations;

        // PORTED_RVA: 0x5d780a0
        public HashSet<string> SyncStacksToSynchronize { get; }

        // PORTED_RVA: 0x5d780a8
        public HashSet<string> PutPlayerInventoriesId { get; }

        // PORTED_RVA: 0x5d69610
        public IEnumerable<InventoryStackToSyncStashAssociation> InventoryStackToSyncStashAssociations => _inventoryStackToSyncStashAssociations.Values;

        // PORTED_RVA: 0x5d780b0
        public IEnumerable<PlayerCollectionStatusDescription> PlayerCollectionStatusDescriptions { get; }

        // PORTED_RVA: 0x5d780b8
        public IEnumerable<BuildingCollectionStatusDescription> BuildingCollectionStatusDescriptions { get; }

        // PORTED_RVA: 0x5d780c0
        public DroneSynchronizeDescription DroneSynchronizeDescription { get; }

        // PORTED_RVA: 0x5d780c8, 0x5d78688, 0x5d786f0, 0x5d786f8, 0x5d7870c, 0x5d78764
        public SyncSynchronizationDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            SyncStacksToSynchronize = descrNode.GetHashSet<string>("sync_stacks");
            PutPlayerInventoriesId = descrNode.GetHashSet<string>("put_player_inventories");
            _inventoryStackToSyncStashAssociations = descrNode.BuildList("sync_stacks_by_builder_stash", BuildStackAssociation).ToDictionary(item => item.StackId);
            PlayerCollectionStatusDescriptions = descrNode.BuildList("status_player_collections", node => new PlayerCollectionStatusDescription(node));
            BuildingCollectionStatusDescriptions = descrNode.BuildList("status_building_collections", node => new BuildingCollectionStatusDescription(node));
            DroneSynchronizeDescription = new DroneSynchronizeDescription(descrNode.GetNode("sync_drone"));
        }

        // PORTED_RVA: 0x5d7853c
        private InventoryStackToSyncStashAssociation BuildStackAssociation(IDictionary<string, object> descrNode)
        {
            return new InventoryStackToSyncStashAssociation(descrNode);
        }

        // PORTED_RVA: 0x5d78594
        public bool CheckStack(string stackId)
        {
            return SyncStacksToSynchronize.Contains(stackId) || _inventoryStackToSyncStashAssociations.ContainsKey(stackId);
        }

        // PORTED_RVA: 0x5d78628
        public bool CheckDroneStack(string stackId)
        {
            return DroneSynchronizeDescription.Stacks.Contains(stackId);
        }
    }
}

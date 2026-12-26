// PORTED_CLASS: Assets.Core.Models.Builder.RaidGraph.LootableBuildingWrappers.ContainerLootableBuilding
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Models.Builder.RaidGraph.LootableBuildingWrappers
{
    public class ContainerLootableBuilding : global::Assets.Core.Models.Builder.RaidGraph.LootableBuildingWrappers.LootableBuildingBase
    {
        private global::Assets.Core.Models.InventoryModels.IInventories _inventories;

        public override global::Assets.Core.Models.InventoryModels.IInventories LootableInventories
        {
            // PORTED_RVA: 0x5ed6374
            get => _inventories;
        }

        // PORTED_RVA: 0x5ed6274
        public ContainerLootableBuilding(global::Assets.Core.Models.Builder.Building.IContainerFurnitureBuilding containerFurnitureBuilding)
            : base(containerFurnitureBuilding)
        {
            _inventories = containerFurnitureBuilding.Inventories;
        }
    }
}

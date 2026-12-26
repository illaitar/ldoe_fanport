// PORTED_CLASS: Assets.Core.Models.Builder.RaidGraph.LootableBuildingWrappers.WorkbenchLootableBuilding
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Models.Builder.RaidGraph.LootableBuildingWrappers
{
    public class WorkbenchLootableBuilding : global::Assets.Core.Models.Builder.RaidGraph.LootableBuildingWrappers.LootableBuildingBase
    {
        private global::Assets.Core.Models.InventoryModels.Inventories _inventories;

        public override global::Assets.Core.Models.InventoryModels.IInventories LootableInventories
        {
            // PORTED_RVA: 0x5ed68d0
            get => _inventories;
        }

        // PORTED_RVA: 0x5ed6474
        public WorkbenchLootableBuilding(global::Assets.Core.Models.Builder.Building.WorkbenchFurnitureBuilding workbenchFurnitureBuilding)
            : base(workbenchFurnitureBuilding)
        {
            _inventories = new global::Assets.Core.Models.InventoryModels.Inventories(workbenchFurnitureBuilding, false, new global::System.Collections.Generic.Dictionary<string, object>());
            foreach (var inventory in workbenchFurnitureBuilding.Workbench.InputInventories.InventoryParts)
            {
                _inventories.AddInventory(inventory);
            }
            foreach (var inventory in workbenchFurnitureBuilding.Workbench.OutputInventories.InventoryParts)
            {
                _inventories.AddInventory(inventory);
            }
        }
    }
}

// PORTED_CLASS: Assets.Core.Models.Location.FurnitureInitializer.WorkbenchFurnitureInitializer
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Models.Location.FurnitureInitializer
{
    public class WorkbenchFurnitureInitializer : FurnitureInitializer<WorkbenchFurnitureBuilding, WorkbenchBuildingFurnitureLocationDescription>
    {
        // PORTED_RVA: 0x5d1e62c
        public WorkbenchFurnitureInitializer(IEntity location, WorkbenchFurnitureBuilding furnitureModel, WorkbenchBuildingFurnitureLocationDescription furnitureLocationDescription)
            : base(location, furnitureModel, furnitureLocationDescription)
        {
        }

        // PORTED_RVA: 0x5d1e69c
        public override void Init()
        {
            IWorkbench workbench = _furnitureModel.Workbench;
            InitInventories(workbench.InputInventories, _furnitureLocationDescription.InputStack);
            FillInventoryFromLootPool(workbench.InputInventories, _furnitureLocationDescription.InputLootPool, "_input");
            InitInventories(workbench.OutputInventories, _furnitureLocationDescription.OutputStack);
            FillInventoryFromLootPool(workbench.OutputInventories, _furnitureLocationDescription.OutputLootPool, "_output");
            if (workbench is FuelWorkbench fuelWorkbench)
            {
                InitInventories(fuelWorkbench.FuelInventories, _furnitureLocationDescription.FuelStack);
                FillInventoryFromLootPool(fuelWorkbench.FuelInventories, _furnitureLocationDescription.FuelLootPool, "_fuel");
            }
        }

        // PORTED_RVA: 0x5d1f118
        private void FillInventoryFromLootPool(IInventories inventories, string poolId, string suffix)
        {
            if (!string.IsNullOrEmpty(poolId))
            {
                FillFromLootPool(inventories, poolId, suffix);
            }
        }

        // PORTED_RVA: 0x5d1e980
        private void InitInventories(IInventories inventories, InventoryStackInitData stackData)
        {
            if (stackData == null || string.IsNullOrEmpty(stackData.StackId))
            {
                return;
            }
            InventoryStackDescription stackDescription = global::Client.Models.References.References.Instance.InventoryStacks[stackData.StackId];
            Dictionary<string, object> amounts = new Dictionary<string, object>(stackData.Amounts.Count);
            foreach (string key in stackData.Amounts.Keys)
            {
                amounts.Add(key, stackData.Amounts[key].Generate(_location));
            }
            inventories.Add(FactoryManager.Factory.Build<IInventoryStack>(stackDescription.Type, stackData.StackId, stackDescription, amounts));
        }
    }
}

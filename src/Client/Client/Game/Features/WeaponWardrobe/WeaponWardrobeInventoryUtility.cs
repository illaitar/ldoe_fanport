// PORTED_CLASS: Client.Game.Features.WeaponWardrobe.WeaponWardrobeInventoryUtility
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Client.Game.Features.WeaponWardrobe
{
    public static class WeaponWardrobeInventoryUtility
    {
        public static int WardrobeTabCount;

        // PORTED_RVA: 0x511d1fc
        static WeaponWardrobeInventoryUtility()
        {
            WardrobeTabCount = 3;
        }

        // PORTED_RVA: 0x51196b0
        public static int GetInventorySizeForWardrobe(global::Assets.Core.Models.InventoryModels.Inventory.IInventory inventory)
        {
            return inventory.Cells.Count / WardrobeTabCount;
        }

        // PORTED_RVA: 0x511c7d0
        public static global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell[] GetInventoryCellForWardrobeTab(global::Assets.Core.Models.InventoryModels.Inventory.IInventory inventory, int tabIndex)
        {
            int tabSize = GetInventorySizeForWardrobe(inventory);
            global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell[] cells = new global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell[tabSize];
            for (int i = 0; i < tabSize; i++)
            {
                cells[i] = inventory.Cells[tabSize * tabIndex + i];
            }

            return cells;
        }

        // PORTED_RVA: 0x511c984
        public static void CopyStacksByTabs(global::Assets.Core.Models.InventoryModels.IInventories destination, global::Assets.Core.Models.InventoryModels.IInventories source)
        {
            global::Assets.Core.Models.InventoryModels.Inventory.IInventory sourceInventory = source.InventoryParts[0];
            global::Assets.Core.Models.InventoryModels.Inventory.IInventory destinationInventory = destination.InventoryParts[0];
            int sourceTabSize = GetInventorySizeForWardrobe(sourceInventory);
            int destinationTabSize = GetInventorySizeForWardrobe(destinationInventory);
            using (global::Assets.Core.Extensions.PooledList<global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack> overflow = global::Assets.Core.Extensions.PooledList<global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack>.Get())
            {
                destinationInventory.Cells.ForEach(cell => cell.Clear());
                for (int i = 0; i < sourceInventory.Cells.Count; i++)
                {
                    global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell = sourceInventory.Cells[i];
                    if (cell.IsEmpty())
                    {
                        continue;
                    }

                    int tabIndex = i / sourceTabSize;
                    int cellInTab = i % sourceTabSize;
                    if (tabIndex < WardrobeTabCount && cellInTab < destinationTabSize)
                    {
                        destination.Add(cell.Stack, 0, cellInTab + tabIndex * destinationTabSize);
                    }
                    else
                    {
                        overflow.Add(cell.Stack);
                    }
                }

                foreach (global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack stack in overflow.List)
                {
                    destination.Add(stack);
                }
            }
        }
    }
}

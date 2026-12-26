// PORTED_CLASS: Client.Models.Builder.Building.UpgradeResolvers.InventoriesReplacer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Client.Models.References;

namespace Client.Models.Builder.Building.UpgradeResolvers
{
    public class InventoriesReplacer
    {
        // PORTED_RVA: 0x4d7c2f8
        public InventoriesReplacer()
        {
        }

        // PORTED_RVA: 0x4d7c300
        public void Run(IInventories inventories, IEntity owner, string inventoryId, Client.Models.References.References references)
        {
            if (string.IsNullOrEmpty(inventoryId))
            {
                return;
            }
            if (references != null && references.Inventories != null)
            {
                if (!references.Inventories.ContainsKey(inventoryId))
                {
                    return;
                }
                List<IInventoryCell> oldCells = inventories.Cells.ToList();
                inventories.RemoveInventories();
                AddInventory(owner, inventories, inventoryId, references);
                List<IInventoryCell> newCells = inventories.Cells.ToList();
                if (oldCells != null && newCells != null)
                {
                    if (oldCells.Count <= newCells.Count)
                    {
                        for (int i = 0; i < newCells.Count && i < oldCells.Count; i++)
                        {
                            if (!oldCells[i].IsEmpty())
                            {
                                newCells[i].Exchange(oldCells[i].Stack);
                            }
                        }
                    }
                    else
                    {
                        List<IInventoryStack> stacks = oldCells.Where(cell => !cell.IsEmpty()).Select(cell => cell.Stack).ToList();
                        for (int i = 0; i < newCells.Count && i < stacks.Count; i++)
                        {
                            newCells[i].Exchange(stacks[i]);
                        }
                    }
                }
            }
        }

        // PORTED_RVA: 0x4d7fcc8
        private void AddInventory(IEntity owner, IInventories inventories, string inventoryId, Client.Models.References.References references)
        {
            InventoryDescription description = references.Inventories[inventoryId];
            inventories.AddInventory(new Inventory(owner, inventoryId, 0, description, inventories.Owned, new Dictionary<string, object>()));
        }
    }
}

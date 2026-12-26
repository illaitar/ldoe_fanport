// PORTED_CLASS: Assets.Core.Ecs.System.TimeStackSystem
using System;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.TsNow;

namespace Assets.Core.Ecs.System
{
    public class TimeStackSystem : RateSystem<IInventories>
    {
        private readonly ITsNow _ts;
        private const int DurabilityResolution = 100;

        // PORTED_RVA: 0x5b677d4
        public TimeStackSystem(ITsNow ts)
            : base("time_stack", 1f)
        {
            _ts = ts;
        }

        // PORTED_RVA: 0x5b67858
        protected override void Update(IInventories inventories, double deltaTime)
        {
            double now = _ts.Now;
            for (int i = 0; i < inventories.InventoryParts.Count; i++)
            {
                IInventory inventory = inventories.InventoryParts[i];
                for (int j = 0; j < inventory.Cells.Count; j++)
                {
                    IInventoryCell inventoryCell = inventory.Cells[j];
                    if (inventoryCell.IsEmpty())
                    {
                        continue;
                    }
                    if (inventoryCell.Stack is WeaponTimeInventoryStack weaponTimeInventoryStack)
                    {
                        double num = Math.Clamp((now - weaponTimeInventoryStack.StartTime) / (weaponTimeInventoryStack.EndTime - weaponTimeInventoryStack.StartTime) * 100.0, 0.0, 100.0);
                        int num2 = 100 - (int)num;
                        if (weaponTimeInventoryStack.Durability != num2)
                        {
                            weaponTimeInventoryStack.SetDurability(num2);
                        }
                        if (num2 <= 0 && (!(inventoryCell is TagInventoryCell tagInventoryCell) || !(tagInventoryCell.Tag == "weapon")))
                        {
                            inventories.RemoveStack(i, j);
                        }
                    }
                }
            }
        }

        // PORTED_RVA: 0x5b67e78
        public void UpdateImmediate()
        {
            for (int i = 0; i < _items.Count; i++)
            {
                IInventories inventories = _items[i];
                if (!_removedHash.Contains(inventories))
                {
                    Update(inventories, 0.0);
                }
            }
        }
    }
}

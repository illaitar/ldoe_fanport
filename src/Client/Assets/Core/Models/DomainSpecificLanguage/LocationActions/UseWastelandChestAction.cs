// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.UseWastelandChestAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public abstract class UseWastelandChestAction : LocationActionBase<UseSyncNakedChestActionDescription>
    {
        protected readonly IInventories _itemsStorage;
        protected readonly IInventories _characterInventory;
        protected readonly Inventories _characterEquip;
        protected readonly IInventories _equipItemsStorage;

        // PORTED_RVA: 0x45cbe2c
        protected UseWastelandChestAction(UseSyncNakedChestActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _itemsStorage = context.Player.PlayerInventories.Get(Description.PlayerInventoryId);
            _equipItemsStorage = context.Player.PlayerInventories.Get(Description.PlayerEquipId);
            _characterInventory = owner.GetProperty<Inventories>("inventories");
            _characterEquip = owner.GetProperty<Inventories>("equip");
        }

        // PORTED_RVA: 0x45cc070
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x45cc074
        protected void SwapInventoriesItems(IInventories inventoriesFrom, IInventories inventoriesTo)
        {
            Dictionary<IInventoryCell, int> cellsFrom = new Dictionary<IInventoryCell, int>();
            foreach (IInventory inventory in inventoriesFrom.InventoryParts)
            {
                int index = 0;
                foreach (IInventoryCell cell in inventory.Cells)
                {
                    if (!cell.IsEmpty())
                    {
                        cellsFrom.Add(cell, index);
                    }
                    index++;
                }
            }

            Dictionary<IInventoryCell, int> cellsTo = new Dictionary<IInventoryCell, int>();
            foreach (IInventory inventory in inventoriesTo.InventoryParts)
            {
                int index = 0;
                foreach (IInventoryCell cell in inventory.Cells)
                {
                    cellsTo.Add(cell, index);
                    index++;
                }
            }

            foreach (KeyValuePair<IInventoryCell, int> cellFrom in cellsFrom)
            {
                foreach (KeyValuePair<IInventoryCell, int> cellTo in cellsTo)
                {
                    if (inventoriesFrom.CheckDragItemTo(cellFrom.Key, cellTo.Key))
                    {
                        inventoriesFrom.DragItemTo(cellFrom.Key.InventoryIndex, cellFrom.Value, inventoriesTo, cellTo.Key.InventoryIndex, cellTo.Value);
                    }
                }
            }
        }

        // PORTED_RVA: 0x45ccb34
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x45ccb38
        protected override void Disposed()
        {
        }
    }
}

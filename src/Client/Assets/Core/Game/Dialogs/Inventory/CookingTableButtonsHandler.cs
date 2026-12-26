// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.CookingTableButtonsHandler
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class CookingTableButtonsHandler : InventoryButtonsHandler
    {
        private readonly IWorkbench _workbench;

        // PORTED_RVA: 0x50337dc
        public CookingTableButtonsHandler(GameManager manager, IMainSceneController sceneController, InventoryUiController inventoryUiController, IWorkbench workbench)
            : base(manager, sceneController, inventoryUiController)
        {
            _workbench = workbench;
        }

        // PORTED_RVA: 0x5033878
        protected override void OnDrop(Selection<IInventoryCell> self, IInventoryCell oldCell, IInventoryCell newCell)
        {
            Exchange(_inventoryViewModel.CurrentDragBegin.Item, newCell);
        }

        // PORTED_RVA: 0x50338d4
        private void Exchange(IInventoryCell cellFrom, IInventoryCell cellTo)
        {
            if (cellFrom == null || cellFrom.IsEmpty())
            {
                return;
            }
            InventoryCellController slotFrom = _inventoryViewModel.Slots[cellFrom];
            InventoryCellController slotTo = _inventoryViewModel.Slots[cellTo];
            if (CheckWorkInLeftInventory(slotTo, slotFrom))
            {
                if (slotFrom.Inventories.CheckDragItemTo(slotFrom.InventoryIndex, slotFrom.InventoryCell, slotTo.Inventories, slotTo.InventoryIndex, slotTo.InventoryCell))
                {
                    DropItem(slotFrom, slotTo, cellTo);
                }
                return;
            }
            if (!CheckIsCrossInventoryDrag(slotTo, slotFrom))
            {
                return;
            }
            if (slotTo.Inventories == _workbench.InputInventories)
            {
                if (CheckDragToWorkbench(cellTo, cellFrom))
                {
                    DropSingleItemToKitchenCell(slotFrom, slotTo, cellTo);
                }
                return;
            }
            if (CheckRightToLeftWithNoSwap(cellTo, slotTo, cellFrom))
            {
                DropItem(slotFrom, slotTo, cellTo);
            }
        }

        // PORTED_RVA: 0x5034980
        private static bool CheckRightToLeftWithNoSwap(IInventoryCell cellTo, InventoryCellController slotTo, IInventoryCell cellFrom)
        {
            if (cellTo.IsEmpty())
            {
                return true;
            }
            return slotTo.Inventories.CheckMerge(cellTo.Stack, cellFrom.Stack);
        }

        // PORTED_RVA: 0x5034160
        private void DropSingleItemToKitchenCell(InventoryCellController slotFrom, InventoryCellController slotTo, IInventoryCell cellTo)
        {
            IInventories inventoriesFrom = slotFrom.Inventories;
            IInventories inventoriesTo = slotTo.Inventories;
            IInventoryCell inventoryCellFrom = inventoriesFrom.InventoryParts[slotFrom.InventoryIndex].Cells[slotFrom.InventoryCell];
            IInventoryCell inventoryCellTo = inventoriesTo.InventoryParts[slotTo.InventoryIndex].Cells[slotTo.InventoryCell];
            string stackId = inventoryCellFrom.Stack.Id;
            IInventoryStack clone = inventoryCellFrom.Stack.Clone();
            int amount = inventoryCellFrom.Stack.GetAmount();
            if (amount == 1)
            {
                inventoryCellFrom.Clear();
            }
            else
            {
                inventoryCellFrom.Stack.ChangeAmount(-1);
            }
            clone.ChangeAmount(1 - amount);
            cellTo.Add(clone);
            CallItemDropped(inventoriesFrom, inventoriesTo, inventoryCellFrom, inventoryCellTo, stackId, 1);
            _inventoryViewModel.CurrentSelected.Item = cellTo;
            UpdateLootButtons();
        }

        // PORTED_RVA: 0x5033e24
        private bool CheckDragToWorkbench(IInventoryCell cellTo, IInventoryCell cellFrom)
        {
            return !_workbench.Working
                && _workbench.OutputInventories.IsEmpty()
                && cellTo.IsEmpty()
                && !cellFrom.Stack.GetDescription().Tags.Contains("uncookable");
        }

        // PORTED_RVA: 0x5033ddc
        private bool CheckIsCrossInventoryDrag(InventoryCellController slotTo, InventoryCellController slotFrom)
        {
            return slotTo.Inventories != slotFrom.Inventories;
        }

        // PORTED_RVA: 0x5033cd8
        private bool CheckWorkInLeftInventory(InventoryCellController slotTo, InventoryCellController slotFrom)
        {
            return slotTo.Inventories == slotFrom.Inventories && slotTo.Inventories != _workbench.InputInventories;
        }

        // PORTED_RVA: 0x5034b9c
        protected override void UpdateSplitButton(IInventoryCell inventoryCell)
        {
            bool active = false;
            if (inventoryCell != null)
            {
                InventoryCellController cellController = _inventoryViewModel.Slots[inventoryCell];
                if (cellController.Inventories.CheckSplit(cellController.InventoryIndex, cellController.InventoryCell))
                {
                    active = cellController.Inventories != _workbench.InputInventories;
                }
            }
            _splitButton.ChangeInteractable(active);
        }

        // PORTED_RVA: 0x5034db8
        protected override bool CheckUseButtonActive(IInventoryCell itemCell)
        {
            if (itemCell == null)
            {
                return false;
            }
            if (_inventoryViewModel.Slots[itemCell].Inventories == _workbench.InputInventories)
            {
                return false;
            }
            return base.CheckUseButtonActive(itemCell);
        }

        // PORTED_RVA: 0x5034f2c
        protected override void CallPutAll()
        {
        }

        // PORTED_RVA: 0x5034f30
        protected override void CallTakeAll()
        {
        }

        // PORTED_RVA: 0x5034f34
        protected override void OnDoubleClick(Selection<IInventoryCell> self, IInventoryCell oldItem, IInventoryCell newItem)
        {
            if (newItem == null || newItem.IsEmpty() || CheckIgnore(newItem))
            {
                return;
            }
            InventoryCellController slot = _inventoryViewModel.Slots[newItem];
            if (slot.Inventories == _character.Inventories)
            {
                foreach (IInventoryCell cell in _workbench.InputInventories.InventoryParts[0].Cells)
                {
                    if (cell.IsEmpty())
                    {
                        Exchange(newItem, cell);
                        return;
                    }
                }
                return;
            }
            if (_character.Inventories.CheckAddStack(newItem.Stack) && slot.Inventories.CheckRemoveStack(slot.InventoryIndex, slot.InventoryCell))
            {
                if (_character.Inventories.Add(newItem.Stack).Result)
                {
                    slot.Inventories.RemoveStack(slot.InventoryIndex, slot.InventoryCell);
                }
            }
            UpdateLootButtons();
        }
    }
}

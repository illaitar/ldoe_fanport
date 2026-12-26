// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.FilterButtonsHandler
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.Inventory.View;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryCell.View;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class FilterButtonsHandler : InventoryButtonsHandler
    {
        private readonly IInventories _targetInventories;

        // PORTED_RVA: 0x503dfc8
        public FilterButtonsHandler(GameManager manager, IMainSceneController sceneController, InventoryUiController inventoryUiController, IInventories targetInventories)
            : base(manager, sceneController, inventoryUiController)
        {
            _targetInventories = targetInventories;
        }

        // PORTED_RVA: 0x503e064
        protected override void OnDrop(Selection<IInventoryCell> self, IInventoryCell oldCell, IInventoryCell newCell)
        {
            IInventoryCell dragCell = _inventoryViewModel.CurrentDragBegin.Item;
            if (dragCell == null || dragCell.IsEmpty())
            {
                return;
            }

            InventoryCellController slotFrom = _inventoryViewModel.Slots[dragCell];
            InventoryCellController slotTo = _inventoryViewModel.Slots[newCell];
            int maxTo = GetMaxAmount(newCell, slotTo);
            int maxFrom = GetMaxAmount(dragCell, slotFrom);

            if (!newCell.IsEmpty())
            {
                if (maxTo == 0 && maxFrom == 0)
                {
                    base.OnDrop(self, oldCell, newCell);
                    return;
                }

                if (maxTo != 0 && maxFrom != 0)
                {
                    if (!slotFrom.Inventories.CheckDragItemTo(slotFrom.InventoryIndex, slotFrom.InventoryCell, slotTo.Inventories, slotTo.InventoryIndex, slotTo.InventoryCell))
                    {
                        return;
                    }

                    IInventoryStack stackTo = newCell.Stack;
                    IInventoryStack stackFrom = dragCell.Stack;
                    newCell.Clear();
                    dragCell.Clear();
                    newCell.Add(stackFrom);
                    dragCell.Add(stackTo);
                    return;
                }

                if (maxTo == 0)
                {
                    if (maxFrom < newCell.Stack.GetAmount())
                    {
                        if (!slotTo.Inventories.CheckMerge(newCell.Stack, dragCell.Stack))
                        {
                            return;
                        }

                        if (slotTo.Inventories.GetStackMaxAmountInCell(newCell.Stack) <= newCell.Stack.GetAmount() + dragCell.Stack.GetAmount()
                            || slotTo.Inventories.FindEmptyCell(dragCell.Stack) != null)
                        {
                            base.OnDrop(self, oldCell, newCell);
                        }

                        return;
                    }

                    base.OnDrop(self, oldCell, newCell);
                    return;
                }

                if (maxTo < dragCell.Stack.GetAmount())
                {
                    if (slotFrom.Inventories.FindEmptyCell(newCell.Stack) == null)
                    {
                        return;
                    }

                    IInventoryStack stackTo = newCell.Stack;
                    newCell.Clear();
                    slotFrom.Inventories.Add(stackTo);
                    DropFilterItemToCell(slotFrom, slotTo, newCell);
                    return;
                }

                base.OnDrop(self, oldCell, newCell);
                return;
            }

            if (maxTo != 0)
            {
                DropFilterItemToCell(slotFrom, slotTo, newCell);
            }
            else
            {
                base.OnDrop(self, oldCell, newCell);
            }
        }

        // PORTED_RVA: 0x503ea34
        private void DropFilterItemToCell(InventoryCellController slotFrom, InventoryCellController slotTo, IInventoryCell cellTo)
        {
            if (!slotFrom.Inventories.CheckDragItemTo(slotFrom.InventoryIndex, slotFrom.InventoryCell, slotTo.Inventories, slotTo.InventoryIndex, slotTo.InventoryCell))
            {
                return;
            }

            IInventories inventoriesFrom = slotFrom.Inventories;
            IInventories inventoriesTo = slotTo.Inventories;
            IInventoryCell cellFrom = inventoriesFrom.InventoryParts[slotFrom.InventoryIndex].Cells[slotFrom.InventoryCell];
            IInventoryCell cellToTarget = inventoriesTo.InventoryParts[slotTo.InventoryIndex].Cells[slotTo.InventoryCell];
            string stackId = cellFrom.Stack.Id;
            IInventoryStack clonedStack = cellFrom.Stack.Clone();
            int maxAmount = GetMaxAmount(cellTo, slotTo);
            int remaining = maxAmount - cellFrom.Stack.GetAmount();
            if (remaining == 0)
            {
                cellFrom.Clear();
            }
            else
            {
                cellFrom.Stack.ChangeAmount(-maxAmount);
            }

            clonedStack.ChangeAmount(remaining);
            cellTo.Add(clonedStack);
            CallItemDropped(inventoriesFrom, inventoriesTo, cellFrom, cellToTarget, stackId, maxAmount);
            _inventoryViewModel.CurrentSelected.Item = cellTo;
            if (_lootInventories != null)
            {
                UpdateLootButtons();
            }
        }

        // PORTED_RVA: 0x503f378
        protected override void UpdateSplitButton(IInventoryCell inventoryCell)
        {
            bool active = false;
            if (inventoryCell != null)
            {
                InventoryCellController slot = _inventoryViewModel.Slots[inventoryCell];
                active = slot.Inventories.CheckSplit(slot.InventoryIndex, slot.InventoryCell) && slot.Inventories != _targetInventories;
            }

            _splitButton.ChangeInteractable(active);
        }

        // PORTED_RVA: 0x503f51c
        protected override bool CheckUseButtonActive(IInventoryCell itemCell)
        {
            if (itemCell == null || _inventoryViewModel.Slots[itemCell].Inventories == _targetInventories)
            {
                return false;
            }

            return base.CheckUseButtonActive(itemCell);
        }

        // PORTED_RVA: 0x503e744
        private int GetMaxAmount(IInventoryCell cell, InventoryCellController cellController)
        {
            IInventory inventory = cellController.Inventories.InventoryParts[cell.InventoryIndex];
            if (!_manager.References.InventoriesView.TryGetValue(inventory.Description.Id, out InventoryView inventoryView))
            {
                return 0;
            }

            if (!inventoryView.Cells.TryGetValue(cell.Description.Id, out InventoryCellView cellView))
            {
                return 0;
            }

            return cellView.MaxAmount;
        }

        // PORTED_RVA: 0x503f60c
        protected override void CallPutAll()
        {
        }

        // PORTED_RVA: 0x503f610
        protected override void CallTakeAll()
        {
        }
    }
}

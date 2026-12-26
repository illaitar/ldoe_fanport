// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.RepairDialogButtonsHandler
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class RepairDialogButtonsHandler : global::Assets.Core.Game.Dialogs.Inventory.InventoryButtonsHandler
    {
        private readonly global::Assets.Core.Models.Builder.Workbench.RepairWorkbench _workbench;

        // PORTED_RVA: 0x506e0d4
        public RepairDialogButtonsHandler(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.IMainSceneController sceneController, global::Assets.Core.Game.Battle.Gui.InventoryUI.InventoryUiController inventoryUiController, global::Assets.Core.Models.Builder.Workbench.RepairWorkbench workbench)
            : base(manager, sceneController, inventoryUiController, default, false, "")
        {
            _workbench = workbench;
        }

        // PORTED_RVA: 0x506e170
        protected override void OnDrop(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell> self, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell oldCell, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell newCell)
        {
            var dragCell = _inventoryViewModel.CurrentDragBegin.Item;
            if (dragCell == null || dragCell.IsEmpty())
            {
                return;
            }
            var slotFrom = _inventoryViewModel.Slots[dragCell];
            var slotTo = _inventoryViewModel.Slots[newCell];
            if (slotFrom.Inventories == _workbench.InputInventories && slotTo.Inventories == _workbench.OutputInventories)
            {
                return;
            }
            if (CheckWorkInUserInventory(slotTo, slotFrom) || CheckMoveRepairingPartsToUserInventory(slotTo, slotFrom) || CheckMoveItemForRepairingToWorkbench(slotTo, slotFrom))
            {
                if (slotFrom.Inventories.CheckDragItemTo(slotFrom.InventoryIndex, slotFrom.InventoryCell, slotTo.Inventories, slotTo.InventoryIndex, slotTo.InventoryCell))
                {
                    DropItem(slotFrom, slotTo, newCell);
                }
                return;
            }
            if (CheckMoveRepairingPartsToWorkbench(slotTo, slotFrom))
            {
                DropRepairingPartsToWorkbench(slotFrom, slotTo, newCell);
                return;
            }
            if (CheckMoveRepairingItemToUserInventory(slotTo, slotFrom))
            {
                if (slotFrom.Inventories.CheckDragItemTo(slotFrom.InventoryIndex, slotFrom.InventoryCell, slotTo.Inventories, slotTo.InventoryIndex, slotTo.InventoryCell))
                {
                    DropItem(slotFrom, slotTo, newCell);
                    MovePartsToPlayerInventory();
                }
            }
        }

        // PORTED_RVA: 0x506e63c
        private bool CheckWorkInUserInventory(global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController slotTo, global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController slotFrom)
        {
            return slotTo.Inventories == slotFrom.Inventories && slotTo.Inventories == _manager.Player.Character.Inventories;
        }

        // PORTED_RVA: 0x506e6d8
        private bool CheckMoveRepairingPartsToUserInventory(global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController slotTo, global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController slotFrom)
        {
            if (_workbench.Working)
            {
                return false;
            }
            if (slotFrom.Inventories != _workbench.OutputInventories)
            {
                return false;
            }
            if (global::System.Linq.Enumerable.Contains(_workbench.AllInventories, slotTo.Inventories))
            {
                return false;
            }
            if (slotTo.CellModel.IsEmpty())
            {
                return true;
            }
            return slotTo.CellModel.Stack.Id == slotFrom.CellModel.Stack.Id;
        }

        // PORTED_RVA: 0x506f868
        private bool CheckMoveRepairingItemToUserInventory(global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController slotTo, global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController slotFrom)
        {
            if (!slotTo.CellModel.IsEmpty() && !_workbench.CheckCanItemBeRepaired(slotTo.CellModel.Stack.Id))
            {
                return false;
            }
            if (_workbench.Working)
            {
                return false;
            }
            if (slotFrom.Inventories != _workbench.InputInventories)
            {
                return false;
            }
            return GetCountNecessaryFreeCells(GetAllStacks(true)) <= _manager.Player.Character.Inventories.FreeCellsCount();
        }

        // PORTED_RVA: 0x506ffc8
        private bool CanPlaceStackToPlayerInventory(bool includeOutputInventories = true)
        {
            return GetCountNecessaryFreeCells(GetAllStacks(includeOutputInventories)) <= _manager.Player.Character.Inventories.FreeCellsCount();
        }

        // PORTED_RVA: 0x50700b8
        private global::System.Collections.Generic.IEnumerable<global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack> GetAllStacks(bool includeOutputInventories)
        {
            foreach (var cell in _workbench.OutputInventories.Cells)
            {
                if (!cell.IsEmpty())
                {
                    yield return cell.Stack;
                }
            }
            if (!includeOutputInventories)
            {
                yield break;
            }
            foreach (var cell in _workbench.InputInventories.Cells)
            {
                if (!cell.IsEmpty())
                {
                    yield return cell.Stack;
                }
            }
        }

        // PORTED_RVA: 0x507014c
        private int GetCountNecessaryFreeCells(global::System.Collections.Generic.IEnumerable<global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack> stacks)
        {
            var playerInventories = _manager.Player.Character.Inventories;
            var count = 0;
            foreach (var stack in stacks)
            {
                count += global::Assets.Core.Models.InventoryModels.InventoriesHelper.GetCountNecessaryFreeCellsForStack(_manager.Player, playerInventories, stack.Id, stack.GetAmount());
            }
            return count;
        }

        // PORTED_RVA: 0x506ea1c
        private bool CheckMoveItemForRepairingToWorkbench(global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController slotTo, global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController slotFrom)
        {
            var canRepair = _workbench.CheckCanItemBeRepaired(slotFrom.CellModel.Stack.Id);
            return canRepair && !_workbench.Working && _workbench.OutputInventories.IsEmpty() && slotTo.Inventories == _workbench.InputInventories && !global::System.Linq.Enumerable.Contains(_workbench.AllInventories, slotFrom.Inventories);
        }

        // PORTED_RVA: 0x506eca4
        private bool CheckMoveRepairingPartsToWorkbench(global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController slotTo, global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController slotFrom)
        {
            if (_workbench.RepairRecipe == null || _workbench.Working)
            {
                return false;
            }
            if (slotTo.Inventories != _workbench.OutputInventories)
            {
                return false;
            }
            return _workbench.RepairRecipe.SpareParts[slotTo.InventoryCell].Item1 == slotFrom.CellModel.Stack.Id;
        }

        // PORTED_RVA: 0x506ee98
        private void DropRepairingPartsToWorkbench(global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController slotFrom, global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController slotTo, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cellTo)
        {
            var inventoriesFrom = slotFrom.Inventories;
            var inventoriesTo = slotTo.Inventories;
            var cellFrom = inventoriesFrom.InventoryParts[slotFrom.InventoryIndex].Cells[slotFrom.InventoryCell];
            var stackId = cellFrom.Stack.Id;
            var cloneStack = cellFrom.Stack.Clone();
            var min = global::System.Math.Min(cellFrom.Stack.GetAmount(), CalcMaxItemsForRepairingCount(cloneStack, slotTo));
            if (min == 0)
            {
                return;
            }
            var diff = min - cellFrom.Stack.GetAmount();
            if (diff == 0)
            {
                cellFrom.Clear();
            }
            else
            {
                cellFrom.Stack.ChangeAmount(-min);
            }
            cloneStack.ChangeAmount(diff);
            if (cellTo.IsEmpty())
            {
                cellTo.Add(cloneStack);
            }
            else
            {
                cellTo.Stack.ChangeAmount(cloneStack.GetAmount());
            }
            CallItemDropped(inventoriesFrom, inventoriesTo, cellFrom, cellTo, stackId, min);
            _inventoryViewModel.CurrentSelected.Item = cellTo;
            UpdateLootButtons();
        }

        // PORTED_RVA: 0x506fa9c
        private void MovePartsToPlayerInventory()
        {
            foreach (var cell in _workbench.OutputInventories.Cells)
            {
                if (!cell.IsEmpty())
                {
                    _manager.Player.Character.Inventories.Add(cell.Stack);
                    cell.Clear();
                }
            }
        }

        // PORTED_RVA: 0x5070594
        private int CalcMaxItemsForRepairingCount(global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack stack, global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController slotTo)
        {
            if (_workbench.RepairRecipe == null)
            {
                return 0;
            }
            var maxAmountInCell = _workbench.InputInventories.GetStackMaxAmountInCell(stack);
            var currentAmount = slotTo.CellModel.IsEmpty() ? 0 : slotTo.CellModel.Stack.GetAmount();
            return global::System.Math.Min(_workbench.CalcItemsCountForFullRepairing(stack), maxAmountInCell - currentAmount);
        }

        // PORTED_RVA: 0x507085c
        protected override void UpdateSplitButton(global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell inventoryCell)
        {
            var interactable = false;
            if (inventoryCell != null)
            {
                var cellController = _inventoryViewModel.Slots[inventoryCell];
                if (!global::System.Linq.Enumerable.Contains(_workbench.AllInventories, cellController.Inventories))
                {
                    interactable = cellController.Inventories.CheckSplit(cellController.InventoryIndex, cellController.InventoryCell);
                }
            }
            _splitButton.ChangeInteractable(interactable);
        }

        // PORTED_RVA: 0x5070a44
        protected override bool CheckUseButtonActive(global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell itemCell)
        {
            if (itemCell == null)
            {
                return false;
            }
            var cellController = _inventoryViewModel.Slots[itemCell];
            if (global::System.Linq.Enumerable.Contains(_workbench.AllInventories, cellController.Inventories))
            {
                return false;
            }
            return base.CheckUseButtonActive(itemCell);
        }

        // PORTED_RVA: 0x5070b84
        protected override bool CheckRemoveCell(global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell itemCell)
        {
            if (itemCell == null)
            {
                return false;
            }
            var cellController = _inventoryViewModel.Slots[itemCell];
            if (_workbench.Working)
            {
                return false;
            }
            if (cellController.Inventories == _workbench.InputInventories && !CanPlaceStackToPlayerInventory(false))
            {
                return false;
            }
            return base.CheckRemoveCell(itemCell);
        }

        // PORTED_RVA: 0x5070cac
        protected override void OnDeleteDialogClose(bool result)
        {
            if (_currentSelectedCell == _workbench.InputInventories.InventoryParts[0].Cells[0])
            {
                MovePartsToPlayerInventory();
            }
            base.OnDeleteDialogClose(result);
        }

        // PORTED_RVA: 0x5070e54
        protected override void OnDragBegin(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell> self, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell oldItem, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell newItem)
        {
            base.OnDragBegin(self, oldItem, newItem);
            if (_workbench.OutputInventories.InventoryParts[0].Cells.Contains(_currentSelectedCell) || _workbench.InputInventories.InventoryParts[0].Cells.Contains(_currentSelectedCell))
            {
                _inventoryViewModel.CurrentSelected.Item = null;
            }
        }
    }
}

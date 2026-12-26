// PORTED_CLASS: Assets.Core.Game.Features.AnimalFarm.AnimalFarmButtonsHandler`1
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Game.Features.AnimalFarm
{
    public class AnimalFarmButtonsHandler<TWorkbench> : InventoryButtonsHandler where TWorkbench : AnimalFarmWorkbench
    {
        private readonly TWorkbench _workbench;
        private readonly Action<IInventoryCell> _onInputCellUpdated;

        // PORTED_RVA: 0x86b6464
        public AnimalFarmButtonsHandler(
            GameManager manager,
            IMainSceneController sceneController,
            InventoryUiController inventoryUiController,
            TWorkbench workbench,
            Action<IInventoryCell> onInputCellUpdated = null,
            InventoryButtonsHandlerLootInventoriesParams lootInventoriesParams = default)
            : base(manager, sceneController, inventoryUiController, lootInventoriesParams, true, string.Empty, null)
        {
            _workbench = workbench;
            _onInputCellUpdated = onInputCellUpdated;
        }

        // PORTED_RVA: 0x86b652c
        protected override bool OnDoubleClickTryPlaceItem(IInventories targetInventories, IInventoryCell targetCell)
        {
            if (IsInputInventories(targetInventories))
            {
                return true;
            }

            return targetInventories.Add(targetCell.Stack).Result;
        }

        // PORTED_RVA: 0x86b657c
        protected override void OnDoubleClickPlaceItem(IInventories targetInventories, IInventoryCell targetCell)
        {
            if (IsInputInventories(targetInventories))
            {
                IInventoryCell inputCell = MoveMaxAmountStacks(targetInventories, targetCell);
                if (inputCell != null)
                {
                    _onInputCellUpdated?.Invoke(inputCell);
                }
                return;
            }

            InventoryCellController controller = _inventoryViewModel.Slots[targetCell];
            controller.Inventories.RemoveStack(controller.InventoryIndex, controller.InventoryCell);
        }

        // PORTED_RVA: 0x86b6620
        protected override void DropItem(InventoryCellController slotFrom, InventoryCellController slotTo, IInventoryCell cellTo)
        {
            IInventories fromInventories = slotFrom.Inventories;
            IInventories toInventories = slotTo.Inventories;

            if (!IsInputInventories(toInventories))
            {
                base.DropItem(slotFrom, slotTo, cellTo);
                return;
            }

            IInventoryCell cellFrom = fromInventories.InventoryParts[slotFrom.InventoryIndex].Cells[slotFrom.InventoryCell];
            IInventoryCell targetCell = toInventories.InventoryParts[slotTo.InventoryIndex].Cells[slotTo.InventoryCell];
            IInventoryCell inputCell = MoveMaxAmountStacks(toInventories, cellFrom);
            IInventoryStack stack = inputCell?.Stack;
            string stackId = stack?.Id ?? string.Empty;
            int amount = stack?.GetAmount() ?? 0;
            CallItemDropped(fromInventories, toInventories, cellFrom, targetCell, stackId, amount);

            if (inputCell != null)
            {
                _onInputCellUpdated?.Invoke(inputCell);
            }

            if (cellTo == null || cellTo.Description.IsSelectAfterDrop)
            {
                _inventoryViewModel.CurrentSelected.Item = cellTo;
            }
        }

        // PORTED_RVA: 0x86b6c10
        private bool IsInputInventories(IInventories targetInventories)
        {
            if (targetInventories == null || targetInventories.InventoryParts.Count == 0)
            {
                return false;
            }

            if (_workbench == null || _workbench.InputInventories == null || _workbench.InputInventories.InventoryParts.Count == 0)
            {
                return false;
            }

            return targetInventories.InventoryParts[0].Description.Id == _workbench.InputInventories.InventoryParts[0].Description.Id;
        }

        // PORTED_RVA: 0x86b6f50
        private IInventoryCell MoveMaxAmountStacks(IInventories targetInventories, IInventoryCell fromCell)
        {
            if (fromCell == null || fromCell.IsEmpty())
            {
                return GetInputCell(targetInventories);
            }

            IInventoryStack stack = fromCell.Stack;
            int amount = stack.GetAmount();
            int maxAdd = _workbench.GetMaxAmountToAdd(stack, amount);
            int moveAmount = Math.Clamp(maxAdd, 0, amount);
            if (moveAmount < 1)
            {
                return GetInputCell(targetInventories);
            }

            IInventoryStack cloned = stack.Clone();
            cloned.SetAmount(moveAmount);
            int remainder = Math.Clamp(amount - moveAmount, 0, stack.GetMaxAmount());
            stack.SetAmount(remainder);
            targetInventories.Add(cloned);
            return GetInputCell(targetInventories);
        }

        // PORTED_RVA: 0x86b7308
        private static IInventoryCell GetInputCell(IInventories targetInventories)
        {
            if (targetInventories?.InventoryParts == null || targetInventories.InventoryParts.Count == 0)
            {
                return null;
            }

            IInventory inventory = targetInventories.InventoryParts[0];
            if (inventory.Cells == null || inventory.Cells.Count == 0)
            {
                return null;
            }

            return inventory.Cells[0];
        }

        // PORTED_RVA: 0x86b75c0
        private void NotifyInputCellUpdated(IInventoryCell inputCell)
        {
            if (inputCell != null)
            {
                _onInputCellUpdated?.Invoke(inputCell);
            }
        }
    }
}

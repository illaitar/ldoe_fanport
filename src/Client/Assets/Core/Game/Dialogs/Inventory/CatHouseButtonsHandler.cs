// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.CatHouseButtonsHandler
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public sealed class CatHouseButtonsHandler : InventoryButtonsHandler
    {
        private readonly ICatHouseWorkbench _catHouseWorkbench;

        // PORTED_RVA: 0x502896c
        public CatHouseButtonsHandler(GameManager manager, IMainSceneController sceneController, InventoryUiController inventoryUiController, ICatHouseWorkbench catHouseWorkbench, InventoryButtonsHandlerLootInventoriesParams lootInventoriesParams = default)
            : base(manager, sceneController, inventoryUiController, lootInventoriesParams, true, string.Empty, null)
        {
            _catHouseWorkbench = catHouseWorkbench;
        }

        // PORTED_RVA: 0x5028a18
        protected override bool OnDoubleClickTryPlaceItem(IInventories targetInventories, IInventoryCell targetCell)
        {
            if (IsInputInventories(targetInventories))
            {
                return true;
            }

            return targetInventories.Add(targetCell.Stack).Result;
        }

        // PORTED_RVA: 0x5028c4c
        protected override void OnDoubleClickPlaceItem(IInventories targetInventories, IInventoryCell targetCell)
        {
            if (IsInputInventories(targetInventories))
            {
                MoveMaxAmountStacks(targetInventories, targetCell);
                return;
            }

            InventoryCellController slot = _inventoryViewModel.Slots[targetCell];
            slot.Inventories.RemoveStack(slot.InventoryIndex, slot.InventoryCell);
        }

        // PORTED_RVA: 0x50290f8
        protected override void DropItem(InventoryCellController slotFrom, InventoryCellController slotTo, IInventoryCell cellTo)
        {
            IInventories fromInventories = slotFrom.Inventories;
            IInventories toInventories = slotTo.Inventories;
            if (!IsInputInventories(toInventories))
            {
                base.DropItem(slotFrom, slotTo, cellTo);
                UpdateLootButtons();
                UpdateAdditionalButtons();
                return;
            }

            IInventoryCell fromCell = fromInventories.InventoryParts[slotFrom.InventoryIndex].Cells[slotFrom.InventoryCell];
            IInventoryCell toCell = toInventories.InventoryParts[slotTo.InventoryIndex].Cells[slotTo.InventoryCell];
            IInventoryStack movedStack = MoveMaxAmountStacks(toInventories, fromCell);
            CallItemDropped(fromInventories, toInventories, fromCell, toCell, movedStack.Id, movedStack.GetAmount());
            if (cellTo == null || cellTo.Description.IsSelectAfterDrop)
            {
                _inventoryViewModel.CurrentSelected.Item = cellTo;
            }
        }

        // PORTED_RVA: 0x5028a64
        private static bool IsInputInventories(IInventories targetInventories)
        {
            if (targetInventories.InventoryParts.Count == 0)
            {
                return false;
            }

            return targetInventories.InventoryParts[0].Description.Id == "workbench_fish_input";
        }

        // PORTED_RVA: 0x5028ca0
        private IInventoryStack MoveMaxAmountStacks(IInventories targetInventories, IInventoryCell targetCell)
        {
            IInventoryStack stack = targetCell.Stack;
            int amount = stack.GetAmount();
            int maxAdd = _catHouseWorkbench.GetMaxAmountToAdd(stack.Id, amount);
            IInventoryStack movedStack = stack.Clone();
            movedStack.SetAmount(maxAdd);
            int remaining = Math.Clamp(amount - maxAdd, 0, stack.DefaultMaxAmount());
            stack.SetAmount(remaining);
            targetInventories.Add(movedStack);
            return movedStack;
        }
    }
}

// PORTED_CLASS: Assets.Core.Game.Features.StPatrickCauldron.StPatrickCauldronButtonsHandler
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Game.Features.StPatrickCauldron
{
    public sealed class StPatrickCauldronButtonsHandler : InventoryButtonsHandler
    {
        private const string InputInventoryId = "workbench_cauldron_input";
        private readonly StPatrickCauldronWorkbench _workbench;

        // PORTED_RVA: 0x4860778
        public StPatrickCauldronButtonsHandler(
            GameManager manager,
            IMainSceneController sceneController,
            InventoryUiController inventoryUiController,
            StPatrickCauldronWorkbench workbench,
            InventoryButtonsHandlerLootInventoriesParams lootInventoriesParams = default)
            : base(manager, sceneController, inventoryUiController, lootInventoriesParams, true, string.Empty, null)
        {
            _workbench = workbench;
        }

        // PORTED_RVA: 0x4860824
        protected override bool OnDoubleClickTryPlaceItem(IInventories targetInventories, IInventoryCell targetCell)
        {
            if (IsInputInventories(targetInventories))
            {
                return true;
            }

            return targetInventories.Add(targetCell.Stack).Result;
        }

        // PORTED_RVA: 0x4860a58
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

        // PORTED_RVA: 0x4860e44
        protected override void DropItem(InventoryCellController slotFrom, InventoryCellController slotTo, IInventoryCell cellTo)
        {
            IInventories inventoriesFrom = slotFrom.Inventories;
            IInventories inventoriesTo = slotTo.Inventories;
            if (!IsInputInventories(inventoriesTo))
            {
                base.DropItem(slotFrom, slotTo, cellTo);
                return;
            }

            IInventoryCell cellFrom = inventoriesFrom.InventoryParts[slotFrom.InventoryIndex].Cells[slotFrom.InventoryCell];
            IInventoryCell targetCell = inventoriesTo.InventoryParts[slotTo.InventoryIndex].Cells[slotTo.InventoryCell];
            IInventoryStack movedStack = MoveMaxAmountStacks(inventoriesTo, cellFrom);
            CallItemDropped(inventoriesFrom, inventoriesTo, cellFrom, targetCell, movedStack.Id, movedStack.GetAmount());
            if (cellTo == null || cellTo.Description.IsSelectAfterDrop)
            {
                _inventoryViewModel.CurrentSelected.Item = cellTo;
            }
        }

        // PORTED_RVA: 0x4860870
        private static bool IsInputInventories(IInventories targetInventories)
        {
            return targetInventories.InventoryParts.Count > 0
                && targetInventories.InventoryParts[0].Description.Id == InputInventoryId;
        }

        // PORTED_RVA: 0x4860aac
        private IInventoryStack MoveMaxAmountStacks(IInventories targetInventories, IInventoryCell fromCell)
        {
            IInventoryStack fromStack = fromCell.Stack;
            int stackAmount = fromStack.GetAmount();
            int maxAmount = _workbench.GetMaxAmountToAdd(fromStack.Id, stackAmount);
            int moveAmount = Math.Clamp(maxAmount, 0, stackAmount);

            IInventoryStack clonedStack = fromStack.Clone();
            clonedStack.SetAmount(moveAmount);

            int remainingAmount = Math.Clamp(stackAmount - moveAmount, 0, fromStack.GetMaxAmount());
            fromStack.SetAmount(remainingAmount);

            targetInventories.Add(clonedStack);
            return clonedStack;
        }
    }
}

// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.ConversionButtonsHandler
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class ConversionButtonsHandler : InventoryButtonsHandler
    {
        private readonly IInventories _fuelInventories;
        private readonly IInventories _inputInventories;

        // PORTED_RVA: 0x502f6cc
        public ConversionButtonsHandler(
            GameManager manager,
            IMainSceneController sceneController,
            InventoryUiController inventoryUiController,
            IInventories inputInventories,
            IInventories fuelInventories)
            : base(manager, sceneController, inventoryUiController, default, true)
        {
            _fuelInventories = fuelInventories;
            _inputInventories = inputInventories;
        }

        // PORTED_RVA: 0x502f784
        protected override void OnDoubleClick(Selection<IInventoryCell> self, IInventoryCell oldItem, IInventoryCell newItem)
        {
            if (newItem == null || newItem.IsEmpty() || CheckIgnore(newItem))
            {
                return;
            }

            InventoryCellController slot = _inventoryViewModel.Slots[newItem];
            IInventoryStack stack = newItem.Stack;
            IInventories backpackInventories = _character.Inventories;
            IInventories currentInventories = slot.Inventories;
            IInventories targetInventories;
            if (currentInventories == backpackInventories)
            {
                if (_fuelInventories != null && CheckIsFuel(_fuelInventories, stack) && (_fuelInventories.IsEmpty() || CheckMerge(stack)))
                {
                    targetInventories = _fuelInventories;
                }
                else
                {
                    targetInventories = _inputInventories;
                }
            }
            else
            {
                targetInventories = backpackInventories;
            }

            TryShiftStack(slot, stack, currentInventories, targetInventories);
            UpdateLootButtons();
        }

        // PORTED_RVA: 0x502f9f4
        private static bool CheckIsFuel(IInventories fuelInventories, IInventoryStack stack)
        {
            return fuelInventories.InventoryParts[0].Cells[0] is TagInventoryCell tagCell && stack.GetDescription().Tags.Contains(tagCell.Tag);
        }

        // PORTED_RVA: 0x502fc60
        private bool CheckMerge(IInventoryStack stack)
        {
            IInventoryStack fuelStack = _fuelInventories.InventoryParts[0].Cells[0].Stack;
            return _fuelInventories.CheckMerge(fuelStack, stack) && fuelStack.GetAmount() < _fuelInventories.GetStackMaxAmountInCell(fuelStack);
        }

        // PORTED_RVA: 0x502ffb0
        private static void TryShiftStack(InventoryCellController slot, IInventoryStack stack, IInventories currentInventories, IInventories targetInventories)
        {
            if (!targetInventories.CheckAddStack(stack))
            {
                return;
            }

            if (!currentInventories.CheckRemoveStack(slot.InventoryIndex, slot.InventoryCell))
            {
                return;
            }

            InventoriesAddInfo addInfo = targetInventories.Add(stack);
            if (addInfo.Result)
            {
                currentInventories.RemoveStack(slot.InventoryIndex, slot.InventoryCell);
            }
        }
    }
}

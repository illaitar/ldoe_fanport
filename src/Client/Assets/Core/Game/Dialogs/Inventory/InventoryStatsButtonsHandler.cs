// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.InventoryStatsButtonsHandler
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class InventoryStatsButtonsHandler : global::Assets.Core.Game.Dialogs.Inventory.InventoryButtonsHandler
    {
        // PORTED_RVA: 0x50650a0
        public InventoryStatsButtonsHandler(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.IMainSceneController sceneController, global::Assets.Core.Game.Battle.Gui.InventoryUI.InventoryUiController inventoryUiController, global::Assets.Core.Game.Battle.IUiController uiContainer, global::Assets.Core.Game.Dialogs.Inventory.InventoryButtonsHandlerLootInventoriesParams lootInventoriesParams = default, bool useDoubleClick = false)
            : base(manager, sceneController, inventoryUiController, lootInventoriesParams, useDoubleClick, string.Empty, null)
        {
        }

        // PORTED_RVA: 0x5065140
        protected override void OnDragEnd(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell> self, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell oldItem, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell newItem)
        {
            base.OnDragEnd(self, oldItem, newItem);
            var slot = _inventoryViewModel.Slots[newItem];
            if (slot == null)
            {
                return;
            }
            if (slot.Inventories == _character.Equip)
            {
                return;
            }
            var rotator = _inventoryUiController?.Container?.StatsContainer?.Rotator;
            var canvas = _uiContainer?.MainCanvas;
            if (rotator == null || !canvas)
            {
                return;
            }
            if (global::UnityEngine.RectTransformUtility.RectangleContainsScreenPoint(rotator, global::UnityEngine.Input.mousePosition, canvas.worldCamera))
            {
                OnDoubleClick(null, null, newItem);
            }
        }

        // PORTED_RVA: 0x5065404
        protected override void OnDoubleClick(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell> self, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell oldItem, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell newItem)
        {
            if (newItem == null || !_useDoubleClick || newItem.IsEmpty())
            {
                return;
            }
            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            var slot = _inventoryViewModel.Slots[newItem];
            if (slot.Inventories == _character.Inventories)
            {
                StackEquipBehaviour(newItem.Stack, slot);
                UpdateLootButtons();
                return;
            }
            if (CheaterHatCheck(newItem))
            {
                return;
            }
            if (newItem.Stack.GetDescription().Tags.Contains("backpack"))
            {
                return;
            }
            if (_character.Equip.CheckAddStack(newItem.Stack, false)
                && _character.Equip.CheckRemoveStack(slot.InventoryIndex, slot.InventoryCell)
                && _character.Inventories.Add(newItem.Stack).Result)
            {
                _character.Equip.RemoveStack(slot.InventoryIndex, slot.InventoryCell);
            }
            UpdateLootButtons();
        }
    }
}

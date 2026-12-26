// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.InventoryItemUseBehaviour.EquipInventoryItemUseBehaviour
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Inventory.InventoryItemUseBehaviour
{
    public class EquipInventoryItemUseBehaviour : global::Assets.Core.Game.Dialogs.Inventory.InventoryItemUseBehaviour.InventoryItemUseBehaviour
    {
        private readonly global::Assets.Core.Models.InventoryModels.InventoryStack.View.InventoryStackView _inventoryStackView;

        // PORTED_RVA: 0x50bb454
        public EquipInventoryItemUseBehaviour(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.InventoryViewModel inventoryViewModel, global::Assets.Core.Game.Battle.IMainSceneController sceneController)
            : base(manager, cell, battleController, inventoryViewModel, sceneController)
        {
            _inventoryStackView = manager.References.InventoryStackViews[_cell.Stack.Id];
        }

        // PORTED_RVA: 0x50bb5fc
        public override bool CheckButtonEnable()
        {
            if (_cell is global::Assets.Core.Models.InventoryModels.InventoryCell.EquipInventoryCell)
            {
                return false;
            }
            var slotFrom = _inventoryViewModel.Slots[_cell];
            var equipCell = FindEquipInventoryCell(_cell.Stack);
            if (equipCell == null)
            {
                return false;
            }
            var slotTo = _inventoryViewModel.Slots[equipCell];
            if (slotTo == null)
            {
                return false;
            }
            return slotFrom.Inventories.CheckDragItemTo(slotFrom.InventoryIndex, slotFrom.InventoryCell, slotTo.Inventories, slotTo.InventoryIndex, slotTo.InventoryCell);
        }

        // PORTED_RVA: 0x50bb94c
        private global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell FindEquipInventoryCell(global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack inventoryStack)
        {
            foreach (var pair in _sceneController.CharacterModelView.Equip)
            {
                if (inventoryStack.GetDescription().Tags.Contains(pair.Value.Tag))
                {
                    return pair.Value;
                }
            }
            return null;
        }

        // PORTED_RVA: 0x50bbc10
        public override string GetButtonCaption()
        {
            string label = _inventoryStackView.UseBehaviourButtonTextLabel.GetLabel(_manager.Player);
            return global::I2.Loc.LocalizationManager.GetTranslation(label);
        }

        // PORTED_RVA: 0x50bbd34
        public override void Use()
        {
            var equipCell = FindEquipInventoryCell(_cell.Stack);
            if (equipCell == null)
            {
                return;
            }
            var slotTo = _inventoryViewModel.Slots[equipCell];
            var slotFrom = _inventoryViewModel.Slots[_cell];
            slotFrom.Inventories.DragItemTo(slotFrom.InventoryIndex, slotFrom.InventoryCell, slotTo.Inventories, slotTo.InventoryIndex, slotTo.InventoryCell);
            _manager.SoundManager.PlaySound("sounds_other_take_loot");
        }
    }
}

// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.InventoryItemUseBehaviour.InventoryItemUseBehaviour
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Inventory.InventoryItemUseBehaviour
{
    public class InventoryItemUseBehaviour : global::Assets.Core.Game.Dialogs.Inventory.InventoryItemUseBehaviour.IInventoryItemUseBehaviour
    {
        protected readonly global::Assets.Core.Manager.GameManager _manager;
        protected readonly global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell _cell;
        protected readonly global::Assets.Core.Game.Battle.BattleController _battleController;
        protected readonly global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.InventoryViewModel _inventoryViewModel;
        protected readonly global::Assets.Core.Game.Battle.IMainSceneController _sceneController;

        // PORTED_RVA: 0x50bac84
        public InventoryItemUseBehaviour(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.InventoryViewModel inventoryViewModel, global::Assets.Core.Game.Battle.IMainSceneController sceneController)
        {
            _manager = manager;
            _cell = cell;
            _battleController = battleController;
            _inventoryViewModel = inventoryViewModel;
            _sceneController = sceneController;
        }

        // PORTED_RVA: 0x50bc02c
        public virtual bool CheckButtonEnable()
        {
            return false;
        }

        // PORTED_RVA: 0x50bc034
        public virtual string GetButtonCaption()
        {
            return global::I2.Loc.LocalizationManager.GetTranslation("ui_inventory_use_button");
        }

        // PORTED_RVA: 0x50bc0c4
        public virtual void Use()
        {
        }
    }
}

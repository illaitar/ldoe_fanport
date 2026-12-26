// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.InventoryItemUseBehaviour.BuildInventoryItemUseBehaviour
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Inventory.InventoryItemUseBehaviour
{
    public class BuildInventoryItemUseBehaviour : global::Assets.Core.Game.Dialogs.Inventory.InventoryItemUseBehaviour.InventoryItemUseBehaviour
    {
        private readonly global::Assets.Core.Models.Resources.ConsumableResource _defecateResource;
        private readonly global::Assets.Core.Models.Resources.IResource _onlineRaid;
        private readonly global::Assets.Core.Models.InventoryModels.InventoryStack.View.InventoryStackView _inventoryStackView;

        // PORTED_RVA: 0x50ba944
        public BuildInventoryItemUseBehaviour(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.InventoryViewModel inventoryViewModel, global::Assets.Core.Game.Battle.IMainSceneController sceneController)
            : base(manager, cell, battleController, inventoryViewModel, sceneController)
        {
            _defecateResource = manager.Player.Character.Stats.Get<global::Assets.Core.Models.Resources.ConsumableResource>("defecate");
            _onlineRaid = manager.Player.Resources.Get<global::Assets.Core.Models.Resources.IResource>("raid_online_process");
            _inventoryStackView = manager.References.InventoryStackViews[_cell.Stack.Id];
        }

        // PORTED_RVA: 0x50bad14
        public override bool CheckButtonEnable()
        {
            var slot = _inventoryViewModel.Slots[_cell];
            if (_battleController == null)
            {
                return false;
            }
            if (_battleController.BattleUiModelView.LocationSelection.Item != global::Assets.Core.Game.Battle.LocationState.HomeLocationState)
            {
                return false;
            }
            if (slot.Inventories != _sceneController.CharacterModelView.Model.Inventories)
            {
                return false;
            }
            return _sceneController.CanBuild();
        }

        // PORTED_RVA: 0x50baf94
        public override string GetButtonCaption()
        {
            string label = _inventoryStackView.UseBehaviourButtonTextLabel.GetLabel(_manager.Player);
            return global::I2.Loc.LocalizationManager.GetTranslation(label);
        }

        // PORTED_RVA: 0x50bb0b8
        public override void Use()
        {
            if (_defecateResource.GetAmount() >= _defecateResource.Maximum)
            {
                return;
            }
            if (global::System.Math.Abs(_onlineRaid.GetAmount()) >= 0.001)
            {
                return;
            }
            if (_battleController.Character.States["defecating"].Activated)
            {
                return;
            }
            if (!_sceneController.CanBuild())
            {
                return;
            }
            _battleController.DialogsController.HideDialog();
            _battleController.BattleUiModelView.UiSelection.Item = global::Assets.Core.Game.Battle.UiState.Builder;
            _battleController.BuilderController.ChangeBuilderMode(true);
            _battleController.BattleUiController.Container.BuilderUiController.SetEnableInventory(_cell);
        }
    }
}

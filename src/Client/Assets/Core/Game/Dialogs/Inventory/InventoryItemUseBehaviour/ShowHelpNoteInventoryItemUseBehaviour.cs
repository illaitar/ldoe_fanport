// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.InventoryItemUseBehaviour.ShowHelpNoteInventoryItemUseBehaviour
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Inventory.InventoryItemUseBehaviour
{
    public class ShowHelpNoteInventoryItemUseBehaviour : global::Assets.Core.Game.Dialogs.Inventory.InventoryItemUseBehaviour.InventoryItemUseBehaviour
    {
        private readonly global::Assets.Core.Models.InventoryModels.InventoryStack.View.InventoryStackView _inventoryStackView;

        // PORTED_RVA: 0x50be6f0
        public ShowHelpNoteInventoryItemUseBehaviour(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.InventoryViewModel inventoryViewModel, global::Assets.Core.Game.Battle.IMainSceneController sceneController)
            : base(manager, cell, battleController, inventoryViewModel, sceneController)
        {
            _inventoryStackView = manager.References.InventoryStackViews[_cell.Stack.Id];
        }

        // PORTED_RVA: 0x50be898
        public override bool CheckButtonEnable()
        {
            string reqId = global::Extensions.RawNodeExtension.GetString(_manager.References.ContentViews[_cell.Stack.Id].ParamsNode, "show_requirement_id", "");
            return _manager.References.Requirements[reqId].Requirement.Check(_manager.Player);
        }

        // PORTED_RVA: 0x50beb7c
        public override string GetButtonCaption()
        {
            string label = _inventoryStackView.UseBehaviourButtonTextLabel.GetLabel(_manager.Player);
            return global::I2.Loc.LocalizationManager.GetTranslation(label);
        }

        // PORTED_RVA: 0x50beca0
        public override void Use()
        {
            var dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<global::Assets.Core.Game.Dialogs.OverlayDialogs.Quests.QuestsListDialog>("quests_list");
            if (!dialog.IsShow)
            {
                dialog.Setup(_cell.Stack.Id);
                dialog.Show();
            }
        }
    }
}

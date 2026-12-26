// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.InventoryItemUseBehaviour.OpenPetBoxInventoryItemUseBehaviour
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Inventory.InventoryItemUseBehaviour
{
    public class OpenPetBoxInventoryItemUseBehaviour : global::Assets.Core.Game.Dialogs.Inventory.InventoryItemUseBehaviour.UseInventoryItemUseBehaviour
    {
        // PORTED_RVA: 0x50bcb18
        public OpenPetBoxInventoryItemUseBehaviour(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.InventoryViewModel inventoryViewModel, global::Assets.Core.Game.Battle.IMainSceneController sceneController)
            : base(manager, cell, battleController, inventoryViewModel, sceneController)
        {
        }

        // PORTED_RVA: 0x50bcb1c
        public override bool CheckButtonEnable()
        {
            if (!_sceneController.IsHome)
            {
                return false;
            }
            string reqId = global::Extensions.RawNodeExtension.GetString(_manager.References.ContentViews[_cell.Stack.Id].ParamsNode, "use_requirement_id", "");
            var req = _manager.References.Requirements[reqId].Requirement;
            var args = new global::Assets.Core.Models.Arguments.Arguments();
            args.AddEntity("character", _manager.Player.Character);
            args.AddEntity("location", _battleController.Location);
            return req.Check(_manager.Player, args);
        }

        // PORTED_RVA: 0x50bcf24
        public override string GetButtonCaption()
        {
            string label = _inventoryStackView.UseBehaviourButtonTextLabel.GetLabel(_manager.Player);
            return global::I2.Loc.LocalizationManager.GetTranslation(label);
        }

        // PORTED_RVA: 0x50bd048
        public override void Use()
        {
            if (_defecateResource.GetAmount() >= _defecateResource.Maximum)
            {
                return;
            }
            if (_battleController.Character.States["defecating"].Activated)
            {
                return;
            }
            if (!global::Client.Helpers.UpgradeBuildingHelper.TryGetBuildingsOrNextGrade(_manager.References, _manager.LocationsManager.Current, "workbench_dog_enclosure", out var buildings))
            {
                return;
            }
            var workbench = buildings[0].Get<global::Assets.Core.Models.Builder.Workbench.PetWorkbench>("workbench");
            var addInfo = workbench.AddChildPet(_manager, (global::Assets.Core.Models.InventoryModels.InventoryStack.PetBoxInventoryStack)_cell.Stack);
            if (!addInfo.Result)
            {
                return;
            }
            StackUseBehaviour();
            var childPetStack = (global::Assets.Core.Models.InventoryModels.InventoryStack.ChildPetInventoryStack)addInfo.AddedCellInfo.Cell.Stack;
            var dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<global::Assets.Core.Game.Dialogs.Pets.NewPuppy.NewPuppyDialogController>("new_puppy");
            dialog.Show();
            dialog.SetNewPuppy(childPetStack);
        }
    }
}

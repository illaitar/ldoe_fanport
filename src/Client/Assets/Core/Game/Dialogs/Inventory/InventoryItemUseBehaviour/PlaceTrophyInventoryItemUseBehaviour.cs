// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.InventoryItemUseBehaviour.PlaceTrophyInventoryItemUseBehaviour
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Inventory.InventoryItemUseBehaviour
{
    public class PlaceTrophyInventoryItemUseBehaviour : global::Assets.Core.Game.Dialogs.Inventory.InventoryItemUseBehaviour.InventoryItemUseBehaviour
    {
        private const string WrongPlaceStr = "drag_box_notify_wrong_place";
        private readonly global::Assets.Core.Models.Resources.ConsumableResource _defecateResource;
        private readonly global::Assets.Core.Models.InventoryModels.InventoryStack.View.InventoryStackView _inventoryStackView;

        // PORTED_RVA: 0x50bd580
        public PlaceTrophyInventoryItemUseBehaviour(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.InventoryViewModel inventoryViewModel, global::Assets.Core.Game.Battle.IMainSceneController sceneController)
            : base(manager, cell, battleController, inventoryViewModel, sceneController)
        {
            _defecateResource = manager.Player.Character.Stats.Get<global::Assets.Core.Models.Resources.ConsumableResource>("defecate");
            _inventoryStackView = manager.References.InventoryStackViews[_cell.Stack.Id];
        }

        // PORTED_RVA: 0x50bd7f8
        public override bool CheckButtonEnable()
        {
            var useBehaviour = _cell.Stack.GetDescription().UseBehaviour;
            if (_battleController == null)
            {
                return false;
            }
            return useBehaviour.Check(_manager.Player.Character);
        }

        // PORTED_RVA: 0x50bd9fc
        public override string GetButtonCaption()
        {
            string label = _inventoryStackView.UseBehaviourButtonTextLabel.GetLabel(_manager.Player);
            return global::I2.Loc.LocalizationManager.GetTranslation(label);
        }

        // PORTED_RVA: 0x50bdb20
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
            if (CheckCanPlace())
            {
                UseItem();
            }
            else
            {
                ShowNotify();
            }
            _battleController.DialogsController.HideDialog();
        }

        // PORTED_RVA: 0x50bdcf4
        private bool CheckCanPlace()
        {
            var charModel = _battleController.Character;
            var charController = _battleController.Characters[charModel];
            int layerMask = global::UnityEngine.LayerMask.GetMask(new string[] { "Obstacle", "Ground" });
            global::UnityEngine.Vector3 charPos = charModel.Position;
            global::UnityEngine.Vector3 placeOffset = global::UnityEngine.Vector3.zero;
            if (_cell.Stack.GetDescription().UseBehaviour is global::Assets.Core.Models.InventoryModels.InventoryItemBehaviour.MakeLocationActionInventoryItemBehaviour behaviour
                && behaviour.ActionDescription is global::Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.PlaceItemLocationActionDescription placeDesc)
            {
                placeOffset = placeDesc.PlaceOffset;
            }
            global::UnityEngine.Vector3 rayOrigin = charPos + (global::UnityEngine.Quaternion.Euler(charModel.Rotation) * placeOffset) + global::UnityEngine.Vector3.up;
            global::UnityEngine.RaycastHit[] hits = global::UnityEngine.Physics.RaycastAll(new global::UnityEngine.Ray(rayOrigin, global::UnityEngine.Vector3.down.normalized), 0.99999f, layerMask);
            bool boxHit = global::UnityEngine.Physics.BoxCast(charModel.Position + new global::UnityEngine.Vector3(0f, -0.2f, 0f), global::UnityEngine.Vector3.one * 0.2f, charController.CharacterContainer.Transfrom.forward, global::UnityEngine.Quaternion.Euler(charModel.Rotation), 1f, layerMask);
            return hits.Length == 0 && !boxHit;
        }

        // PORTED_RVA: 0x50be380
        private void UseItem()
        {
            var stack = _cell.Stack;
            var desc = stack.GetDescription();
            if (desc.UseBehaviour == null || !desc.Useable)
            {
                return;
            }
            _ = _inventoryViewModel.Slots[_cell];
            desc.UseBehaviour.Use(_manager.Player, _battleController.Location, _battleController.Character, _battleController.Character.Inventories, _manager.References, stack);
        }

        // PORTED_RVA: 0x50be630
        private void ShowNotify()
        {
            _battleController.BattleUiController.FollowNotify(global::I2.Loc.LocalizationManager.GetTranslation(WrongPlaceStr), global::Assets.Core.Any.NotifyHud.NotifyHudType.Bad, true);
        }
    }
}

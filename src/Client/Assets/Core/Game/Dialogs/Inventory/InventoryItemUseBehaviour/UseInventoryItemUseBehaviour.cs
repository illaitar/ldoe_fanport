// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.InventoryItemUseBehaviour.UseInventoryItemUseBehaviour
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Inventory.InventoryItemUseBehaviour
{
    public class UseInventoryItemUseBehaviour : global::Assets.Core.Game.Dialogs.Inventory.InventoryItemUseBehaviour.InventoryItemUseBehaviour
    {
        private const string UseString = "-1 {0}";
        protected readonly global::Assets.Core.Models.Resources.ConsumableResource _defecateResource;
        protected readonly global::Assets.Core.Models.InventoryModels.InventoryStack.View.InventoryStackView _inventoryStackView;

        // PORTED_RVA: 0x50bc10c
        public UseInventoryItemUseBehaviour(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.InventoryViewModel inventoryViewModel, global::Assets.Core.Game.Battle.IMainSceneController sceneController)
            : base(manager, cell, battleController, inventoryViewModel, sceneController)
        {
            _defecateResource = manager.Player.Character.Stats.Get<global::Assets.Core.Models.Resources.ConsumableResource>("defecate");
            _inventoryStackView = manager.References.InventoryStackViews[_cell.Stack.Id];
        }

        // PORTED_RVA: 0x50bee44
        public override bool CheckButtonEnable()
        {
            return _cell.Stack.GetDescription().Useable;
        }

        // PORTED_RVA: 0x50bef6c
        public override string GetButtonCaption()
        {
            string label = _inventoryStackView.UseBehaviourButtonTextLabel.GetLabel(_manager.Player);
            return global::I2.Loc.LocalizationManager.GetTranslation(label);
        }

        // PORTED_RVA: 0x50bf090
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
            StackUseBehaviour();
        }

        // PORTED_RVA: 0x50bc660
        protected void StackUseBehaviour()
        {
            var stack = _cell.Stack;
            var desc = stack.GetDescription();
            if (desc.UseBehaviour == null || !desc.Useable)
            {
                return;
            }
            var slot = _inventoryViewModel.Slots[_cell];
            var location = _battleController != null ? _battleController.Location : null;
            desc.UseBehaviour.Use(_manager.Player, location, _manager.Player.Character, slot.Inventories, _manager.References, stack);
            if (_inventoryStackView.ShowUseNotify)
            {
                var notify = _manager.CacheManager.Take<global::Assets.Core.Any.NotifyHud.UiNotifyHudController>(global::Assets.Core.Manager.CacheType.Object, "ui_hud");
                notify.Init(_manager);
                notify.CachedTransform.position = slot.CachedTransform.position;
                string itemName = global::I2.Loc.LocalizationManager.GetTranslation(_inventoryStackView.Name);
                notify.Show(string.Format(UseString, itemName), 26, 0f, 1.5f, global::Assets.Core.Any.NotifyHud.NotifyHudType.Neutral);
            }
            if (!string.IsNullOrEmpty(_inventoryStackView.SoundUse))
            {
                _manager.SoundManager.PlaySound(_inventoryStackView.SoundUse);
            }
        }
    }
}

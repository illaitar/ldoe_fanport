// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.InventoryCell.SecondQuickSlotInventoryCellProxyController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Inventory.InventoryCell
{
    public class SecondQuickSlotInventoryCellProxyController : global::Assets.Core.Game.Dialogs.Inventory.InventoryCellProxyController
    {
        private global::Assets.Core.Models.PlayerPerks.PlayerPerk _perk;
        private global::Assets.Core.Game.Dialogs.Inventory.SecondQuickSlotInventoryCellContainer _container;
        private global::Assets.Core.Models.PlayerPerks.Views.PlayerPerkView _perkView;
        private const string PerkId = "second_quick_slot_perk";

        // PORTED_RVA: 0x50c1590
        public SecondQuickSlotInventoryCellProxyController(global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController cellController, global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.InventoryViewModel inventoryViewModel, global::Assets.Core.Models.InventoryModels.IInventories inventories, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell inventoryCell, int inventoryIndex, int inventoryCellIndex, int scrollTrigger = 25)
            : base(cellController, manager, inventoryViewModel, inventories, inventoryCell, inventoryIndex, inventoryCellIndex, scrollTrigger)
        {
            _perk = manager.Player.Get<global::Assets.Core.Models.PlayerPerks.PlayerPerks>("perks")[PerkId];
            _perkView = manager.References.PlayerPerkViews.Perks[PerkId];
            _container = (global::Assets.Core.Game.Dialogs.Inventory.SecondQuickSlotInventoryCellContainer)base.Container;
            UpdateByPerk();
            _perk.Upgraded += OnPerkUpgraded;
            _container.LockButton.onClick.AddListener(OnLockButtonClick);
        }

        // PORTED_RVA: 0x50c18d0
        private void OnLockButtonClick()
        {
            if (!_manager.ModelView.DialogsModel.OverlayDialogs.IsShow("perk_required"))
            {
                global::Assets.Core.Game.Dialogs.PlayerPerks.PerkRequiredDialog dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<global::Assets.Core.Game.Dialogs.PlayerPerks.PerkRequiredDialog>("perk_required");
                dialog.Setup(_perkView);
                dialog.Show();
            }
        }

        // PORTED_RVA: 0x50c19ac
        private void OnPerkUpgraded(global::Assets.Core.Models.PlayerPerks.PlayerPerk perk)
        {
            UpdateByPerk();
        }

        // PORTED_RVA: 0x50c1868
        private void UpdateByPerk()
        {
            SetActive(GetPerkIsActive());
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_container.LockButtonGo, !_isActive);
            base.Container.Icon.gameObject.SetActive(_isActive);
        }

        // PORTED_RVA: 0x50c19b0
        private bool GetPerkIsActive()
        {
            return _inventoryCell.CheckActive(_manager.EntityContext.Arguments);
        }

        // PORTED_RVA: 0x50c1a78
        public override void SetEnabled(bool state)
        {
            base.SetEnabled(state && GetPerkIsActive());
        }

        // PORTED_RVA: 0x50c1ab0
        public override void SetActive(bool state)
        {
            base.SetActive(state && GetPerkIsActive());
        }

        // PORTED_RVA: 0x50c1ae8
        public override void Dispose()
        {
            base.Dispose();
            _perk.Upgraded -= OnPerkUpgraded;
            _container.LockButton.onClick.RemoveListener(OnLockButtonClick);
        }
    }
}

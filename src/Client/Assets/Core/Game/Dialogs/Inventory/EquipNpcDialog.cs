// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.EquipNpcDialog
using Assets.Core.Any.NotifyHud;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.Dialogs.Inventory.EquipNpc;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Extensions;
using I2.Loc;
using UnityEngine;
using UnityEngine.EventSystems;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class EquipNpcDialog : DialogController, ICancelHandler, IEventSystemHandler
    {
        public InventoryUiController InventoryUiController;
        private const string CanNotUseString = "wave_event_npc_can_not_equip_stack";
        private EquipNpcContainer _container;
        private InventoryButtonsHandler _buttonsHandler;
        private CharacterController _characterController;
        private string _cachedName;
        private Sprite _cachedSprite;

        // PORTED_RVA: 0x5038e34
        public override string DialogId => "equip_npc";

        // PORTED_RVA: 0x5038e74
        protected override GameObject GetRoot()
        {
            return _container.Root;
        }

        // PORTED_RVA: 0x5038e8c
        protected override void OnInit()
        {
            _cachedName = LocalizationManager.GetTermTranslation("wave_event_npc_2_name");
            _cachedSprite = Manager.LoadManager.GetSprite("UI/Icon_NPC");
        }

        // PORTED_RVA: 0x5038f74
        protected override void OnShow()
        {
            _container = InventoryUiController.Container.Get<EquipNpcContainer>("equip_npc");
            _container.Root.SetActive(true);
            _container.Panel.SetSafeActive(true);
            _container.TitleLabel.text = _cachedName;
            _container.TitleImage.sprite = _cachedSprite;
            InventoryUiController.Show();
            InventoryUiController.Container.InventoryUiGo.SetActive(true);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(true);
            DialogsController.SceneController.SetEnableFog(false);
            InventoryUiController.Container.CloseButton.onClick.AddListener(CloseDialog);
            _characterController = GetParam<CharacterController>("character_controller");
            var inventories = _characterController.Model.Inventories;
            var inventoryPart = inventories.InventoryParts[0];
            for (int i = 0; i < 3; i++)
            {
                InitCell(inventoryPart, i, inventories);
            }
            _container.NpcEquip.Init(Manager, _characterController.Model.Equip, InventoryUiController.InventoryViewModel, 25);
            var inventoriesParams = new InventoryButtonsHandlerLootInventoriesParams(_characterController.Model.Equip);
            _buttonsHandler = new InventoryButtonsHandler(
                Manager,
                DialogsController.SceneController,
                InventoryUiController,
                inventoriesParams,
                true,
                string.Empty);
            _buttonsHandler.CellIgnored += OnCellIgnored;
            _buttonsHandler.SetIgnoredStackIds(new[] { "minigun", "bow_simple" });
        }

        // PORTED_RVA: 0x503969c
        private void OnCellIgnored(IInventoryCell inventoryCell)
        {
            UiNotifyHudController hud = Manager.CacheManager.Take<UiNotifyHudController>(global::Assets.Core.Manager.CacheType.Object, "ui_hud");
            hud.Init(Manager);
            hud.transform.position = InventoryUiController.InventoryViewModel.Slots[inventoryCell].transform.position;
            hud.Show(LocalizationManager.GetTermTranslation(CanNotUseString), 26, 0f, 1.5f, NotifyHudType.Bad);
        }

        // PORTED_RVA: 0x5039514
        private void InitCell(IInventory inventoryPart, int cellIndex, IInventories inventories)
        {
            IInventoryCell cell = inventoryPart.Cells[cellIndex];
            InventoryCellController cellController = _container.InventoryCells[cellIndex];
            cellController.Init(Manager, InventoryUiController.InventoryViewModel, inventories, cell, 0, cellIndex, 25);
            cellController.SetActive(true);
            InventoryUiController.InventoryViewModel.AddSlot(cell, cellController);
        }

        // PORTED_RVA: 0x503987c
        private void DisposeCell(IInventory inventoryPart, int cellIndex)
        {
            IInventoryCell cell = inventoryPart.Cells[cellIndex];
            InventoryCellController cellController = _container.InventoryCells[cellIndex];
            InventoryUiController.InventoryViewModel.RemoveSlot(cell);
            cellController.SetActive(false);
            cellController.Dispose();
        }

        // PORTED_RVA: 0x50399c8
        protected override void OnHide()
        {
            _container.Root.SetActive(false);
            _container.Panel.SetSafeActive(false);
            InventoryUiController.Hide();
            InventoryUiController.Container.InventoryUiGo.SetActive(false);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(false);
            DialogsController.SceneController.SetEnableFog(true);
            InnerDispose();
            InventoryUiController.HideTooltip();
            InventoryUiController.Container.InventoryUiGo.SetActive(false);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(false);
        }

        // PORTED_RVA: 0x5039b84
        private void InnerDispose()
        {
            InventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
            if (_buttonsHandler != null)
            {
                _buttonsHandler.CellIgnored -= OnCellIgnored;
                _buttonsHandler.Dispose();
            }
            _buttonsHandler = null;
            if (_characterController != null && _container != null)
            {
                IInventory inventoryPart = _characterController.Model.Inventories.InventoryParts[0];
                for (int i = 0; i < 3; i++)
                {
                    DisposeCell(inventoryPart, i);
                }
                _container.NpcEquip.Dispose();
            }
        }

        // PORTED_RVA: 0x5039e14
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x5039e1c
        public void OnCancel(BaseEventData eventData)
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x5039e24
        protected override void OnDispose()
        {
            InnerDispose();
        }

        // PORTED_RVA: 0x5039e28
        public EquipNpcDialog()
        {
        }
    }
}

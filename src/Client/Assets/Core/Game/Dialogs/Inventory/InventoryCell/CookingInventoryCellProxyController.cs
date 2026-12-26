// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.InventoryCell.CookingInventoryCellProxyController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Inventory.InventoryCell
{
    public class CookingInventoryCellProxyController : global::Assets.Core.Game.Dialogs.Inventory.InventoryCellProxyController
    {
        private readonly global::Assets.Core.Models.Builder.Workbench.KitchenWorkbench _kitchenWorkbench;

        // PORTED_RVA: 0x50bfccc
        public CookingInventoryCellProxyController(global::Assets.Core.Models.Builder.Workbench.KitchenWorkbench kitchenWorkbench, global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController cellController, global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.InventoryViewModel inventoryViewModel, global::Assets.Core.Models.InventoryModels.IInventories inventories, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell inventoryCell, int inventoryIndex, int invetoryCellIndex, int scrollTrigger = 25)
            : base(cellController, manager, inventoryViewModel, inventories, inventoryCell, inventoryIndex, invetoryCellIndex, scrollTrigger)
        {
            _kitchenWorkbench = kitchenWorkbench;
            _kitchenWorkbench.Started += OnStarted;
            _kitchenWorkbench.Stopped += OnStopped;
            _kitchenWorkbench.OutputInventories.InventoryChanged += OnOutputChanged;
        }

        // PORTED_RVA: 0x50bff24
        public override void OnBeginDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (!_kitchenWorkbench.Working && _kitchenWorkbench.OutputInventories.IsEmpty())
            {
                base.OnBeginDrag(eventData);
            }
        }

        // PORTED_RVA: 0x50c0014
        public override void OnEndDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (!_kitchenWorkbench.Working && _kitchenWorkbench.OutputInventories.IsEmpty())
            {
                base.OnEndDrag(eventData);
            }
        }

        // PORTED_RVA: 0x50c0104
        public override void SetActive(bool state)
        {
            base.SetActive(state);
            if (_kitchenWorkbench.Working || !_kitchenWorkbench.OutputInventories.IsEmpty())
            {
                DrawLastInput();
            }
        }

        // PORTED_RVA: 0x50c03ac
        private void OnOutputChanged(global::Assets.Core.Models.InventoryModels.IInventories inventories)
        {
            if (_kitchenWorkbench.OutputInventories.IsEmpty())
            {
                Clear();
            }
        }

        // PORTED_RVA: 0x50c047c
        private void Clear()
        {
            Container.Icon.gameObject.SetActive(false);
        }

        // PORTED_RVA: 0x50c04a4
        private void OnStopped(global::Assets.Core.Models.Builder.Workbench.IWorkbench workbench)
        {
            DrawLastInput();
        }

        // PORTED_RVA: 0x50c04a8
        private void OnStarted(global::Assets.Core.Models.Builder.Workbench.IWorkbench workbench)
        {
            DrawLastInput();
        }

        // PORTED_RVA: 0x50c01fc
        private void DrawLastInput()
        {
            string stackId = _kitchenWorkbench.LastIngredients[InventoryIndex];
            bool isEmpty = string.IsNullOrEmpty(stackId);
            if (!isEmpty)
            {
                global::Assets.Core.Models.InventoryModels.InventoryStack.View.InventoryStackView stackView = _manager.References.InventoryStackViews[stackId];
                Container.Icon.sprite = _manager.LoadManager.GetSprite(stackView.Sprite);
                global::Assets.Core.Extensions.UiExtension.SetPreparedColor(Container.Icon, _defaultColor);
                Container.Icon.SetNativeSize();
                Container.Icon.rectTransform.anchoredPosition = global::UnityEngine.Vector3.zero;
            }
            Container.Icon.gameObject.SetActive(!isEmpty);
        }

        // PORTED_RVA: 0x50c04ac
        public override void Dispose()
        {
            base.Dispose();
            _kitchenWorkbench.Started -= OnStarted;
            _kitchenWorkbench.Stopped -= OnStopped;
            _kitchenWorkbench.OutputInventories.InventoryChanged -= OnOutputChanged;
        }
    }
}

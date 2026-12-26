// PORTED_CLASS: Client.Game.Features.WeaponWardrobe.WeaponWardrobeTabGroupController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Linq;
using Extensions;

namespace Client.Game.Features.WeaponWardrobe
{
    public sealed class WeaponWardrobeTabGroupController : global::Assets.Core.Any.BaseCoreController
    {
        private readonly global::Assets.Core.Manager.GameManager _manager;
        private readonly global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController> _inventoryCells;
        private readonly global::Assets.Core.Game.Battle.Gui.InventoryUI.InventoryUiController _inventoryUiController;
        private readonly global::Client.Game.Features.WeaponWardrobe.WeaponWardrobeTabGroupContainer _container;
        private readonly global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<int> _selection;
        private readonly int _currentIndex;

        // PORTED_RVA: 0x511b89c
        // PORTED_RVA: 0x511b8a4
        public string CurrentStackType { get; private set; }

        // PORTED_RVA: 0x51194bc
        public WeaponWardrobeTabGroupController(global::Assets.Core.Manager.GameManager manager, int index, global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<int> selection, global::Client.Game.Features.WeaponWardrobe.WeaponWardrobeTabGroupContainer container, global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController> inventoryCells, global::Assets.Core.Game.Battle.Gui.InventoryUI.InventoryUiController inventoryUiController)
        {
            _currentIndex = index;
            _manager = manager;
            _container = container;
            _inventoryCells = inventoryCells;
            _inventoryUiController = inventoryUiController;
            _selection = selection;
            foreach (global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController cell in _inventoryCells)
            {
                cell.transform.SetParent(_container.CellsRoot);
            }
        }

        // PORTED_RVA: 0x511b8ac
        protected override void OnActivate()
        {
            UpdateCount();
            UpdateButtonState();
            UpdateCurrentGroupItemType();
            Attach();
        }

        // PORTED_RVA: 0x511c274
        protected override void OnDeactivate()
        {
            Detach();
        }

        // PORTED_RVA: 0x511bf78
        private void Attach()
        {
            _selection.Selected += OnTabSelected;
            _container.Button.onClick.AddListener(OnCategoryButtonClicked);
            foreach (global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController cell in _inventoryCells)
            {
                cell.CellModel.Changed += OnInventoryCellChanged;
            }
        }

        // PORTED_RVA: 0x511c278
        private void Detach()
        {
            _selection.Selected -= OnTabSelected;
            _container.Button.onClick.RemoveListener(OnCategoryButtonClicked);
            foreach (global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController cell in _inventoryCells)
            {
                cell.CellModel.Changed -= OnInventoryCellChanged;
            }
        }

        // PORTED_RVA: 0x511c578
        private void OnCategoryButtonClicked()
        {
            if (_selection.Item != _currentIndex && _inventoryUiController.InventoryViewModel.CurrentDragBegin.Item == null)
            {
                _selection.Item = _currentIndex;
            }
        }

        // PORTED_RVA: 0x511c61c
        private void OnInventoryCellChanged(global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell)
        {
            UpdateCurrentGroupItemType();
            UpdateCount();
        }

        // PORTED_RVA: 0x511bae0
        private void UpdateCurrentGroupItemType()
        {
            foreach (global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController cell in _inventoryCells)
            {
                if (!cell.CellModel.IsEmpty() && cell.CellModel.Stack is global::Assets.Core.Models.InventoryModels.InventoryStack.IDurabilityInventoryStack durabilityStack)
                {
                    CurrentStackType = durabilityStack.Id;
                    global::Assets.Core.Models.InventoryModels.InventoryStack.View.InventoryStackView view = _manager.References.InventoryStackViews[durabilityStack.Id];
                    _container.GroupTypeIcon.sprite = _manager.LoadManager.GetSprite(view.Sprite);
                    _container.HasTypeState.State = 0;
                    return;
                }
            }

            _container.GroupTypeIcon.sprite = null;
            _container.HasTypeState.State = 1;
        }

        // PORTED_RVA: 0x511c634
        private void OnTabSelected(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<int> self, int oldItem, int newItem)
        {
            if (_currentIndex == newItem)
            {
                ShowTabGroupContent();
            }
            else
            {
                HideTabGroupContent();
            }

            UpdateButtonState();
        }

        // PORTED_RVA: 0x511ba74
        private void UpdateButtonState()
        {
            _container.ActiveState.State = _selection.Item != _currentIndex ? 1 : 0;
        }

        // PORTED_RVA: 0x511b8d4
        private void UpdateCount()
        {
            int count = _inventoryCells.Count(cell => !cell.CellModel.IsEmpty());
            _container.Count.text = string.Format("{0}/{1}", count, _inventoryCells.Count);
        }

        // PORTED_RVA: 0x511c660
        private void ShowTabGroupContent()
        {
            _container.ScrollGO.SetSafeActive(true);
        }

        // PORTED_RVA: 0x511c680
        private void HideTabGroupContent()
        {
            _container.ScrollGO.SetSafeActive(false);
        }
    }
}

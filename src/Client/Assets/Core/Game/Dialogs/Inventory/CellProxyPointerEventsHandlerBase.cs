// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.CellProxyPointerEventsHandlerBase
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Inventory.Containers;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryCell;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public abstract class CellProxyPointerEventsHandlerBase : ICellProxyPointerEventsHandlerVariant
    {
        protected readonly GameManager _manager;
        protected readonly IInventoryCell _inventoryCell;
        protected readonly InventoryCellController _cellController;
        protected readonly InventoryCellContainer _container;
        protected readonly InventoryViewModel _inventoryViewModel;
        protected readonly IDictionary<string, object> _contentView;
        protected (float, PointerEventData.InputButton) _lastClick;
        private bool _showToolTip = true;

        // PORTED_RVA: 0x50560bc
        protected CellProxyPointerEventsHandlerBase(GameManager manager, IInventoryCell inventoryCell, InventoryCellController cellController, InventoryCellContainer container, InventoryViewModel inventoryViewModel)
        {
            _manager = manager;
            _inventoryCell = inventoryCell;
            _cellController = cellController;
            _container = container;
            _inventoryViewModel = inventoryViewModel;
            _contentView = manager.References.ContentViews["pc_platform_inventories_view_param"].ParamsNode;
        }

        public abstract void OnPointerClick(PointerEventData eventData);
        public abstract void OnPointerDown(PointerEventData eventData);
        public abstract void OnPointerUp(PointerEventData eventData);
        public abstract void OnPointerEnter(PointerEventData eventData);
        public abstract void OnPointerExit(PointerEventData eventData);
        protected abstract void OnDispose();

        // PORTED_RVA: 0x50561d4
        public virtual void HideTooltip()
        {
            _manager.ModelView.TooltipModelView.HideTooltip();
            _inventoryViewModel.ShowInventoryCellTooltip.Item = null;
        }

        // PORTED_RVA: 0x5056250
        protected void ShowTooltip(bool immediate)
        {
            if (!_showToolTip)
            {
                return;
            }

            _manager.ModelView.TooltipModelView.ShowInventoryStackTooltip(_inventoryCell.Stack, _container.Transform.position, Vector3.zero, immediate);
            _inventoryViewModel.ShowInventoryCellTooltip.Item = _inventoryCell;
        }

        // PORTED_RVA: 0x50563f8
        protected void HandleCellSelection()
        {
            if (_inventoryCell.IsEmpty())
            {
                _inventoryViewModel.CurrentSelected.Item = null;
                return;
            }

            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            _inventoryViewModel.CurrentSelected.Item = _inventoryViewModel.CurrentSelected.Item == _inventoryCell ? null : _inventoryCell;
        }

        // PORTED_RVA: 0x5056590
        protected bool IsDoubleClick(PointerEventData eventData, (float, PointerEventData.InputButton) lastClick)
        {
            return eventData.clickTime - lastClick.Item1 < 0.25f
                && eventData.button == PointerEventData.InputButton.Left
                && lastClick.Item2 == PointerEventData.InputButton.Left;
        }

        // PORTED_RVA: 0x50565d4
        protected void HandleDoubleClick()
        {
            if (_inventoryCell.IsEmpty())
            {
                return;
            }

            _inventoryViewModel.CurrentSelected.Item = null;
            _inventoryViewModel.CurrentDoubleClick.Item = _inventoryCell;
        }

        // PORTED_RVA: 0x50566f0
        public void Dispose()
        {
            OnDispose();
        }

        // PORTED_RVA: 0x5056700
        public void SetTooltipAvailable(bool value)
        {
            _showToolTip = value;
        }
    }
}

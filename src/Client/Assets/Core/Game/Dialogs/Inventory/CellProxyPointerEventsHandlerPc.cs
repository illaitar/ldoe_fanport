// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.CellProxyPointerEventsHandlerPc
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections;
using Assets.Core.Game.Dialogs.Inventory.Containers;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class CellProxyPointerEventsHandlerPc : CellProxyPointerEventsHandlerBase
    {
        private Coroutine _tooltipShowRoutine;

        // PORTED_RVA: 0x50567e4
        public CellProxyPointerEventsHandlerPc(GameManager manager, IInventoryCell inventoryCell, InventoryCellController cellController, InventoryCellContainer container, InventoryViewModel inventoryViewModel)
            : base(manager, inventoryCell, cellController, container, inventoryViewModel)
        {
            Attach();
        }

        // PORTED_RVA: 0x50569a4
        public override void OnPointerDown(PointerEventData eventData)
        {
        }

        // PORTED_RVA: 0x50569a8
        public override void OnPointerUp(PointerEventData eventData)
        {
        }

        // PORTED_RVA: 0x50569ac
        public override void OnPointerEnter(PointerEventData eventData)
        {
            ShowToolTip();
        }

        // PORTED_RVA: 0x50569b0
        private void ShowToolTip()
        {
            HideTooltip();
            DisposeTooltipCoroutine();
            float delay = _contentView.GetFloat("tooltip_delay_on_pointer_hover");
            float threshold = _contentView.GetFloat("tooltip_pointer_movement_threshold");
            _tooltipShowRoutine = _cellController.StartCoroutine(ShowTooltipRoutine(delay, threshold));
        }

        // PORTED_RVA: 0x5056b54
        public override void OnPointerExit(PointerEventData eventData)
        {
            HideTooltip();
            DisposeTooltipCoroutine();
        }

        // PORTED_RVA: 0x5056b78
        public override void OnPointerClick(PointerEventData eventData)
        {
            HideTooltip();
            DisposeTooltipCoroutine();
            if (IsDoubleClick(eventData, _lastClick))
            {
                HandleDoubleClick();
                _lastClick = (eventData.clickTime, eventData.button);
                return;
            }

            _lastClick = (eventData.clickTime, eventData.button);
            if (eventData.button == PointerEventData.InputButton.Right)
            {
                _inventoryViewModel.CurrentSelected.Item = null;
                _inventoryViewModel.CurrentContextMenu.Item = _inventoryViewModel.CurrentContextMenu.Item == _inventoryCell ? null : _inventoryCell;
            }
            else if (eventData.button == PointerEventData.InputButton.Left)
            {
                HandleCellSelection();
                _inventoryViewModel.CurrentContextMenu.Item = null;
            }
        }

        // PORTED_RVA: 0x5056a94
        private void DisposeTooltipCoroutine()
        {
            if (_tooltipShowRoutine != null)
            {
                _cellController.StopCoroutine(_tooltipShowRoutine);
                _tooltipShowRoutine = null;
            }
        }

        // PORTED_RVA: 0x5056ad4
        private IEnumerator ShowTooltipRoutine(float tooltipShowDelay, float mouseMovementThreshold)
        {
            double startTime = _manager.TsNow.Now;
            Vector2 previousMousePosition = Vector2.zero;

            while (!_inventoryCell.IsEmpty())
            {
                if (_manager.TsNow.Now - startTime >= tooltipShowDelay)
                {
                    ShowTooltip(true);
                    break;
                }

                Vector2 currentMousePosition = GetCurrentMousePositionNormalized();
                if (PointerPositionChanged(currentMousePosition, previousMousePosition, mouseMovementThreshold))
                {
                    startTime = _manager.TsNow.Now;
                }

                previousMousePosition = currentMousePosition;
                yield return null;
            }

            _tooltipShowRoutine = null;
        }

        // PORTED_RVA: 0x5056d20
        private Vector2 GetCurrentMousePositionNormalized()
        {
            if (Mouse.current == null)
            {
                return Vector2.zero;
            }

            Vector2 pos = Mouse.current.position.ReadValue();
            return new Vector2(pos.x / Screen.width, pos.y / Screen.height);
        }

        // PORTED_RVA: 0x5056e0c
        private bool PointerPositionChanged(Vector2 currentMousePosition, Vector2 previousMousePosition, float threshold)
        {
            return Mathf.Max(Mathf.Abs(currentMousePosition.x - previousMousePosition.x), Mathf.Abs(currentMousePosition.y - previousMousePosition.y)) >= threshold;
        }

        // PORTED_RVA: 0x50567fc
        private void Attach()
        {
            _inventoryCell.StackAdded += OnInventoryCellStackAdded;
            _inventoryCell.StackRemoved += OnInventoryCellStackRemoved;
        }

        // PORTED_RVA: 0x5056e24
        private void Detach()
        {
            _inventoryCell.StackAdded -= OnInventoryCellStackAdded;
            _inventoryCell.StackRemoved -= OnInventoryCellStackRemoved;
        }

        // PORTED_RVA: 0x5056fcc
        private void OnInventoryCellStackAdded(IInventoryCell cell, IInventoryStack stack)
        {
            if (_cellController.IsPointerEnter)
            {
                ShowToolTip();
            }
        }

        // PORTED_RVA: 0x5056fec
        private void OnInventoryCellStackRemoved(IInventoryCell cell, IInventoryStack stack)
        {
            DisposeTooltipCoroutine();
            if (TooltipForThisCellIsShowing())
            {
                HideTooltip();
            }
        }

        // PORTED_RVA: 0x5057024
        private bool TooltipForThisCellIsShowing()
        {
            return _inventoryViewModel.ShowInventoryCellTooltip.Item == _inventoryCell;
        }

        // PORTED_RVA: 0x5057080
        protected override void OnDispose()
        {
            Detach();
            DisposeTooltipCoroutine();
        }
    }
}

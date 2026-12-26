// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.CellProxyPointerEventsHandlerMobile
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.Inventory.Containers;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryCell;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class CellProxyPointerEventsHandlerMobile : CellProxyPointerEventsHandlerBase
    {
        // PORTED_RVA: 0x5056708
        public CellProxyPointerEventsHandlerMobile(GameManager manager, IInventoryCell inventoryCell, InventoryCellController cellController, InventoryCellContainer container, InventoryViewModel inventoryViewModel)
            : base(manager, inventoryCell, cellController, container, inventoryViewModel)
        {
        }

        // PORTED_RVA: 0x505670c
        public override void OnPointerClick(PointerEventData eventData)
        {
            if (IsDoubleClick(eventData, _lastClick))
            {
                HandleDoubleClick();
            }
            else
            {
                HandleCellSelection();
            }

            _lastClick = (eventData.clickTime, eventData.button);
        }

        // PORTED_RVA: 0x50567c0
        public override void OnPointerDown(PointerEventData eventData)
        {
            ShowTooltip(false);
        }

        // PORTED_RVA: 0x50567c8
        public override void OnPointerUp(PointerEventData eventData)
        {
            HideTooltip();
        }

        // PORTED_RVA: 0x50567d8
        public override void OnPointerEnter(PointerEventData eventData)
        {
        }

        // PORTED_RVA: 0x50567dc
        public override void OnPointerExit(PointerEventData eventData)
        {
        }

        // PORTED_RVA: 0x50567e0
        protected override void OnDispose()
        {
        }
    }
}

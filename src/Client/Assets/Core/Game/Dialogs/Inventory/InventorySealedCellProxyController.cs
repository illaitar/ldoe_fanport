// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.InventorySealedCellProxyController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class InventorySealedCellProxyController : global::Assets.Core.Game.Dialogs.Inventory.IInventoryCellProxyController
    {
        public global::Assets.Core.Game.Dialogs.Inventory.Containers.InventoryCellContainer Container;
        private global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.InventoryViewModel _inventoryViewModel;
        private bool _needScroll;
        private static bool _scrolling;
        private readonly int _scrollTrigger;
        private readonly global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController _cell;
        // PORTED_RVA: 0x505db6c
        public event global::System.Action Changed;
        public int InventoryIndex { get; private set; }
        public bool IsInitialized
        {
            // PORTED_RVA: 0x505dcb4
            get => false;
        }
        public global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell CellModel { get; private set; }
        public bool Highlighted { get; private set; }
        public global::Assets.Core.Models.InventoryModels.IInventories Inventories { get; }
        public int InventoryCellIndex { get; private set; }

        // PORTED_RVA: 0x5058af8
        public InventorySealedCellProxyController(global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController cell, global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.InventoryViewModel inventoryViewModel, global::Assets.Core.Models.InventoryModels.IInventories inventories, int scrollTrigger = 25)
        {
            _cell = cell;
            Container = _cell.Container;
            _inventoryViewModel = inventoryViewModel;
            _scrollTrigger = scrollTrigger;
            Inventories = inventories;
            UpdateNeedScroll();
        }

        // PORTED_RVA: 0x505ddac
        public void Init()
        {
        }

        // PORTED_RVA: 0x505ddb0
        public void OnBeginDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            TryScroll(eventData);
        }

        // PORTED_RVA: 0x505ddb4
        private void TryScroll(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (!_needScroll)
            {
                return;
            }
            global::UnityEngine.Vector2 dir = eventData.delta;
            dir.Normalize();
            float angle = global::Extensions.Vector2Extension.Angle(dir);
            if ((angle >= 0f && angle <= 20f) || (angle >= 160f && angle <= 200f) || (angle >= 340f && angle <= 360f))
            {
                _inventoryViewModel.ScrollDragBegin.Item = eventData;
                _scrolling = true;
            }
        }

        // PORTED_RVA: 0x505dec8
        public void OnDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (!_scrolling)
            {
                return;
            }
            _inventoryViewModel.ScrollDrag.Item = eventData;
        }

        // PORTED_RVA: 0x505df64
        public void OnDrop(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
        }

        // PORTED_RVA: 0x505df68
        public void OnEndDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (!_scrolling)
            {
                return;
            }
            _inventoryViewModel.ScrollDragEnd.Item = eventData;
            _scrolling = false;
        }

        // PORTED_RVA: 0x505e004
        public void OnPointerClick(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
        }

        // PORTED_RVA: 0x505e008
        public void OnPointerDown(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
        }

        // PORTED_RVA: 0x505e00c
        public void OnPointerUp(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
        }

        // PORTED_RVA: 0x505e010
        public void OnPointerEnter(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
        }

        // PORTED_RVA: 0x505e014
        public void OnPointerExit(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
        }

        // PORTED_RVA: 0x505e018
        public void ResetHighlight()
        {
        }

        // PORTED_RVA: 0x505e01c
        public void SetActive(bool state)
        {
            if (!state)
            {
                Container.Background.sprite = Container.BlockedSprite;
                global::Assets.Core.Extensions.UiExtension.SetPreparedColor(Container.Background, Container.BlockedSpriteColor);
            }
            else
            {
                ResetBackground();
            }
            SetRaycastActive(state);
            Container.Root.SetActive(true);
        }

        // PORTED_RVA: 0x505e0a8
        private void ResetBackground()
        {
            Container.Background.sprite = Container.InactiveSprite;
            if (Container.Background != null)
            {
                Container.Background.color = Container.InactiveSpriteColor;
            }
        }

        // PORTED_RVA: 0x505e138
        public void SetEnabled(bool state)
        {
        }

        // PORTED_RVA: 0x505e13c
        public void SetHighlight()
        {
        }

        // PORTED_RVA: 0x505e140
        public void SetHighlightEnabled(bool value)
        {
        }

        // PORTED_RVA: 0x505e0f0
        public void SetRaycastActive(bool state)
        {
            Container.Background.raycastTarget = state && _needScroll;
        }

        // PORTED_RVA: 0x505e144
        public void SetSelect(bool state)
        {
        }

        // PORTED_RVA: 0x505e148
        public void Update()
        {
        }

        // PORTED_RVA: 0x505e14c
        public void Show()
        {
        }

        // PORTED_RVA: 0x505e150
        public void Hide()
        {
        }

        // PORTED_RVA: 0x505dcf4
        public void UpdateNeedScroll()
        {
            _needScroll = Inventories.CellsCount() > _scrollTrigger;
        }

        // PORTED_RVA: 0x505e154
        public void SetTooltipAvailable(bool value)
        {
        }

        // PORTED_RVA: 0x505e158
        public void Dispose()
        {
            _inventoryViewModel = null;
        }

        // PORTED_RVA: 0x505e164
        private static void ResetStatics()
        {
            _scrolling = false;
        }
    }
}

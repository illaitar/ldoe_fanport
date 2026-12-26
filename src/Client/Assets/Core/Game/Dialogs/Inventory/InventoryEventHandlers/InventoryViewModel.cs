// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.InventoryViewModel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers
{
    public class InventoryViewModel
    {
        public readonly global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<bool> IsOpened;
        public readonly global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack> ResourceChanged;
        public readonly global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell> ShowInventoryCellTooltip;
        public readonly global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell> CurrentSelected;
        public readonly global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell> CurrentContextMenu;
        public readonly global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell> CurrentDoubleClick;
        public readonly global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell> CurrentDrop;
        public readonly global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell> CurrentDragBegin;
        public readonly global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell> CurrentDragEnd;
        public readonly global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::UnityEngine.EventSystems.PointerEventData> CurrentDrag;
        public readonly global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::UnityEngine.EventSystems.PointerEventData> ScrollDrag;
        public readonly global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::UnityEngine.EventSystems.PointerEventData> ScrollDragBegin;
        public readonly global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::UnityEngine.EventSystems.PointerEventData> ScrollDragEnd;
        public readonly global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.Entity.IEntity> TargetObject;
        private readonly global::System.Collections.Generic.Dictionary<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell, global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController> _slots;

        public global::System.Collections.Generic.IReadOnlyDictionary<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell, global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController> Slots
        {
            // PORTED_RVA: 0x50bf234
            get => _slots;
        }

        // PORTED_RVA: 0x50bf23c
        public void AddSlot(global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell, global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController cellController)
        {
            DeselectCurrentCell();
            _slots.Add(cell, cellController);
        }

        // PORTED_RVA: 0x50bf300
        public void RemoveSlot(global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell)
        {
            DeselectCurrentCell();
            _slots.Remove(cell);
        }

        // PORTED_RVA: 0x50bf360
        public void ClearSlots()
        {
            DeselectCurrentCell();
            _slots.Clear();
        }

        // PORTED_RVA: 0x50bf3b8
        public void SetOpened()
        {
            IsOpened.Item = true;
        }

        // PORTED_RVA: 0x50bf40c
        public void SetHide()
        {
            IsOpened.Item = false;
        }

        // PORTED_RVA: 0x50bf2ac
        private void DeselectCurrentCell()
        {
            CurrentSelected.Item = null;
        }

        // PORTED_RVA: 0x50bf460
        public InventoryViewModel()
        {
            IsOpened = new global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<bool>();
            ResourceChanged = new global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack>();
            ShowInventoryCellTooltip = new global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell>();
            CurrentSelected = new global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell>();
            CurrentContextMenu = new global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell>();
            CurrentDoubleClick = new global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell>();
            CurrentDrop = new global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell>();
            CurrentDragBegin = new global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell>();
            CurrentDragEnd = new global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell>();
            CurrentDrag = new global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::UnityEngine.EventSystems.PointerEventData>();
            ScrollDrag = new global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::UnityEngine.EventSystems.PointerEventData>();
            ScrollDragBegin = new global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::UnityEngine.EventSystems.PointerEventData>();
            ScrollDragEnd = new global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::UnityEngine.EventSystems.PointerEventData>();
            TargetObject = new global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.Entity.IEntity>();
            _slots = new global::System.Collections.Generic.Dictionary<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell, global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController>();
        }
    }
}

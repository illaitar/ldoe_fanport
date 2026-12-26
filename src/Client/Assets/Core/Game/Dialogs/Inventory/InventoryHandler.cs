// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.InventoryHandler
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class InventoryHandler
    {
        protected readonly global::Assets.Core.Manager.GameManager _manager;
        protected readonly global::Assets.Core.Game.Battle.IUiController _uiContainer;
        protected readonly global::Assets.Core.Models.InventoryModels.IInventories _lootInventories;
        protected readonly global::Assets.Core.Game.Battle.IMainSceneController _sceneController;
        protected readonly bool _useDoubleClick;
        protected readonly global::Assets.Core.Models.Resources.ConsumableResource _defecateResource;
        protected readonly global::Assets.Core.Models.Characters.CharacterModel _character;
        protected readonly global::Assets.Core.Game.Dialogs.Inventory.IInventoryAnalyticsSender _analyticsSender;
        protected readonly global::Assets.Core.Game.Dialogs.Inventory.InventoryCombiner _inventoryCombiner;
        protected global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.InventoryViewModel _inventoryViewModel;
        private global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell _dragCell;
        private readonly global::UnityEngine.UI.ScrollRect _lootScroll;
        private readonly global::UnityEngine.Transform _rootTransform;
        private readonly global::Assets.Core.Game.Dialogs.Inventory.DragAndDropCellController _dragItem;
        // PORTED_RVA: 0x5061624
        public event global::Assets.Core.Game.Dialogs.Inventory.InventoryButtonsHandlerItemDropped ItemDropped;
        // PORTED_RVA: 0x506175c
        public event global::Assets.Core.Game.Dialogs.Inventory.InventoryButtonsHandlerItemDropFailed ItemDropFailed;
        // PORTED_RVA: 0x5061894
        public event global::System.Action<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell> CellIgnored;

        // PORTED_RVA: 0x5048d58
        public InventoryHandler(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.IMainSceneController sceneController, global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.InventoryViewModel inventoryViewModel, global::Assets.Core.Game.Dialogs.Inventory.DragAndDropCellController dragItem, global::UnityEngine.UI.ScrollRect lootScroll, global::UnityEngine.Transform rootTransform, global::Assets.Core.Models.InventoryModels.IInventories lootInventories = default, bool useDoubleClick = false)
        {
            _rootTransform = rootTransform;
            _lootScroll = lootScroll;
            _useDoubleClick = useDoubleClick;
            _sceneController = sceneController;
            _manager = manager;
            _character = manager.Player.Character;
            _uiContainer = _sceneController.UiController;
            _lootInventories = lootInventories;
            _analyticsSender = CreateAnalyticsSender(manager);
            _inventoryCombiner = new global::Assets.Core.Game.Dialogs.Inventory.InventoryCombiner(manager, _analyticsSender);
            _inventoryViewModel = inventoryViewModel;
            _inventoryViewModel.CurrentSelected.Selected += OnSelected;
            _inventoryViewModel.CurrentContextMenu.Selected += OnContextMenuSelected;
            _inventoryViewModel.CurrentDoubleClick.Selected += OnDoubleClick;
            _inventoryViewModel.CurrentDragBegin.Selected += OnDragBegin;
            _inventoryViewModel.CurrentDragEnd.Selected += OnDragEnd;
            _inventoryViewModel.CurrentDrag.Selected += OnDrag;
            _inventoryViewModel.CurrentDrop.Selected += OnDrop;
            _inventoryViewModel.ScrollDrag.Selected += ScrollDragOnSelected;
            _inventoryViewModel.ScrollDragBegin.Selected += ScrollDragBeginOnSelected;
            _inventoryViewModel.ScrollDragEnd.Selected += ScrollDragEndOnSelected;
            _dragItem = dragItem;
            _defecateResource = _character.Stats.Get<global::Assets.Core.Models.Resources.ConsumableResource>("defecate");
        }

        // PORTED_RVA: 0x50619f4
        protected virtual global::Assets.Core.Game.Dialogs.Inventory.IInventoryAnalyticsSender CreateAnalyticsSender(global::Assets.Core.Manager.GameManager manager)
        {
            return new global::Assets.Core.Game.Dialogs.Inventory.EmptyInventoryAnalyticsSender();
        }

        // PORTED_RVA: 0x504f49c
        protected virtual void OnContextMenuSelected(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell> self, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell oldItem, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell newItem)
        {
        }

        // PORTED_RVA: 0x504ec00
        protected virtual void OnDoubleClick(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell> self, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell oldItem, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell newItem)
        {
            if (newItem == null || !_useDoubleClick || newItem.IsEmpty() || CheckIgnore(newItem))
            {
                return;
            }
            var slot = _inventoryViewModel.Slots[newItem];
            var stack = newItem.Stack;
            var targetInventories = slot.Inventories == _character.Inventories ? _lootInventories : _character.Inventories;
            if (!targetInventories.CheckAddStack(stack, false))
            {
                return;
            }
            if (!slot.Inventories.CheckRemoveStack(slot.InventoryIndex, slot.InventoryCell))
            {
                return;
            }
            if (!OnDoubleClickTryPlaceItem(targetInventories, newItem))
            {
                return;
            }
            OnDoubleClickPlaceItem(targetInventories, newItem);
            SendTakePutAnalytics(slot.Inventories, targetInventories, stack);
        }

        // PORTED_RVA: 0x5061b58
        protected virtual bool OnDoubleClickTryPlaceItem(global::Assets.Core.Models.InventoryModels.IInventories targetInventories, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell targetCell)
        {
            return targetInventories.Add(targetCell.Stack).Result;
        }

        // PORTED_RVA: 0x5061c94
        protected virtual void OnDoubleClickPlaceItem(global::Assets.Core.Models.InventoryModels.IInventories targetInventories, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell targetCell)
        {
            var slot = _inventoryViewModel.Slots[targetCell];
            slot.Inventories.RemoveStack(slot.InventoryIndex, slot.InventoryCell);
        }

        // PORTED_RVA: 0x5061dec
        private void ScrollDragEndOnSelected(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::UnityEngine.EventSystems.PointerEventData> self, global::UnityEngine.EventSystems.PointerEventData oldItem, global::UnityEngine.EventSystems.PointerEventData newItem)
        {
            _lootScroll.OnEndDrag(newItem);
        }

        // PORTED_RVA: 0x5061e10
        private void ScrollDragBeginOnSelected(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::UnityEngine.EventSystems.PointerEventData> self, global::UnityEngine.EventSystems.PointerEventData oldItem, global::UnityEngine.EventSystems.PointerEventData newItem)
        {
            _lootScroll.OnBeginDrag(newItem);
        }

        // PORTED_RVA: 0x5061e34
        private void ScrollDragOnSelected(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::UnityEngine.EventSystems.PointerEventData> self, global::UnityEngine.EventSystems.PointerEventData oldItem, global::UnityEngine.EventSystems.PointerEventData newItem)
        {
            _lootScroll.OnDrag(newItem);
        }

        // PORTED_RVA: 0x504f034
        protected virtual void OnSelected(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell> self, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell oldCell, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell newCell)
        {
            if (oldCell != null && _inventoryViewModel.Slots.TryGetValue(oldCell, out var oldSlot))
            {
                oldSlot.SetSelect(false);
            }
            if (newCell != null && _inventoryViewModel.Slots.TryGetValue(newCell, out var newSlot))
            {
                newSlot.SetSelect(true);
            }
        }

        // PORTED_RVA: 0x5061e58
        protected virtual void OnDrop(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell> self, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell oldCell, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell newCell)
        {
            var cellFrom = _inventoryViewModel.CurrentDragBegin.Item;
            if (cellFrom == null || cellFrom == newCell || cellFrom.IsEmpty() || CheckIgnore(newCell))
            {
                return;
            }
            var slotFrom = _inventoryViewModel.Slots[cellFrom];
            var slotTo = _inventoryViewModel.Slots[newCell];
            if (slotFrom.Inventories.CheckDragItemTo(slotFrom.InventoryIndex, slotFrom.InventoryCell, slotTo.Inventories, slotTo.InventoryIndex, slotTo.InventoryCell))
            {
                DropItem(slotFrom, slotTo, newCell);
            }
            else
            {
                ItemDropFailed?.Invoke(slotFrom.Inventories, slotTo.Inventories, cellFrom, newCell);
            }
        }

        // PORTED_RVA: 0x504f4cc
        protected virtual void DropItem(global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController slotFrom, global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController slotTo, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cellTo)
        {
            var fromInventories = slotFrom.Inventories;
            var toInventories = slotTo.Inventories;
            global::Assets.Core.Manager.CrashlyticsManager.InventoryItemDropLog(slotFrom, slotTo);
            var cellFrom = fromInventories.InventoryParts[slotFrom.InventoryIndex].Cells[slotFrom.InventoryCell];
            var toCell = toInventories.InventoryParts[slotTo.InventoryIndex].Cells[slotTo.InventoryCell];
            var movedStack = cellFrom.Stack;
            int prevAmount = movedStack.GetAmount();
            slotFrom.Inventories.DragItemTo(slotFrom.InventoryIndex, slotFrom.InventoryCell, slotTo.Inventories, slotTo.InventoryIndex, slotTo.InventoryCell);
            SendTakePutAnalytics(slotFrom.Inventories, slotTo.Inventories, movedStack);
            int remainingAmount = (cellFrom.IsEmpty() || cellFrom.Stack.Id != movedStack.Id) ? 0 : cellFrom.Stack.GetAmount();
            ItemDropped?.Invoke(fromInventories, toInventories, cellFrom, toCell, movedStack.Id, prevAmount - remainingAmount);
            if (cellTo == null || cellTo.Description.IsSelectAfterDrop)
            {
                _inventoryViewModel.CurrentSelected.Item = cellTo;
            }
        }

        // PORTED_RVA: 0x5061a48
        private void SendTakePutAnalytics(global::Assets.Core.Models.InventoryModels.IInventories fromInventories, global::Assets.Core.Models.InventoryModels.IInventories toInventories, global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack stack)
        {
            if (fromInventories == toInventories)
            {
                return;
            }
            _analyticsSender.SendMove(null, stack, _lootInventories == fromInventories ? "take" : "put");
        }

        // PORTED_RVA: 0x50621e0
        private void ResetDrag()
        {
            if (_dragCell != null)
            {
                _inventoryViewModel.CurrentDragBegin.Item = null;
                OnDragEnd(null, null, _dragCell);
            }
        }

        // PORTED_RVA: 0x5062270
        private void OnDrag(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::UnityEngine.EventSystems.PointerEventData> self, global::UnityEngine.EventSystems.PointerEventData oldItem, global::UnityEngine.EventSystems.PointerEventData newItem)
        {
            if (newItem == null)
            {
                return;
            }
            var canvas = _uiContainer.MainCanvas;
            if (canvas == null)
            {
                return;
            }
            var pos = global::Extensions.StringExtensionCanvasExtension.PositionFromMouseToRectTransform(canvas, newItem.position);
            _dragItem.transform.localPosition = pos - _rootTransform.localPosition;
        }

        // PORTED_RVA: 0x50623f0
        protected virtual void OnDragBegin(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell> self, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell oldItem, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell newItem)
        {
            if (newItem == null || newItem.IsEmpty())
            {
                return;
            }
            if (CheckIgnore(newItem))
            {
                _inventoryViewModel.CurrentDragBegin.Item = null;
                return;
            }
            _dragCell = newItem;
            var slot = _inventoryViewModel.Slots[newItem];
            _dragItem.Init(slot.Container);
            _dragItem.SetActive(true);
            slot.SetEnabled(false);
        }

        // PORTED_RVA: 0x50625c8
        protected virtual void OnDragEnd(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell> self, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell oldItem, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell newItem)
        {
            _dragCell = null;
            _inventoryViewModel.Slots[newItem].SetEnabled(true);
            _dragItem.SetActive(false);
            _inventoryViewModel.CurrentDragBegin.Item = null;
        }

        // PORTED_RVA: 0x504c3dc
        protected global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell FindEquipInventoryCell(global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack inventoryStack)
        {
            var desc = inventoryStack.GetDescription();
            int bestPriority = -1;
            global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell bestCell = null;
            foreach (var pair in _sceneController.CharacterModelView.Equip)
            {
                var cell = pair.Value;
                if (cell.CheckPlaceStack() && desc.Tags.Contains(cell.Tag))
                {
                    int priority = cell.GetPriority(desc.Id);
                    if (priority > bestPriority)
                    {
                        bestPriority = priority;
                        bestCell = cell;
                    }
                }
            }
            return bestCell;
        }

        // PORTED_RVA: 0x504e6e8
        public virtual void SetIgnoredStackIds(string[] stackIds)
        {
            _inventoryCombiner.SetIgnoredStackIds(stackIds);
        }

        // PORTED_RVA: 0x504c00c
        protected bool CheckIgnore(global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell sourceCell = default)
        {
            bool ignored = _inventoryCombiner.CheckIgnore(cell);
            if (ignored)
            {
                CellIgnored?.Invoke(sourceCell != null ? sourceCell : cell);
            }
            return ignored;
        }

        // PORTED_RVA: 0x50626fc
        protected bool CheaterHatCheck(global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell)
        {
            return _inventoryCombiner.CheaterHatCheck(cell);
        }

        // PORTED_RVA: 0x50626e0
        private void CallCellIgnored(global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell)
        {
            CellIgnored?.Invoke(cell);
        }

        // PORTED_RVA: 0x50621c4
        protected void CallItemDropped(global::Assets.Core.Models.InventoryModels.IInventories fromInventories, global::Assets.Core.Models.InventoryModels.IInventories toInventories, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cellFrom, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cellTo, string stackId, int amount)
        {
            ItemDropped?.Invoke(fromInventories, toInventories, cellFrom, cellTo, stackId, amount);
        }

        // PORTED_RVA: 0x5055b44
        public virtual void Dispose()
        {
            ResetDrag();
            _inventoryCombiner.ClearIgnoredStackIds();
            _inventoryViewModel.CurrentSelected.Selected -= OnSelected;
            _inventoryViewModel.CurrentContextMenu.Selected -= OnContextMenuSelected;
            _inventoryViewModel.CurrentDoubleClick.Selected -= OnDoubleClick;
            _inventoryViewModel.CurrentDragBegin.Selected -= OnDragBegin;
            _inventoryViewModel.CurrentDragEnd.Selected -= OnDragEnd;
            _inventoryViewModel.CurrentDrag.Selected -= OnDrag;
            _inventoryViewModel.CurrentDrop.Selected -= OnDrop;
            _inventoryViewModel.ScrollDrag.Selected -= ScrollDragOnSelected;
            _inventoryViewModel.ScrollDragBegin.Selected -= ScrollDragBeginOnSelected;
            _inventoryViewModel.ScrollDragEnd.Selected -= ScrollDragEndOnSelected;
            _inventoryViewModel = null;
        }
    }
}

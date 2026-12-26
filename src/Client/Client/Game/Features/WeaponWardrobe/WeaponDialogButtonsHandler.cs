// PORTED_CLASS: Client.Game.Features.WeaponWardrobe.WeaponDialogButtonsHandler
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Linq;

namespace Client.Game.Features.WeaponWardrobe
{
    public sealed class WeaponDialogButtonsHandler : global::Assets.Core.Game.Dialogs.Inventory.InventoryButtonsHandler
    {
        private readonly global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.Weapon.WeaponDescription> _weaponSelection;
        private readonly global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<int> _tabGroupSelection;
        private readonly global::System.Func<string, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell, bool> _canPlaceStackItemToGroupTab;
        private readonly global::System.Func<global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack, bool> _canPlaceStackItem;
        private readonly global::Assets.Core.Game.Dialogs.Inventory.InventoryActionButtonController _takeAllButton;
        private readonly global::Assets.Core.Game.Dialogs.Inventory.InventoryActionButtonController _putAllButton;
        private readonly global::Assets.Core.Game.Dialogs.Inventory.InventoryActionButtonController _mergeButton;
        private int _desireCellIndex;
        private bool _useAdditionalMoveCheck;

        // PORTED_RVA: 0x4fee3e4
        // PORTED_RVA: 0x4fee494
        public event global::System.Action<global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack> StackSelected;

        // PORTED_RVA: 0x4fee544
        // PORTED_RVA: 0x4fee5e0
        public event global::System.Action OnSorted;

        // PORTED_RVA: 0x4fee67c
        public WeaponDialogButtonsHandler(
            global::Assets.Core.Manager.GameManager manager,
            global::Assets.Core.Game.Battle.IMainSceneController sceneController,
            global::Assets.Core.Game.Battle.Gui.InventoryUI.InventoryUiController inventoryUiController,
            global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.Weapon.WeaponDescription> weaponSelection,
            global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<int> tabGroupSelection,
            global::System.Func<string, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell, bool> canPlaceStackItemToGroupTab,
            global::System.Func<global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack, bool> canPlaceStackItem,
            global::Assets.Core.Game.Dialogs.Inventory.InventoryActionButtonController takeAllButton,
            global::Assets.Core.Game.Dialogs.Inventory.InventoryActionButtonController putAllButton,
            global::Assets.Core.Game.Dialogs.Inventory.InventoryActionButtonController mergeButton,
            global::Assets.Core.Game.Dialogs.Inventory.InventoryButtonsHandlerLootInventoriesParams lootInventoriesParams = default)
            : base(manager, sceneController, inventoryUiController, lootInventoriesParams, true, "", null)
        {
            _weaponSelection = weaponSelection;
            _tabGroupSelection = tabGroupSelection;
            _canPlaceStackItemToGroupTab = canPlaceStackItemToGroupTab;
            _canPlaceStackItem = canPlaceStackItem;
            _mergeButton = mergeButton;
            _putAllButton = putAllButton;
            _takeAllButton = takeAllButton;
            InitAdditionalButtons(manager);
            UpdateAdditionalButtons();
        }

        // PORTED_RVA: 0x4fee948
        public void Init()
        {
            Attach();
        }

        // PORTED_RVA: 0x4fee94c
        private void Attach()
        {
            _lootInventories.StackAdded += OnStackChanged;
            _lootInventories.StackRemoved += OnStackChanged;
        }

        // PORTED_RVA: 0x4feeacc
        private void Detach()
        {
            _lootInventories.StackAdded -= OnStackChanged;
            _lootInventories.StackRemoved -= OnStackChanged;
        }

        // PORTED_RVA: 0x4feec4c
        private void OnStackChanged(global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell arg1, global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack arg2)
        {
            UpdateAdditionalButtons();
        }

        // PORTED_RVA: 0x4feec5c
        protected override global::Assets.Core.Game.Dialogs.Inventory.IInventoryAnalyticsSender CreateAnalyticsSender(global::Assets.Core.Manager.GameManager manager)
        {
            return new global::Assets.Core.Game.Dialogs.Inventory.WeaponInventoryAnalyticsSender(manager, _lootInventories);
        }

        // PORTED_RVA: 0x4feeccc
        private bool CanPlace(global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cellFrom)
        {
            if (_canPlaceStackItem == null)
            {
                return true;
            }

            return _canPlaceStackItem(cellFrom.Stack);
        }

        // PORTED_RVA: 0x4feed9c
        protected override void StackEquipBehaviour(global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack inventoryStack, global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController slot)
        {
            global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell equipCell = FindEquipInventoryCell(inventoryStack);
            if (equipCell == null || CheckIgnore(equipCell, _currentSelectedCell))
            {
                return;
            }

            global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController equipSlot = _inventoryViewModel.Slots[equipCell];
            if (slot.Inventories == _lootInventories && !equipCell.IsEmpty() && equipCell.Stack != null && !equipCell.Stack.IsEmpty())
            {
                if (!TryFindFreeCellInPlayerInventory(equipCell.Stack, out int inventoryIndex, out int cellIndex))
                {
                    _inventoryUiController?.Container?.LabelNotifyController?.Show(global::I2.Loc.LocalizationManager.GetTermTranslation("ui_notify_inventory_is_full"));
                    return;
                }

                global::Assets.Core.Models.InventoryModels.IInventories equipInventories = equipSlot.Inventories;
                global::Assets.Core.Models.InventoryModels.IInventories playerInventories = _character.Inventories;
                if (!equipInventories.CheckDragItemTo(equipSlot.InventoryIndex, equipSlot.InventoryCell, playerInventories, inventoryIndex, cellIndex))
                {
                    _inventoryUiController?.Container?.LabelNotifyController?.Show(global::I2.Loc.LocalizationManager.GetTermTranslation("ui_notify_inventory_is_full"));
                    return;
                }

                global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack equipStack = equipCell.Stack;
                equipInventories.DragItemTo(equipSlot.InventoryIndex, equipSlot.InventoryCell, playerInventories, inventoryIndex, cellIndex);
                _analyticsSender?.SendMove(equipInventories, equipStack, "use");

                if (!slot.Inventories.CheckDragItemTo(slot.InventoryIndex, slot.InventoryCell, equipInventories, equipSlot.InventoryIndex, equipSlot.InventoryCell))
                {
                    return;
                }

                global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack slotStack = slot.CellModel.Stack;
                slot.Inventories.DragItemTo(slot.InventoryIndex, slot.InventoryCell, equipInventories, equipSlot.InventoryIndex, equipSlot.InventoryCell);
                _analyticsSender?.SendMove(slot.Inventories, slotStack, "use");
                _manager.SoundManager.PlaySound("sounds_other_take_loot");
                return;
            }

            base.StackEquipBehaviour(inventoryStack, slot);
        }

        // PORTED_RVA: 0x4fef3c8
        private bool TryFindFreeCellInPlayerInventory(global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack stack, out int inventoryIndex, out int cellIndex)
        {
            inventoryIndex = -1;
            cellIndex = -1;
            global::Assets.Core.Models.InventoryModels.IInventories playerInventories = _character.Inventories;
            if (playerInventories == null || playerInventories.IsEmpty())
            {
                return false;
            }

            for (int i = 0; i < playerInventories.InventoryParts.Count; i++)
            {
                global::System.Collections.Generic.List<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell> cells = playerInventories.InventoryParts[i].Cells;
                for (int j = 0; j < cells.Count; j++)
                {
                    global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell = cells[j];
                    if (cell.IsEmpty() && cell.Description.Writable && cell.Check(stack))
                    {
                        inventoryIndex = i;
                        cellIndex = j;
                        return true;
                    }
                }
            }

            return false;
        }

        // PORTED_RVA: 0x4fef7e4
        protected override void OnDragEnd(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell> self, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell oldItem, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell newItem)
        {
            base.OnDragEnd(self, oldItem, newItem);
            _inventoryViewModel.CurrentDragBegin.Item = null;
        }

        // PORTED_RVA: 0x4fef86c
        protected override void OnDrop(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell> self, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell oldCell, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell newCell)
        {
            global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell dragCell = _inventoryViewModel.CurrentDragBegin.Item;
            if (dragCell == null || dragCell.IsEmpty())
            {
                return;
            }

            global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController slotTo = _inventoryViewModel.Slots[newCell];
            global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController slotFrom = _inventoryViewModel.Slots[dragCell];
            if (slotTo.Inventories == _lootInventories || slotFrom.Inventories != _lootInventories)
            {
                if (CanPlace(dragCell))
                {
                    bool? canPlaceToGroup = _canPlaceStackItemToGroupTab?.Invoke(dragCell.Stack.Id, dragCell, newCell);
                    if (canPlaceToGroup.HasValue && canPlaceToGroup.Value)
                    {
                        base.OnDrop(self, oldCell, newCell);
                    }
                }
            }
            else if (newCell.IsEmpty())
            {
                base.OnDrop(self, oldCell, newCell);
            }
            else if (CanPlace(newCell))
            {
                bool? canPlaceToGroup = _canPlaceStackItemToGroupTab?.Invoke(newCell.Stack.Id, newCell, dragCell);
                if (canPlaceToGroup.HasValue && canPlaceToGroup.Value)
                {
                    base.OnDrop(self, oldCell, newCell);
                }
            }

            _inventoryViewModel.CurrentDragBegin.Item = null;
        }

        // PORTED_RVA: 0x4fefdc8
        protected override void OnDoubleClick(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell> self, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell oldItem, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell newItem)
        {
            if (!newItem.IsEmpty() && CheckWeapon(newItem.Stack))
            {
                base.OnDoubleClick(self, oldItem, newItem);
            }
        }

        // PORTED_RVA: 0x4ff0054
        protected override bool OnDoubleClickTryPlaceItem(global::Assets.Core.Models.InventoryModels.IInventories targetInventories, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell targetCell)
        {
            bool canMove = base.AdditionalCheckMoveInventoryCell(targetCell) && !targetCell.IsEmpty() && CheckWeapon(targetCell.Stack);
            global::Assets.Core.Models.InventoryModels.Inventory.IInventory wardrobeInventory = _lootInventories.InventoryParts[0];
            int tabCount = global::Client.Game.Features.WeaponWardrobe.WeaponWardrobeInventoryUtility.WardrobeTabCount;
            int tabSize = global::Client.Game.Features.WeaponWardrobe.WeaponWardrobeInventoryUtility.GetInventorySizeForWardrobe(wardrobeInventory);
            global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController cellController = _inventoryViewModel.Slots[targetCell];
            if (cellController.Inventories != _character.Inventories)
            {
                return base.OnDoubleClickTryPlaceItem(targetInventories, targetCell);
            }

            if (!CanPlace(targetCell))
            {
                return false;
            }

            _desireCellIndex = -1;
            for (int tab = 0; tab < tabCount; tab++)
            {
                bool foundEmpty = false;
                int emptyCellIndex = -1;
                bool validTab = true;
                for (int i = 0; i < tabSize; i++)
                {
                    int index = i + tab * tabSize;
                    global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell = wardrobeInventory.Cells[index];
                    if (!foundEmpty && cell.IsEmpty())
                    {
                        foundEmpty = true;
                        emptyCellIndex = index;
                    }
                    else if (cell.Stack != null && cell.Stack.Id != targetCell.Stack.Id)
                    {
                        validTab = false;
                        break;
                    }
                }

                if (validTab && foundEmpty)
                {
                    return canMove && targetInventories.Add(targetCell.Stack, 0, emptyCellIndex).Result;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x4ff0808
        protected override bool AdditionalCheckMoveInventoryCell(global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell inventoryCell)
        {
            bool canMove = base.AdditionalCheckMoveInventoryCell(inventoryCell) && !inventoryCell.IsEmpty() && CheckWeapon(inventoryCell.Stack);
            global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController cellController = _inventoryViewModel.Slots[inventoryCell];
            if (cellController.Inventories != _character.Inventories)
            {
                return true;
            }

            if (!CanPlace(inventoryCell))
            {
                return false;
            }

            global::Assets.Core.Models.InventoryModels.Inventory.IInventory wardrobeInventory = _lootInventories.InventoryParts[0];
            int tabCount = global::Client.Game.Features.WeaponWardrobe.WeaponWardrobeInventoryUtility.WardrobeTabCount;
            int tabSize = global::Client.Game.Features.WeaponWardrobe.WeaponWardrobeInventoryUtility.GetInventorySizeForWardrobe(wardrobeInventory);
            _desireCellIndex = -1;
            for (int tab = 0; tab < tabCount; tab++)
            {
                bool foundEmpty = false;
                int emptyCellIndex = -1;
                bool validTab = true;
                for (int i = 0; i < tabSize; i++)
                {
                    int index = i + tab * tabSize;
                    global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell = wardrobeInventory.Cells[index];
                    if (!foundEmpty && cell.IsEmpty())
                    {
                        foundEmpty = true;
                        emptyCellIndex = index;
                    }
                    else if (cell.Stack != null && cell.Stack.Id != inventoryCell.Stack.Id)
                    {
                        validTab = false;
                        break;
                    }
                }

                if (validTab && foundEmpty)
                {
                    _desireCellIndex = emptyCellIndex;
                    return canMove;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x4ff0ecc
        protected override global::System.ValueTuple<bool, int> AdditionalCheckDesireMoveInventoryCell(global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell inventoryCell)
        {
            if (!_useAdditionalMoveCheck || _desireCellIndex < 0)
            {
                return new global::System.ValueTuple<bool, int>(false, 0);
            }

            return new global::System.ValueTuple<bool, int>(true, _desireCellIndex);
        }

        // PORTED_RVA: 0x4feff14
        private bool CheckWeapon(global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack stack)
        {
            global::Assets.Core.Models.Weapon.WeaponDescription selectedWeapon = _weaponSelection.Item;
            if (!_manager.References.Weapons.TryGetValue(stack.Id, out global::Assets.Core.Models.Weapon.WeaponDescription weapon))
            {
                return false;
            }

            return selectedWeapon == null || selectedWeapon.Id == weapon.Id;
        }

        // PORTED_RVA: 0x4fee7dc
        private void InitAdditionalButtons(global::Assets.Core.Manager.GameManager manager)
        {
            _putAllButton.Init(manager, null);
            _putAllButton.SetOnClick(TryPutAllItemsFromPlayerToWorkbench);
            _takeAllButton.Init(manager, null);
            _takeAllButton.SetOnClick(TryGetAllItemsFromCurrentTab);
            _mergeButton.Init(manager, null);
            _mergeButton.SetOnClick(Sort);
        }

        // PORTED_RVA: 0x4ff0f4c
        private void TryGetAllItemsFromCurrentTab()
        {
            _useAdditionalMoveCheck = false;
            int tabSize = global::Client.Game.Features.WeaponWardrobe.WeaponWardrobeInventoryUtility.GetInventorySizeForWardrobe(_lootInventories.InventoryParts[0]);
            int startIndex = _tabGroupSelection.Item * tabSize;
            CallTakeFromTo(startIndex, startIndex + tabSize - 1);
        }

        // PORTED_RVA: 0x4ff1088
        private void TryPutAllItemsFromPlayerToWorkbench()
        {
            _useAdditionalMoveCheck = true;
            CallPutAll();
        }

        // PORTED_RVA: 0x4ff10a0
        private void Sort()
        {
            int tabSize = global::Client.Game.Features.WeaponWardrobe.WeaponWardrobeInventoryUtility.GetInventorySizeForWardrobe(_lootInventories.InventoryParts[0]);
            int startIndex = _tabGroupSelection.Item * tabSize;
            MergeLootInventories(startIndex, startIndex + tabSize - 1, stack =>
            {
                if (stack is global::Assets.Core.Models.InventoryModels.InventoryStack.WeaponInventoryStack weaponStack)
                {
                    return new global::System.ValueTuple<float, float>(weaponStack.Durability, weaponStack.Durability);
                }

                return new global::System.ValueTuple<float, float>(0f, 0f);
            });
            OnSorted?.Invoke();
        }

        // PORTED_RVA: 0x4ff12c0
        protected override void UpdateAdditionalButtons()
        {
            base.UpdateAdditionalButtons();
            bool canPutAll = !_character.Inventories.IsEmpty()
                && _lootInventories.IsWritable()
                && IsCanPutIn(_canPlaceStackItem)
                && _character.Inventories.Stacks.Any(CheckWeapon);
            bool isEmpty = CheckLootInventoriesIsEmptyWithIgnoreItems();
            _putAllButton.ChangeInteractable(canPutAll);
            _takeAllButton.ChangeInteractable(!isEmpty);
            _mergeButton.ChangeInteractable(!isEmpty);
        }

        // PORTED_RVA: 0x4ff1534
        protected override bool AdditionalCheckDragItem(global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController slotFrom, global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController slotTo)
        {
            return CheckWeaponSlots(slotFrom, slotTo)
                && CheckWeaponSlots(slotTo, slotFrom)
                && base.AdditionalCheckDragItem(slotFrom, slotTo);
        }

        // PORTED_RVA: 0x4ff1598
        private bool CheckWeaponSlots(global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController slotFrom, global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController slotTo)
        {
            if (slotFrom.Inventories != _lootInventories)
            {
                return true;
            }

            if (slotTo.CellModel.IsEmpty())
            {
                return true;
            }

            if (!_manager.References.Weapons.TryGetValue(slotTo.CellModel.Stack.Id, out global::Assets.Core.Models.Weapon.WeaponDescription weapon))
            {
                return false;
            }

            return _weaponSelection.Item == null || _weaponSelection.Item == weapon;
        }

        // PORTED_RVA: 0x4ff17e8
        protected override void OnDragBegin(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell> self, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell oldItem, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell newItem)
        {
            base.OnDragBegin(self, oldItem, newItem);
            if (newItem != null
                && _inventoryViewModel.Slots.TryGetValue(newItem, out global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController slot)
                && slot.Inventories != _lootInventories
                && !newItem.IsEmpty()
                && _manager.References.EquipSets.TryGetSet(newItem.Stack.Id, out _))
            {
                StackSelected?.Invoke(newItem.Stack);
            }
        }

        // PORTED_RVA: 0x4ff1aa4
        protected override void OnSelected(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell> self, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell oldCell, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell newCell)
        {
            base.OnSelected(self, oldCell, newCell);
            if (newCell != null
                && _inventoryViewModel.Slots.TryGetValue(newCell, out global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController slot)
                && slot.Inventories != _lootInventories
                && !newCell.IsEmpty()
                && _manager.References.Weapons.TryGetValue(newCell.Stack.Id, out _))
            {
                StackSelected?.Invoke(newCell.Stack);
            }
        }

        // PORTED_RVA: 0x4ff1d74
        public override void Dispose()
        {
            Detach();
            base.Dispose();
            _putAllButton.Dispose();
            _takeAllButton.Dispose();
            _mergeButton.Dispose();
        }
    }
}

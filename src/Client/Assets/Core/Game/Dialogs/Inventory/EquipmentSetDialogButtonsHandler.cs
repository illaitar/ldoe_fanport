// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.EquipmentSetDialogButtonsHandler
using System;
using System.Linq;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.Equip;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public sealed class EquipmentSetDialogButtonsHandler : InventoryButtonsHandler
    {
        private readonly Selection<SetDescription> _equipmentSetSelection;
        private readonly InventoryActionButtonController _takeAllButton;
        private readonly InventoryActionButtonController _putAllButton;
        private readonly InventoryActionButtonController _mergeButton;

        // PORTED_RVA: 0x5039e30
        // PORTED_RVA: 0x5039ee0
        public event Action<IInventoryStack> SetStackSelected;

        // PORTED_RVA: 0x5039f90
        public EquipmentSetDialogButtonsHandler(
            GameManager manager,
            IMainSceneController sceneController,
            InventoryUiController inventoryUiController,
            Selection<SetDescription> equipmentSetSelection,
            InventoryActionButtonController takeAllButton,
            InventoryActionButtonController putAllButton,
            InventoryActionButtonController mergeButton,
            InventoryButtonsHandlerLootInventoriesParams lootInventoriesParams = default)
            : base(manager, sceneController, inventoryUiController, lootInventoriesParams, true, string.Empty, null)
        {
            _equipmentSetSelection = equipmentSetSelection;
            _mergeButton = mergeButton;
            _putAllButton = putAllButton;
            _takeAllButton = takeAllButton;
            InitAdditionalButtons(manager);
            UpdateAdditionalButtons();
        }

        // PORTED_RVA: 0x503a1f0
        public void Init()
        {
            Attach();
        }

        // PORTED_RVA: 0x503a1f4
        private void Attach()
        {
            _lootInventories.StackAdded += OnStackChanged;
            _lootInventories.StackRemoved += OnStackChanged;
        }

        // PORTED_RVA: 0x503a374
        private void Detach()
        {
            _lootInventories.StackAdded -= OnStackChanged;
            _lootInventories.StackRemoved -= OnStackChanged;
        }

        // PORTED_RVA: 0x503a4f4
        private void OnStackChanged(IInventoryCell arg1, IInventoryStack arg2)
        {
            UpdateAdditionalButtons();
        }

        // PORTED_RVA: 0x503a504
        protected override IInventoryAnalyticsSender CreateAnalyticsSender(GameManager manager)
        {
            return new EquipmentSetInventoryAnalyticsSender(manager, _lootInventories);
        }

        // PORTED_RVA: 0x503a574
        protected override void OnDrop(Selection<IInventoryCell> self, IInventoryCell oldCell, IInventoryCell newCell)
        {
            IInventoryCell selectedCell = _inventoryViewModel.CurrentSelected.Item;
            if (selectedCell == null || selectedCell.IsEmpty())
            {
                return;
            }
            int stacksCount = _lootInventories.Stacks.Count();
            IInventories targetInventories = _inventoryViewModel.Slots[newCell].Inventories;
            IInventories sourceInventories = _inventoryViewModel.Slots[selectedCell].Inventories;

            bool newCellHasSet = false;
            bool newCellMatchesSet = false;
            if (newCell.Stack != null && _manager.References.EquipSets.TryGetSet(newCell.Stack.Id, out SetDescription newSet))
            {
                newCellHasSet = true;
                newCellMatchesSet = _equipmentSetSelection.Item != null && _equipmentSetSelection.Item.Id == newSet.Id;
            }

            if (targetInventories != _lootInventories && sourceInventories == _lootInventories)
            {
                if (!newCell.IsEmpty() && (!newCellHasSet || (stacksCount != 1 && !newCellMatchesSet)))
                {
                    return;
                }
                base.OnDrop(self, oldCell, newCell);
                return;
            }

            bool selectedHasSet = false;
            bool selectedMatchesSet = false;
            if (selectedCell.Stack != null && _manager.References.EquipSets.TryGetSet(selectedCell.Stack.Id, out SetDescription selectedSet))
            {
                selectedHasSet = true;
                selectedMatchesSet = _equipmentSetSelection.Item == null || _equipmentSetSelection.Item.Id == selectedSet.Id;
            }

            bool singleLootWithStack = stacksCount == 1 && newCell.Stack != null;
            if (targetInventories == _lootInventories && sourceInventories != _lootInventories && (!selectedHasSet || (!singleLootWithStack && !selectedMatchesSet)))
            {
                return;
            }

            base.OnDrop(self, oldCell, newCell);
        }

        // PORTED_RVA: 0x503acdc
        protected override void OnDoubleClick(Selection<IInventoryCell> self, IInventoryCell oldItem, IInventoryCell newItem)
        {
            if (!newItem.IsEmpty() && CheckSet(newItem.Stack))
            {
                base.OnDoubleClick(self, oldItem, newItem);
                UpdateLootButtons();
                UpdateAdditionalButtons();
            }
        }

        // PORTED_RVA: 0x503af54
        protected override bool AdditionalCheckMoveInventoryCell(IInventoryCell inventoryCell)
        {
            return base.AdditionalCheckMoveInventoryCell(inventoryCell) && !inventoryCell.IsEmpty() && CheckSet(inventoryCell.Stack);
        }

        // PORTED_RVA: 0x503ae28
        private bool CheckSet(IInventoryStack stack)
        {
            SetDescription selectedSet = _equipmentSetSelection.Item;
            if (!_manager.References.EquipSets.TryGetSet(stack.Id, out SetDescription set))
            {
                return false;
            }
            return selectedSet == null || selectedSet.Id == set.Id;
        }

        // PORTED_RVA: 0x503a0a4
        private void InitAdditionalButtons(GameManager manager)
        {
            _putAllButton.Init(manager, null);
            _putAllButton.SetOnClick(CallPutAll);
            _takeAllButton.Init(manager, null);
            _takeAllButton.SetOnClick(CallTakeAll);
            _mergeButton.Init(manager, null);
            _mergeButton.SetOnClick(MergeLootInventories);
        }

        // PORTED_RVA: 0x503b088
        public void UpdateButtons()
        {
            UpdateAdditionalButtons();
        }

        // PORTED_RVA: 0x503b098
        protected override void UpdateAdditionalButtons()
        {
            base.UpdateAdditionalButtons();
            bool canPutIn = !_character.Inventories.IsEmpty()
                && _lootInventories.IsWritable()
                && IsCanPutIn()
                && _character.Inventories.Stacks.Any(CheckSet);
            bool isEmpty = CheckLootInventoriesIsEmptyWithIgnoreItems();
            _putAllButton.ChangeInteractable(canPutIn);
            _takeAllButton.ChangeInteractable(!isEmpty);
            _mergeButton.ChangeInteractable(!isEmpty);
        }

        // PORTED_RVA: 0x503b30c
        protected override bool AdditionalCheckDragItem(InventoryCellController slotFrom, InventoryCellController slotTo)
        {
            return CheckSetSlots(slotFrom, slotTo) && CheckSetSlots(slotTo, slotFrom) && base.AdditionalCheckDragItem(slotFrom, slotTo);
        }

        // PORTED_RVA: 0x503b370
        private bool CheckSetSlots(InventoryCellController slotFrom, InventoryCellController slotTo)
        {
            if (slotFrom.Inventories != _lootInventories)
            {
                return true;
            }
            if (slotTo.CellModel.IsEmpty())
            {
                return true;
            }
            if (!_manager.References.EquipSets.TryGetSet(slotTo.CellModel.Stack.Id, out SetDescription set))
            {
                return false;
            }
            return _equipmentSetSelection.Item == null || _equipmentSetSelection.Item == set;
        }

        // PORTED_RVA: 0x503b5ac
        protected override void OnDragBegin(Selection<IInventoryCell> self, IInventoryCell oldItem, IInventoryCell newItem)
        {
            base.OnDragBegin(self, oldItem, newItem);
            if (newItem != null
                && _inventoryViewModel.Slots.TryGetValue(newItem, out InventoryCellController slot)
                && slot.Inventories != _lootInventories
                && !newItem.IsEmpty()
                && _manager.References.EquipSets.TryGetSet(newItem.Stack.Id, out _))
            {
                SetStackSelected?.Invoke(newItem.Stack);
            }
        }

        // PORTED_RVA: 0x503b868
        protected override void OnSelected(Selection<IInventoryCell> self, IInventoryCell oldCell, IInventoryCell newCell)
        {
            base.OnSelected(self, oldCell, newCell);
            if (newCell != null
                && _inventoryViewModel.Slots.TryGetValue(newCell, out InventoryCellController slot)
                && slot.Inventories != _lootInventories
                && !newCell.IsEmpty()
                && _manager.References.EquipSets.TryGetSet(newCell.Stack.Id, out _))
            {
                SetStackSelected?.Invoke(newCell.Stack);
            }
        }

        // PORTED_RVA: 0x503bb24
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

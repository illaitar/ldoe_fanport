// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.EquipmentSet.EquipmentSetStorageDialog
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Equip;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.Inventory.EquipmentSet
{
    public sealed class EquipmentSetStorageDialog : DialogController, ICancelHandler, IEventSystemHandler
    {
        [SerializeField]
        private InventoryUiController _inventoryUiController;
        private readonly Selection<string> _tagSelection = new Selection<string>();
        private readonly Selection<SetDescription> _equipmentSetSelection = new Selection<SetDescription>();
        private readonly Dictionary<string, List<InventoryCellController>> _tagsCellsDictionary = new Dictionary<string, List<InventoryCellController>>();
        private readonly List<EquipmentSetCategoryController> _categoryControllers = new List<EquipmentSetCategoryController>();
        private readonly List<InventoryCellController> _cellsList = new List<InventoryCellController>();
        private EquipSetStorageDialogContainer _container;
        private IInventories _inventories;
        private EquipmentSetDialogButtonsHandler _buttonsHandler;
        private int _lastCellViewIndex;
        private EquipmentSetNotifiesController _notifiesController;
        private EquipmentSetStorageDialogDescription _description;

        // PORTED_RVA: 0x50e5798
        public override string DialogId => "equipment_set_storage_dialog";

        // PORTED_RVA: 0x50e57d8
        protected override void OnInit()
        {
            _description = new EquipmentSetStorageDialogDescription(DialogDescription.Params);
        }

        // PORTED_RVA: 0x50e584c
        protected override void OnDispose()
        {
            Detach();
            DisposeCategoryControllers();
            ButtonHandlerDispose();
            _notifiesController?.Deactivate();
        }

        // PORTED_RVA: 0x50e5f70
        protected override void OnShow()
        {
            _container = _inventoryUiController.Container.Get<EquipSetStorageDialogContainer>("equipment_set_storage_dialog");
            _container.Root.SetActive(true);
            _inventoryUiController.ShowWithBackpack();
            _container.Header.text = GetParam<string>("title_label");
            _inventories = GetParam<IInventories>("inventories");
            UpdateCurrentSet();
            var lootInventoriesParams = new InventoryButtonsHandlerLootInventoriesParams(_inventories, false, false, false, false);
            _buttonsHandler = new EquipmentSetDialogButtonsHandler(
                Manager,
                DialogsController.SceneController,
                _inventoryUiController,
                _equipmentSetSelection,
                _container.TakeAllButton,
                _container.PutAllButton,
                _container.MergeButton,
                lootInventoriesParams);
            _buttonsHandler.Init();
            _notifiesController = new EquipmentSetNotifiesController(
                Manager,
                _buttonsHandler,
                _container.DressButton,
                _container.UndressButton,
                _description,
                _container.NotifyContainer);
            InitInventories(_inventories);
            ActivateCells();
            InitCategories();
            UpdateButtonsInteractable();
            _notifiesController.Activate();
            _tagSelection.Item = _tagsCellsDictionary.Keys.First();
            Attach();
        }

        // PORTED_RVA: 0x50e77c0
        protected override void OnHide()
        {
            Detach();
            _container.Root.SetActive(false);
            _inventoryUiController.HideWithBackpack();
            ButtonHandlerDispose();
            DisposeCategoryControllers();
            DisposeInventoryCells();
            _notifiesController.Deactivate();
            _tagSelection.Item = null;
        }

        // PORTED_RVA: 0x50e7300
        private void Attach()
        {
            _inventoryUiController.Container.CloseButton.onClick.AddListener(CloseDialog);
            _inventories.StackAdded += OnStackAdded;
            _inventories.StackRemoved += OnStackRemoved;
            Manager.Player.Character.Inventories.StackAdded += OnCharacterStackChanged;
            Manager.Player.Character.Inventories.StackRemoved += OnCharacterStackChanged;
            _container.DressButton.onClick.AddListener(OnDressClicked);
            _container.UndressButton.onClick.AddListener(OnUndressClicked);
            _container.InfoButton.onClick.AddListener(OnInfoButtonClicked);
            _buttonsHandler.SetStackSelected += OnSetStackSelected;
        }

        // PORTED_RVA: 0x50e5884
        private void Detach()
        {
            if (_container != null)
            {
                _container.DressButton.onClick.RemoveListener(OnDressClicked);
                _container.UndressButton.onClick.RemoveListener(OnUndressClicked);
                _container.InfoButton.onClick.RemoveListener(OnInfoButtonClicked);
            }
            if (_inventoryUiController != null)
            {
                _inventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
            }
            if (_inventories != null)
            {
                _inventories.StackAdded -= OnStackAdded;
                _inventories.StackRemoved -= OnStackRemoved;
            }
            Manager.Player.Character.Inventories.StackAdded -= OnCharacterStackChanged;
            Manager.Player.Character.Inventories.StackRemoved -= OnCharacterStackChanged;
            if (_buttonsHandler != null)
            {
                _buttonsHandler.SetStackSelected -= OnSetStackSelected;
            }
        }

        // PORTED_RVA: 0x50e7a68
        private void OnInfoButtonClicked()
        {
            var param = new Dictionary<string, object>();
            param.Add("content_view", "equipment_set_wardrobe_tutorial");
            param.Add("analytics_category", "builder");
            param.Add("analytics_action", "window_open");
            Manager.ModelView.DialogsModel.ShowOverlayDialog(new DialogParams("tutorial_dialog", param));
        }

        // PORTED_RVA: 0x50e7c48
        private void OnSetStackSelected(IInventoryStack stack)
        {
            IInventoryCell cell = FindEquipInventoryCell(stack);
            if (cell is TagInventoryCell tagCell && _tagsCellsDictionary.ContainsKey(tagCell.Tag) && _tagSelection.Item != tagCell.Tag)
            {
                _tagSelection.Item = tagCell.Tag;
            }
        }

        // PORTED_RVA: 0x50e6db8
        private void InitCategories()
        {
            int index = 0;
            foreach (string tag in _tagsCellsDictionary.Keys)
            {
                if (index >= _container.GroupContainers.Count)
                {
                    break;
                }
                if (!_description.CategoryDefaultTagImages.TryGetValue(tag, out string defaultIcon))
                {
                    defaultIcon = string.Empty;
                }
                var categoryController = new EquipmentSetCategoryController(
                    Manager,
                    _equipmentSetSelection,
                    _tagSelection,
                    tag,
                    _tagsCellsDictionary[tag],
                    _container.GroupContainers[index],
                    defaultIcon);
                _categoryControllers.Add(categoryController);
                categoryController.Activate();
                index++;
            }
        }

        // PORTED_RVA: 0x50e5dc4
        private void DisposeCategoryControllers()
        {
            foreach (EquipmentSetCategoryController controller in _categoryControllers)
            {
                controller.Deactivate();
            }
            _categoryControllers.Clear();
        }

        // PORTED_RVA: 0x50e8088
        private void OnUndressClicked()
        {
            Manager.SoundManager.PlaySound("sounds/other/take_loot");
            var character = Manager.Player.Character;
            int totalToMove = 0;
            int failedToMove = 0;
            foreach (IInventoryCell cell in character.Equip.Cells)
            {
                if (cell is TagInventoryCell tagCell && _description.CategoryDefaultTagImages.ContainsKey(tagCell.Tag))
                {
                    InventoryCellController cellController = _inventoryUiController.InventoryViewModel.Slots[cell];
                    IInventoryStack stack = cell.Stack;
                    if (stack == null)
                    {
                        continue;
                    }
                    bool matchesSet = CheckSet(stack);
                    if (!character.Equip.CheckRemoveStack(cellController.InventoryIndex, cellController.InventoryCell))
                    {
                        continue;
                    }
                    totalToMove++;
                    bool added = false;
                    if (matchesSet && _inventories.CheckAddStack(stack))
                    {
                        added = _inventories.Add(stack).Result;
                    }
                    if (!added)
                    {
                        if (character.Inventories.CheckAddStack(stack))
                        {
                            added = character.Inventories.Add(stack).Result;
                        }
                    }
                    if (added)
                    {
                        character.Equip.RemoveStack(cellController.InventoryIndex, cellController.InventoryCell);
                        Manager.AnalyticsManager.SendUseEquipWardrobe((IDurabilityInventoryStack)stack, "unequip");
                    }
                    else
                    {
                        failedToMove++;
                    }
                }
            }
            if (totalToMove > 0 && failedToMove == totalToMove)
            {
                _notifiesController.NotifyInventoryIsFull();
            }
        }

        // PORTED_RVA: 0x50e8b54
        private void OnDressClicked()
        {
            Manager.SoundManager.PlaySound("sounds/other/take_loot");
            var character = Manager.Player.Character;
            int totalToSwap = 0;
            int failedToSwap = 0;
            foreach (EquipmentSetCategoryController categoryController in _categoryControllers)
            {
                InventoryCellController bestCellController = categoryController.BestStackCell;
                IInventoryStack stack = bestCellController.CellModel.Stack;
                if (stack == null)
                {
                    continue;
                }
                IInventoryCell equipCell = FindEquipInventoryCell(stack);
                if (equipCell == null || CheaterHatCheck(equipCell))
                {
                    continue;
                }
                InventoryCellController equipCellController = _inventoryUiController.InventoryViewModel.Slots[equipCell];
                bool canAddEquip = character.Equip.CheckAddStack(stack);
                bool canDrag = bestCellController.Inventories.CheckDragItemTo(
                    bestCellController.InventoryIndex,
                    bestCellController.InventoryCell,
                    equipCellController.Inventories,
                    equipCellController.InventoryIndex,
                    equipCellController.InventoryCell);
                if (equipCell.IsEmpty())
                {
                    if (canAddEquip && canDrag)
                    {
                        bestCellController.Inventories.DragItemTo(
                            bestCellController.InventoryIndex,
                            bestCellController.InventoryCell,
                            equipCellController.Inventories,
                            equipCellController.InventoryIndex,
                            equipCellController.InventoryCell);
                        Manager.AnalyticsManager.SendUseEquipWardrobe((IDurabilityInventoryStack)stack, "equip");
                    }
                    continue;
                }
                if (!character.Equip.CheckRemoveStack(equipCellController.InventoryIndex, equipCellController.InventoryCell))
                {
                    continue;
                }
                totalToSwap++;
                if (character.Inventories.CheckAddStack(equipCell.Stack) && character.Inventories.Add(equipCell.Stack).Result)
                {
                    character.Equip.RemoveStack(equipCellController.InventoryIndex, equipCellController.InventoryCell);
                    bestCellController.Inventories.DragItemTo(
                        bestCellController.InventoryIndex,
                        bestCellController.InventoryCell,
                        equipCellController.Inventories,
                        equipCellController.InventoryIndex,
                        equipCellController.InventoryCell);
                    Manager.AnalyticsManager.SendUseEquipWardrobe((IDurabilityInventoryStack)stack, "equip");
                }
                else
                {
                    failedToSwap++;
                }
            }
            if (totalToSwap > 0 && failedToSwap == totalToSwap)
            {
                _notifiesController.NotifyInventoryIsFull();
            }
            _buttonsHandler.UpdateButtons();
        }

        // PORTED_RVA: 0x50e8a28
        private bool CheckSet(IInventoryStack stack)
        {
            if (stack == null)
            {
                return false;
            }
            SetDescription selectedSet = _equipmentSetSelection.Item;
            if (!Manager.References.EquipSets.TryGetSet(stack.Id, out SetDescription set))
            {
                return false;
            }
            return selectedSet == null || selectedSet.Id == set.Id;
        }

        // PORTED_RVA: 0x50e9748
        private bool CheaterHatCheck(IInventoryCell cell)
        {
            if (!Manager.Player.IsNHats)
            {
                return false;
            }
            return cell.Stack.Id == "cheater_hat";
        }

        // PORTED_RVA: 0x50e7d84
        private IInventoryCell FindEquipInventoryCell(IInventoryStack inventoryStack)
        {
            var stackDescription = inventoryStack.GetDescription();
            string stackId = stackDescription.Id;
            TagInventoryCell bestCell = null;
            int bestPriority = -1;
            foreach (KeyValuePair<string, TagInventoryCell> pair in DialogsController.SceneController.CharacterModelView.Equip)
            {
                TagInventoryCell cell = pair.Value;
                if (cell.CheckPlaceStack() && stackDescription.Tags.Contains(cell.Tag))
                {
                    int priority = cell.GetPriority(stackId);
                    if (priority > bestPriority)
                    {
                        bestPriority = priority;
                        bestCell = cell;
                    }
                }
            }
            return bestCell;
        }

        // PORTED_RVA: 0x50e98ac
        private void OnStackRemoved(IInventoryCell arg1, IInventoryStack arg2)
        {
            DelayedUpdateButtonsInteractable();
            if (_inventories.IsEmpty())
            {
                _equipmentSetSelection.Item = null;
                _container.BestSetTerm.SetTerm(_description.DefaultBestSetTerm);
            }
        }

        // PORTED_RVA: 0x50e9a5c
        private void OnStackAdded(IInventoryCell arg1, IInventoryStack arg2)
        {
            DelayedUpdateButtonsInteractable();
            if (_equipmentSetSelection.Item == null)
            {
                UpdateCurrentSet();
            }
        }

        // PORTED_RVA: 0x50e9ac0
        private void OnCharacterStackChanged(IInventoryCell arg1, IInventoryStack arg2)
        {
            DelayedUpdateButtonsInteractable();
        }

        // PORTED_RVA: 0x50e99b4
        private async void DelayedUpdateButtonsInteractable()
        {
            await AsyncExtensions.WaitForFrames(1);
            UpdateButtonsInteractable();
        }

        // PORTED_RVA: 0x50e7140
        private void UpdateButtonsInteractable()
        {
            Dictionary<string, TagInventoryCell> taggedEquip = Manager.Player.Character.TaggedEquip;
            bool anyEquipped = _categoryControllers.Aggregate(false, (current, controller) => current || !taggedEquip[controller.Tag].IsEmpty());
            bool isStorageEmpty = _inventories.IsEmpty();
            _container.UndressButton.interactable = anyEquipped;
            _container.DressButton.interactable = !isStorageEmpty;
        }

        // PORTED_RVA: 0x50e62d4
        private void UpdateCurrentSet()
        {
            string term = _description.DefaultBestSetTerm;
            SetDescription foundSet = null;
            foreach (IInventoryCell cell in _inventories.Cells)
            {
                if (!cell.IsEmpty() && Manager.References.EquipSets.TryGetSet(cell.Stack.Id, out SetDescription set))
                {
                    foundSet = set;
                    term = foundSet.Name;
                    break;
                }
            }
            _equipmentSetSelection.Item = foundSet;
            _container.BestSetTerm.Term = term;
        }

        // PORTED_RVA: 0x50e6824
        private void InitInventories(IInventories inventories)
        {
            _lastCellViewIndex = 0;
            for (int i = 0; i < inventories.InventoryParts.Count; i++)
            {
                IInventory inventory = _inventories.InventoryParts[i];
                if (inventory.Description.IsVisible)
                {
                    InitInventoryCells(inventory, i);
                }
            }
        }

        // PORTED_RVA: 0x50e9ac4
        private void InitInventoryCells(IInventory inventory, int inventoryIndex)
        {
            for (int i = 0; i < inventory.Cells.Count; i++)
            {
                IInventoryCell cell = inventory.Cells[i];
                InventoryCellController cellController;
                if (_lastCellViewIndex < _container.Cells.Count)
                {
                    cellController = _container.Cells[_lastCellViewIndex];
                }
                else
                {
                    GameObject prefab = Manager.LoadManager.GetLoader(LoaderType.Other).Get<GameObject>("prefab/SingleInventoryCell");
                    GameObject instance = Instantiate(prefab, _container.CellsInitRoot);
                    cellController = instance.GetComponent<InventoryCellController>();
                    _container.Cells.Add(cellController);
                }
                if (cellController != null)
                {
                    TagInventoryCellDescription tagDescription = (TagInventoryCellDescription)cell.Description;
                    if (!_tagsCellsDictionary.TryGetValue(tagDescription.Tag, out List<InventoryCellController> list))
                    {
                        list = new List<InventoryCellController>();
                        _tagsCellsDictionary.Add(tagDescription.Tag, list);
                    }
                    list.Add(cellController);
                    cellController.Init(Manager, _inventoryUiController.InventoryViewModel, _inventories, cell, inventoryIndex, i, 25);
                    cellController.SetActive(true);
                    _cellsList.Add(cellController);
                    _inventoryUiController.InventoryViewModel.AddSlot(cell, cellController);
                }
                _lastCellViewIndex++;
            }
        }

        // PORTED_RVA: 0x50e6a24
        private void ActivateCells()
        {
            foreach (InventoryCellController cellController in _container.Cells.Where(cellController => cellController != null))
            {
                cellController.SetActive(cellController.IsInitialized);
            }
        }

        // PORTED_RVA: 0x50e7870
        private void DisposeInventoryCells()
        {
            _tagsCellsDictionary.Clear();
            foreach (InventoryCellController cellController in _cellsList)
            {
                _inventoryUiController.InventoryViewModel.RemoveSlot(cellController.CellModel);
                cellController.SetActive(false);
                cellController.Dispose();
            }
            _cellsList.Clear();
        }

        // PORTED_RVA: 0x50e5f34
        private void ButtonHandlerDispose()
        {
            if (_buttonsHandler != null)
            {
                _buttonsHandler.Dispose();
                _buttonsHandler = null;
            }
        }

        // PORTED_RVA: 0x50ea100
        protected override GameObject GetRoot()
        {
            return _container.Root;
        }

        // PORTED_RVA: 0x50ea118
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x50ea120
        public void OnCancel(BaseEventData eventData)
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x50ea128
        public EquipmentSetStorageDialog()
        {
        }
    }
}

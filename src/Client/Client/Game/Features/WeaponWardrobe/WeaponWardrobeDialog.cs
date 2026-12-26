// PORTED_CLASS: Client.Game.Features.WeaponWardrobe.WeaponWardrobeDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Linq;
using Extensions;

namespace Client.Game.Features.WeaponWardrobe
{
    public class WeaponWardrobeDialog : global::Assets.Core.Game.Dialogs.DialogController, global::UnityEngine.EventSystems.ICancelHandler, global::UnityEngine.EventSystems.IEventSystemHandler
    {
        public global::Assets.Core.Game.Battle.Gui.InventoryUI.InventoryUiController InventoryUiController;
        private readonly global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<int> _tabGroupSelection = new global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<int>();
        private readonly global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.Weapon.WeaponDescription> _weaponSelection = new global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.Weapon.WeaponDescription>();
        private readonly global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController> _cellsList = new global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController>();
        private readonly global::System.Collections.Generic.List<global::Client.Game.Features.WeaponWardrobe.WeaponWardrobeTabGroupController> _tabGroupControllers = new global::System.Collections.Generic.List<global::Client.Game.Features.WeaponWardrobe.WeaponWardrobeTabGroupController>();
        private global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController>[] _inventoryGroups;
        private global::Client.Game.Features.WeaponWardrobe.WeaponWardrobeContainer _container;
        private int _lastCellViewIndex;
        private global::Assets.Core.Models.InventoryModels.IInventories _inventories;
        private global::Client.Game.Features.WeaponWardrobe.WeaponDialogButtonsHandler _buttonsHandler;
        private global::Assets.Core.Game.Dialogs.Inventory.IBuildingButtonController _gradeButtonController;
        private global::Client.Game.Features.WeaponWardrobe.WeaponWardrobeNotifiesController _notifiesController;
        private global::System.Collections.Generic.List<string> _availableWeapons = new global::System.Collections.Generic.List<string>();

        public override string DialogId
        {
            // PORTED_RVA: 0x511790c
            get => "weapon_storage";
        }

        // PORTED_RVA: 0x511794c
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x5117950
        protected override global::UnityEngine.GameObject GetRoot()
        {
            return _container.Root;
        }

        // PORTED_RVA: 0x5117968
        protected override void OnShow()
        {
            _container = InventoryUiController.Container.Get<global::Client.Game.Features.WeaponWardrobe.WeaponWardrobeContainer>("weapon_storage");
            InventoryUiController.Show();
            InventoryUiController.Container.CloseButton.onClick.AddListener(CloseDialog);
            InventoryUiController.Container.InventoryUiGo.SetActive(true);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(true);
            _container.Root.SetActive(true);
            _inventories = GetParam<global::Assets.Core.Models.InventoryModels.IInventories>("inventories");
            _availableWeapons = GetDialogParam<global::System.Collections.Generic.List<string>>("weapons");
            _container.Title.text = GetParam<string>("title_label");

            global::Assets.Core.Game.Dialogs.Inventory.InventoryButtonsHandlerLootInventoriesParams lootParams = new global::Assets.Core.Game.Dialogs.Inventory.InventoryButtonsHandlerLootInventoriesParams(_inventories, false, false, false, false);
            _buttonsHandler = new global::Client.Game.Features.WeaponWardrobe.WeaponDialogButtonsHandler(
                Manager,
                DialogsController.SceneController,
                InventoryUiController,
                _weaponSelection,
                _tabGroupSelection,
                CanPlaceStackItemToGroupTab,
                CanPlaceStack,
                _container.TakeAllButton,
                _container.PutAllButton,
                _container.MergeButton,
                lootParams);
            _buttonsHandler.Init();
            InventoryUiController.InventoryViewModel.CurrentDragBegin.Item = null;
            _notifiesController = new global::Client.Game.Features.WeaponWardrobe.WeaponWardrobeNotifiesController(_container.NotifyContainer);
            InitInfoForDialog(_container.InfoButton, Manager.References.GetInfoDialogDescription(DialogDescription.InfoDialogId));
            SetupGradeButton();
            InitInventories();
            InitTabGroups();
            ActivateCells();
            _notifiesController.Activate();
            _tabGroupSelection.Item = 0;
            Attach();
        }

        // PORTED_RVA: 0x5117ed4
        private void SetupGradeButton()
        {
            global::Assets.Core.Game.Battle.Builder.FurnitureStructureController structureController = GetParam<global::Assets.Core.Game.Battle.Builder.FurnitureStructureController>("furniture_structure_controller");
            if (structureController == null)
            {
                _container.UpgradeFurnitureButton.Root.SetSafeActive(false);
                return;
            }

            _gradeButtonController = new global::Assets.Core.Game.Dialogs.Inventory.GradeUpBuildingButtonController(
                Manager,
                InventoryUiController,
                Manager.LocationsManager.Current.BuilderModel,
                structureController.FurnitureBuilding,
                _container.UpgradeFurnitureButton,
                OnBuildingUpgraded);
            _gradeButtonController.Activate();
        }

        // PORTED_RVA: 0x5119014
        private void OnBuildingUpgraded(global::Assets.Core.Models.Builder.Building.IBuilding newBuilding)
        {
            if (!(newBuilding is global::Assets.Core.Models.Builder.Building.IContainerFurnitureBuilding containerBuilding))
            {
                CloseDialog();
                return;
            }

            global::Assets.Core.Game.Battle.BattleController battleController = (global::Assets.Core.Game.Battle.BattleController)DialogsController.SceneController;
            global::System.Collections.Generic.Dictionary<string, object> nextParams = new global::System.Collections.Generic.Dictionary<string, object>(_param);
            nextParams["furniture_structure_controller"] = battleController.BuilderController.GetBuildingController(newBuilding, newBuilding.X, newBuilding.Y);
            nextParams["inventories"] = containerBuilding.Inventories;
            nextParams["title_label"] = global::I2.Loc.LocalizationManager.GetTermTranslation(Manager.References.InventoryStackViews[newBuilding.Id].Name);
            Manager.ModelView.DialogsModel.ShowDialogAsync(new global::Assets.Core.Manager.ModelViews.DialogParams(DialogId, nextParams));
        }

        // PORTED_RVA: 0x51187b4
        private void InitTabGroups()
        {
            int tabCount = global::Client.Game.Features.WeaponWardrobe.WeaponWardrobeInventoryUtility.WardrobeTabCount;
            for (int i = 0; i < tabCount; i++)
            {
                global::Client.Game.Features.WeaponWardrobe.WeaponWardrobeTabGroupController controller = new global::Client.Game.Features.WeaponWardrobe.WeaponWardrobeTabGroupController(
                    Manager,
                    i,
                    _tabGroupSelection,
                    _container.TabGroupContainers[i],
                    _inventoryGroups[i],
                    InventoryUiController);
                _tabGroupControllers.Add(controller);
                controller.Activate();
            }
        }

        // PORTED_RVA: 0x5118104
        private void InitInventories()
        {
            global::Assets.Core.Models.InventoryModels.Inventory.IInventory inventory = _inventories.InventoryParts[0];
            int tabCount = global::Client.Game.Features.WeaponWardrobe.WeaponWardrobeInventoryUtility.WardrobeTabCount;
            int tabSize = global::Client.Game.Features.WeaponWardrobe.WeaponWardrobeInventoryUtility.GetInventorySizeForWardrobe(inventory);
            _inventoryGroups = new global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController>[tabCount];
            for (int i = 0; i < inventory.Cells.Count; i++)
            {
                global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell = inventory.Cells[i];
                global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController cellController;
                if (i < _container.Cells.Count)
                {
                    cellController = _container.Cells[i];
                }
                else
                {
                    global::UnityEngine.GameObject prefab = Manager.LoadManager.GetLoader(global::Assets.Core.Manager.LoaderType.Other).Get<global::UnityEngine.GameObject>("prefab_SingleInventoryCell");
                    cellController = global::UnityEngine.Object.Instantiate(prefab, _container.CellsInitRoot).GetComponent<global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController>();
                    _container.Cells.Add(cellController);
                }

                if (cellController != null)
                {
                    cellController.Init(Manager, InventoryUiController.InventoryViewModel, _inventories, cell, 0, i, 25);
                    cellController.SetActive(true);
                    _cellsList.Add(cellController);
                    int groupIndex = i / tabSize;
                    if (_inventoryGroups[groupIndex] == null)
                    {
                        _inventoryGroups[groupIndex] = new global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController>(tabSize);
                    }

                    _inventoryGroups[groupIndex].Add(cellController);
                    InventoryUiController.InventoryViewModel.AddSlot(cell, cellController);
                }
            }
        }

        // PORTED_RVA: 0x5118970
        private void ActivateCells()
        {
            foreach (global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController cellController in _container.Cells.Where(cellController => cellController != null))
            {
                cellController.SetActive(cellController.IsInitialized);
            }
        }

        // PORTED_RVA: 0x5118d04
        private void Attach()
        {
            InventoryUiController.Container.CloseButton.onClick.AddListener(CloseDialog);
            _inventories.StackRemoved += OnStackRemoved;
            _buttonsHandler.OnSorted += OnSorted;
            _buttonsHandler.OnPutAll += OnTryPutAllItems;
            _buttonsHandler.OnTakeAll += OnTryGetAllItemsFromCurrentTab;
        }

        // PORTED_RVA: 0x51197a0
        private void Detach()
        {
            if (_container != null)
            {
                _buttonsHandler.OnSorted -= OnSorted;
                _buttonsHandler.OnPutAll -= OnTryPutAllItems;
                _buttonsHandler.OnTakeAll -= OnTryGetAllItemsFromCurrentTab;
            }

            if (InventoryUiController != null)
            {
                InventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
            }

            if (_inventories != null)
            {
                _inventories.StackRemoved -= OnStackRemoved;
            }
        }

        // PORTED_RVA: 0x5119b28
        private bool CanPlaceStack(global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack stack)
        {
            return stack != null && _availableWeapons.Contains(stack.Id);
        }

        // PORTED_RVA: 0x5119c04
        private bool CanPlaceStackItemToGroupTab(string stackId, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell oldCell, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell destinationCell)
        {
            if (destinationCell == null)
            {
                return false;
            }

            if (!InventoryUiController.InventoryViewModel.Slots.TryGetValue(destinationCell, out global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController slot) || slot.Inventories != _inventories)
            {
                return true;
            }

            global::Assets.Core.Models.InventoryModels.Inventory.IInventory inventory = _inventories.InventoryParts[0];
            int tabSize = global::Client.Game.Features.WeaponWardrobe.WeaponWardrobeInventoryUtility.GetInventorySizeForWardrobe(inventory);
            int startIndex = (slot.InventoryCell / tabSize) * tabSize;
            int endIndex = startIndex + tabSize;
            int otherCount = 0;
            for (int i = startIndex; i < endIndex; i++)
            {
                global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell = inventory.Cells[i];
                if (cell != null && cell.Stack != null && !cell.Stack.IsEmpty() && cell != oldCell)
                {
                    otherCount++;
                }
            }

            for (int i = startIndex; i < endIndex; i++)
            {
                global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell = inventory.Cells[i];
                if (cell.Stack != null && cell != oldCell && !cell.Stack.IsEmpty() && cell.Stack.Id != stackId)
                {
                    return otherCount <= 1 && !destinationCell.IsEmpty();
                }
            }

            return true;
        }

        // PORTED_RVA: 0x511a30c
        private void OnStackRemoved(global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell arg1, global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack arg2)
        {
            if (_inventories.IsEmpty())
            {
                _weaponSelection.Item = null;
            }
        }

        // PORTED_RVA: 0x511a3e8
        protected override bool OnTryOpenInfoForDialog()
        {
            if (base.OnTryOpenInfoForDialog())
            {
                return true;
            }

            global::System.Collections.Generic.ICollection<object> weapons = GetDialogParam<global::System.Collections.Generic.ICollection<object>>("weapons");
            global::System.Collections.Generic.Dictionary<string, object> dialogParams = new global::System.Collections.Generic.Dictionary<string, object>
            {
                ["content_view"] = "furniture_weapon_wardrobe",
                ["analytics_category"] = "builder",
                ["analytics_action"] = "window_open_weapon_wardrobe",
                ["additional_params"] = weapons
            };
            return Manager.ModelView.DialogsModel.ShowOverlayDialog(new global::Assets.Core.Manager.ModelViews.DialogParams("tutorial_dialog", dialogParams)).Item1;
        }

        // PORTED_RVA: 0x511a648
        private void OnSorted()
        {
            _notifiesController.Notify(GetDialogParam<string>("sort_action_term"));
        }

        // PORTED_RVA: 0x511a6e4
        private void OnTryPutAllItems(bool value)
        {
            bool hasWeaponLeft = false;
            foreach (global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell in Manager.Player.Character.Inventories.Cells)
            {
                if (!cell.IsEmpty() && cell.Stack != null && cell.Stack is global::Assets.Core.Models.InventoryModels.InventoryStack.WeaponInventoryStack)
                {
                    hasWeaponLeft = true;
                    break;
                }
            }

            if (hasWeaponLeft)
            {
                _notifiesController.Notify(GetDialogParam<string>("wardrobe_full_term"));
            }
        }

        // PORTED_RVA: 0x511ac10
        private void OnTryGetAllItemsFromCurrentTab(bool value)
        {
            global::Assets.Core.Models.InventoryModels.Inventory.IInventory inventory = _inventories.InventoryParts[0];
            int tabSize = global::Client.Game.Features.WeaponWardrobe.WeaponWardrobeInventoryUtility.GetInventorySizeForWardrobe(inventory);
            int startIndex = _tabGroupSelection.Item * tabSize;
            int endIndex = startIndex + tabSize;
            for (int i = startIndex; i < endIndex; i++)
            {
                if (!inventory.Cells[i].IsEmpty())
                {
                    _notifiesController.Notify(GetDialogParam<string>("inventory_full_term"));
                    return;
                }
            }
        }

        // PORTED_RVA: 0x511aed8
        protected override void OnHide()
        {
            Detach();
            InnerDispose();
            _container.Root.SetActive(false);
            InventoryUiController.HideWithBackpack();
            ButtonHandlerDispose();
            DisposeGradeButton();
            DisposeTabGroups();
            DisposeInventoryCells();
            _container = null;
        }

        // PORTED_RVA: 0x511af5c
        private void InnerDispose()
        {
            InventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
        }

        // PORTED_RVA: 0x511b264
        private void DisposeInventoryCells()
        {
            foreach (global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController cellController in _cellsList)
            {
                InventoryUiController.InventoryViewModel.RemoveSlot(cellController.CellModel);
                cellController.SetActive(false);
                cellController.Dispose();
            }

            _cellsList.Clear();
        }

        // PORTED_RVA: 0x511b0f4
        private void DisposeTabGroups()
        {
            foreach (global::Client.Game.Features.WeaponWardrobe.WeaponWardrobeTabGroupController tabGroup in _tabGroupControllers)
            {
                tabGroup.Deactivate();
            }

            _tabGroupControllers.Clear();
        }

        // PORTED_RVA: 0x511affc
        private void ButtonHandlerDispose()
        {
            if (_buttonsHandler != null)
            {
                _buttonsHandler.Dispose();
                _buttonsHandler = null;
            }
        }

        // PORTED_RVA: 0x511b038
        private void DisposeGradeButton()
        {
            if (_gradeButtonController != null)
            {
                _gradeButtonController.Deactivate();
                _gradeButtonController = null;
            }
        }

        // PORTED_RVA: 0x511b438
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x511b440
        protected override void OnDispose()
        {
            _notifiesController?.Deactivate();
        }

        // PORTED_RVA: 0x511b454
        public void OnCancel(global::UnityEngine.EventSystems.BaseEventData eventData)
        {
            OnNativeReturn();
        }

        // PORTED_RVA: 0x511b464
        public WeaponWardrobeDialog()
        {
        }
    }
}

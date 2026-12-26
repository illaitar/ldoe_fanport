// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.DragBoxStorage.DragBoxStorageDialog
using System.Collections.Generic;
using Assets.Core.Any.Addressable;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Building.Views;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.DragBoxStorage
{
    public class DragBoxStorageDialog : DialogController
    {
        public InventoryUiController InventoryUiController;
        private DragBoxStorageDialogContainer _container;
        private InventoryButtonsHandler _buttonsHandler;
        private IInventories _inventories;
        private readonly Selection<IInventoryCell> _selection = new Selection<IInventoryCell>();
        private readonly List<DragBoxStorageItemController> _inventoryItemsControllers = new List<DragBoxStorageItemController>();
        private readonly List<GameObject> _instantiatedPrefabs = new List<GameObject>();
        private DragBoxRewardViewResolver _dragBoxRewardViewResolver;
        private FurnitureStructureController _structureController;
        private GradeUpBuildingButtonController _buildingButtonController;
        private LocationModel _locationModel;
        private const string ItemPrefab = "prefab_DragBoxCell";

        // PORTED_RVA: 0x50f279c
        public override string DialogId => "drag_box_storage_dialog";

        // PORTED_RVA: 0x50f27dc
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x50f27e0
        protected override void OnDispose()
        {
            InnerDispose();
        }

        // PORTED_RVA: 0x50f27e4
        private void InnerDispose()
        {
            Detach();
            DisposeInventoryCells();
            DisposeButtonController();
            _buttonsHandler?.Dispose();
            _buttonsHandler = null;
            _container = null;
        }

        // PORTED_RVA: 0x50f2d14
        private void DisposeButtonController()
        {
            if (_locationModel != null)
            {
                _locationModel.BuilderModel.BuilderEventsDispatcher.BuildingUpgraded -= OnBuildingUpgraded;
            }
            if (_buildingButtonController != null)
            {
                _buildingButtonController.Deactivate();
                _buildingButtonController = null;
            }
        }

        // PORTED_RVA: 0x50f2e58
        protected override void OnShow()
        {
            _container = InventoryUiController.Container.Get<DragBoxStorageDialogContainer>(DialogId);
            _container.Root.SetActive(true);
            InventoryDialogOnShow(InventoryUiController);
            _buttonsHandler = new InventoryButtonsHandler(Manager, SceneController, InventoryUiController);
            _locationModel = Manager.LocationsManager.Current;
            _inventories = GetParam<IInventories>("inventories");
            _container.Title.text = GetParam<string>("title_label");
            _container.TitleIcon.sprite = Manager.LoadManager.GetSprite(GetParam<string>("title_icon"));
            _structureController = GetParam<FurnitureStructureController>("furniture_structure_controller");
            _selection.Item = null;
            _dragBoxRewardViewResolver = new DragBoxRewardViewResolver(
                Manager,
                new DragBoxRewardViewSettings(
                    DialogDescription.Params.GetString("reputation_converter_id"),
                    DialogDescription.Params.GetString("reputation_icon_id"),
                    DialogDescription.Params.GetInt("rewards_reputation_state", 1)));
            InitInfoForDialog(_container.InfoButton, Manager.References.GetInfoDialogDescription(DialogDescription.InfoDialogId));
            SetupGradeUpButtonController(_structureController, _structureController.Building);
            InitInventoryCells();
            UpdateTakeButtonInteractable();
            Attach();
        }

        // PORTED_RVA: 0x50f3cd8
        protected override void OnHide()
        {
            _container.Root.SetActive(false);
            InventoryDialogOnHide(InventoryUiController);
            InnerDispose();
        }

        // PORTED_RVA: 0x50f352c
        private void InitInventoryCells()
        {
            GameObject prefab = Manager.LoadManager.GetLoader(LoaderType.Other).Get<GameObject>(ItemPrefab);
            foreach (IInventoryCell cell in _inventories.Cells)
            {
                GameObject instance = Object.Instantiate(prefab, _container.StorageItemsRoot);
                DragBoxStorageItemContainer itemContainer = instance.GetComponent<DragBoxStorageItemContainer>();
                DragBoxStorageItemController itemController = new DragBoxStorageItemController(Manager, itemContainer, cell, _selection, _dragBoxRewardViewResolver);
                itemController.Activate();
                _inventoryItemsControllers.Add(itemController);
                _instantiatedPrefabs.Add(instance);
            }
        }

        // PORTED_RVA: 0x50f2a4c
        private void DisposeInventoryCells()
        {
            foreach (DragBoxStorageItemController itemController in _inventoryItemsControllers)
            {
                itemController.Deactivate();
            }
            _inventoryItemsControllers.Clear();
            foreach (GameObject prefabInstance in _instantiatedPrefabs)
            {
                Object.Destroy(prefabInstance);
            }
            _instantiatedPrefabs.Clear();
        }

        // PORTED_RVA: 0x50f3b18
        private void Attach()
        {
            InventoryUiController.Container.CloseButton.onClick.AddListener(CloseDialog);
            _container.TakeDragBoxButton.onClick.AddListener(OnTakeButtonClick);
            _selection.Selected += OnSelectedItemChanged;
            _container.InfoButton.onClick.AddListener(TryOpenInfoForDialog);
        }

        // PORTED_RVA: 0x50f2848
        private void Detach()
        {
            InventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
            if (_container != null)
            {
                _container.TakeDragBoxButton.onClick.RemoveListener(OnTakeButtonClick);
                _container.InfoButton.onClick.RemoveListener(TryOpenInfoForDialog);
            }
            _selection.Selected -= OnSelectedItemChanged;
        }

        // PORTED_RVA: 0x50f3e54
        private void OnBuildingUpgraded(IBuilding oldBuilding, IBuilding newBuilding)
        {
            if (_structureController == null || _structureController.Building != oldBuilding)
            {
                return;
            }
            SetupGradeUpButtonController(_structureController, newBuilding);
            BattleController battleController = (BattleController)SceneController;
            FurnitureStructureController structureController = battleController.BuilderController.GetBuildingController(newBuilding, newBuilding.X, newBuilding.Y) as FurnitureStructureController;
            StructureView structureView = Manager.References.FurnitureViews[newBuilding.Id];
            InventoryStackView stackView = Manager.References.InventoryStackViews[newBuilding.Id];
            Dictionary<string, object> param = new Dictionary<string, object>
            {
                { "furniture_structure_controller", structureController },
                { "inventories", ((IContainerFurnitureBuilding)newBuilding).Inventories },
                { "title_icon", structureView.LootTitleSprite },
                { "title_label", LocalizationManager.GetTermTranslation(stackView.Name) },
                { "loot_source", structureView.AnalyticsTag }
            };
            Manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams(DialogId, param));
        }

        // PORTED_RVA: 0x50f32e4
        private void SetupGradeUpButtonController(FurnitureStructureController furnitureStructureController, IBuilding building)
        {
            DisposeButtonController();
            if (furnitureStructureController == null)
            {
                return;
            }
            _buildingButtonController = new GradeUpBuildingButtonController(
                Manager,
                InventoryUiController,
                _locationModel.BuilderModel,
                building as IFurnitureBuilding,
                _container.UpgradeFurnitureButton);
            if (_buildingButtonController != null)
            {
                _buildingButtonController.Activate();
            }
            _locationModel.BuilderModel.BuilderEventsDispatcher.BuildingUpgraded += OnBuildingUpgraded;
        }

        // PORTED_RVA: 0x50f4470
        private void OnSelectedItemChanged(Selection<IInventoryCell> self, IInventoryCell oldItem, IInventoryCell newItem)
        {
            UpdateTakeButtonInteractable();
        }

        // PORTED_RVA: 0x50f3ab4
        private void UpdateTakeButtonInteractable()
        {
            _container.TakeDragBoxButton.interactable = _selection.Item != null;
        }

        // PORTED_RVA: 0x50f4474
        private void OnTakeButtonClick()
        {
            if (Manager.LocationsManager.Current == null)
            {
                return;
            }
            string resolverId = DialogDescription.Params.GetString("take_drag_box_resolver_id", "take_storage_drag_box");
            ILocationActionResolver resolver = Manager.References.LocationActionResolversDescriptions[resolverId];
            IContainerFurnitureBuilding building = _structureController.Building as IContainerFurnitureBuilding;
            building.SetSelectedCell(_selection.Item);
            if (resolver.Check(Manager.LocationsManager.Current.BattleContext, Manager.Player.Character, _structureController.Building, new Reasoner()))
            {
                resolver.Resolve(Manager.LocationsManager.Current.BattleContext, Manager.Player.Character, _structureController.Building);
            }
            building.ClearSelectedCell();
            CloseDialog();
        }

        // PORTED_RVA: 0x50f4824
        protected override GameObject GetRoot() => _container.Root;

        // PORTED_RVA: 0x50f483c
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x50f4844
        public DragBoxStorageDialog()
        {
        }
    }
}

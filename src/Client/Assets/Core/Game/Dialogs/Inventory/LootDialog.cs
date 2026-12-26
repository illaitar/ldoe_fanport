// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.LootDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class LootDialog : global::Assets.Core.Game.Dialogs.DialogController, global::UnityEngine.EventSystems.ISubmitHandler, global::UnityEngine.EventSystems.IEventSystemHandler, global::UnityEngine.EventSystems.ICancelHandler
    {
        public global::Assets.Core.Game.Battle.Gui.InventoryUI.InventoryUiController InventoryUiController;
        private string _lootSource;
        private global::Assets.Core.Game.Dialogs.Inventory.InventoryButtonsHandler _buttonsHandler;
        private global::Assets.Core.Models.InventoryModels.IInventories _inventories;
        private global::Assets.Core.Game.Battle.Builder.FurnitureStructureController _furnitureStructureController;
        private global::Assets.Core.Models.Users.LocationModel _locationModel;
        private global::Assets.Core.Game.Dialogs.Inventory.IBuildingButtonController _buildingButtonController;
        private global::Assets.Core.Ecs.System.TimeStackSystem _timeStackSystem;

        public override string DialogId
        {
            // PORTED_RVA: 0x506ada8
            get => "loot";
        }

        public bool ThereIsLoot
        {
            // PORTED_RVA: 0x506ade8
            get => _inventories != null && !_inventories.IsEmpty();
        }

        // PORTED_RVA: 0x506ae9c
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x506aea0
        protected override global::UnityEngine.GameObject GetRoot()
        {
            return InventoryUiController.Container.InventoryUiGo;
        }

        // PORTED_RVA: 0x506aec4
        protected override void OnShow()
        {
            InventoryUiController.Show();
            InventoryUiController.Container.CloseButton.onClick.AddListener(CloseDialog);
            InventoryUiController.Container.InventoryUiGo.SetActive(true);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(true);
            InventoryUiController.Container.LootSlotsController.Container.Root.SetActive(true);
            _locationModel = Manager.LocationsManager.Current;
            _lootSource = GetParam<string>("loot_source");
            _inventories = GetParam<global::Assets.Core.Models.InventoryModels.IInventories>("inventories");
            _timeStackSystem = Manager.Engine.GetSystem<global::Assets.Core.Ecs.System.TimeStackSystem>("time_stack");
            _timeStackSystem.Add(_inventories);
            _timeStackSystem.UpdateImmediate();
            InventoryUiController.Container.LootSlotsController.Init(Manager, _inventories, InventoryUiController.InventoryViewModel);
            var lootParams = new global::Assets.Core.Game.Dialogs.Inventory.InventoryButtonsHandlerLootInventoriesParams(_inventories, true, true, true, true);
            _buttonsHandler = new global::Assets.Core.Game.Dialogs.Inventory.InventoryButtonsHandler(Manager, DialogsController.SceneController, InventoryUiController, lootParams, true, _lootSource);
            _buttonsHandler.ItemDropped += OnItemDropped;
            _buttonsHandler.OnTakeAll += OnTakeAll;
            InventoryUiController.Container.LootTitleLabel.text = GetParam<string>("title_label");
            InventoryUiController.Container.LootTitleIcon.sprite = Manager.LoadManager.GetSprite(GetParam<string>("title_icon"));
            InventoryUiController.Container.LootTitleIcon.SetNativeSize();
            InventoryUiController.Container.LootScroll.verticalNormalizedPosition = 1f;
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(InventoryUiController.Container.ChestGradeUpButton.Root, false);
            _furnitureStructureController = GetParam<global::Assets.Core.Game.Battle.Builder.FurnitureStructureController>("furniture_structure_controller");
            if (_furnitureStructureController != null)
            {
                SetupGradeUpButtonController(_furnitureStructureController, _furnitureStructureController.FurnitureBuilding);
            }
            InfoDialogDescription = GetParam<global::Assets.Core.Game.Features.InfoView.InfoDialogDescription>("info_dialog_description");
            InitInfoForDialog(InventoryUiController.Container.InfoButton, InfoDialogDescription);
            SetupCanPaint(_furnitureStructureController);
        }

        // PORTED_RVA: 0x506b618
        private void SetupGradeUpButtonController(global::Assets.Core.Game.Battle.Builder.FurnitureStructureController furnitureStructureController, global::Assets.Core.Models.Builder.Building.IBuilding building)
        {
            DisposeButtonController();
            if (furnitureStructureController == null)
            {
                return;
            }
            if (furnitureStructureController is global::Assets.Core.Game.Battle.Builder.BuilderChestController chestController
                && chestController.Chest is global::Assets.Core.Models.Builder.Building.ImprovableContainerFurnitureBuilding improvable)
            {
                _buildingButtonController = new global::Assets.Core.Game.Dialogs.Inventory.ImprovableBuildingButtonController(Manager, InventoryUiController, improvable);
            }
            else
            {
                _buildingButtonController = new global::Assets.Core.Game.Dialogs.Inventory.GradeUpBuildingButtonController(Manager, InventoryUiController, _locationModel.BuilderModel, (global::Assets.Core.Models.Builder.Building.IFurnitureBuilding)building, InventoryUiController.Container.ChestGradeUpButton);
            }
            _buildingButtonController?.Activate();
            _locationModel.BuilderModel.BuilderEventsDispatcher.BuildingUpgraded += OnBuildingUpgraded;
        }

        // PORTED_RVA: 0x506b99c
        private void SetupCanPaint(global::Assets.Core.Game.Battle.Builder.FurnitureStructureController furnitureStructureController)
        {
            bool canPaint = false;
            if (furnitureStructureController is global::Assets.Core.Game.Battle.Builder.BuilderChestController chestController)
            {
                var view = Manager.References.FurnitureViews[chestController.FurnitureBuilding.Description.Id];
                InventoryUiController.Container.ChestPaintButton.Button.onClick.AddListener(OnChestPaintClick);
                canPaint = view.CanPaint && DialogsController.SceneController.IsHome;
            }
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(InventoryUiController.Container.ChestPaintButton.Root, canPaint);
        }

        // PORTED_RVA: 0x506be24
        private void OnBuildingUpgraded(global::Assets.Core.Models.Builder.Building.IBuilding oldBuilding, global::Assets.Core.Models.Builder.Building.IBuilding newBuilding)
        {
            if (_furnitureStructureController == null || _furnitureStructureController.Building != oldBuilding)
            {
                return;
            }
            SetupGradeUpButtonController(_furnitureStructureController, newBuilding);
            var battleController = (global::Assets.Core.Game.Battle.BattleController)DialogsController.SceneController;
            var newStruct = (global::Assets.Core.Game.Battle.Builder.FurnitureStructureController)battleController.BuilderController.GetBuildingController(newBuilding, newBuilding.X, newBuilding.Y);
            var view = Manager.References.FurnitureViews[newBuilding.Id];
            var stackView = Manager.References.InventoryStackViews[newBuilding.Id];
            var paramDict = new global::System.Collections.Generic.Dictionary<string, object>();
            paramDict.Add("furniture_structure_controller", newStruct);
            paramDict.Add("inventories", ((global::Assets.Core.Models.Builder.Building.IContainerFurnitureBuilding)newBuilding).Inventories);
            paramDict.Add("inventories_id", ((global::Assets.Core.Models.Builder.Building.ContainerFurnitureBuildingDescription)_furnitureStructureController.FurnitureBuilding.Description).Inventory);
            paramDict.Add("title_icon", view.LootTitleSprite);
            paramDict.Add("title_label", global::I2.Loc.LocalizationManager.GetTranslation(stackView.Name));
            paramDict.Add("loot_source", view.AnalyticsTag);
            paramDict.Add("info_dialog_description", InfoDialogDescription);
            Manager.ModelView.DialogsModel.ShowDialogAsync(new global::Assets.Core.Manager.ModelViews.DialogParams(DialogId, paramDict));
        }

        // PORTED_RVA: 0x506c548
        private void OnChestPaintClick()
        {
            var dialog = Manager.ModelView.DialogsModel.OverlayDialogs.Get<global::Assets.Core.Game.Dialogs.Inventory.ChestRecoloring.ChestRecoloringDialogController>("chest_recoloring");
            dialog.Setup(_furnitureStructureController as global::Assets.Core.Game.Battle.Builder.BuilderChestController);
            dialog.Show();
        }

        // PORTED_RVA: 0x506c638
        private void OnTakeAll(bool result)
        {
            if (_lootSource != "character")
            {
                return;
            }
            if (_inventories.OccupiedCellsCount() != 0)
            {
                return;
            }
            StartCoroutine(DelayedClose());
        }

        // PORTED_RVA: 0x506c72c
        private global::System.Collections.IEnumerator DelayedClose()
        {
            yield return new global::UnityEngine.WaitForSeconds(0.2f);
            CloseDialog();
        }

        // PORTED_RVA: 0x506c7c0
        private void OnItemDropped(global::Assets.Core.Models.InventoryModels.IInventories fromInventories, global::Assets.Core.Models.InventoryModels.IInventories toInventories, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cellfrom, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cellto, string stackId, int amount)
        {
        }

        // PORTED_RVA: 0x506c7c4
        protected override void OnHide()
        {
            StopAllCoroutines();
            InventoryUiController.Hide();
            InventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
            InventoryUiController.Container.ChestPaintButton.Button.onClick.RemoveListener(OnChestPaintClick);
            ButtonsHandlerDispose();
            if (_inventories != null)
            {
                _timeStackSystem?.Remove(_inventories);
            }
            InventoryUiController.Container.LootSlotsController.Dispose();
            DisposeButtonController();
            InventoryUiController.HideTooltip();
            InventoryUiController.Container.InventoryUiGo.SetActive(false);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(false);
            InventoryUiController.Container.LootSlotsController.Container.Root.SetActive(false);
            if (_furnitureStructureController)
            {
                _furnitureStructureController.UpdateView();
            }
        }

        // PORTED_RVA: 0x506bc84
        private void DisposeButtonController()
        {
            if (_buildingButtonController != null)
            {
                _buildingButtonController.Deactivate();
                _buildingButtonController = null;
            }
            _locationModel.BuilderModel.BuilderEventsDispatcher.BuildingUpgraded -= OnBuildingUpgraded;
        }

        // PORTED_RVA: 0x506cbd4
        protected override void OnNativeReturn()
        {
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            DialogsController.HideDialog();
        }

        // PORTED_RVA: 0x506ca4c
        private void ButtonsHandlerDispose()
        {
            if (_buttonsHandler == null)
            {
                return;
            }
            _buttonsHandler.ItemDropped -= OnItemDropped;
            _buttonsHandler.OnTakeAll -= OnTakeAll;
            _buttonsHandler.Dispose();
            _buttonsHandler = null;
        }

        // PORTED_RVA: 0x506cbdc
        protected override void OnDispose()
        {
            StopAllCoroutines();
            InventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
            InventoryUiController.Container.ChestPaintButton.Button.onClick.RemoveListener(OnChestPaintClick);
            if (_inventories != null)
            {
                _timeStackSystem?.Remove(_inventories);
            }
            ButtonsHandlerDispose();
            InventoryUiController.Container.LootSlotsController.Dispose();
        }

        // PORTED_RVA: 0x506cd50
        public void OnSubmit(global::UnityEngine.EventSystems.BaseEventData eventData)
        {
            if (_buttonsHandler == null)
            {
                return;
            }
            if (InventoryUiController.InventoryViewModel.CurrentSelected.Item != null)
            {
                return;
            }
            if (Manager.Context.InputModel.IsSubmitCommited)
            {
                return;
            }
            _buttonsHandler.TakeAll();
            Manager.Context.InputModel.CommitSubmit();
        }

        // PORTED_RVA: 0x506ce04
        public void OnCancel(global::UnityEngine.EventSystems.BaseEventData eventData)
        {
            OnNativeReturn();
        }

        // PORTED_RVA: 0x506ce0c
        public LootDialog()
        {
        }
    }
}

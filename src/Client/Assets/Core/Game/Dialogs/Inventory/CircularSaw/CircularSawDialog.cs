// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.CircularSaw.CircularSawDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Globalization;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.Dialogs.Inventory.Containers;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.Builder;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.Builder.Workbench.View;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using UnityEngine;
using UnityEngine.EventSystems;
using Utils;

namespace Assets.Core.Game.Dialogs.Inventory.CircularSaw
{
    public class CircularSawDialog : DialogController, IWorkbenchDialog
    {
        [SerializeField]
        private InventoryUiController _inventoryUiController;

        private CircularSawDialogContainer _container;
        private InventoryButtonsHandler _buttonsHandler;
        private SkipButtonsHandler _skipButtonsHandler;
        private IInventoryCell _dragBoxCell;
        private IServerCommandModel _commandModel;
        private DragBoxWorkbench _workbench;
        private WorkbenchDragBoxSlotController _dragBoxCellController;
        private WorkbenchDragBoxRecipeController _recipeController;
        private WorkbenchDragBoxButtonsController _buttonsController;
        private WorkbenchDragBoxStatesController _statesController;
        private CircularSawDialogViewDescription _dialogViewDescription;
        private DragBoxRewardViewResolver _dragBoxRewardViewResolver;
        private DragBoxOpenWorkbenchBuilding _furnitureBuilding;
        private IBuilderModel _builderModel;
        private IBuildingButtonController _buildingButtonController;
        private string _location;

        // PORTED_RVA: 0x51469d4
        public IWorkbench Workbench => _workbench;

        // PORTED_RVA: 0x51469dc
        public override string DialogId => "circular_saw_workbench_dialog";

        // PORTED_RVA: 0x5146a1c
        protected override void OnInit()
        {
            _commandModel = Manager.Player.ServerCommandModel;
        }

        // PORTED_RVA: 0x5146a50
        protected override void OnDispose()
        {
            InnerDispose();
        }

        // PORTED_RVA: 0x5146b70
        protected override void OnShow()
        {
            InventoryDialogOnShow(_inventoryUiController);
            _container = _inventoryUiController.Container.Get<CircularSawDialogContainer>(DialogId);
            _container.Root.SetActive(true);
            _workbench = GetParam<DragBoxWorkbench>("workbench");

            IWorkbenchView workbenchView = Manager.References.WorkbenchesView[_workbench.Id];
            InventoryStackView stackView = Manager.References.InventoryStackViews[workbenchView.IconDefaultSprite];
            _container.HeaderLocalize.Term = stackView.Name;

            _dragBoxCell = _workbench.InputInventories.InventoryParts[0].Cells[0];
            _buttonsHandler = new NoDoubleClickPutButtonsHandler(
                Manager,
                SceneController,
                _inventoryUiController,
                new InventoryButtonsHandlerLootInventoriesParams(_workbench.OutputInventories, false, false, false, true));

            _location = GetParam<string>("location");
            _skipButtonsHandler = new SkipButtonsHandler(
                Manager,
                _commandModel,
                _workbench,
                GetParam<string>("uid"),
                _location,
                _container.SkipButtonGo,
                _container.SkipButton,
                _container.AdsButtonContainer);

            _dialogViewDescription = new CircularSawDialogViewDescription(DialogDescription.Params);
            _dragBoxRewardViewResolver = new DragBoxRewardViewResolver(
                Manager,
                new DragBoxRewardViewSettings(
                    _dialogViewDescription.ReputationConverterId,
                    _dialogViewDescription.ReputationIconId,
                    _dialogViewDescription.RewardsReputationState));

            _dragBoxCellController = new WorkbenchDragBoxSlotController(Manager, _dragBoxCell, _container.DragBoxSlotContainer, _dragBoxRewardViewResolver);
            _dragBoxCellController.Activate();

            _recipeController = new WorkbenchDragBoxRecipeController(Manager, _container, _dragBoxCell, _workbench, _inventoryUiController, _dialogViewDescription);
            _recipeController.Activate();

            _furnitureBuilding = GetParam<DragBoxOpenWorkbenchBuilding>("furniture_structure_controller");
            _buttonsController = new WorkbenchDragBoxButtonsController(Manager, _container, _workbench, _buttonsHandler, _dragBoxCell, _furnitureBuilding, _dialogViewDescription);
            _buttonsController.Activate();

            SetupUpgradeButton();

            _statesController = new WorkbenchDragBoxStatesController(_container, _workbench, _dragBoxCell);
            _statesController.Activate();

            _container.LootSlotsController.Init(Manager, _workbench.OutputInventories, _inventoryUiController.InventoryViewModel, 25);
            _container.LootScroll.verticalNormalizedPosition = 1f;

            UpdateView();
            Attach();
        }

        // PORTED_RVA: 0x5148390
        protected override void OnHide()
        {
            InnerDispose();
            InventoryDialogOnHide(_inventoryUiController);
            _container.Root.SetActive(false);
        }

        // PORTED_RVA: 0x5146a54
        private void InnerDispose()
        {
            Detach();
            if (_buttonsHandler != null)
            {
                _buttonsHandler.Dispose();
                _buttonsHandler = null;
            }
            DisposeUpgradeButton();
            _skipButtonsHandler?.Dispose();
            _dragBoxCellController?.Deactivate();
            _recipeController?.Deactivate();
            _buttonsController?.Deactivate();
            _statesController?.Deactivate();
            if (_container != null)
            {
                _container.LootSlotsController.Dispose();
            }
        }

        // PORTED_RVA: 0x5147ef0
        private void Attach()
        {
            _inventoryUiController.Container.CloseButton.onClick.AddListener(CloseDialog);
            _commandModel.OnActionAdded += OnActionAdded;
            _commandModel.OnActionClear += OnActionClear;
            _workbench.Started += OnWorkStarted;
            _workbench.Stopped += OnWorkStopped;
            _workbench.OnUpdate += OnUpdate;
            _inventoryUiController.InventoryViewModel.ScrollDrag.Selected += ScrollDragOnSelected;
            _inventoryUiController.InventoryViewModel.ScrollDragBegin.Selected += ScrollDragBeginOnSelected;
            _inventoryUiController.InventoryViewModel.ScrollDragEnd.Selected += ScrollDragEndOnSelected;
            _buttonsController.OnDragBoxTaken += OnDragBoxTaken;
        }

        // PORTED_RVA: 0x51483d0
        private void Detach()
        {
            _inventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
            _commandModel.OnActionAdded -= OnActionAdded;
            _commandModel.OnActionClear -= OnActionClear;
            if (_workbench != null)
            {
                _workbench.Started -= OnWorkStarted;
                _workbench.Stopped -= OnWorkStopped;
                _workbench.OnUpdate -= OnUpdate;
            }
            _inventoryUiController.InventoryViewModel.ScrollDrag.Selected -= ScrollDragOnSelected;
            _inventoryUiController.InventoryViewModel.ScrollDragBegin.Selected -= ScrollDragBeginOnSelected;
            _inventoryUiController.InventoryViewModel.ScrollDragEnd.Selected -= ScrollDragEndOnSelected;
            if (_buttonsController != null)
            {
                _buttonsController.OnDragBoxTaken -= OnDragBoxTaken;
            }
        }

        // PORTED_RVA: 0x5148b78
        private void OnDragBoxTaken()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x5147b48
        private void SetupUpgradeButton()
        {
            _builderModel = Manager.LocationsManager.Current?.BuilderModel;
            ButtonContainer upgradeButton = _container.UpgradeFurnitureButton;
            if (_furnitureBuilding != null && upgradeButton != null && _builderModel != null)
            {
                _buildingButtonController = new GradeUpBuildingButtonController(Manager, null, _builderModel, _furnitureBuilding, upgradeButton);
                _buildingButtonController.Activate();
                _builderModel.BuilderEventsDispatcher.BuildingUpgraded += OnBuildingUpgraded;
                return;
            }
            if (upgradeButton != null && upgradeButton.gameObject.activeSelf)
            {
                upgradeButton.gameObject.SetActive(false);
            }
        }

        // PORTED_RVA: 0x5148888
        private void DisposeUpgradeButton()
        {
            if (_builderModel != null)
            {
                _builderModel.BuilderEventsDispatcher.BuildingUpgraded -= OnBuildingUpgraded;
                _builderModel = null;
            }
            if (_buildingButtonController != null)
            {
                _buildingButtonController.Deactivate();
                _buildingButtonController = null;
            }
        }

        // PORTED_RVA: 0x5148b80
        private void OnBuildingUpgraded(IBuilding oldBuilding, IBuilding newBuilding)
        {
            if (_furnitureBuilding == null || _furnitureBuilding != oldBuilding)
            {
                return;
            }
            DisposeUpgradeButton();
            if (newBuilding is DragBoxOpenWorkbenchBuilding dragBoxBuilding &&
                dragBoxBuilding.Workbench is DragBoxWorkbench dragBoxWorkbench)
            {
                Dictionary<string, object> dictionary = new Dictionary<string, object>();
                dictionary.Add("workbench", dragBoxWorkbench);
                dictionary.Add("uid", dragBoxBuilding.UId);
                dictionary.Add("furniture_structure_controller", dragBoxBuilding);
                dictionary.Add("location", _location);
                Manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams(DialogId, dictionary));
                return;
            }
            CloseDialog();
        }

        // PORTED_RVA: 0x5148e2c
        private void ScrollDragEndOnSelected(Selection<PointerEventData> self, PointerEventData oldItem, PointerEventData newItem)
        {
            _container.LootScroll.OnEndDrag(newItem);
        }

        // PORTED_RVA: 0x5148e5c
        private void ScrollDragBeginOnSelected(Selection<PointerEventData> self, PointerEventData oldItem, PointerEventData newItem)
        {
            _container.LootScroll.OnBeginDrag(newItem);
        }

        // PORTED_RVA: 0x5148e8c
        private void ScrollDragOnSelected(Selection<PointerEventData> self, PointerEventData oldItem, PointerEventData newItem)
        {
            _container.LootScroll.OnDrag(newItem);
        }

        // PORTED_RVA: 0x5148ebc
        private void OnUpdate()
        {
            if (_workbench.Working)
            {
                UpdateView();
            }
        }

        // PORTED_RVA: 0x5148f18
        private void OnWorkStarted(IWorkbench workbench)
        {
            UpdateView();
        }

        // PORTED_RVA: 0x5148f1c
        private async void OnWorkStopped(IWorkbench workbench)
        {
            await _skipButtonsHandler.UpdateAsync();
        }

        // PORTED_RVA: 0x5147e48
        private async void UpdateView()
        {
            _container.ProgressTimerLabel.text = _workbench.Progress > 0.0
                ? TextHelper.ParsTime(Math.Min((_workbench.GetInverseProgress() + 1.0).Clamp(0.0, double.MaxValue), _workbench.GetRecipeTime()))
                : string.Empty;
            _container.ProgressBar.fillAmount = (float)_workbench.GetClampProgress();
            if (!(await _skipButtonsHandler.UpdateAsync()).SkipByAdsAvailable)
            {
                _container.SkipAmountLabel.text = _workbench.SkipPriceAmount().ToString(CultureInfo.InvariantCulture);
            }
        }

        // PORTED_RVA: 0x5148fc4
        private void OnActionAdded(IClientCommand command)
        {
            if (_container.SkipButton != null)
            {
                _container.SkipButton.interactable = false;
            }
        }

        // PORTED_RVA: 0x514905c
        private async void OnActionClear()
        {
            await _skipButtonsHandler.UpdateAsync();
        }

        // PORTED_RVA: 0x5149104
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x514910c
        protected override GameObject GetRoot()
        {
            return _container.Root;
        }

        // PORTED_RVA: 0x5149124
        public CircularSawDialog()
        {
        }
    }
}

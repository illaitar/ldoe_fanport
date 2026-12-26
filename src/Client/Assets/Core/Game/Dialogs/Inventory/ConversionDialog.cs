// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.ConversionDialog
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Ecs.System;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.Dialogs.Inventory.Containers;
using Assets.Core.Game.Dialogs.Inventory.Conversion;
using Assets.Core.Game.Dialogs.Inventory.Conversion.RecipesDialog;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Models.Builder;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Building.BuildingCommunications;
using Assets.Core.Models.Builder.Building.BuildingCommunications.Description;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.Builder.Workbench.View;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesGetter;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Assets.Core.Models.Users;
using Client.Helpers;
using Extensions;
using I2.Loc;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class ConversionDialog : DialogController, ICancelHandler, IEventSystemHandler, IWorkbenchDialog
    {
        public InventoryUiController InventoryUiController;
        protected IWorkbench _workbench;
        protected ConversionContainer _container;
        private bool _isFuel;
        private IReadOnlyDictionary<string, int> _validFuels;
        private InventoryButtonsHandler _buttonsHandler;
        private InventoryViewModel _inventoryViewModel;
        private ConversionBehaviourBase _conversionBehaviour;
        private IInventory _inputInventory;
        private IInventoryCell _resultCell;
        private IInventoryCell _fuelCell;
        protected ConversionPanelContainer _currentPanel;
        private string _locationId;
        private string _buildingId;
        private UpgradeBuildingProvider _upgradeBuildingProvider;
        private TimeStackSystem _timeStackSystem;
        private IBuilding _buildingModel;
        private IBuilderModel _builderModel;

        // PORTED_RVA: 0x503033c
        public IWorkbench Workbench => _workbench;

        // PORTED_RVA: 0x5030344
        public override string DialogId => "conversion";

        // PORTED_RVA: 0x5030384
        protected override void OnInit()
        {
            _inventoryViewModel = InventoryUiController.InventoryViewModel;
        }

        // PORTED_RVA: 0x50303a0
        protected override GameObject GetRoot()
        {
            return _container.Root;
        }

        // PORTED_RVA: 0x50303b8
        private void OnRecipesButtonClick()
        {
            List<string> recipes = _workbench.Description.Recipes.Keys.ToList();
            IInventoriesGetter inventoriesGetter = Manager.References.InventoriesGetters[_workbench.Description.RecipeInventoriesGetterId].InventoriesGetter;
            ConversionRecipesDialog dialog = Manager.ModelView.DialogsModel.OverlayDialogs.Get<ConversionRecipesDialog>("conversion_recipes");
            dialog.Setup(recipes, _workbench, inventoriesGetter, false, OnUpgradeButtonClick);
            dialog.Show();
        }

        // PORTED_RVA: 0x50307d4
        protected override void OnShow()
        {
            _container = InventoryUiController.Container.Get<ConversionContainer>(DialogId);
            InventoryUiController.Show();
            InventoryUiController.Container.InventoryUiGo.SetActive(true);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(true);
            _container.Root.SetActive(true);

            string playerWorkbenchId = GetParam<string>("player_workbench", string.Empty);
            if (!string.IsNullOrEmpty(playerWorkbenchId) && Manager.Player.Context.References.PlayerWorkbenches.ContainsKey(playerWorkbenchId))
            {
                _workbench = Manager.Player.PlayerWorkbenches.GetOrCreate(playerWorkbenchId);
            }
            else
            {
                _workbench = GetParam<IWorkbench>("workbench");
            }

            _buildingId = GetParam<string>("uid");
            _locationId = GetParam<string>("location");
            _upgradeBuildingProvider = new UpgradeBuildingProvider("ConversionDialog", Manager, _locationId, _buildingId);

            IWorkbenchView workbenchView = Manager.References.WorkbenchesView[_workbench.Id];
            UpdateCurrentPanel(workbenchView);
            InventoryStackView stackView = Manager.References.InventoryStackViews[workbenchView.FurnitureId];
            _container.TitleLabel.text = LocalizationManager.GetTermTranslation(stackView.Name);
            UpdateCommunicationView();

            IInventories inputInventories = _workbench.InputInventories;
            _inputInventory = inputInventories.InventoryParts[0];
            _timeStackSystem = Manager.Engine.GetSystem<TimeStackSystem>("time_stack");
            _timeStackSystem.Add(_workbench.InputInventories);
            _timeStackSystem.UpdateImmediate();

            for (int i = 0; i < _inputInventory.Cells.Count; i++)
            {
                IInventoryCell cell = _inputInventory.Cells[i];
                InventoryCellController controller = _currentPanel.MaterialCells[i];
                controller.Init(Manager, _inventoryViewModel, inputInventories, cell, 0, i);
                controller.SetActive(true);
                _inventoryViewModel.AddSlot(cell, controller);
            }

            for (int i = _inputInventory.Cells.Count; i < _currentPanel.MaterialCells.Count; i++)
            {
                _currentPanel.MaterialCells[i].Container.Root.SetSafeActive(false);
            }

            IInventories outputInventories = _workbench.OutputInventories;
            _resultCell = outputInventories.InventoryParts[0].Cells[0];
            _currentPanel.ResultCell.Init(Manager, _inventoryViewModel, outputInventories, _resultCell, 0, 0);
            _currentPanel.ResultCell.SetActive(true);
            _inventoryViewModel.AddSlot(_resultCell, _currentPanel.ResultCell);

            _isFuel = _workbench.Description.Type == "fuel";
            _currentPanel.FuelCell.SetActive(_isFuel);
            _currentPanel.FuelCell.Container.Root.SetSafeActive(_isFuel);

            IInventories fuelInventories = null;
            if (_isFuel)
            {
                _currentPanel.FuelCell.Container.IconDefaultSprite = Manager.LoadManager.GetSprite(workbenchView.IconDefaultSprite);
                FuelWorkbench fuelWorkbench = (FuelWorkbench)_workbench;
                _validFuels = fuelWorkbench.Description.Fuel;
                fuelInventories = fuelWorkbench.FuelInventories;
                _fuelCell = fuelInventories.InventoryParts[0].Cells[0];
                _currentPanel.FuelCell.Init(Manager, _inventoryViewModel, fuelInventories, _fuelCell, 0, 0);
                _currentPanel.FuelCell.SetActive(true);
                _inventoryViewModel.AddSlot(_fuelCell, _currentPanel.FuelCell);
                _conversionBehaviour = new ConversionFuelBehaviour(
                    Manager,
                    _inventoryViewModel,
                    _container,
                    _currentPanel,
                    _workbench,
                    _inputInventory,
                    _resultCell,
                    _fuelCell,
                    _locationId,
                    _buildingId);
            }
            else
            {
                _conversionBehaviour = new ConversionRegularBehaviour(
                    Manager,
                    _inventoryViewModel,
                    _container,
                    _currentPanel,
                    _workbench,
                    _inputInventory,
                    _resultCell,
                    _locationId,
                    _buildingId);
            }

            _conversionBehaviour.Activate();
            _buttonsHandler = new ConversionButtonsHandler(Manager, SceneController, InventoryUiController, inputInventories, fuelInventories);

            (_, _builderModel, _buildingModel) = UpgradeBuildingHelper.GetBuilderModelAndBuilding(Manager, _locationId, _buildingId);
            bool hasUpgrader = UpgradeBuildingHelper.GetBuildingUpgrader(Manager, _locationId, _buildingId).Item1;
            _container.UpgradeButton.Root.SetSafeActive(hasUpgrader);
            Attach();
        }

        // PORTED_RVA: 0x5031ddc
        protected virtual void UpdateCurrentPanel(IWorkbenchView workbenchView)
        {
            _currentPanel = workbenchView.IsSimple ? _container.SmallPanel : _container.LargePanel;
            _container.SmallPanel.Root.SetSafeActive(workbenchView.IsSimple);
            _container.LargePanel.Root.SetSafeActive(!workbenchView.IsSimple);
        }

        // PORTED_RVA: 0x5031fb0
        private void OnUpgradeButtonClick()
        {
            _upgradeBuildingProvider.ShowUpgradeDialog();
        }

        // PORTED_RVA: 0x5031fc8
        private void OnBuildingUpgraded(IBuilding oldBuilding, IBuilding newBuilding)
        {
            if (_buildingModel == null || _buildingModel != oldBuilding)
            {
                return;
            }

            Dictionary<string, object> param = new Dictionary<string, object>
            {
                { "workbench", newBuilding.GetProperty<IWorkbench>("workbench") },
                { "uid", newBuilding.UId },
                { "location", _locationId }
            };
            Manager.ModelView.DialogsModel.ShowDialogAsync(new Manager.ModelViews.DialogParams(DialogId, param));
        }

        // PORTED_RVA: 0x5032280
        private void OnFuelDragBegin(Selection<IInventoryCell> self, IInventoryCell oldItem, IInventoryCell newItem)
        {
            if (newItem == null || newItem.IsEmpty())
            {
                return;
            }

            if (_validFuels.ContainsKey(newItem.Stack.Id))
            {
                return;
            }

            _currentPanel.FuelCell.ResetHighlight();
        }

        // PORTED_RVA: 0x50324a8
        protected virtual void OnWorkbenchFail()
        {
            IWorkbenchView workbenchView = Manager.References.WorkbenchesView[_workbench.Id];
            string message = LocalizationManager.GetTermTranslation(workbenchView.FailNotificationTerm);
            _container.ShowFailNotification(message);
        }

        // PORTED_RVA: 0x5031974
        private void UpdateCommunicationView()
        {
            if (_container.SupplyConsumerState == null)
            {
                return;
            }

            _container.SupplyConsumerState.State = GetConsumerState();
        }

        // PORTED_RVA: 0x5032674
        private int GetConsumerState()
        {
            if (!Manager.Player.Context.GlobalMap.TryGetLocation(_locationId, out LocationModel location))
            {
                return 0;
            }

            if (!location.BuilderModel.Furnitures.TryGetBuilding(_buildingId, out IBuilding building))
            {
                return 0;
            }

            IEnumerable<BuildingCommunication> disabled = building.BuildingCommunications.GetDisabledConsumerCommunications();
            if (!building.BuildingCommunications.IsConsumer)
            {
                return 0;
            }

            _container.ElectricitySupplyGo.SetSafeActive(false);
            _container.WaterSupplyGo.SetSafeActive(false);

            int state = 0;
            foreach (BuildingCommunication communication in disabled)
            {
                if (communication.Description is ConsumerCommunicationBuildingDescription consumerDescription)
                {
                    string amount = consumerDescription.ConsumeAmount.Generate(Manager.Player, Manager.EntityContext.Arguments).ToString();
                    if (communication.Description.SupplyId == "new_base_supply_electricity")
                    {
                        _container.ElectricitySupplyGo.SetSafeActive(true);
                        _container.ElectricitySupplyAmount.text = amount;
                    }

                    if (communication.Description.SupplyId == "new_base_supply_water")
                    {
                        _container.WaterSupplyGo.SetSafeActive(true);
                        _container.WaterSupplyAmount.text = amount;
                    }

                    state = 1;
                }
            }

            return state;
        }

        // PORTED_RVA: 0x5032fc4
        protected override void OnHide()
        {
            InnerDispose();
            InventoryUiController.Hide();
            InventoryUiController.HideTooltip();
            InventoryUiController.Container.InventoryUiGo.SetActive(false);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(false);
            _container.Root.SetActive(false);
            _container = null;
            _validFuels = null;
        }

        // PORTED_RVA: 0x503337c
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x5033384
        private void ButtonsHandlerDispose()
        {
            if (_buttonsHandler == null)
            {
                return;
            }

            _buttonsHandler.Dispose();
            _buttonsHandler = null;
        }

        // PORTED_RVA: 0x50333c0
        private void ConversionBehaviourDispose()
        {
            if (_conversionBehaviour == null)
            {
                return;
            }

            _conversionBehaviour.Deactivate();
            _conversionBehaviour = null;
        }

        // PORTED_RVA: 0x5033098
        private void InnerDispose()
        {
            Detach();
            ButtonsHandlerDispose();
            if (_workbench != null && _timeStackSystem != null)
            {
                _timeStackSystem.Remove(_workbench.InputInventories);
            }

            for (int i = 0; i < _inputInventory.Cells.Count; i++)
            {
                _inventoryViewModel.RemoveSlot(_inputInventory.Cells[i]);
                _currentPanel.MaterialCells[i].Dispose();
            }

            _inventoryViewModel.RemoveSlot(_resultCell);
            _currentPanel.ResultCell.Dispose();

            if (_isFuel)
            {
                _inventoryViewModel.RemoveSlot(_fuelCell);
                _currentPanel.FuelCell.Dispose();
            }

            ConversionBehaviourDispose();
        }

        // PORTED_RVA: 0x50337b4
        public void OnCancel(BaseEventData eventData)
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x5031a1c
        private void Attach()
        {
            _workbench.StartWorkbenchFail += OnWorkbenchFail;
            _container.UpgradeButton.Button.onClick.AddListener(OnUpgradeButtonClick);
            InventoryUiController.Container.CloseButton.onClick.AddListener(CloseDialog);
            if (_builderModel != null)
            {
                _builderModel.BuilderEventsDispatcher.BuildingUpgraded += OnBuildingUpgraded;
            }

            if (_currentPanel.RecipesButton != null)
            {
                _currentPanel.RecipesButton.onClick.AddListener(OnRecipesButtonClick);
            }

            if (_isFuel)
            {
                _inventoryViewModel.CurrentDragBegin.Selected += OnFuelDragBegin;
            }

            OnAttach();
        }

        // PORTED_RVA: 0x50333f4
        private void Detach()
        {
            _container.UpgradeButton.Button.onClick.RemoveListener(OnUpgradeButtonClick);
            InventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
            if (_builderModel != null)
            {
                _builderModel.BuilderEventsDispatcher.BuildingUpgraded -= OnBuildingUpgraded;
            }

            if (_currentPanel.RecipesButton != null)
            {
                _currentPanel.RecipesButton.onClick.RemoveListener(OnRecipesButtonClick);
            }

            if (_isFuel)
            {
                _inventoryViewModel.CurrentDragBegin.Selected -= OnFuelDragBegin;
            }

            if (_workbench != null)
            {
                _workbench.StartWorkbenchFail -= OnWorkbenchFail;
            }

            OnDetach();
        }

        // PORTED_RVA: 0x50337bc
        protected virtual void OnAttach()
        {
        }

        // PORTED_RVA: 0x50337c0
        protected virtual void OnDetach()
        {
        }

        // PORTED_RVA: 0x50337c4
        protected override void OnDispose()
        {
            if (!InitedController)
            {
                return;
            }

            InnerDispose();
        }

        // PORTED_RVA: 0x50337d4
        public ConversionDialog()
        {
        }
    }
}

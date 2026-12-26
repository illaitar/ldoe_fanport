// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.GramophoneDialog
using System.Collections.Generic;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.Dialogs.Inventory.Containers;
using Assets.Core.Game.Dialogs.Inventory.Conversion;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Extensions;
using I2.Loc;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public sealed class GramophoneDialog : DialogController, ICancelHandler, IEventSystemHandler
    {
        public InventoryUiController InventoryUiController;
        private TrophyContainer _container;
        private BattleController _battleController;
        private InventoryButtonsHandler _buttonsHandler;
        private InventoryViewModel _inventoryViewModel;
        private IInventory _inputInventory;
        private IInventoryCell _fuelCell;
        private ConversionPanelContainer _currentPanel;
        private IDictionary<string, object> _contentView;
        private WorkbenchFurnitureBuilding _building;
        private ConversionBehaviourBase _conversionBehaviour;
        private string _buildingId;
        private string _locationId;
        private IAmount _expiringTimeAmount;
        private IWorkbench _gramophoneWorkbench;

        // PORTED_RVA: 0x504535c
        public override string DialogId => "gramophone_dialog";

        // PORTED_RVA: 0x504539c
        protected override void OnInit()
        {
            _inventoryViewModel = InventoryUiController.InventoryViewModel;
        }

        // PORTED_RVA: 0x50453b8
        protected override void OnShow()
        {
            _container = InventoryUiController.Container.Get<TrophyContainer>("gramophone_dialog");
            string contentId = GetParam<string>("content_id", "gramophone_dialog");
            _contentView = Manager.References.ContentViews[contentId].ParamsNode;
            _battleController = (BattleController)DialogsController.SceneController;

            InventoryUiController.Show();
            InventoryUiController.Container.CloseButton.onClick.AddListener(CloseDialog);
            InventoryUiController.Container.InventoryUiGo.SetActive(true);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(true);
            _container.Root.SetActive(true);

            _building = GetParam<WorkbenchFurnitureBuilding>("building");
            _buildingId = GetParam<string>("uid");
            _locationId = GetParam<string>("location");
            _gramophoneWorkbench = _building.Workbench;
            _currentPanel = _container.LargePanel;
            _container.LargePanel.Root.SetSafeActive(true);
            _container.FuelCellState.State = 1;
            _container.TitleLabel.text = LocalizationManager.GetTranslation(_contentView.GetString("title_name", string.Empty));
            _container.HeadIcon.sprite = Manager.LoadManager.GetSprite(_contentView.GetString("head_icon", string.Empty));
            _container.Description.text = LocalizationManager.GetTranslation(_contentView.GetString("description", string.Empty));
            _container.ProgressTextPannel.SetSafeActive(false);

            IInventories inputInventories = _gramophoneWorkbench.InputInventories;
            _fuelCell = inputInventories.InventoryParts[0].Cells[0];
            _currentPanel.FuelCell.Init(Manager, _inventoryViewModel, inputInventories, _fuelCell, 0, 0);
            _currentPanel.FuelCell.SetActive(true);
            _currentPanel.FuelCell.Container.Root.SetSafeActive(true);
            _currentPanel.FuelCell.Container.IconDefaultSprite = Manager.LoadManager.GetSprite(_contentView.GetString("default_cell_icon", string.Empty));
            _currentPanel.FuelCell.SetEnabled(true);
            _inventoryViewModel.AddSlot(_fuelCell, _currentPanel.FuelCell);

            _inputInventory = _gramophoneWorkbench.InputInventories.InventoryParts[0];
            _conversionBehaviour = new ConversionRegularBehaviour(Manager, InventoryUiController.InventoryViewModel, _container, _currentPanel, _gramophoneWorkbench, _inputInventory, null, _locationId, _buildingId);
            _conversionBehaviour.Activate();
            _buttonsHandler = new InventoryButtonsHandler(Manager, DialogsController.SceneController, InventoryUiController);
            _battleController.Location.BuilderModel.OnRemoveFurniture += OnRemoveFurniture;
        }

        // PORTED_RVA: 0x5045f00
        private void OnRemoveFurniture(IFurnitureBuilding furnitureBuilding, int x, int y, bool usesfx)
        {
            if (_building == furnitureBuilding)
            {
                DialogsController.HideDialog();
            }
        }

        // PORTED_RVA: 0x5045f28
        protected override void OnHide()
        {
            _battleController.Location.BuilderModel.OnRemoveFurniture -= OnRemoveFurniture;
            InnerDispose();
            InventoryUiController.Hide();
            InventoryUiController.HideTooltip();
            InventoryUiController.Container.InventoryUiGo.SetActive(false);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(false);
            InventoryUiController.Container.Get<ConversionContainer>("conversion").Root.SetActive(false);
        }

        // PORTED_RVA: 0x5046100
        private void InnerDispose()
        {
            InventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
            if (_buttonsHandler != null)
            {
                _buttonsHandler.Dispose();
                _buttonsHandler = null;
            }

            foreach (IInventoryCell cell in _inputInventory.Cells)
            {
                _inventoryViewModel.RemoveSlot(cell);
            }

            _inventoryViewModel.RemoveSlot(_fuelCell);
            _currentPanel.FuelCell.Dispose();
            if (_conversionBehaviour != null)
            {
                _conversionBehaviour.Deactivate();
                _conversionBehaviour = null;
            }

            if (_container != null)
            {
                _container.Root.SetSafeActive(false);
                _container = null;
            }

            _battleController = null;
        }

        // PORTED_RVA: 0x504642c
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x5046434
        protected override void OnDispose()
        {
            if (IsShow)
            {
                InnerDispose();
            }
        }

        // PORTED_RVA: 0x5046444
        protected override GameObject GetRoot()
        {
            return _container.Root;
        }

        // PORTED_RVA: 0x504645c
        public void OnCancel(BaseEventData eventData)
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x5046464
        public GramophoneDialog()
        {
        }
    }
}

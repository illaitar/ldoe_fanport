// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.TrophyDialog
using System.Collections.Generic;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.Dialogs.Inventory.Containers;
using Assets.Core.Game.Dialogs.Inventory.Conversion;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.Builder.Workbench.View;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Extensions;
using I2.Loc;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class TrophyDialog : DialogController, ICancelHandler, IEventSystemHandler
    {
        public InventoryUiController InventoryUiController;
        private TrophyContainer _container;
        private BattleController _battleController;
        private InventoryButtonsHandler _buttonsHandler;
        private InventoryViewModel _inventoryViewModel;
        private ConversionBehaviourBase _conversionBehaviour;
        private IInventory _inputInventory;
        private IInventoryCell _fuelCell;
        private ConversionPanelContainer _currentPanel;
        private IDictionary<string, object> _contentView;
        private ShredderBuilding _building;
        private string _buildingId;
        private string _locationId;
        private IAmount _expiringTimeAmount;
        private TotemWorkbench _totemWorkbench;
        private bool _isExpiring;

        // PORTED_RVA: 0x508738c
        public override string DialogId => "trophy";

        // PORTED_RVA: 0x50873cc
        protected override void OnInit()
        {
            _inventoryViewModel = InventoryUiController.InventoryViewModel;
            _contentView = Manager.References.Dialogs["trophy"].Params;
        }

        // PORTED_RVA: 0x5087478
        protected override GameObject GetRoot()
        {
            return _container.Root;
        }

        // PORTED_RVA: 0x5087490
        protected override void OnShow()
        {
            _container = InventoryUiController.Container.Get<TrophyContainer>("trophy");
            _battleController = (BattleController)DialogsController.SceneController;
            InventoryUiController.Show();
            InventoryUiController.Container.CloseButton.onClick.AddListener(CloseDialog);
            InventoryUiController.Container.InventoryUiGo.SetActive(true);
            InventoryUiController.Container.LootSlotsController.Container.Root.SetActive(true);
            _container.Root.SetActive(true);
            _building = GetParam<ShredderBuilding>("building");
            _buildingId = GetParam<string>("uid");
            _locationId = GetParam<string>("location");
            _totemWorkbench = _building.Workbench;
            IWorkbenchView workbenchView = Manager.References.WorkbenchesView[_totemWorkbench.Id];
            _currentPanel = _container.SmallPanel;
            _container.SmallPanel.Root.SetSafeActive(true);
            InventoryStackView stackView = Manager.References.InventoryStackViews[workbenchView.FurnitureId];
            _container.TitleLabel.text = LocalizationManager.GetTranslation(stackView.Name);
            IDictionary<string, object> node = _contentView.GetNode(stackView.Id);
            _container.HeadIcon.sprite = Manager.LoadManager.GetSprite(node.GetString("head_icon", string.Empty));
            _container.Description.text = LocalizationManager.GetTranslation(node.GetString("description", string.Empty));
            _container.FuelCellState.State = 0;
            _fuelCell = _totemWorkbench.FuelInventories.InventoryParts[0].Cells[0];
            _currentPanel.FuelCell.Init(Manager, _inventoryViewModel, _totemWorkbench.FuelInventories, _fuelCell, 0, 0);
            _currentPanel.FuelCell.SetActive(true);
            _currentPanel.FuelCell.Container.Root.SetSafeActive(true);
            _currentPanel.FuelCell.Container.IconDefaultSprite = Manager.LoadManager.GetSprite(node.GetString("window_icon", string.Empty));
            _currentPanel.FuelCell.SetEnabled(true);
            _inventoryViewModel.AddSlot(_fuelCell, _currentPanel.FuelCell);
            _inputInventory = _totemWorkbench.InputInventories.InventoryParts[0];
            _conversionBehaviour = new TrophyFuelBehaviour(Manager, _inventoryViewModel, _container, _currentPanel, _totemWorkbench, _inputInventory, null, _fuelCell, _locationId, _buildingId, node.GetBool("use_timer", true));
            _conversionBehaviour.Activate();
            _buttonsHandler = new InventoryButtonsHandler(Manager, DialogsController.SceneController, InventoryUiController);
            _battleController.Location.BuilderModel.OnRemoveFurniture += OnRemoveFurniture;
            string expiringAmountId = node.GetString("expiring_time_amount_id", string.Empty);
            _isExpiring = node.GetBool("is_expiring", true);
            _expiringTimeAmount = Manager.References.Amounts[expiringAmountId].Amount;
            Manager.ModelView.SecondsRate.OnTick += UpdateExpiringProgress;
            UpdateExpiringProgress();
        }

        // PORTED_RVA: 0x508814c
        private void UpdateExpiringProgress()
        {
            _container.ExpiringTime.fillAmount = !_isExpiring ? 1f : GetExpiringAmount();
        }

        // PORTED_RVA: 0x5088188
        private float GetExpiringAmount()
        {
            return 1f - (float)(_totemWorkbench.WorkingTime / _expiringTimeAmount.Generate(Player));
        }

        // PORTED_RVA: 0x508825c
        private void OnRemoveFurniture(IFurnitureBuilding furnitureBuilding, int x, int y, bool usesfx)
        {
            if (_building == furnitureBuilding)
            {
                DialogsController.HideDialog();
            }
        }

        // PORTED_RVA: 0x5088284
        protected override void OnHide()
        {
            _battleController.Location.BuilderModel.OnRemoveFurniture -= OnRemoveFurniture;
            InnerDispose();
            Manager.ModelView.SecondsRate.OnTick -= UpdateExpiringProgress;
            InventoryUiController.Hide();
            InventoryUiController.HideTooltip();
            InventoryUiController.Container.InventoryUiGo.SetActive(false);
            InventoryUiController.Container.LootSlotsController.Container.Root.SetActive(false);
            InventoryUiController.Container.Get<ConversionContainer>("conversion").Root.SetActive(false);
        }

        // PORTED_RVA: 0x50884c8
        private void InnerDispose()
        {
            InventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
            ButtonsHandlerDispose();
            for (int i = 0; i < _inputInventory.Cells.Count; i++)
            {
                _inventoryViewModel.RemoveSlot(_inputInventory.Cells[i]);
                _currentPanel.MaterialCells[i].Dispose();
            }
            _inventoryViewModel.RemoveSlot(_fuelCell);
            _currentPanel.FuelCell.Dispose();
            ConversionBehaviourDispose();
            if (_container != null)
            {
                _container.Root.SetSafeActive(false);
                _container = null;
            }
            _battleController = null;
        }

        // PORTED_RVA: 0x508882c
        protected override void OnNativeReturn()
        {
            DialogsController.HideDialog();
        }

        // PORTED_RVA: 0x50887bc
        private void ButtonsHandlerDispose()
        {
            if (_buttonsHandler != null)
            {
                _buttonsHandler.Dispose();
                _buttonsHandler = null;
            }
        }

        // PORTED_RVA: 0x50887f8
        private void ConversionBehaviourDispose()
        {
            if (_conversionBehaviour != null)
            {
                _conversionBehaviour.Deactivate();
                _conversionBehaviour = null;
            }
        }

        // PORTED_RVA: 0x5088834
        protected override void OnDispose()
        {
            if (IsShow)
            {
                InnerDispose();
            }
        }

        // PORTED_RVA: 0x5088844
        public void OnCancel(BaseEventData eventData)
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x508884c
        public TrophyDialog()
        {
        }
    }
}

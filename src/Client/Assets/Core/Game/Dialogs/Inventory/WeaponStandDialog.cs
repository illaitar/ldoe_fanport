// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.WeaponStandDialog
using System.Collections;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.Dialogs.Inventory.Containers;
using Assets.Core.Game.Dialogs.Inventory.Conversion;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Extensions;
using UnityEngine;
using UnityEngine.EventSystems;
using Utils;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class WeaponStandDialog : DialogController, ICancelHandler, IEventSystemHandler
    {
        public InventoryUiController InventoryUiController;
        private WeaponStandContainer _container;
        private InventoryViewModel _inventoryViewModel;
        private InventoryButtonsHandler _buttonsHandler;
        private FuelWorkbench _workbench;
        private string _buildingId;
        private string _locationId;
        private ConversionPanelContainer _currentPanel;
        private IInventory _inputInventory;
        private IInventoryCell _fuelCell;
        private ConversionFuelBehaviour _conversionBehaviour;
        private IInventoryCell _resultCell;
        private Coroutine _updateTimerCoroutine;

        // PORTED_RVA: 0x508b8fc
        public override string DialogId => "weapon_stand";

        // PORTED_RVA: 0x508b8ec
        public void OnCancel(BaseEventData eventData)
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x508b93c
        protected override void OnInit()
        {
            _inventoryViewModel = InventoryUiController.InventoryViewModel;
        }

        // PORTED_RVA: 0x508b958
        protected override void OnShow()
        {
            _container = InventoryUiController.Container.Get<WeaponStandContainer>("weapon_stand");
            InventoryUiController.Show();
            InventoryUiController.Container.CloseButton.onClick.AddListener(CloseDialog);
            InventoryUiController.Container.InventoryUiGo.SetActive(true);
            InventoryUiController.Container.LootSlotsController.Container.Root.SetActive(true);
            _container.Root.SetActive(true);
            _workbench = GetParam<FuelWorkbench>("workbench");
            _buildingId = GetParam<string>("uid");
            _locationId = GetParam<string>("location");
            _currentPanel = _container.ConversionPanel;
            _inputInventory = _workbench.InputInventories.InventoryParts[0];
            int i = 0;
            for (; i < _inputInventory.Cells.Count; i++)
            {
                IInventoryCell cell = _inputInventory.Cells[i];
                InventoryCellController controller = _currentPanel.MaterialCells[i];
                controller.Init(Manager, _inventoryViewModel, _workbench.InputInventories, cell, 0, i);
                controller.SetActive(true);
                _inventoryViewModel.AddSlot(cell, controller);
            }
            for (; i < _currentPanel.MaterialCells.Count; i++)
            {
                _currentPanel.MaterialCells[i].Container.Root.SetSafeActive(false);
            }
            _currentPanel.FuelCell.Container.Root.SetSafeActive(true);
            _fuelCell = _workbench.FuelInventories.InventoryParts[0].Cells[0];
            _currentPanel.FuelCell.Init(Manager, _inventoryViewModel, _workbench.FuelInventories, _fuelCell, 0, 0);
            _inventoryViewModel.AddSlot(_fuelCell, _currentPanel.FuelCell);
            _currentPanel.FuelCell.SetActive(true);
            _resultCell = _workbench.OutputInventories.InventoryParts[0].Cells[0];
            _conversionBehaviour = new ConversionFuelBehaviour(Manager, _inventoryViewModel, _container.ConversionContainer, _currentPanel, _workbench, _inputInventory, _resultCell, _fuelCell, _locationId, _buildingId);
            _conversionBehaviour.Activate();
            _buttonsHandler = new ConversionButtonsHandler(Manager, DialogsController.SceneController, InventoryUiController, _workbench.InputInventories, _workbench.FuelInventories);
            ActivateTimer();
        }

        // PORTED_RVA: 0x508c294
        private void ActivateTimer()
        {
            _container.TimerLabel.text = string.Empty;
            _container.TimerGO.SetSafeActive(true);
            if (_updateTimerCoroutine == null)
            {
                _updateTimerCoroutine = StartCoroutine(UpdateTimer());
            }
        }

        // PORTED_RVA: 0x508c348
        protected override GameObject GetRoot()
        {
            return _container.Root;
        }

        // PORTED_RVA: 0x508c360
        // PORTED_RVA: 0x508c424
        // PORTED_RVA: 0x508c818
        // PORTED_RVA: 0x508c81c
        // PORTED_RVA: 0x508cd8c
        // PORTED_RVA: 0x508cd94
        // PORTED_RVA: 0x508cdcc
        private IEnumerator UpdateTimer()
        {
            while (true)
            {
                double fuelTime = _workbench.Fuel;
                IInventoryCell fuelCell = _workbench.FuelInventories.InventoryParts[0].Cells[0];
                if (!fuelCell.IsEmpty())
                {
                    int amount = fuelCell.Stack.GetAmount();
                    fuelTime += _workbench.Description.Fuel[fuelCell.Stack.Id] * amount;
                }
                if (fuelTime <= 0.0)
                {
                    _container.TimerLabel.text = string.Empty;
                }
                else
                {
                    _container.TimerLabel.text = fuelTime >= 3600.0 ? TextHelper.ParsTime(fuelTime) : TextHelper.ParsTimeDigits(fuelTime);
                }
                yield return new WaitForSeconds(0.5f);
            }
        }

        // PORTED_RVA: 0x508c3cc
        private void DeactivateTimer()
        {
            _container.TimerGO.SetSafeActive(false);
            if (_updateTimerCoroutine != null)
            {
                StopCoroutine(_updateTimerCoroutine);
            }
            _updateTimerCoroutine = null;
        }

        // PORTED_RVA: 0x508c44c
        protected override void OnHide()
        {
            InnerDispose();
            InventoryUiController.Hide();
            InventoryUiController.HideTooltip();
            InventoryUiController.Container.InventoryUiGo.SetActive(false);
            InventoryUiController.Container.LootSlotsController.Container.Root.SetActive(false);
            _container.Root.SetActive(false);
            _container = null;
        }

        // PORTED_RVA: 0x508c504
        private void InnerDispose()
        {
            InventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
            ButtonsHandlerDispose();
            for (int i = 0; i < _inputInventory.Cells.Count; i++)
            {
                _inventoryViewModel.RemoveSlot(_inputInventory.Cells[i]);
                _currentPanel.MaterialCells[i].Dispose();
            }
            _inventoryViewModel.RemoveSlot(_resultCell);
            _inventoryViewModel.RemoveSlot(_fuelCell);
            _currentPanel.FuelCell.Dispose();
            ConversionBehaviourDispose();
            DeactivateTimer();
        }

        // PORTED_RVA: 0x508c794
        private void ButtonsHandlerDispose()
        {
            if (_buttonsHandler != null)
            {
                _buttonsHandler.Dispose();
                _buttonsHandler = null;
            }
        }

        // PORTED_RVA: 0x508c7d0
        private void ConversionBehaviourDispose()
        {
            if (_conversionBehaviour != null)
            {
                _conversionBehaviour.Deactivate();
                _conversionBehaviour = null;
            }
        }

        // PORTED_RVA: 0x508c804
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x508c80c
        protected override void OnDispose()
        {
        }

        // PORTED_RVA: 0x508c810
        public WeaponStandDialog()
        {
        }
    }
}

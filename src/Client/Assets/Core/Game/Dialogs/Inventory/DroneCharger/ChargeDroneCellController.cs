// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.DroneCharger.ChargeDroneCellController
using System.Collections.Generic;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.PlayerDrone;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.DroneCharger
{
    public class ChargeDroneCellController : ControllerBase
    {
        [SerializeField]
        private ChargeDroneCellContainer _container;
        private GameManager _manager;
        private DroneChargerDialogDescription _description;
        private IMainSceneController _sceneController;
        private InventoryUiController _inventoryUiController;
        private IInventories _targetInventories;
        private IInventoryCell _targetCell;
        private InventoryButtonsHandler _buttonsHandler;
        private bool _oldTargetCellActiveState;
        private PlayerDroneModel _droneModel;

        // PORTED_RVA: 0x50edf7c
        public void Init(GameManager manager, DroneChargerDialogDescription description, IMainSceneController sceneController, InventoryUiController inventoryUiController)
        {
            if (InitedController)
            {
                return;
            }
            CallInited();
            _manager = manager;
            _description = description;
            _sceneController = sceneController;
            _inventoryUiController = inventoryUiController;
            _droneModel = _manager.Player.Drone;
            _targetInventories = _manager.Player.PlayerInventories.Get(_description.InventoryForDrone);
            _targetCell = _targetInventories.InventoryParts[0].Cells[0];
            _buttonsHandler = new InventoryButtonsHandler(
                _manager,
                _sceneController,
                _inventoryUiController,
                new InventoryButtonsHandlerLootInventoriesParams(_targetInventories, false, false, false, true),
                true);
            _container.StackDropController.Init(_manager, _inventoryUiController, new List<string> { _droneModel.CurrentPlayerDroneDescription.DroneStack });
            _container.StackDropController.Locked = false;
            _container.ChargeCell.Init(_manager, _inventoryUiController.InventoryViewModel, _targetInventories, _targetCell, 0, 0);
            _container.ChargeCell.SetTooltipAvailable(false);
            _inventoryUiController.InventoryViewModel.AddSlot(_targetCell, _container.ChargeCell);
            _oldTargetCellActiveState = GetTargetCellActiveState();
            SetTargetCellActiveState(_oldTargetCellActiveState);
            Attach();
        }

        // PORTED_RVA: 0x50ee6d4
        private void Attach()
        {
            _manager.ModelView.SecondsRate.OnTick += OnTick;
            _targetInventories.InventoryChanged += OnTargetInventoryChanged;
            _droneModel.DroneSkipCharge += OnDroneSkipCharge;
        }

        // PORTED_RVA: 0x50ee884
        private void Detach()
        {
            _manager.ModelView.SecondsRate.OnTick -= OnTick;
            _targetInventories.InventoryChanged -= OnTargetInventoryChanged;
            _droneModel.DroneSkipCharge -= OnDroneSkipCharge;
        }

        // PORTED_RVA: 0x50eea34
        private void OnTick()
        {
            UpdateTargetCellActiveSate();
        }

        // PORTED_RVA: 0x50eea6c
        private void OnTargetInventoryChanged(IInventories inventories)
        {
            UpdateTargetCellActiveSate();
        }

        // PORTED_RVA: 0x50eea70
        private void OnDroneSkipCharge()
        {
            UpdateTargetCellActiveSate();
        }

        // PORTED_RVA: 0x50eea38
        private void UpdateTargetCellActiveSate()
        {
            bool state = GetTargetCellActiveState();
            if (_oldTargetCellActiveState == state)
            {
                return;
            }
            _oldTargetCellActiveState = state;
            SetTargetCellActiveState(state);
        }

        // PORTED_RVA: 0x50ee440
        private bool GetTargetCellActiveState()
        {
            if (_targetCell.IsEmpty() || !(_targetCell.Stack is IDurabilityInventoryStack stack))
            {
                return true;
            }
            double minDurability = _description.MinDurabilityForReturn.Generate(_manager.Player, _manager.EntityContext.Arguments);
            return _description.CalcCurrentDurability(_droneModel, stack) >= minDurability;
        }

        // PORTED_RVA: 0x50ee66c
        private void SetTargetCellActiveState(bool state)
        {
            _oldTargetCellActiveState = state;
            _container.ChargeCell.SetActive(state);
            _container.DroneCanvasGroup.alpha = state ? _container.UnlockedDroneAlpha : _container.LockedDroneAlpha;
        }

        // PORTED_RVA: 0x50eea74
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }
            CallDisposed();
            Detach();
            _buttonsHandler.Dispose();
            _container.StackDropController.Dispose();
            _container.ChargeCell.Dispose();
            _inventoryUiController.InventoryViewModel.RemoveSlot(_targetCell);
        }

        // PORTED_RVA: 0x50eeb10
        public ChargeDroneCellController()
        {
        }
    }
}

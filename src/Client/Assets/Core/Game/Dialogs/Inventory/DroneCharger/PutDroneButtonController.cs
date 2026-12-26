// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.DroneCharger.PutDroneButtonController
using System;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.DroneCharger
{
    public class PutDroneButtonController : ControllerBase
    {
        [SerializeField]
        private Button _putButton;
        private CharacterModel _character;
        private DroneChargerDialogDescription _description;
        private IInventoryCell _targetCell;
        private string _droneStackId;

        // PORTED_RVA: 0x50efbe8
        // PORTED_RVA: 0x50efeec
        public event Action ButtonClicked;

        // PORTED_RVA: 0x50ef514
        public void Init(DroneChargerDialogDescription description, CharacterModel character, IInventoryCell targetCell)
        {
            if (InitedController)
            {
                return;
            }
            CallInited();
            _description = description;
            _character = character;
            _targetCell = targetCell;
            _droneStackId = _character.Context.Player.Drone.CurrentPlayerDroneDescription.DroneStack;
            UpdateView();
            Attach();
        }

        // PORTED_RVA: 0x50f0bd8
        private void Attach()
        {
            _character.Inventories.InventoryChanged += OnInventoryChanged;
            _character.Equip.InventoryChanged += OnInventoryChanged;
            _targetCell.Changed += OnTargetCellChanged;
            _putButton.onClick.AddListener(OnButtonClick);
        }

        // PORTED_RVA: 0x50f0e88
        private void Detach()
        {
            _character.Inventories.InventoryChanged -= OnInventoryChanged;
            _character.Equip.InventoryChanged -= OnInventoryChanged;
            _targetCell.Changed -= OnTargetCellChanged;
            _putButton.onClick.RemoveListener(OnButtonClick);
        }

        // PORTED_RVA: 0x50f113c
        private void OnButtonClick()
        {
            ButtonClicked?.Invoke();
        }

        // PORTED_RVA: 0x50f1158
        private void OnTargetCellChanged(IInventoryCell cell)
        {
            UpdateView();
        }

        // PORTED_RVA: 0x50f115c
        private void OnInventoryChanged(IInventories inventories)
        {
            UpdateView();
        }

        // PORTED_RVA: 0x50f0a08
        private void UpdateView()
        {
            bool canPut = (_character.Inventories.Contains(_droneStackId) || _character.Equip.Contains(_droneStackId)) && _targetCell.IsEmpty();
            _putButton.interactable = canPut;
        }

        // PORTED_RVA: 0x50f1160
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }
            CallDisposed();
            Detach();
        }

        // PORTED_RVA: 0x50f1188
        public PutDroneButtonController()
        {
        }
    }
}

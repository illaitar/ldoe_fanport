// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.DroneCharger.DroneChargerDialog
using System.Linq;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.PlayerDrone;
using Framework.Legacy.Core.Either;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.DroneCharger
{
    public class DroneChargerDialog : DialogController
    {
        [SerializeField]
        private InventoryUiController _inventoryUiController;
        private DroneChargerDialogDescription _description;
        private DroneChargerDialogContainer _container;
        private IInventories _droneChargeInventories;
        private IInventoryCell _targetCell;
        private CharacterModel _character;
        private PlayerDroneModel _droneModel;
        private string _droneStackId;

        // PORTED_RVA: 0x50eeb18
        public override string DialogId => "drone_charger_dialog";

        // PORTED_RVA: 0x50eeb58
        protected override GameObject GetRoot() => _container.Root;

        // PORTED_RVA: 0x50eeb70
        protected override void OnInit()
        {
            _description = new DroneChargerDialogDescription(string.Empty, Manager.References.ContentViews["drone_charge_dialog"].ParamsNode);
            _character = Manager.Player.Character;
            _droneChargeInventories = Manager.Player.PlayerInventories.Get(_description.InventoryForDrone);
            _targetCell = _droneChargeInventories.InventoryParts[0].Cells[0];
        }

        // PORTED_RVA: 0x50ef2e8
        protected override void OnShow()
        {
            _droneModel = Manager.Player.Drone;
            _droneStackId = _droneModel.CurrentPlayerDroneDescription.DroneStack;
            _container = _inventoryUiController.Container.Get<DroneChargerDialogContainer>(DialogId);
            _container.Root.SetActive(true);
            _inventoryUiController.Show();
            _inventoryUiController.Container.InventoryUiGo.SetActive(true);
            _inventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(true);
            _container.ChargeDroneCellController.Init(Manager, _description, SceneController, _inventoryUiController);
            _container.PutDroneButtonController.Init(_description, Manager.Player.Character, _targetCell);
            _container.SkipChargeButtonController.Init(Manager, _description, Manager.Player.Character, _targetCell);
            _container.ChargeDroneAnimationsController.Init(Manager, _description);
            Attach();
        }

        // PORTED_RVA: 0x50ef980
        private void Attach()
        {
            _inventoryUiController.Container.CloseButton.onClick.AddListener(CloseDialog);
            _container.PutDroneButtonController.ButtonClicked += OnPutButtonClicked;
            _droneChargeInventories.StackAdded += OnDronePutToCharge;
            _droneChargeInventories.StackRemoved += OnStackRemovedFromCharge;
        }

        // PORTED_RVA: 0x50efc84
        private void Detach()
        {
            _inventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
            _container.PutDroneButtonController.ButtonClicked -= OnPutButtonClicked;
            _droneChargeInventories.StackAdded -= OnDronePutToCharge;
            _droneChargeInventories.StackRemoved -= OnStackRemovedFromCharge;
        }

        // PORTED_RVA: 0x50eff88
        private void OnStackRemovedFromCharge(IInventoryCell cell, IInventoryStack droneStack)
        {
            if (!(droneStack is IDurabilityInventoryStack durabilityStack))
            {
                return;
            }
            if (droneStack.GetDescription().Id != _droneStackId)
            {
                return;
            }
            IEither<bool, IInventoryStack> stackEither = GetStackFromCharacterById(_character, droneStack.Id);
            if (stackEither.IsRight && stackEither.AsRight is IDurabilityInventoryStack rightDurability)
            {
                durabilityStack = rightDurability;
            }
            _droneModel.StopCharge(durabilityStack);
        }

        // PORTED_RVA: 0x50f0484
        private void OnDronePutToCharge(IInventoryCell arg1, IInventoryStack arg2)
        {
            _droneModel.StartCharge();
        }

        // PORTED_RVA: 0x50f0208
        private IEither<bool, IInventoryStack> GetStackFromCharacterById(CharacterModel character, string id)
        {
            if (character.Inventories.Contains(id))
            {
                return new Right<bool, IInventoryStack>(character.Inventories.GetStacksById(id).First());
            }
            if (character.Equip.Contains(id))
            {
                return new Right<bool, IInventoryStack>(character.Equip.GetStacksById(id).First());
            }
            return new Left<bool, IInventoryStack>(false);
        }

        // PORTED_RVA: 0x50f049c
        private void OnPutButtonClicked()
        {
            MoveDroneToChargeCell();
        }

        // PORTED_RVA: 0x50f04a0
        private void MoveDroneToChargeCell()
        {
            IInventoryCell cell = _character.Inventories.GetCellByStackId(_droneStackId) ?? _character.Equip.GetCellByStackId(_droneStackId);
            if (cell == null || !_targetCell.IsEmpty())
            {
                return;
            }
            IInventoryStack stack = cell.Stack;
            cell.Clear();
            _targetCell.Add(stack);
        }

        // PORTED_RVA: 0x50f0790
        protected override void OnHide()
        {
            _container.Root.SetActive(false);
            _inventoryUiController.Hide();
            _inventoryUiController.HideTooltip();
            _inventoryUiController.Container.InventoryUiGo.SetActive(false);
            _inventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(false);
            InnerDispose();
        }

        // PORTED_RVA: 0x50f083c
        private void InnerDispose()
        {
            Detach();
            _container.ChargeDroneCellController.Dispose();
            _container.PutDroneButtonController.Dispose();
            _container.SkipChargeButtonController.Dispose();
            _container.ChargeDroneAnimationsController.Dispose();
        }

        // PORTED_RVA: 0x50f08c0
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x50f08c8
        protected override void OnDispose()
        {
            if (!IsShow)
            {
                return;
            }
            InnerDispose();
        }

        // PORTED_RVA: 0x50f08d8
        public DroneChargerDialog()
        {
        }
    }
}

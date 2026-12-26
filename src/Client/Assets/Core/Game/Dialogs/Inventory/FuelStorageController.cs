// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.FuelStorageController
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.Dialogs.Inventory.Containers.FuelStorage;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryItemBehaviour.FuelBehaviors;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Resources;
using Extensions;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public sealed class FuelStorageController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly IMainSceneController _sceneController;
        private readonly InventoryUiController _inventoryUiController;
        private readonly InventoryViewModel _inventoryViewModel;
        private readonly CharacterModel _characterModel;
        private readonly FuelStorageDialogDescription _description;
        private readonly LimitedResource _fuelResource;
        private readonly FuelStorageDialogContainer _container;
        private readonly IArguments _fuelBehaviourArguments;
        private InventoryButtonsHandler _buttonsHandler;
        private IInventoryCell _fuelCell;
        private IFuelBehaviour _fuelBehaviour;
        private const string SoundsInterfaceFuel = "sounds_interface_fuel";

        // PORTED_RVA: 0x5041c1c
        public FuelStorageController(GameManager manager, InventoryUiController inventoryUiController, IMainSceneController sceneController, FuelStorageDialogDescription description, FuelStorageDialogContainer container, LimitedResource fuelResource, IArguments fuelBehaviourArguments)
        {
            _manager = manager;
            _sceneController = sceneController;
            _inventoryUiController = inventoryUiController;
            _inventoryViewModel = _inventoryUiController.InventoryViewModel;
            _characterModel = _manager.Player.Character;
            _description = description;
            _fuelResource = fuelResource;
            _fuelBehaviourArguments = fuelBehaviourArguments;
            _container = container;
        }

        // PORTED_RVA: 0x5041d24
        protected override void OnActivate()
        {
            _buttonsHandler = new InventoryButtonsHandler(_manager, _sceneController, _inventoryUiController);
            InitFuelCell();
            UpdateView();
            Attach();
        }

        // PORTED_RVA: 0x5041df4
        private void InitFuelCell()
        {
            IInventories inventories = _manager.Player.PlayerInventories.Get(_description.FuelStorageInventoryId);
            _fuelCell = inventories.InventoryParts[0].Cells[0];
            _container.FuelCell.Init(_manager, _inventoryViewModel, inventories, _fuelCell, 0, 0);
            _container.FuelCell.SetActive(true);
            _inventoryViewModel.AddSlot(_fuelCell, _container.FuelCell);
            if (!_fuelCell.IsEmpty())
            {
                CreateFuelBehaviour(_fuelCell.Stack);
            }
        }

        // PORTED_RVA: 0x5042128
        private void UpdateView()
        {
            UpdateFuelAmount();
            UpdateFuelButtons();
        }

        // PORTED_RVA: 0x5042a70
        private void OnFuelResourceChanged(IResource resource, double oldValue, double newValue)
        {
            UpdateView();
        }

        // PORTED_RVA: 0x5042a88
        private void CharacterInventoryChanged(IInventories inventories)
        {
            UpdateFuelButtons();
        }

        // PORTED_RVA: 0x5042a8c
        private void UseFuel()
        {
            _manager.SoundManager.PlaySound("sounds_interface_fuel");
            _fuelBehaviour.Use(_manager.Player, null, 1, _fuelBehaviourArguments);
            UpdateFuelButtons();
        }

        // PORTED_RVA: 0x5042b98
        private void FuelCellOnStackRemoved(IInventoryCell cell, IInventoryStack stack)
        {
            _fuelBehaviour = null;
            UpdateFuelButtons();
        }

        // PORTED_RVA: 0x5042bb8
        private void FuelCellOnStackAdded(IInventoryCell cell, IInventoryStack stack)
        {
            CreateFuelBehaviour(stack);
            UpdateFuelButtons();
        }

        // PORTED_RVA: 0x50424d0
        private void CreateFuelBehaviour(IInventoryStack stack)
        {
            if (!_description.FuelBehaviors.ContainsKey(stack.Id))
            {
                return;
            }

            IDictionary<string, object> node = _description.FuelBehaviors.GetNode(stack.Id);
            _fuelBehaviour = FactoryManager.Factory.Build<IFuelBehaviour>(node.GetString("type", string.Empty), node, stack);
        }

        // PORTED_RVA: 0x50427e4
        private void UpdateFuelAmount()
        {
            double amount = _fuelResource.GetAmount();
            float maximum = _fuelResource.Maximum;
            _container.FuelProgressBar.fillAmount = (float)(amount / maximum);
            _container.FuelAmountText.text = string.Format("{0}/{1}", (int)amount, (int)maximum);
        }

        // PORTED_RVA: 0x5042924
        private void UpdateFuelButtons()
        {
            if (_fuelCell.IsEmpty())
            {
                _container.PourOnButton.interactable = false;
                _container.PourOffButton.interactable = false;
                return;
            }

            bool isAdd = IsAddFuelBehaviour();
            bool available = CheckAvailableToFuel(_manager.Player);
            _container.PourOnButton.interactable = isAdd && available;
            _container.PourOffButton.interactable = available && !isAdd;
        }

        // PORTED_RVA: 0x5042bd4
        private bool IsAddFuelBehaviour()
        {
            return _fuelBehaviour is AddFuelStorageBehaviour;
        }

        // PORTED_RVA: 0x5042c50
        private bool CheckAvailableToFuel(Models.Users.Player selfPlayer)
        {
            return _fuelBehaviour != null && _fuelBehaviour.Check(selfPlayer, null, 1, _fuelBehaviourArguments);
        }

        // PORTED_RVA: 0x5042140
        private void Attach()
        {
            _container.PourOnButton.onClick.AddListener(UseFuel);
            _container.PourOffButton.onClick.AddListener(UseFuel);
            _fuelCell.StackAdded += FuelCellOnStackAdded;
            _fuelCell.StackRemoved += FuelCellOnStackRemoved;
            _fuelResource.AmountChanged += OnFuelResourceChanged;
            _characterModel.Inventories.InventoryChanged += CharacterInventoryChanged;
        }

        // PORTED_RVA: 0x5042d14
        private void Detach()
        {
            _container.PourOnButton.onClick.RemoveListener(UseFuel);
            _container.PourOffButton.onClick.RemoveListener(UseFuel);
            _fuelCell.StackAdded -= FuelCellOnStackAdded;
            _fuelCell.StackRemoved -= FuelCellOnStackRemoved;
            _fuelResource.AmountChanged -= OnFuelResourceChanged;
            if (_characterModel != null)
            {
                _characterModel.Inventories.InventoryChanged -= CharacterInventoryChanged;
            }
        }

        // PORTED_RVA: 0x50430b8
        protected override void OnDeactivate()
        {
            Detach();
            _buttonsHandler.Dispose();
            _container.FuelCell.Dispose();
            _inventoryViewModel.RemoveSlot(_fuelCell);
            _fuelCell = null;
        }
    }
}

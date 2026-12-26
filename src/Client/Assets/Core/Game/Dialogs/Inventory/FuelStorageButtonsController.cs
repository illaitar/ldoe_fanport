// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.FuelStorageButtonsController
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Game.Dialogs.Inventory.Containers.FuelStorage;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryItemBehaviour.FuelBehaviors;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Resources;
using Client.Helpers;
using Extensions;
using I2.Loc;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public sealed class FuelStorageButtonsController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly FuelStorageDialogDescription _description;
        private readonly FuelStorageDialogContainer _container;
        private readonly IBuilding _building;
        private readonly IInventories _playerInventories;
        private readonly ITimer _updateNotifyTimer;
        private readonly LimitedResource _fuelResource;
        private readonly IArguments _fuelBehaviourArguments;
        private readonly IBuilderModel _builderModel;
        private readonly UpgradeBuildingProvider _upgradeBuildingProvider;
        private readonly SimpleCancellationToken _cancellationToken;
        private const string SoundsInterfaceFuel = "sounds_interface_fuel";

        // PORTED_RVA: 0x503f614
        public FuelStorageButtonsController(GameManager manager, FuelStorageDialogDescription description, FuelStorageDialogContainer container, IBuilding building, LimitedResource fuelResource, IArguments fuelBehaviourArguments)
        {
            _manager = manager;
            _description = description;
            _container = container;
            _building = building;
            _playerInventories = _manager.Player.Character.Inventories;
            _updateNotifyTimer = _manager.ModelView.Timers.BuildTimer(0.10000000149011612);
            _fuelResource = fuelResource;
            _fuelBehaviourArguments = fuelBehaviourArguments;
            _builderModel = _manager.EntityContext.Location?.BuilderModel;
            _upgradeBuildingProvider = new UpgradeBuildingProvider("FuelStorageDialog", _manager, _building, _builderModel);
            _cancellationToken = new SimpleCancellationToken();
        }

        // PORTED_RVA: 0x503f890
        protected override void OnActivate()
        {
            UpdateUpgradeButtonVisibility();
            UpdateButtonsInteractable();
            Attach();
        }

        // PORTED_RVA: 0x503fefc
        private void Attach()
        {
            _container.FillAllFuelStacks.onClick.AddListener(OnFillAllFuelStacksClick);
            _container.UseAllFuelStacks.onClick.AddListener(OnUseAllFuelStacksClick);
            _container.UpgradeButton.onClick.AddListener(OnUpgradeButtonClick);
            _playerInventories.InventoryChanged += OnPlayerInventoriesChanged;
            _fuelResource.AmountChanged += OnFuelResourceChanged;
            if (_builderModel != null)
            {
                _builderModel.BuilderEventsDispatcher.OnBuildingUpgraded += OnBuildingUpgraded;
            }
        }

        // PORTED_RVA: 0x5040264
        private void OnFuelResourceChanged(IResource resource, double oldvalue, double newvalue)
        {
            UpdateButtons();
        }

        // PORTED_RVA: 0x5040310
        private void OnPlayerInventoriesChanged(IInventories inventories)
        {
            UpdateButtons();
        }

        // PORTED_RVA: 0x5040268
        private async void UpdateButtons()
        {
            if (!_updateNotifyTimer.IsCompleted)
            {
                _updateNotifyTimer.Restart();
                return;
            }

            _updateNotifyTimer.Restart();
            await _updateNotifyTimer.WaitForCompletion();
            if (!_cancellationToken.IsCancelled)
            {
                UpdateButtonsInteractable();
            }
        }

        // PORTED_RVA: 0x503f8b0
        private void UpdateUpgradeButtonVisibility()
        {
            bool hasUpgrader = _manager.References.BuildingUpgraders.ContainsKey(_building.Description.UpgraderId);
            _container.UpgradeButtonRoot.SetSafeActive(hasUpgrader);
        }

        // PORTED_RVA: 0x503fa28
        private void UpdateButtonsInteractable()
        {
            double fuelAmount = _fuelResource.GetAmount();
            float minFuelPerStack = _fuelResource.Maximum;
            bool hasAddFuel = false;
            bool hasRemoveFuel = false;

            foreach (IInventoryStack stack in _playerInventories.GetStacksByTag<IInventoryStack>(_description.FuelStackTag))
            {
                if (CreateFuelBehaviour(stack, out IFuelBehaviour behaviour) && behaviour != null)
                {
                    if (behaviour is AddFuelStorageBehaviour)
                    {
                        hasAddFuel = true;
                    }
                    else if (behaviour is RemoveFuelStorageBehaviour removeFuel)
                    {
                        hasRemoveFuel = true;
                        if (Math.Abs(removeFuel.FuelPerStack) <= minFuelPerStack)
                        {
                            minFuelPerStack = Math.Abs(removeFuel.FuelPerStack);
                        }
                    }
                }
            }

            _container.UseAllFuelStacks.interactable = hasAddFuel && fuelAmount < _fuelResource.Maximum;
            _container.FillAllFuelStacks.interactable = hasRemoveFuel && minFuelPerStack <= fuelAmount;
        }

        // PORTED_RVA: 0x504062c
        private void OnFillAllFuelStacksClick()
        {
            _manager.SoundManager.PlaySound("sounds_interface_fuel");
            int freeSpace = (int)_fuelResource.GetAmount();
            bool filledAny = false;

            foreach (IInventoryStack stack in _playerInventories.GetStacksByTag<IInventoryStack>(_description.FuelStackTag))
            {
                if (CreateFuelBehaviour(stack, out IFuelBehaviour behaviour) && behaviour is RemoveFuelStorageBehaviour removeFuel)
                {
                    filledAny |= UseFuelFromStorageByStack(stack, removeFuel, ref freeSpace);
                }
            }

            if (!filledAny)
            {
                _container.LabelNotifyController.Show(LocalizationManager.GetTranslation(_description.InventoryFullNotificationMessage));
            }
        }

        // PORTED_RVA: 0x5040b44
        private void OnUseAllFuelStacksClick()
        {
            _manager.SoundManager.PlaySound("sounds_interface_fuel");
            int freeSpace = (int)(_fuelResource.Maximum - _fuelResource.GetAmount());

            foreach (IInventoryStack stack in _playerInventories.GetStacksByTag<IInventoryStack>(_description.FuelStackTag))
            {
                if (CreateFuelBehaviour(stack, out IFuelBehaviour behaviour) && behaviour is AddFuelStorageBehaviour addFuel)
                {
                    UseFuelFromStorageByStack(stack, addFuel, ref freeSpace);
                }
            }
        }

        // PORTED_RVA: 0x5040f7c
        private void OnUpgradeButtonClick()
        {
            _upgradeBuildingProvider.ShowUpgradeDialog();
        }

        // PORTED_RVA: 0x5040f94
        private void OnBuildingUpgraded(IBuilding oldBuilding, IBuilding newBuilding)
        {
            if (_building == null || _building != oldBuilding)
            {
                return;
            }

            Dictionary<string, object> args = new Dictionary<string, object>();
            args.Add("building", newBuilding);
            _manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams("fuel_storage_dialog", args));
        }

        // PORTED_RVA: 0x5040ad4
        private bool UseFuelFromStorageByStack(IInventoryStack stack, ChangeFuelStorageBehaviour fuelBehaviour, ref int freeSpace)
        {
            (int fuelAmount, int outStackAmount) = GetFuelAndOutStackAmount(stack, fuelBehaviour, freeSpace);
            freeSpace -= fuelAmount;
            return fuelBehaviour.Use(_manager.Player, null, outStackAmount, _fuelBehaviourArguments);
        }

        // PORTED_RVA: 0x50410fc
        private ValueTuple<int, int> GetFuelAndOutStackAmount(IInventoryStack stack, ChangeFuelStorageBehaviour fuelBehaviour, int freeSpace)
        {
            int itemFuelStackAmount = (int)Math.Abs(fuelBehaviour.FuelPerStack);
            int maxAmountStackToUse = GetMaxAmountStackToUse(stack, fuelBehaviour, freeSpace, itemFuelStackAmount);
            return new ValueTuple<int, int>(maxAmountStackToUse * itemFuelStackAmount, maxAmountStackToUse);
        }

        // PORTED_RVA: 0x5041200
        private int GetMaxAmountStackToUse(IInventoryStack stack, ChangeFuelStorageBehaviour fuelBehaviour, int freeSpace, int itemFuelStackAmount)
        {
            int amount = stack.GetAmount();
            int maxBySpace = itemFuelStackAmount != 0 ? freeSpace / itemFuelStackAmount : 0;
            if (maxBySpace <= amount)
            {
                amount = maxBySpace;
            }

            int freeOutStackCount = GetFreeOutStackCount(fuelBehaviour, amount);
            if (freeOutStackCount <= amount)
            {
                amount = freeOutStackCount;
            }

            return amount;
        }

        // PORTED_RVA: 0x50412e8
        private int GetFreeOutStackCount(ChangeFuelStorageBehaviour fuelBehaviour, int stackAmount)
        {
            int clampedAmount = stackAmount < 0 ? 0 : stackAmount;
            for (int i = 0; i < clampedAmount; i++)
            {
                if (!fuelBehaviour.Check(_manager.Player, null, i + 1, _fuelBehaviourArguments))
                {
                    return i;
                }
            }

            return clampedAmount;
        }

        // PORTED_RVA: 0x5040314
        private bool CreateFuelBehaviour(IInventoryStack stack, out IFuelBehaviour behaviour)
        {
            if (!_description.FuelBehaviors.ContainsKey(stack.Id))
            {
                behaviour = null;
                return false;
            }

            IDictionary<string, object> node = _description.FuelBehaviors.GetNode(stack.Id);
            behaviour = FactoryManager.Factory.Build<IFuelBehaviour>(node.GetString("type", string.Empty), node, stack);
            return true;
        }

        // PORTED_RVA: 0x5041360
        private void Detach()
        {
            _container.FillAllFuelStacks.onClick.RemoveListener(OnFillAllFuelStacksClick);
            _container.UseAllFuelStacks.onClick.RemoveListener(OnUseAllFuelStacksClick);
            _container.UpgradeButton.onClick.RemoveListener(OnUpgradeButtonClick);
            _playerInventories.InventoryChanged -= OnPlayerInventoriesChanged;
            _fuelResource.AmountChanged -= OnFuelResourceChanged;
            if (_builderModel != null)
            {
                _builderModel.BuilderEventsDispatcher.OnBuildingUpgraded -= OnBuildingUpgraded;
            }
        }

        // PORTED_RVA: 0x50416c8
        protected override void OnDeactivate()
        {
            Detach();
            _cancellationToken.Cancel();
        }
    }
}

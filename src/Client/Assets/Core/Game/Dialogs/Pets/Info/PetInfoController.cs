// PORTED_CLASS: Assets.Core.Game.Dialogs.Pets.Info.PetInfoController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Dialogs.Pets.Info.States;
using Assets.Core.Manager;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Pets.Info
{
    public class PetInfoController : ControllerBase
    {
        [Space]
        public PetInfoContainer Container;

        private string _currentState;
        private GameManager _manager;
        private PetsDialogViewDescription _view;
        private Dictionary<string, PetInfoBase> _petInfoStates;
        private InventoryViewModel _inventoryViewModel;
        private IInventoryCell _selectedCell;
        private PetWorkbench _workbench;
        private bool _isInit;
        private string _buildingId;
        private string _locationId;
        private SkipDogUpgradeCommand _skipDogUpgradeCommand;
        private IServerCommandModel _commandModel;
        private SimpleCancellationToken _skipByAdsCancellationToken;
        private AdsButtonController _adsButtonController;

        // PORTED_RVA: 0x4ee6c1c
        public void Init(
            GameManager manager,
            PetsDialogViewDescription view,
            PetWorkbench workbench,
            InventoryViewModel inventoryViewModel,
            string locationId,
            string buildingId,
            IDictionary<string, object> param)
        {
            _view = view;
            _manager = manager;
            _inventoryViewModel = inventoryViewModel;
            _workbench = workbench;
            _isInit = true;
            _locationId = locationId;
            _buildingId = buildingId;
            InitAdsButton();
            _petInfoStates = new Dictionary<string, PetInfoBase>
            {
                { "pet", new AdultPetInfo(_manager, Container, _view, _workbench, _inventoryViewModel, _adsButtonController, param) },
                { "child_pet", new ChildPetInfo(_manager, Container, _view, _workbench, _inventoryViewModel, _adsButtonController) },
                { "empty", new EmptyPetInfo(_manager, Container, _view, _workbench, _inventoryViewModel, _adsButtonController) }
            };
            _commandModel = manager.Player.ServerCommandModel;
            Attach();
            SetEmptyState();
            Container.ModelRenderer.StartRender(false);
        }

        // PORTED_RVA: 0x4ef03a0
        private void InitAdsButton()
        {
            _skipByAdsCancellationToken = new SimpleCancellationToken();
            _adsButtonController = new AdsButtonController(_manager, Container.AdsButtonContainer, "skip_dog_upgrade");
            _adsButtonController.Activate();
            _adsButtonController.Clicked += OnPressAds;
        }

        // PORTED_RVA: 0x4ef0b10
        private void DisposeAdsButton()
        {
            _adsButtonController.Clicked -= OnPressAds;
            _adsButtonController.Deactivate();
            _skipByAdsCancellationToken.Cancel();
        }

        // PORTED_RVA: 0x4ef0bc0
        private void OnPressSkip()
        {
            if (_selectedCell == null)
            {
                return;
            }

            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            InventoryCellController cellController = _inventoryViewModel.Slots[_selectedCell];
            if (!_workbench.CheckSkipUpgrade(_manager.Player, cellController.InventoryIndex, cellController.InventoryCell))
            {
                var param = new Dictionary<string, object>
                {
                    { "category", "money" }
                };
                _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog("shop", param);
                return;
            }

            if (!_commandModel.IsEmpty)
            {
                return;
            }

            int skipUpgradeAmount = (int)_workbench.GetSkipUpgradeAmount(_manager.Player, cellController.InventoryIndex, cellController.InventoryCell);
            if (skipUpgradeAmount > 0)
            {
                string resourceId = _workbench.GetSkipSyncPriceDescription(_manager.Player).ResourceId;
                ChildPetInventoryStack stack = _workbench.GetInventoryStack(cellController.InventoryIndex, cellController.InventoryCell);
                _skipDogUpgradeCommand = new SkipDogUpgradeCommand(
                    "skip_dog_upgrade",
                    _manager.Player,
                    skipUpgradeAmount,
                    resourceId,
                    _locationId,
                    _buildingId,
                    cellController.InventoryIndex,
                    cellController.InventoryCell,
                    stack.Uid);
                _skipDogUpgradeCommand.OnPetUpgraded += PetUpgraded;
                _commandModel.AddAction(_skipDogUpgradeCommand);
            }
            else if (skipUpgradeAmount == 0)
            {
                PetInventoryStack upgraded = _workbench.UpgradePet(_manager.Player, cellController.InventoryIndex, cellController.InventoryCell);
                PetUpgraded(upgraded);
            }
        }

        // PORTED_RVA: 0x4ef1350
        private void OnPressAds()
        {
            if (_selectedCell == null)
            {
                return;
            }

            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            SkipChildPetTimerByAds(_skipByAdsCancellationToken);
        }

        // PORTED_RVA: 0x4ef13cc
        private async void SkipChildPetTimerByAds(SimpleCancellationToken cancellationToken)
        {
            InventoryCellController cellController = _inventoryViewModel.Slots[_selectedCell];
            _workbench.SetParameters(cellController.InventoryIndex, cellController.InventoryCell);
            if (await _workbench.SkipByAds() && !cancellationToken.IsCancelled)
            {
                _workbench.SkipChildPetTime(cellController.InventoryIndex, cellController.InventoryCell);
                Container.ShowTimerAnimation();
            }
        }

        // PORTED_RVA: 0x4ef1228
        private void PetUpgraded(PetInventoryStack stack)
        {
            if (_skipDogUpgradeCommand != null)
            {
                _skipDogUpgradeCommand.OnPetUpgraded -= PetUpgraded;
                _skipDogUpgradeCommand = null;
            }

            PuppyGrownUpDialog dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<PuppyGrownUpDialog>("puppy_grown_up");
            dialog.SetPet(stack);
            dialog.Show();
            dialog.AnimationPerkAppearance();
        }

        // PORTED_RVA: 0x4ef1490
        private void OnCurrentSelected(Selection<IInventoryCell> self, IInventoryCell oldCell, IInventoryCell newCell)
        {
            _petInfoStates[_currentState].Deactivate();
            if (newCell == null || newCell.IsEmpty())
            {
                SetEmptyState();
                return;
            }

            _currentState = GetCurrentState(newCell);
            _petInfoStates[_currentState].Activate(newCell);
            _selectedCell = newCell;
        }

        // PORTED_RVA: 0x4ef15d0
        private static string GetCurrentState(IInventoryCell newCell)
        {
            return ((IPetInventoryStack)newCell.Stack).Type;
        }

        // PORTED_RVA: 0x4ef0a84
        private void SetEmptyState()
        {
            _currentState = "empty";
            _petInfoStates[_currentState].Activate(null);
        }

        // PORTED_RVA: 0x4ef1744
        private void OnSettingsClick()
        {
            Container.PetInfoSettings.SetVisible(true);
        }

        // PORTED_RVA: 0x4ee8580
        public bool NativeReturn()
        {
            return Container.PetInfoSettings.NativeReturn();
        }

        // PORTED_RVA: 0x4ee84cc
        public void UpdateState()
        {
            if (!_isInit)
            {
                return;
            }

            _petInfoStates[_currentState].UpdateState();
        }

        // PORTED_RVA: 0x4ef17c4
        private void OnActionAdded(IClientCommand command)
        {
            UpdateSkipButton();
        }

        // PORTED_RVA: 0x4ef188c
        private void OnActionClear()
        {
            UpdateSkipButton();
        }

        // PORTED_RVA: 0x4ef17c8
        private void UpdateSkipButton()
        {
            Container.SkipButton.interactable = _commandModel.IsEmpty;
        }

        // PORTED_RVA: 0x4ef07a4
        private void Attach()
        {
            _commandModel.OnActionAdded += OnActionAdded;
            _commandModel.OnActionClear += OnActionClear;
            Container.SettingsButton.onClick.AddListener(OnSettingsClick);
            Container.SkipButton.onClick.AddListener(OnPressSkip);
            _inventoryViewModel.CurrentSelected.Selected += OnCurrentSelected;
        }

        // PORTED_RVA: 0x4ef1890
        private void Detach()
        {
            _commandModel.OnActionAdded -= OnActionAdded;
            _commandModel.OnActionClear -= OnActionClear;
            Container.SettingsButton.onClick.RemoveListener(OnSettingsClick);
            Container.SkipButton.onClick.RemoveListener(OnPressSkip);
            _inventoryViewModel.CurrentSelected.Selected -= OnCurrentSelected;
        }

        // PORTED_RVA: 0x4ef1b74
        public override void Dispose()
        {
            if (!_isInit)
            {
                return;
            }

            Detach();
            _petInfoStates[_currentState].Deactivate();
            Container.ModelRenderer.InterruptRender();
            if (_skipDogUpgradeCommand != null)
            {
                _skipDogUpgradeCommand.OnPetUpgraded -= PetUpgraded;
            }

            Container.PetInfoPerks.Dispose();
            Container.PetInfoSettings.Dispose();
            DisposeAdsButton();
        }

        // PORTED_RVA: 0x4ef1ca8
        public PetInfoController()
        {
        }
    }
}

// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.RepairStation.RepairDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Inventory.RepairStation
{
    public sealed class RepairDialog : global::Assets.Core.Game.Dialogs.DialogController, global::Assets.Core.Game.Dialogs.IWorkbenchDialog
    {
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Battle.Gui.InventoryUI.InventoryUiController _inventoryUiController;
        private global::Assets.Core.Game.Dialogs.Inventory.RepairStation.RepairDialogContainer _container;
        private global::Assets.Core.Models.Arguments.Arguments _arguments;
        private global::Assets.Core.Game.Dialogs.Inventory.RepairStation.RepairDialogViewDescription _viewDescription;
        private global::Assets.Core.Manager.ServerCommands.IServerCommandModel _commandModel;
        private global::Assets.Core.Models.Builder.Workbench.IWorkbench _workbench;
        private string _buildingId;
        private string _locationId;
        private global::Assets.Core.Game.Dialogs.Inventory.InventoryButtonsHandler _inputButtonsHandler;
        private global::Assets.Core.Models.Resources.IResource _singleResource;

        public global::Assets.Core.Models.Builder.Workbench.IWorkbench Workbench
        {
            // PORTED_RVA: 0x50a0a90
            get => _workbench;
        }

        public override string DialogId
        {
            // PORTED_RVA: 0x50a0a98
            get => "repair_dialog";
        }

        // PORTED_RVA: 0x50a0ad8
        protected override void OnInit()
        {
            _commandModel = Manager.Player.ServerCommandModel;
            _arguments = new global::Assets.Core.Models.Arguments.Arguments();
            _arguments.AddEntity("player", Manager.Player);
            _arguments.Set<global::Assets.Core.Models.Entity.IEntity>("location", Manager.EntityContext.Location);
        }

        // PORTED_RVA: 0x50a0bf0
        protected override global::UnityEngine.GameObject GetRoot()
        {
            return _container.Root;
        }

        // PORTED_RVA: 0x50a0c08
        protected override void OnShow()
        {
            _viewDescription = new global::Assets.Core.Game.Dialogs.Inventory.RepairStation.RepairDialogViewDescription(DialogDescription.Params);
            _container = _inventoryUiController.Container.Get<global::Assets.Core.Game.Dialogs.Inventory.RepairStation.RepairDialogContainer>("repair_dialog");
            _container.Root.SetActive(true);
            _inventoryUiController.Show();
            _inventoryUiController.Container.InventoryUiGo.SetActive(true);
            _inventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(true);
            _workbench = GetParam<global::Assets.Core.Models.Builder.Workbench.IWorkbench>("workbench");
            _buildingId = GetParam<string>("uid");
            _locationId = GetParam<string>("location");
            _container.SkipButton.interactable = _commandModel.IsEmpty;
            _container.InputInventory.Init(Manager, _workbench.InputInventories, _inventoryUiController.InventoryViewModel);
            _container.OutputInventory.Init(Manager, _workbench.OutputInventories, _inventoryUiController.InventoryViewModel);
            UpdateInputInventories();
            UpdateOutputInventories();
            var lootParams = new global::Assets.Core.Game.Dialogs.Inventory.InventoryButtonsHandlerLootInventoriesParams(_workbench.InputInventories, false, false, false, true);
            _inputButtonsHandler = new global::Assets.Core.Game.Dialogs.Inventory.InventoryButtonsHandler(Manager, DialogsController.SceneController, _inventoryUiController, lootParams, true, "");
            DialogsController.SceneController.SetEnableFog(false);
            _container.CurrencyPanelState.State = _workbench.Description.UseSyncResources ? 0 : 1;
            if (!_workbench.Description.UseSyncResources)
            {
                SetupSingleResource();
            }
            SetStaticView();
            UpdateWorked();
            Attach();
        }

        // PORTED_RVA: 0x50a1b68
        private void SetupSingleResource()
        {
            _singleResource = Manager.Player.Resources[_viewDescription.SingleSkipResourceId];
            _container.CurrencyIcon.sprite = Manager.LoadManager.GetSprite(_viewDescription.SkipResourceIcon);
            _container.CurrencyLabelAmount.SetText(string.Format("{0}", (int)_singleResource.GetAmount()));
        }

        // PORTED_RVA: 0x50a1d80
        private void SetStaticView()
        {
            _container.DescriptionLabel.text = global::I2.Loc.LocalizationManager.GetTermTranslation(_viewDescription.HeaderDescriptionTerm);
            _container.SkipResourceIcon.sprite = Manager.LoadManager.GetSprite(_viewDescription.SkipResourceIcon);
        }

        // PORTED_RVA: 0x50a2754
        private void OnWorkbenchFail()
        {
            var workbenchView = Manager.References.WorkbenchesView[_workbench.Id];
            var term = global::I2.Loc.LocalizationManager.GetTermTranslation(workbenchView.FailNotificationTerm);
            _container.ShowFailNotification(term);
        }

        // PORTED_RVA: 0x50a29b4
        private void OnSecondsTick()
        {
            if (IsShow)
            {
                UpdateView();
            }
        }

        // PORTED_RVA: 0x50a29c4
        private void UpdateView()
        {
            if (_workbench.InputInventories.IsEmpty() && _workbench.OutputInventories.IsEmpty())
            {
                _container.RepairPanelState.State = 0;
            }
            else
            {
                _container.RepairPanelState.State = _workbench.Working ? 1 : 2;
            }
            UpdateTimeAndSkip();
            if (!_workbench.Description.UseSyncResources && _workbench.Working)
            {
                UpdateSkipButtonStatus(_singleResource.GetAmount());
            }
        }

        // PORTED_RVA: 0x50a3260
        private async void OnSkipButtonClick()
        {
            if (!_commandModel.IsEmpty)
            {
                return;
            }
            var skipAvailability = await _workbench.CheckSkip();
            if (!skipAvailability.PaidSkipAvailable.Item1)
            {
                if (_workbench.Description.UseSyncResources)
                {
                    var args = new global::System.Collections.Generic.Dictionary<string, object>();
                    args.Add("category", "money");
                    Manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog("shop", args);
                }
                return;
            }
            await ProceedWorkbenchSkip();
        }

        // PORTED_RVA: 0x50a3308
        private void OnSingleSkipResourceChanged(global::Assets.Core.Models.Resources.IResource resource, double oldValue, double newValue)
        {
            _container.CurrencyLabelAmount.SetText(string.Format("{0}", (int)newValue));
            UpdateSkipButtonStatus(newValue);
        }

        // PORTED_RVA: 0x50a33c8
        private async global::Framework.Legacy.Core.Awaiter.IAwaiter<bool> ProceedWorkbenchSkip()
        {
            var amount = _workbench.SkipPriceAmount();
            Manager.AnalyticsManager.SendWorkbench(_workbench.Description.AnalyticsCategory, _workbench.Description.AnalyticsSkipAction, _workbench.Description.Id, amount);
            if (amount == 0)
            {
                if (_workbench.CheckAward())
                {
                    await _workbench.Skip();
                }
            }
            else if (_workbench.Description.UseSyncResources)
            {
                var command = new global::Assets.Core.Manager.ServerCommands.SkipWorkbenchCommand("skip_workbench", _workbench, Manager.Player, amount, _locationId, _buildingId);
                _commandModel.AddAction(command);
            }
            else
            {
                PaySingleResource(amount);
                await _workbench.Skip();
            }
            return true;
        }

        // PORTED_RVA: 0x50a3490
        private void PaySingleResource(int amount)
        {
            var resource = Manager.Player.Resources[_workbench.SkipResourceId];
            resource.SetAmount(resource.GetAmount() - amount);
        }

        // PORTED_RVA: 0x50a36b0
        private void OnWorkbenchInventoriesChanged(global::Assets.Core.Models.Builder.Workbench.IWorkbench workbench)
        {
            UpdateInputInventories();
            UpdateOutputInventories();
        }

        // PORTED_RVA: 0x50a36c8
        private void OnDragEnded(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell> selection, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell oldItem, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell newItem)
        {
            if (!_workbench.OutputInventories.IsEmpty())
            {
                return;
            }
            _container.OutputInventory.Container.Cells[0].gameObject.SetActive(false);
        }

        // PORTED_RVA: 0x50a14f8
        private void UpdateInputInventories()
        {
            _container.InputInventory.Container.Cells[0].SetActive(_workbench.OutputInventories.IsEmpty());
            _container.InputInventory.Container.Cells[0].SetRaycastActive(_workbench.InputInventories.IsEmpty());
            TurnOffCellDurabilityBar(_container.InputInventory.Container);
        }

        // PORTED_RVA: 0x50a17a0
        private void UpdateOutputInventories()
        {
            var isEmpty = _workbench.OutputInventories.IsEmpty();
            var cell = _container.OutputInventory.Container.Cells[0];
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(cell.Container.Root, !isEmpty);
            if (!isEmpty)
            {
                cell.gameObject.SetActive(true);
            }
            _workbench.InputInventories.InventoryParts[0].Cells[0].SetAccessible(isEmpty);
            TurnOffCellDurabilityBar(_container.OutputInventory.Container);
        }

        // PORTED_RVA: 0x50a3850
        private static void TurnOffCellDurabilityBar(global::Assets.Core.Game.Dialogs.Inventory.Containers.InventorySlotsContainer slotsContainer)
        {
            foreach (var cell in slotsContainer.Cells)
            {
                global::Extensions.StringExtensionCanvasExtension.SetSafeActive(cell.Container.DurabilityGo, false);
            }
        }

        // PORTED_RVA: 0x50a399c
        private void OnStopped(global::Assets.Core.Models.Builder.Workbench.IWorkbench workbench)
        {
            UpdateWorked();
        }

        // PORTED_RVA: 0x50a39a0
        private void OnStarted(global::Assets.Core.Models.Builder.Workbench.IWorkbench workbench)
        {
            _inventoryUiController.InventoryViewModel.CurrentSelected.Item = null;
            UpdateWorked();
        }

        // PORTED_RVA: 0x50a1e70
        private void UpdateWorked()
        {
            UpdateView();
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_container.SkipButtonGo, _workbench.Working);
            _container.FillAnimationImage.gameObject.SetActive(_workbench.Working);
        }

        // PORTED_RVA: 0x50a3188
        private void UpdateSkipButtonStatus(double curSkipResValue)
        {
            _container.SkipButton.interactable = _workbench.SkipPriceAmount() <= curSkipResValue;
        }

        // PORTED_RVA: 0x50a2e54
        private void UpdateTimeAndSkip()
        {
            _container.TimeLabel.text = _workbench.Working ? global::Utils.TextHelper.ParsTime(_workbench.GetInverseProgress() + 1.0) : string.Empty;
            _container.SkipAmountLabel.text = _workbench.SkipPriceAmount().ToString();
            if (_workbench.Working)
            {
                _container.FillAnimationImage.fillAmount = 1f - (float)_workbench.Progress;
            }
        }

        // PORTED_RVA: 0x50a3a0c
        protected override void OnNativeReturn()
        {
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            CloseDialog();
        }

        // PORTED_RVA: 0x50a3a14
        private void OnActionClear()
        {
            if (_container.SkipButton != null)
            {
                _container.SkipButton.interactable = true;
            }
        }

        // PORTED_RVA: 0x50a3aac
        private void OnActionAdded(global::Assets.Core.Manager.ServerCommands.IClientCommand command)
        {
            if (_container.SkipButton != null)
            {
                _container.SkipButton.interactable = false;
            }
        }

        // PORTED_RVA: 0x50a1fd4
        private void Attach()
        {
            _inventoryUiController.Container.CloseButton.onClick.AddListener(CloseDialog);
            _inventoryUiController.InventoryViewModel.CurrentDragEnd.Selected += OnDragEnded;
            _container.SkipButton.onClick.AddListener(OnSkipButtonClick);
            _workbench.InventoriesChanged += OnWorkbenchInventoriesChanged;
            _workbench.Started += OnStarted;
            _workbench.Stopped += OnStopped;
            _workbench.StartWorkbenchFail += OnWorkbenchFail;
            Manager.ModelView.SecondsRate.OnTick += OnSecondsTick;
            _commandModel.OnActionAdded += OnActionAdded;
            _commandModel.OnActionClear += OnActionClear;
            if (!_workbench.Description.UseSyncResources)
            {
                _singleResource.AmountChanged += OnSingleSkipResourceChanged;
            }
        }

        // PORTED_RVA: 0x50a3b44
        private void Detach()
        {
            _inventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
            _inventoryUiController.InventoryViewModel.CurrentDragEnd.Selected -= OnDragEnded;
            if (_container != null)
            {
                _container.SkipButton.onClick.RemoveListener(OnSkipButtonClick);
            }
            if (_workbench != null)
            {
                _workbench.InventoriesChanged -= OnWorkbenchInventoriesChanged;
                _workbench.Started -= OnStarted;
                _workbench.Stopped -= OnStopped;
                _workbench.StartWorkbenchFail -= OnWorkbenchFail;
                if (!_workbench.Description.UseSyncResources && _singleResource != null)
                {
                    _singleResource.AmountChanged -= OnSingleSkipResourceChanged;
                }
            }
            Manager.ModelView.SecondsRate.OnTick -= OnSecondsTick;
            _commandModel.OnActionAdded -= OnActionAdded;
            _commandModel.OnActionClear -= OnActionClear;
        }

        // PORTED_RVA: 0x50a42f4
        protected override void OnHide()
        {
            _container.Root.SetActive(false);
            _inventoryUiController.Hide();
            _inventoryUiController.Container.InventoryUiGo.SetActive(false);
            _inventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(false);
            DialogsController.SceneController.SetEnableFog(true);
            InnerDispose();
            _inventoryUiController.HideTooltip();
            _inventoryUiController.Container.InventoryUiGo.SetActive(false);
            _inventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(false);
        }

        // PORTED_RVA: 0x50a4578
        protected override void OnDispose()
        {
            InnerDispose();
        }

        // PORTED_RVA: 0x50a4498
        private void InnerDispose()
        {
            Detach();
            if (_inputButtonsHandler != null)
            {
                _inputButtonsHandler.Dispose();
                _inputButtonsHandler = null;
            }
            if (_container != null)
            {
                _container.InputInventory.Dispose();
                _container.OutputInventory.Dispose();
            }
        }

        // PORTED_RVA: 0x50a457c
        public RepairDialog()
        {
        }
    }
}

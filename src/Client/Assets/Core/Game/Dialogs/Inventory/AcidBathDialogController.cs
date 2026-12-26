// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.AcidBathDialogController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Globalization;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.Dialogs.Inventory.Containers;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.Content;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;
using I2.Loc;
using UnityEngine;
using Utils;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class AcidBathDialogController : DialogController, IWorkbenchDialog
    {
        public InventoryUiController InventoryUiController;
        private AcidBathDialogContainer _container;
        private InventoryButtonsHandler _buttonsHandler;
        private SkipButtonsHandler _skipButtonsHandler;
        private ContentView _contentView;
        private AcidBathWorkbench _workbench;
        private IInventoryCell _dragBoxCell;
        private IServerCommandModel _commandModel;

        // PORTED_RVA: 0x501bdc8
        public IWorkbench Workbench => _workbench;

        // PORTED_RVA: 0x501bdd0
        public override string DialogId => "acid_bath";

        // PORTED_RVA: 0x501be10
        protected override GameObject GetRoot()
        {
            return _container.Root;
        }

        // PORTED_RVA: 0x501be28
        protected override void OnInit()
        {
            _contentView = Manager.References.ContentViews["acid_bath_dialog"];
            _commandModel = Manager.Player.ServerCommandModel;
        }

        // PORTED_RVA: 0x501bedc
        protected override void OnShow()
        {
            _container = InventoryUiController.Container.Get<AcidBathDialogContainer>("acid_bath");
            _container.Root.SetActive(true);
            InventoryUiController.Container.InventoryUiGo.SetActive(true);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(true);
            SceneController.SetEnableFog(false);
            InventoryUiController.Show();
            InventoryUiController.Container.CloseButton.onClick.AddListener(CloseDialog);
            _buttonsHandler = new InventoryButtonsHandler(Manager, SceneController, InventoryUiController);
            _container.TitleLabel.text = LocalizationManager.GetTermTranslation(_contentView.Name);
            _container.TitleIcon.sprite = Manager.LoadManager.GetSprite(_contentView.Sprite);
            _container.TitleIcon.SetNativeSize();
            _workbench = GetParam<AcidBathWorkbench>("workbench");
            _skipButtonsHandler = new SkipButtonsHandler(
                Manager,
                _commandModel,
                _workbench,
                GetParam<string>("uid"),
                GetParam<string>("location"),
                _container.SkipButtonGo,
                _container.SkipButton,
                _container.AdsButtonContainer);

            IInventoryCell acidCell = _workbench.InputInventories.InventoryParts[0].Cells[1];
            _dragBoxCell = _workbench.InputInventories.InventoryParts[0].Cells[0];
            int maxAmount = _dragBoxCell.Stack == null ? 0 : _contentView.ParamsNode.GetInt(_dragBoxCell.Stack.Id);
            IInventoryCell filterCell = _workbench.FilterInventory.InventoryParts[0].Cells[0];

            _container.AcidSlot.Init(Manager, acidCell, InventoryUiController, maxAmount, _contentView.ParamsNode.GetString("acid_slot", string.Empty));
            UpdateAcidSlotMaxAmount();
            _container.FilterSlot.Init(Manager, filterCell, InventoryUiController, 1, _contentView.ParamsNode.GetString("filter_slot", string.Empty));
            _container.FilterProgressBar.fillAmount = (float)_workbench.Filter;
            _container.BoxSlot.Init(Manager, _dragBoxCell);
            Attach();

            if (!_workbench.Working)
            {
                OnWorkStopped(_workbench);
            }
            else
            {
                _container.PlaceDragItemHerePanelGo.SetSafeActive(false);
                _container.CleaningInProgressPanelGo.SetSafeActive(true);
                _container.ProgressBarGo.SetSafeActive(FilterBarEnabled());
                UpdateView();
            }
        }

        // PORTED_RVA: 0x501d0a8
        private void OnWorkbenchFail()
        {
            _container.ShowFailNotification(LocalizationManager.GetTermTranslation(Manager.References.WorkbenchesView[_workbench.Id].FailNotificationTerm));
        }

        // PORTED_RVA: 0x501cbe0
        private void Attach()
        {
            AttachCommand();
            _workbench.Started += OnWorkStarted;
            _workbench.Stopped += OnWorkStopped;
            _workbench.OnUpdate += OnUpdate;
            _workbench.StartWorkbenchFail += OnWorkbenchFail;
            _container.AcidSlot.OnInputCellChange += OnInputCellChange;
            _container.FilterSlot.OnInputCellChange += OnInputCellChange;
            _dragBoxCell.StackAdded += OnDragBoxStackAddedOrRemoved;
            _dragBoxCell.StackRemoved += OnDragBoxStackAddedOrRemoved;
        }

        // PORTED_RVA: 0x501d3a8
        private void OnDragBoxStackAddedOrRemoved(IInventoryCell cell, IInventoryStack stack)
        {
            UpdateAcidSlotMaxAmount();
        }

        // PORTED_RVA: 0x501c9dc
        private void UpdateAcidSlotMaxAmount()
        {
            int maxAmount = _dragBoxCell.Stack == null ? 0 : _workbench.Description.RecipeAcidCount[_dragBoxCell.Stack.Id];
            _container.AcidSlot.SetMaxAmount(maxAmount);
        }

        // PORTED_RVA: 0x501d3ac
        private void Detach()
        {
            DetachCommand();
            if (_workbench != null)
            {
                _workbench.Started -= OnWorkStarted;
                _workbench.Stopped -= OnWorkStopped;
                _workbench.OnUpdate -= OnUpdate;
                _workbench.StartWorkbenchFail -= OnWorkbenchFail;
            }
            if (_container != null)
            {
                _container.AcidSlot.OnInputCellChange -= OnInputCellChange;
                _container.FilterSlot.OnInputCellChange -= OnInputCellChange;
                _container.AcidSlot.Dispose();
                _container.FilterSlot.Dispose();
                _container.BoxSlot.Dispose();
                _container = null;
            }
            InventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
            _dragBoxCell.StackAdded -= OnDragBoxStackAddedOrRemoved;
            _dragBoxCell.StackRemoved -= OnDragBoxStackAddedOrRemoved;
        }

        // PORTED_RVA: 0x501da18
        private async void OnInputCellChange()
        {
            await _workbench.Update();
        }

        // PORTED_RVA: 0x501dac0
        private void OnUpdate()
        {
            if (_workbench.Working)
            {
                UpdateView();
            }
        }

        // PORTED_RVA: 0x501db1c
        private async void UpdateView()
        {
            _container.FilterProgressBar.fillAmount = (float)_workbench.Filter;
            _container.ProgressTimerLabel.text = TextHelper.ParsTime(_workbench.GetInverseProgress());
            WorkbenchSkipAvailabilityData skipData = await _skipButtonsHandler.UpdateAsync();
            if (_container.PriceEnabledState != null)
            {
                _container.PriceEnabledState.State = skipData.FreeSkipAvailable ? 0 : 1;
            }
            if (!skipData.FreeSkipAvailable)
            {
                _container.SkipAmountLabel.text = _workbench.SkipPriceAmount().ToString(CultureInfo.InvariantCulture);
            }
        }

        // PORTED_RVA: 0x501d000
        private async void OnWorkStopped(IWorkbench workbench)
        {
            _container.PlaceDragItemHerePanelGo.SetSafeActive(true);
            _container.CleaningInProgressPanelGo.SetSafeActive(false);
            _container.ProgressBarGo.SetSafeActive(false);
            UpdateAcidSlotMaxAmount();
            await _skipButtonsHandler.UpdateAsync();
        }

        // PORTED_RVA: 0x501cf8c
        private void OnWorkStarted(IWorkbench workbench)
        {
            _container.PlaceDragItemHerePanelGo.SetSafeActive(false);
            _container.CleaningInProgressPanelGo.SetSafeActive(true);
            _container.ProgressBarGo.SetSafeActive(FilterBarEnabled());
            UpdateView();
        }

        // PORTED_RVA: 0x501dbc4
        private bool FilterBarEnabled()
        {
            if (_workbench.Filter <= 0.01f || 1.0 <= _workbench.Filter)
            {
                return _workbench.Working;
            }
            return true;
        }

        // PORTED_RVA: 0x501dc3c
        protected override void OnHide()
        {
            _container.Root.SetActive(false);
            InventoryUiController.Container.InventoryUiGo.SetActive(false);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(false);
            SceneController.SetEnableFog(true);
            InnerDispose();
            InventoryUiController.Hide();
            InventoryUiController.HideTooltip();
            InventoryUiController.Container.InventoryUiGo.SetActive(false);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(false);
        }

        // PORTED_RVA: 0x501ded0
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x501ded8
        private async void OnActionClear()
        {
            await _skipButtonsHandler.UpdateAsync();
        }

        // PORTED_RVA: 0x501df80
        private void OnActionAdded(IClientCommand command)
        {
            if (_container.SkipButton != null)
            {
                _container.SkipButton.interactable = false;
            }
        }

        // PORTED_RVA: 0x501d204
        private void AttachCommand()
        {
            _commandModel.OnActionAdded += OnActionAdded;
            _commandModel.OnActionClear += OnActionClear;
        }

        // PORTED_RVA: 0x501d870
        private void DetachCommand()
        {
            _commandModel.OnActionAdded -= OnActionAdded;
            _commandModel.OnActionClear -= OnActionClear;
        }

        // PORTED_RVA: 0x501dde0
        private void InnerDispose()
        {
            Detach();
            InventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
            if (_buttonsHandler != null)
            {
                _buttonsHandler.Dispose();
                _buttonsHandler = null;
            }
            if (_skipButtonsHandler != null)
            {
                _skipButtonsHandler.Dispose();
            }
        }

        // PORTED_RVA: 0x501e018
        protected override void OnDispose()
        {
            if (InitedController)
            {
                InnerDispose();
            }
        }

        // PORTED_RVA: 0x501e028
        public AcidBathDialogController()
        {
        }
    }
}

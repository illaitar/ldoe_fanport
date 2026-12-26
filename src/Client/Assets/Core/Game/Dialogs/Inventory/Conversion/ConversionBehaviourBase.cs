// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Conversion.ConversionBehaviourBase
using System;
using System.Collections;
using System.Globalization;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs;
using Assets.Core.Game.Dialogs.Inventory.Containers;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;
using Utils;

namespace Assets.Core.Game.Dialogs.Inventory.Conversion
{
    public abstract class ConversionBehaviourBase : BaseCoreController
    {
        protected ConversionContainer Container;
        protected ConversionPanelContainer CurrentPanel;
        protected readonly IInventory MaterialInventory;
        protected readonly IInventoryCell ResultCell;
        protected readonly GameManager Manager;
        protected readonly InventoryViewModel InventoryViewModel;
        private readonly Player _player;
        private readonly IServerCommandModel _commandModel;
        private readonly IWorkbench _workbench;
        private readonly string _locationId;
        private readonly string _buildingId;
        private readonly WaitForSeconds _waiter;
        private SkipButtonsHandler _skipButtonsHandler;

        // PORTED_RVA: 0x51039c0
        protected ConversionBehaviourBase(
            GameManager manager,
            InventoryViewModel inventoryViewModel,
            ConversionContainer container,
            ConversionPanelContainer currentPanel,
            IWorkbench workbench,
            IInventory materialInventory,
            IInventoryCell resultCell,
            string locationId,
            string buildingId)
        {
            _waiter = new WaitForSeconds(0.1f);
            _buildingId = buildingId;
            _locationId = locationId;
            Manager = manager;
            _player = Manager.Player;
            InventoryViewModel = inventoryViewModel;
            Container = container;
            CurrentPanel = currentPanel;
            MaterialInventory = materialInventory;
            ResultCell = resultCell;
            _commandModel = _player.ServerCommandModel;
            _workbench = workbench;
        }

        // PORTED_RVA: 0x5103b50
        protected override void OnActivate()
        {
            _skipButtonsHandler = new SkipButtonsHandler(
                Manager,
                _commandModel,
                _workbench,
                _buildingId,
                _locationId,
                Container.SkipButtonGo,
                Container.SkipButton,
                Container.AdsButtonContainer);

            if (CurrentPanel.ConversionInfoController != null)
            {
                CurrentPanel.ConversionInfoController.Init(Manager, InventoryViewModel);
            }

            foreach (IInventoryCell cell in MaterialInventory.Cells)
            {
                cell.StackAdded += OnMaterialChange;
                cell.StackRemoved += OnMaterialChange;
            }

            if (ResultCell != null)
            {
                ResultCell.StackAdded += OnResultChange;
                ResultCell.StackRemoved += OnResultChange;
                OnResultChange(ResultCell, ResultCell.Stack);
            }

            CurrentPanel.FuelBar.fillAmount = 0f;
            _workbench.Started += WorkbenchChanged;
            _workbench.Stopped += WorkbenchChanged;
            _workbench.Changed += WorkbenchChanged;
            _workbench.InventoriesChanged += WorkbenchChanged;
            Container.StartCoroutine(UpdateRoutine());
            UpdateUi();
            Attach();
        }

        // PORTED_RVA: 0x5104620
        private void WorkbenchChanged(IWorkbench workbench)
        {
            UpdateUi();
        }

        // PORTED_RVA: 0x5104360
        private IEnumerator UpdateRoutine()
        {
            while (true)
            {
                UpdateWorkbench();
                yield return _waiter;
            }
        }

        // PORTED_RVA: 0x5104624
        private async void UpdateWorkbench()
        {
            await _workbench.Update();
            UpdateUi();
        }

        // PORTED_RVA: 0x51043d4
        private async void UpdateUi()
        {
            if (CurrentPanel.ProgressBar != null)
            {
                CurrentPanel.ProgressBar.fillAmount = (float)_workbench.GetClampProgress();
            }

            if (CurrentPanel.ProgressBarAmountLabel != null)
            {
                CurrentPanel.ProgressBarAmountLabel.text = _workbench.Progress <= 0.0
                    ? string.Empty
                    : TextHelper.ParsTime(Math.Min(MathHelper.Clamp(_workbench.GetInverseProgress() + 1.0, 0.0, double.MaxValue), _workbench.GetRecipeTime()));
            }

            WorkbenchSkipAvailabilityData skipData = await _skipButtonsHandler.UpdateAsync();
            if (Container.PriceEnabledState != null)
            {
                Container.PriceEnabledState.State = skipData.FreeSkipAvailable ? 0 : 1;
            }

            if (Container.SkipAmountLabel != null && !_workbench.IsSkipping && !skipData.FreeSkipAvailable)
            {
                Container.SkipAmountLabel.text = _workbench.SkipPriceAmount().ToString(CultureInfo.InvariantCulture);
            }

            if (CurrentPanel.ProgressBarGo != null)
            {
                CurrentPanel.ProgressBarGo.SetSafeActive(_workbench != null && _workbench.Working && _workbench.IsEnabled);
            }

            if (CurrentPanel.ConversionInfoController != null)
            {
                CurrentPanel.ConversionInfoController.UpdateResultInfo(MaterialInventory, ResultCell, _workbench);
            }

            OnUpdate();
        }

        protected abstract void OnUpdate();

        // PORTED_RVA: 0x51046cc
        private void OnMaterialChange(IInventoryCell cell, IInventoryStack stack)
        {
            UpdateUi();
        }

        // PORTED_RVA: 0x51046d0
        protected virtual void OnResultChange(IInventoryCell cell, IInventoryStack stack)
        {
            UpdateUi();
        }

        // PORTED_RVA: 0x51046d4
        private void OnActionClear()
        {
            UpdateUi();
        }

        // PORTED_RVA: 0x51046d8
        private void OnActionAdded(IClientCommand command)
        {
            UpdateUi();
        }

        // PORTED_RVA: 0x51046dc
        private bool IsSkipButtonInteractable(IServerCommandModel commandModel, IWorkbench workbench)
        {
            return commandModel.IsEmpty
                && workbench.Working
                && workbench.IsEnabled
                && !_workbench.IsSkipping
                && (workbench.SkipPriceAmount() > 0 || workbench.GetFreeSkipsCount() > 0)
                && workbench.Progress <= workbench.GetRecipeTime();
        }

        // PORTED_RVA: 0x510447c
        private void Attach()
        {
            _commandModel.OnActionAdded += OnActionAdded;
            _commandModel.OnActionClear += OnActionClear;
        }

        // PORTED_RVA: 0x5104a70
        private void Detach()
        {
            _commandModel.OnActionAdded -= OnActionAdded;
            _commandModel.OnActionClear -= OnActionClear;
            _workbench.Detach();
        }

        // PORTED_RVA: 0x5104c90
        protected override void OnDeactivate()
        {
            Detach();
            _workbench.Started -= WorkbenchChanged;
            _workbench.Stopped -= WorkbenchChanged;
            _workbench.Changed -= WorkbenchChanged;
            _workbench.InventoriesChanged -= WorkbenchChanged;
            Container.StopCoroutine(UpdateRoutine());
            if (_skipButtonsHandler != null)
            {
                _skipButtonsHandler.Dispose();
            }

            foreach (IInventoryCell cell in MaterialInventory.Cells)
            {
                cell.StackAdded -= OnMaterialChange;
                cell.StackRemoved -= OnMaterialChange;
            }

            if (ResultCell != null)
            {
                ResultCell.StackAdded -= OnResultChange;
                ResultCell.StackRemoved -= OnResultChange;
            }
        }
    }
}

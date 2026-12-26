// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.CircularSaw.WorkbenchDragBoxStatesController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Linq;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs.Inventory.Containers;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;

namespace Assets.Core.Game.Dialogs.Inventory.CircularSaw
{
    public class WorkbenchDragBoxStatesController : BaseCoreController
    {
        private enum FooterButtonState
        {
            Prepare = 0,
            Skip = 1,
            TakeAll = 2,
            Empty = 3,
        }

        private enum InputOutputInventoriesState
        {
            InputState = 0,
            OutputState = 1,
        }

        private enum StartFillButtonState
        {
            FillState = 0,
            StartState = 1,
        }

        private enum TipsState
        {
            EmptyDragBox = 0,
            FillReagents = 1,
        }

        private enum TipsOrTimerState
        {
            Tips = 0,
            Timer = 1,
            Empty = 2,
        }

        private readonly CircularSawDialogContainer _container;
        private readonly DragBoxWorkbench _workbench;
        private readonly IInventoryCell _dragBoxCell;

        // PORTED_RVA: 0x5147de8
        public WorkbenchDragBoxStatesController(
            CircularSawDialogContainer container,
            DragBoxWorkbench workbench,
            IInventoryCell dragBoxCell)
        {
            _container = container;
            _workbench = workbench;
            _dragBoxCell = dragBoxCell;
        }

        // PORTED_RVA: 0x514f468
        protected override void OnActivate()
        {
            UpdateViewStates();
            Attach();
        }

        // PORTED_RVA: 0x514f730
        protected override void OnDeactivate()
        {
            Detach();
        }

        // PORTED_RVA: 0x514f4b0
        private void Attach()
        {
            _workbench.Started += OnWorkStarted;
            _workbench.Stopped += OnWorkStopped;
            _workbench.InputInventories.InventoryChanged += OnInputInventoriesChanged;
            _workbench.OutputInventories.InventoryChanged += OnOutputInventoriesChanged;
        }

        // PORTED_RVA: 0x514f734
        private void Detach()
        {
            _workbench.Started -= OnWorkStarted;
            _workbench.Stopped -= OnWorkStopped;
            _workbench.InputInventories.InventoryChanged -= OnInputInventoriesChanged;
            _workbench.OutputInventories.InventoryChanged -= OnOutputInventoriesChanged;
        }

        // PORTED_RVA: 0x514f9b4
        private void OnOutputInventoriesChanged(IInventories inventories)
        {
            UpdateWorkbenchInventoryState();
            UpdateButtonsState();
        }

        // PORTED_RVA: 0x514fa94
        private void OnInputInventoriesChanged(IInventories inventories)
        {
            UpdateStartFillButtonState();
        }

        // PORTED_RVA: 0x514fad8
        private void OnWorkStarted(IWorkbench workbench)
        {
            UpdateViewStates();
        }

        // PORTED_RVA: 0x514fadc
        private void OnWorkStopped(IWorkbench workbench)
        {
            UpdateViewStates();
        }

        // PORTED_RVA: 0x514f480
        private void UpdateViewStates()
        {
            UpdateTipsOrTimerState();
            UpdateTipsState();
            UpdateButtonsState();
            UpdateWorkbenchInventoryState();
        }

        // PORTED_RVA: 0x514fae0
        private void UpdateTipsOrTimerState()
        {
            TipsOrTimerState state;
            if (_workbench.Working)
            {
                state = TipsOrTimerState.Timer;
            }
            else if (!_dragBoxCell.IsEmpty() &&
                     _workbench.GetCurrentRecipeByStack().Price.All(price => _workbench.InputInventories.GetStackAmount(price.Item1) >= price.Item2.GetValue()))
            {
                state = TipsOrTimerState.Empty;
            }
            else
            {
                state = TipsOrTimerState.Tips;
            }

            _container.TipsOrTimerState.State = (int)state;
        }

        // PORTED_RVA: 0x514fccc
        private void UpdateTipsState()
        {
            _container.TipsState.State = (int)(_dragBoxCell.IsEmpty() ? TipsState.EmptyDragBox : TipsState.FillReagents);
        }

        // PORTED_RVA: 0x514fa7c
        private void UpdateButtonsState()
        {
            UpdateFooterButtonsState();
            UpdateStartFillButtonState();
        }

        // PORTED_RVA: 0x514f9d4
        private async void UpdateWorkbenchInventoryState()
        {
            await AsyncExtensions.WaitForFrames(1);
            _container.WorkbenchInventoryState.State = (int)(_workbench.OutputInventories.IsEmpty()
                ? InputOutputInventoriesState.InputState
                : InputOutputInventoriesState.OutputState);
        }

        // PORTED_RVA: 0x514fd98
        private void UpdateFooterButtonsState()
        {
            FooterButtonState state;
            if (_dragBoxCell.IsEmpty() && _workbench.OutputInventories.IsEmpty())
            {
                state = FooterButtonState.Empty;
            }
            else if (!_workbench.OutputInventories.IsEmpty())
            {
                state = FooterButtonState.TakeAll;
            }
            else
            {
                state = _workbench.Working ? FooterButtonState.Skip : FooterButtonState.Prepare;
            }

            _container.FooterButtonsState.State = (int)state;
        }

        // PORTED_RVA: 0x514fa98
        private void UpdateStartFillButtonState()
        {
            _container.StartFillButtonState.State = (int)(_workbench.CheckRecipeReady()
                ? StartFillButtonState.StartState
                : StartFillButtonState.FillState);
        }
    }
}

// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.CircularSaw.WorkbenchDragBoxSlotController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.InventoryModels.InventoryStack.View;

namespace Assets.Core.Game.Dialogs.Inventory.CircularSaw
{
    public class WorkbenchDragBoxSlotController : BaseCoreController
    {
        private enum CellEmptyState
        {
            Empty = 0,
            NotEmpty = 1,
        }

        private readonly GameManager _manager;
        private readonly IInventoryCell _dragBoxCell;
        private readonly WorkbenchDragBoxSlotContainer _container;
        private readonly DragBoxRewardViewResolver _dragBoxRewardViewResolver;
        private readonly DragBoxRewardViewBinder _dragBoxRewardViewBinder;

        // PORTED_RVA: 0x51477c8
        public WorkbenchDragBoxSlotController(
            GameManager manager,
            IInventoryCell cell,
            WorkbenchDragBoxSlotContainer container,
            DragBoxRewardViewResolver dragBoxRewardViewResolver)
        {
            _manager = manager;
            _dragBoxCell = cell;
            _container = container;
            _dragBoxRewardViewResolver = dragBoxRewardViewResolver;
            _dragBoxRewardViewBinder = new DragBoxRewardViewBinder(_manager, _container.Icon.transform.parent);
        }

        // PORTED_RVA: 0x514edf8
        protected override void OnActivate()
        {
            UpdateView();
            Attach();
        }

        // PORTED_RVA: 0x514f2cc
        protected override void OnDeactivate()
        {
            Detach();
        }

        // PORTED_RVA: 0x514f138
        private void Attach()
        {
            _dragBoxCell.StackAdded += OnStackAddedOrRemoved;
            _dragBoxCell.StackRemoved += OnStackAddedOrRemoved;
        }

        // PORTED_RVA: 0x514f2d0
        private void Detach()
        {
            _dragBoxCell.StackAdded -= OnStackAddedOrRemoved;
            _dragBoxCell.StackRemoved -= OnStackAddedOrRemoved;
        }

        // PORTED_RVA: 0x514f464
        private void OnStackAddedOrRemoved(IInventoryCell cell, IInventoryStack stack)
        {
            UpdateView();
        }

        // PORTED_RVA: 0x514ee10
        private void UpdateView()
        {
            bool isEmpty = _dragBoxCell.IsEmpty();
            _container.SlotEmptyState.State = (int)(isEmpty ? CellEmptyState.Empty : CellEmptyState.NotEmpty);
            if (isEmpty)
            {
                _dragBoxRewardViewBinder.Hide();
                return;
            }

            InventoryStackView view = _manager.References.InventoryStackViews[_dragBoxCell.Stack.Id];
            _container.BoxName.Term = view.Name;
            _container.Icon.sprite = _manager.LoadManager.GetSprite(view.Sprite);
            DragBoxRewardViewData rewardData = _dragBoxRewardViewResolver.Resolve(_dragBoxCell.Stack);
            _dragBoxRewardViewBinder.Apply(rewardData);
        }
    }
}

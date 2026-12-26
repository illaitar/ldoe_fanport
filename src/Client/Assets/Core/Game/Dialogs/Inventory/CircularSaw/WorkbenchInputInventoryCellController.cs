// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.CircularSaw.WorkbenchInputInventoryCellController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.Dialogs.Inventory.Containers;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.CircularSaw
{
    public class WorkbenchInputInventoryCellController : BaseCoreController
    {
        private enum WrongStackState
        {
            Hide = 0,
            Show = 1,
        }

        private readonly GameManager _manager;
        private readonly IInventoryCell _inventoryCell;
        private readonly IInventoryCell _dragBoxCell;
        private readonly CircularSawDialogContainer _dialogContainer;
        private readonly WorkbenchInputInventoryCellContainer _container;
        private readonly CircularSawDialogViewDescription _dialogViewDescription;
        private readonly InventoryViewModel _inventoryViewModel;
        private int _maxAmount;

        // PORTED_RVA: 0x51508fc
        // PORTED_RVA: 0x5150904
        public string StackId { get; private set; }

        // PORTED_RVA: 0x514dc94
        public bool IsReachedMaxAmount => !_inventoryCell.IsEmpty() && _inventoryCell.Stack.GetAmount() == _maxAmount;

        // PORTED_RVA: 0x514c898
        public WorkbenchInputInventoryCellController(
            GameManager manager,
            IInventoryCell inventoryCell,
            InventoryUiController inventoryUiController,
            IInventoryCell dragBoxCell,
            CircularSawDialogContainer dialogContainer,
            WorkbenchInputInventoryCellContainer container,
            CircularSawDialogViewDescription dialogViewDescription)
        {
            _manager = manager;
            _inventoryCell = inventoryCell;
            _dragBoxCell = dragBoxCell;
            _dialogContainer = dialogContainer;
            _container = container;
            _dialogViewDescription = dialogViewDescription;
            _inventoryViewModel = inventoryUiController.InventoryViewModel;
        }

        // PORTED_RVA: 0x514eda0
        public void UpdateStackData(string stackId, int maxAmount)
        {
            _maxAmount = maxAmount;
            StackId = stackId;
            UpdateView();
        }

        // PORTED_RVA: 0x515092c
        protected override void OnActivate()
        {
            Attach();
        }

        // PORTED_RVA: 0x5150bc8
        protected override void OnDeactivate()
        {
            Detach();
        }

        // PORTED_RVA: 0x5150930
        private void Attach()
        {
            _inventoryCell.Changed += OnCellChanged;
            _container.PointerUpped += OnPointerUpped;
            _container.PointerDowned += OnPointerDowned;
            _container.OnDropped += OnDropped;
            _inventoryViewModel.CurrentDragBegin.Selected += CurrentDragBeginOnSelected;
            _inventoryViewModel.CurrentDragEnd.Selected += CurrentDragEndOnSelected;
        }

        // PORTED_RVA: 0x5150bcc
        private void Detach()
        {
            _inventoryCell.Changed -= OnCellChanged;
            _container.PointerUpped -= OnPointerUpped;
            _container.PointerDowned -= OnPointerDowned;
            _container.OnDropped -= OnDropped;
            _inventoryViewModel.CurrentDragBegin.Selected -= CurrentDragBeginOnSelected;
            _inventoryViewModel.CurrentDragEnd.Selected -= CurrentDragEndOnSelected;
        }

        // PORTED_RVA: 0x5150e68
        private void CurrentDragEndOnSelected(Selection<IInventoryCell> self, IInventoryCell oldItem, IInventoryCell newItem)
        {
            if (string.IsNullOrEmpty(StackId))
            {
                return;
            }
            _container.WrongStackState.State = (int)WrongStackState.Hide;
            _container.Highlight.enabled = false;
        }

        // PORTED_RVA: 0x5150ecc
        private void CurrentDragBeginOnSelected(Selection<IInventoryCell> self, IInventoryCell oldItem, IInventoryCell newItem)
        {
            if (newItem == null || string.IsNullOrEmpty(StackId))
            {
                return;
            }
            bool isEmpty = newItem.IsEmpty();
            _container.WrongStackState.State = (int)(!isEmpty && newItem.Stack.Id != StackId ? WrongStackState.Show : WrongStackState.Hide);
            _container.Highlight.enabled = !isEmpty && newItem.Stack.Id == StackId;
        }

        // PORTED_RVA: 0x51511c8
        private void OnDropped()
        {
            if (_dragBoxCell.IsEmpty())
            {
                _dialogContainer.NotificationLabel.Term = _dialogViewDescription.PutDragBoxNotificationTerm;
                _dialogContainer.NotificationAnimation.Play();
                return;
            }

            if (string.IsNullOrEmpty(StackId))
            {
                return;
            }

            IInventoryCell cell = _inventoryViewModel.CurrentDragBegin.Item;
            _inventoryViewModel.CurrentDragBegin.Item = null;
            if (cell != null && !cell.IsEmpty() && cell.Stack.Id == StackId)
            {
                AddStack(cell.Stack);
            }
        }

        // PORTED_RVA: 0x514e398
        public void AddStack(IInventoryStack stack)
        {
            int amount = stack.GetAmount();
            int currentAmount = _inventoryCell.Stack != null ? _inventoryCell.Stack.GetAmount() : 0;
            int remainAmount = Math.Max(0, currentAmount + amount - _maxAmount);

            IInventoryStack targetStack;
            if (_inventoryCell.Stack == null)
            {
                targetStack = stack.Clone();
                targetStack.ChangeAmount(-targetStack.GetAmount());
            }
            else
            {
                targetStack = _inventoryCell.Stack;
            }

            int added = amount - remainAmount;
            stack.ChangeAmount(-added);
            targetStack.ChangeAmount(added);

            if (_inventoryCell.Stack == null)
            {
                _inventoryCell.Add(targetStack);
            }
        }

        // PORTED_RVA: 0x515148c
        private void OnPointerDowned()
        {
            if (string.IsNullOrEmpty(StackId))
            {
                return;
            }

            InventoryStackView view = _manager.References.InventoryStackViews[StackId];
            string caption = LocalizationManager.GetTermTranslation(view.Name);
            string description = LocalizationManager.GetTermTranslation(view.Description);
            _manager.ModelView.TooltipModelView.ShowTooltip(
                caption,
                description,
                _container.RootTransform.position,
                Vector3.up * (_container.RootTransform.rect.height * 0.5f));
        }

        // PORTED_RVA: 0x515162c
        private void OnPointerUpped()
        {
            if (string.IsNullOrEmpty(StackId))
            {
                return;
            }

            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x5151674
        private void OnCellChanged(IInventoryCell cell)
        {
            UpdateView();
        }

        // PORTED_RVA: 0x515090c
        private void UpdateView()
        {
            UpdateCountLabel();
            UpdateImage();
            UpdateBlockedState();
        }

        // PORTED_RVA: 0x5151bac
        private void UpdateBlockedState()
        {
            _container.BlockedCellState.State = string.IsNullOrEmpty(StackId) ? 1 : 0;
        }

        // PORTED_RVA: 0x5151928
        private void UpdateImage()
        {
            bool empty = string.IsNullOrEmpty(StackId);
            _container.Image.enabled = !empty;
            if (empty)
            {
                return;
            }

            float alpha = !_inventoryCell.IsEmpty() && _inventoryCell.Stack.GetAmount() >= 1 ? 1f : 0.5f;
            _container.Image.SetAlpha(alpha);
            InventoryStackView view = _manager.References.InventoryStackViews[StackId];
            _container.Image.sprite = _manager.LoadManager.GetSprite(view.Sprite);
            _container.Image.SetNativeSize();
        }

        // PORTED_RVA: 0x5151678
        private void UpdateCountLabel()
        {
            if (string.IsNullOrEmpty(StackId))
            {
                _container.Count.enabled = false;
                return;
            }

            _container.Count.enabled = _maxAmount > 0;
            int amount = _inventoryCell.IsEmpty() ? 0 : _inventoryCell.Stack.GetAmount();
            string amountStr = amount < _maxAmount
                ? string.Format(_dialogViewDescription.NotEnoughStacksString, amount)
                : amount.ToString();
            _container.Count.text = string.Format("{0}/{1}", amountStr, _maxAmount);
        }
    }
}

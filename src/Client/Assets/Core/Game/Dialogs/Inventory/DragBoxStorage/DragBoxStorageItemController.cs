// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.DragBoxStorage.DragBoxStorageItemController
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.Inventory.DragBoxStorage
{
    public class DragBoxStorageItemController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly DragBoxStorageItemContainer _container;
        private readonly IInventoryCell _inventoryCell;
        private readonly Selection<IInventoryCell> _selection;
        private readonly TooltipModelView _tooltipModelView;
        private readonly DragBoxRewardViewResolver _dragBoxRewardViewResolver;
        private readonly DragBoxRewardViewBinder _dragBoxRewardViewBinder;

        // PORTED_RVA: 0x50f3d1c
        public DragBoxStorageItemController(
            GameManager manager,
            DragBoxStorageItemContainer container,
            IInventoryCell inventoryCell,
            Selection<IInventoryCell> selection,
            DragBoxRewardViewResolver dragBoxRewardViewResolver)
        {
            _manager = manager;
            _container = container;
            _inventoryCell = inventoryCell;
            _selection = selection;
            _tooltipModelView = _manager.ModelView.TooltipModelView;
            _dragBoxRewardViewResolver = dragBoxRewardViewResolver;
            _dragBoxRewardViewBinder = new DragBoxRewardViewBinder(_manager, _container.Root.transform);
        }

        // PORTED_RVA: 0x50f4a64
        protected override void OnActivate()
        {
            UpdateView();
            Attach();
        }

        // PORTED_RVA: 0x50f4fd4
        protected override void OnDeactivate()
        {
            Detach();
        }

        // PORTED_RVA: 0x50f4dac
        private void Attach()
        {
            _inventoryCell.Changed += OnInventoryCellChanged;
            _selection.Selected += OnSelectedItemChanged;
            _container.SelectItemGuiClickController.AddOnTapAction(OnSelectTap);
            _container.SelectItemGuiClickController.AddOnClickAction(OnSelectClick);
        }

        // PORTED_RVA: 0x50f4fd8
        private void Detach()
        {
            _inventoryCell.Changed -= OnInventoryCellChanged;
            _selection.Selected -= OnSelectedItemChanged;
            _container.SelectItemGuiClickController.RemoveOnTapAction(OnSelectTap);
            _container.SelectItemGuiClickController.RemoveOnClickAction(OnSelectClick);
        }

        // PORTED_RVA: 0x50f5204
        private void OnSelectedItemChanged(Selection<IInventoryCell> self, IInventoryCell olditem, IInventoryCell newitem)
        {
            UpdateSelectedState();
        }

        // PORTED_RVA: 0x50f5274
        private void OnSelectClick(PointerEventData obj)
        {
            if (_inventoryCell.IsEmpty())
            {
                return;
            }
            _selection.Item = _inventoryCell;
        }

        // PORTED_RVA: 0x50f5350
        private void OnSelectTap(PointerEventData eventData, bool state)
        {
            if (state)
            {
                ShowResourceTooltip();
            }
            else
            {
                _tooltipModelView.HideTooltip();
            }
        }

        // PORTED_RVA: 0x50f5370
        private void ShowResourceTooltip()
        {
            if (_inventoryCell.IsEmpty())
            {
                return;
            }
            RectTransform transform = (RectTransform)_container.SelectItemGuiClickController.transform;
            _tooltipModelView.ShowSimpleStackTooltip(_inventoryCell.Stack.Id, transform.position, Vector3.up * transform.rect.height * 0.5f);
        }

        // PORTED_RVA: 0x50f5658
        private void OnInventoryCellChanged(IInventoryCell cell)
        {
            if (cell.IsEmpty())
            {
                if (_selection.Item == cell)
                {
                    _selection.Item = null;
                }
                _tooltipModelView.HideTooltip();
            }
            UpdateView();
        }

        // PORTED_RVA: 0x50f4a7c
        private void UpdateView()
        {
            bool isEmpty = _inventoryCell.IsEmpty();
            _container.EmptyState.State = !isEmpty ? 1 : 0;
            UpdateSelectedState();
            if (!isEmpty)
            {
                InventoryStackView stackView = _manager.References.InventoryStackViews[_inventoryCell.Stack.Id];
                _container.Name.Term = stackView.Name;
                _container.Image.sprite = _manager.LoadManager.GetSprite(stackView.Sprite);
                _dragBoxRewardViewBinder.Apply(_dragBoxRewardViewResolver.Resolve(_inventoryCell.Stack));
                return;
            }
            _dragBoxRewardViewBinder.Hide();
        }

        // PORTED_RVA: 0x50f5208
        private void UpdateSelectedState()
        {
            _container.SelectedState.State = _selection.Item == _inventoryCell ? 1 : 0;
        }
    }
}

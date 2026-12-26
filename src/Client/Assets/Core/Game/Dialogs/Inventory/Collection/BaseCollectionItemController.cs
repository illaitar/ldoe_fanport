// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Collection.BaseCollectionItemController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Collections;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Extensions;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.Inventory.Collection
{
    public class BaseCollectionItemController : ControllerBase, IDropHandler, IEventSystemHandler, IPointerDownHandler, IPointerUpHandler
    {
        public CollectionItemContainer Container;
        protected IBuildingCollection _collection;
        private InventoryViewModel _inventoryViewModel;
        protected GameManager _manager;
        protected string _itemId;
        protected IntPrivate _maxCount;
        private bool _canUse;

        // PORTED_RVA: 0x5145734
        // PORTED_RVA: 0x51457e4
        public event Action<string> OnComplete;

        // PORTED_RVA: 0x5145894
        public void Init(GameManager manager, InventoryViewModel inventoryViewModel, IBuildingCollection collection, string itemId, bool canUse)
        {
            _canUse = canUse;
            _inventoryViewModel = inventoryViewModel;
            _itemId = itemId;
            _collection = collection;
            _manager = manager;

            InventoryStackView stackView = _manager.References.InventoryStackViews[_itemId];
            Container.ItemIcon.sprite = _manager.LoadManager.GetSprite(stackView.Sprite);
            Container.ItemIcon.SetNativeSize();
            Container.ItemIcon.enabled = true;

            _maxCount = _collection.Description.Collections[_itemId];
            if (!UpdateState(_collection.Amounts[_itemId].GetValue()))
            {
                _collection.CollectionItemChanged += CollectionOnCollectionItemChanged;
            }

            _inventoryViewModel.CurrentDragBegin.Selected += CurrentDragBeginOnSelected;
            _inventoryViewModel.CurrentDragEnd.Selected += CurrentDragEndOnSelected;
            Container.Root.SetSafeActive(true);
            OnInit();
        }

        // PORTED_RVA: 0x5145df0
        protected virtual void OnInit()
        {
        }

        // PORTED_RVA: 0x5145df4
        private void CurrentDragEndOnSelected(Selection<IInventoryCell> self, IInventoryCell oldItem, IInventoryCell newItem)
        {
            if (!_canUse)
            {
                return;
            }
            Container.Highlight.enabled = false;
        }

        // PORTED_RVA: 0x5145e2c
        private void CurrentDragBeginOnSelected(Selection<IInventoryCell> self, IInventoryCell oldItem, IInventoryCell newItem)
        {
            if (newItem == null || !_canUse || newItem.IsEmpty() || newItem.Stack.Id != _itemId)
            {
                return;
            }
            Container.Highlight.enabled = true;
        }

        // PORTED_RVA: 0x5145fe4
        protected virtual void CollectionOnCollectionItemChanged(IBuildingCollection collection, string stackId, int oldAmount, int newAmount)
        {
            if (stackId != _itemId)
            {
                return;
            }
            _manager.SoundManager.PlaySound("sounds/interfce/drop");
            UpdateState(newAmount);
        }

        // PORTED_RVA: 0x5146088
        protected virtual bool UpdateState(int newAmount)
        {
            int maxCount = _maxCount.GetValue();
            if (newAmount >= maxCount)
            {
                OnComplete?.Invoke(_itemId);
            }
            Container.ItemIcon.SetAlpha(newAmount < maxCount ? 0.4f : 1f);
            return newAmount >= maxCount;
        }

        // PORTED_RVA: 0x5146110
        public void SetActive(bool state)
        {
            if (Container.Root.activeSelf != state)
            {
                Container.Root.SetActive(state);
            }
        }

        // PORTED_RVA: 0x5146130
        public void OnDrop(PointerEventData eventData)
        {
            if (!_canUse)
            {
                return;
            }

            IInventoryCell cell = _inventoryViewModel.CurrentDragBegin.Item;
            if (cell == null || cell.IsEmpty() || cell.Stack.Id != _itemId)
            {
                return;
            }

            if (_collection.CheckCollect(_manager.Player.Character.Inventories, cell.Stack))
            {
                _collection.Collect(_manager.Player.Character.Inventories, cell.Stack);
            }
        }

        // PORTED_RVA: 0x5146434
        public void OnPointerDown(PointerEventData eventData)
        {
            InventoryStackView stackView = _manager.References.InventoryStackViews[_itemId];
            _manager.ModelView.TooltipModelView.ShowSimpleStackTooltip(
                stackView.Id,
                Container.RootTransform.position,
                Vector3.up * (Container.RootTransform.rect.height * 0.5f));
        }

        // PORTED_RVA: 0x51465a0
        public void OnPointerUp(PointerEventData eventData)
        {
            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x51465cc
        protected virtual void OnDispose()
        {
        }

        // PORTED_RVA: 0x51465d0
        public override void Dispose()
        {
            if (_collection != null)
            {
                _collection.CollectionItemChanged -= CollectionOnCollectionItemChanged;
            }
            if (_inventoryViewModel != null)
            {
                _inventoryViewModel.CurrentDragBegin.Selected -= CurrentDragBeginOnSelected;
                _inventoryViewModel.CurrentDragEnd.Selected -= CurrentDragEndOnSelected;
            }
            StopAllCoroutines();
            OnDispose();
        }

        // PORTED_RVA: 0x5146798
        public BaseCollectionItemController()
        {
        }
    }
}

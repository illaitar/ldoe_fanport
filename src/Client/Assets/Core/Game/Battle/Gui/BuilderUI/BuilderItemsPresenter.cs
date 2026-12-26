// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.BuilderItemsPresenter
using System;
using Assets.Core.Game.Battle.Gui.BuilderUI.BuilderItems;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.BuilderCategories.Descriptions;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Battle.Gui.BuilderUI
{
    public sealed class BuilderItemsPresenter : ControllerBase, IBeginDragHandler, IEventSystemHandler
    {
        [SerializeField]
        private InfinityBuilderScrollView _infinityScrollView;

        [SerializeField]
        private CustomText _emptyBuilderItemsPlaceholder;

        private GameManager _manager;
        private BuilderItemsSortedCollection _currentBuilderItemsData;
        private IBuilderCategoryDescription _currentBuilderCategoryDescription;

        // PORTED_RVA: 0x4ca63f4
        // PORTED_RVA: 0x4ca6490
        public event Action ScrollDragBegin = delegate { };

        // PORTED_RVA: 0x4ca652c
        public void Setup(GameManager manager, BuilderItemsSortedCollection builderItemsData, IBuilderCategoryDescription builderCategoryDescription)
        {
            _manager = manager;
            _currentBuilderCategoryDescription = builderCategoryDescription;
            if (_currentBuilderItemsData != null)
            {
                _currentBuilderItemsData.Changed -= OnBuilderItemsDataChanged;
            }
            _currentBuilderItemsData = builderItemsData;
            _currentBuilderItemsData.Changed += OnBuilderItemsDataChanged;
            UpdateBuilderItems();
        }

        // PORTED_RVA: 0x4ca683c
        public void SelectBuilderItemWithId(string builderItemId)
        {
            for (int i = 0; i < _currentBuilderItemsData.Count; i++)
            {
                if (_currentBuilderItemsData[i].GetBuilderItemId() == builderItemId)
                {
                    _infinityScrollView.SetScrollPosition(i);
                    break;
                }
            }

            foreach (InfinityBuilderItemGenericController itemController in _infinityScrollView.ItemsList)
            {
                if (itemController.TryGetCurrentBuilderItem(out BaseBuilderItemController currentBuilderItem)
                    && currentBuilderItem.BuildingId == builderItemId)
                {
                    currentBuilderItem.Select();
                    break;
                }
            }
        }

        // PORTED_RVA: 0x4ca6b4c
        private void OnBuilderItemsDataChanged()
        {
            UpdateBuilderItems();
        }

        // PORTED_RVA: 0x4ca6638
        private void UpdateBuilderItems()
        {
            UpdatePlaceholder();

            bool scrollEnabled;
            if (_currentBuilderCategoryDescription.TurnOffScrollIfBuilderItemsFit
                && _currentBuilderItemsData.Count < _infinityScrollView.ItemGenerate)
            {
                _infinityScrollView.DetachCurrentScroll();
                _infinityScrollView.ScrollRect.enabled = false;
                scrollEnabled = false;
            }
            else
            {
                _infinityScrollView.ScrollRect.enabled = true;
                _infinityScrollView.SetScroll(_infinityScrollView.ScrollRect);
                scrollEnabled = true;
            }

            _infinityScrollView.SetCollection(_manager, _currentBuilderItemsData);
            _infinityScrollView.Setup(Math.Max(_infinityScrollView.ItemGenerate, _currentBuilderItemsData.Count));

            if (scrollEnabled)
            {
                _infinityScrollView.AttachCurrentScroll();
            }
        }

        // PORTED_RVA: 0x4ca6b50
        private void UpdatePlaceholder()
        {
            string text = _currentBuilderItemsData.Count == 0 && _currentBuilderCategoryDescription.PlaceholderDescription.PlaceholderEnabled
                ? LocalizationManager.GetTermTranslation(_currentBuilderCategoryDescription.PlaceholderDescription.PlaceholderDescription, true)
                : string.Empty;
            _emptyBuilderItemsPlaceholder.text = text;
        }

        // PORTED_RVA: 0x4ca6cb8
        void IBeginDragHandler.OnBeginDrag(PointerEventData eventData)
        {
            ScrollDragBegin.Invoke();
        }

        // PORTED_RVA: 0x4ca6cd8
        public override void Dispose()
        {
            _infinityScrollView.DisposeItems();
            if (_currentBuilderItemsData != null)
            {
                _currentBuilderItemsData.Changed -= OnBuilderItemsDataChanged;
            }
        }

        // PORTED_RVA: 0x4ca6d8c
        public BuilderItemsPresenter()
        {
        }
    }
}

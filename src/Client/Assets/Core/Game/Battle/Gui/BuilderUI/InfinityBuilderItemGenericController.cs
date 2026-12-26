// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.InfinityBuilderItemGenericController
using System;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle.Gui.BuilderUI.BuilderItems;
using Assets.Core.Manager;
using Extensions;
using OneP.InfinityScrollView;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.BuilderUI
{
    public class InfinityBuilderItemGenericController : InfinityBaseItemGeneric<BuilderItemDataProvider>
    {
        private BaseBuilderItemController _currentBuilderItem;
        private float _offsetFromDefaultPosition;

        // PORTED_RVA: 0x4ca8fac
        // PORTED_RVA: 0x4ca8fb4
        public float ContentSize { get; private set; }

        // PORTED_RVA: 0x4ca8fbc
        private InfinityBuilderScrollView InfinityBuilderScrollView => (InfinityBuilderScrollView)InfinityScrollView;

        // PORTED_RVA: 0x4ca9034
        public override void Reload(int index)
        {
            base.Reload(index);
            if (index >= Collection.Count)
            {
                Go.SetSafeActive(false);
                DisposeCurrentBuilderItem();
                return;
            }

            DisposeCurrentBuilderItem();
            InitCurrentBuilderItem(Collection[index]);
            if (!Go.activeSelf)
            {
                Go.SetActive(true);
            }
        }

        // PORTED_RVA: 0x4ca6abc
        public bool TryGetCurrentBuilderItem(out BaseBuilderItemController currentBuilderItem)
        {
            currentBuilderItem = _currentBuilderItem != null ? _currentBuilderItem : null;
            return currentBuilderItem != null;
        }

        // PORTED_RVA: 0x4ca9464
        public float AddDeltaOffsetFromDefaultPosition(float offset)
        {
            _offsetFromDefaultPosition += offset;
            return _offsetFromDefaultPosition;
        }

        // PORTED_RVA: 0x4ca92f8
        private void InitCurrentBuilderItem(BuilderItemDataProvider dataProvider)
        {
            _offsetFromDefaultPosition = 0f;
            _currentBuilderItem = Manager.CacheManager.Take<BaseBuilderItemController>(CacheType.Object, dataProvider.BuilderItemCachedObjectName);
            ((RectTransform)_currentBuilderItem.CachedTransform).SetParent(RectTransform, false);
            _currentBuilderItem.Init(Manager, dataProvider);
            FitContent();
            _currentBuilderItem.RectSizeChanged += OnRectSizeChanged;
        }

        // PORTED_RVA: 0x4ca9474
        private float FitContent()
        {
            ValueTuple<Vector2, float> currentBuilderItemSize = GetCurrentBuilderItemSize();
            float previousSize = ContentSize;
            RectTransform.SetSize(currentBuilderItemSize.Item1);
            ContentSize = currentBuilderItemSize.Item2;
            return ContentSize - previousSize;
        }

        // PORTED_RVA: 0x4ca95a8
        private void OnRectSizeChanged()
        {
            float deltaSize = FitContent();
            InfinityBuilderScrollView.UpdateItemsPositionsWithResizedItem(Index, deltaSize);
        }

        // PORTED_RVA: 0x4ca94cc
        private ValueTuple<Vector2, float> GetCurrentBuilderItemSize()
        {
            Vector2 size = ((RectTransform)_currentBuilderItem.CachedTransform).GetSize();
            float contentSize = InfinityBuilderScrollView.type == InfinityType.Horizontal ? size.x : size.y;
            return new ValueTuple<Vector2, float>(size, contentSize);
        }

        // PORTED_RVA: 0x4ca91f4
        private void DisposeCurrentBuilderItem()
        {
            if (_currentBuilderItem == null)
            {
                return;
            }

            _currentBuilderItem.RectSizeChanged -= OnRectSizeChanged;
            _currentBuilderItem.Dispose();
            _currentBuilderItem = null;
        }

        // PORTED_RVA: 0x4ca97f4
        public override void Dispose()
        {
            base.Dispose();
            DisposeCurrentBuilderItem();
        }

        // PORTED_RVA: 0x4ca9810
        public InfinityBuilderItemGenericController()
        {
        }
    }
}

// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.InfinityBuilderScrollView
using System;
using Assets.Core.Extensions;
using OneP.InfinityScrollView;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.BuilderUI
{
    public class InfinityBuilderScrollView : InfinityScrollView<InfinityBuilderItemGenericController>
    {
        [Header("Builder Scroll View Parameters")]
        [SerializeField]
        private float _spacing = 16f;

        private float _defaultContentSize;
        private float _accumulatedDeltaContentSize;
        private int _activeItemsCount;

        // PORTED_RVA: 0x4ca9858
        protected override void OnSetup()
        {
            base.OnSetup();
            if (ItemsList.Count == 0)
            {
                return;
            }

            float contentSize = ItemsList[0].ContentSize;
            _accumulatedDeltaContentSize = 0f;
            _defaultContentSize = contentSize;
            itemSize = contentSize + _spacing;

            int inactiveCount = 0;
            foreach (InfinityBuilderItemGenericController item in ItemsList)
            {
                if (!item.gameObject.activeSelf)
                {
                    inactiveCount++;
                }
                else
                {
                    UpdateItemPosition(item, item.Index);
                }
            }

            _activeItemsCount = TotalNumberItem - inactiveCount;
            UpdateContent();
        }

        // PORTED_RVA: 0x4ca95e0
        public void UpdateItemsPositionsWithResizedItem(int itemIndex, float deltaSize)
        {
            _accumulatedDeltaContentSize += deltaSize;
            foreach (InfinityBuilderItemGenericController item in ItemsList)
            {
                if (item.Index > itemIndex && item.gameObject.activeSelf)
                {
                    float offset = item.AddDeltaOffsetFromDefaultPosition(deltaSize);
                    UpdateItemPosition(item, item.Index, offset);
                }
            }

            UpdateContent();
            if (Math.Min(_arrayCurrent.Length, _activeItemsCount) - 1 == itemIndex)
            {
                SetScrollPosition(itemIndex);
            }
        }

        // PORTED_RVA: 0x4ca6a4c
        public void SetScrollPosition(int itemIndex)
        {
            ScrollRect.horizontalNormalizedPosition = GetNormalizedScrollPosition(itemIndex);
            UpdateByScrollPosition();
        }

        // PORTED_RVA: 0x4ca9ae4
        private float GetNormalizedScrollPosition(int itemIndex)
        {
            if (itemIndex == 0)
            {
                return 0f;
            }

            if (_activeItemsCount - 1 == itemIndex)
            {
                return 1f;
            }

            return (_accumulatedDeltaContentSize + itemSize * itemIndex) / ScrollRect.content.GetWidth();
        }

        // PORTED_RVA: 0x4ca9a8c
        private void UpdateContent()
        {
            SetContentSize(_activeItemsCount, _accumulatedDeltaContentSize - _spacing);
        }

        // PORTED_RVA: 0x4ca9b4c
        public InfinityBuilderScrollView()
        {
        }
    }
}

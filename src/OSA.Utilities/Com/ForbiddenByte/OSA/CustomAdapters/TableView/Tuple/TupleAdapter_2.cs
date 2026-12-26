// PORTED_CLASS: Com.ForbiddenByte.OSA.CustomAdapters.TableView.Tuple.TupleAdapter`2
using System;
using System.Collections.Generic;
using Com.ForbiddenByte.OSA.Core;
using frame8.Logic.Misc.Other.Extensions;
using frame8.Logic.Misc.Visual.UI;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Com.ForbiddenByte.OSA.CustomAdapters.TableView.Tuple
{
    public abstract class TupleAdapter<TParams, TTupleValueViewsHolder>
        : OSA<TParams, TTupleValueViewsHolder>,
          ITupleAdapter,
          IOSA,
          IScrollRectProxy,
          IInitializePotentialDragHandler,
          IEventSystemHandler,
          IBeginDragHandler,
          IDragHandler,
          IEndDragHandler,
          IScrollHandler
        where TParams : TupleParams, new()
        where TTupleValueViewsHolder : TupleValueViewsHolder, new()
    {
        protected ITuple _CurrentTuple;
        protected ITableColumns _ColumnsProvider;
        private RectTransform _RectTransform;
        private float _MyPrevKnownTransvSize;

        public event Action<TupleValueViewsHolder> ValueClicked;
        public event Action<TupleValueViewsHolder, object> ValueChangedFromInput;

        public TupleParams TupleParameters
        {
            // PORTED_RVA: 0x7c7d114
            get => _Params;
        }

        public ITupleAdapterSizeHandler SizeHandler { get; set; }

        public RectTransform RTransform
        {
            // PORTED_RVA: 0x7c7d134
            get
            {
                if (_RectTransform == null)
                    _RectTransform = transform as RectTransform;
                return _RectTransform;
            }
        }

        // PORTED_RVA: 0x7c7d1f8
        public void ResetWithTuple(ITuple tuple, ITableColumns columnsProvider)
        {
            if (!IsInitialized)
                Init();

            _CurrentTuple = tuple;
            _ColumnsProvider = columnsProvider;

            int count = _ColumnsProvider.ColumnsCount;
            if (GetItemsCount() != count)
            {
                ResetItems(count, false, false);
                return;
            }

            for (int i = 0; i < VisibleItemsCount; i++)
            {
                var vh = GetItemViewsHolder(i);
                ((ITupleAdapter)this).ForceUpdateValueViewsHolder(vh);
            }
        }

        // PORTED_RVA: 0x7c7d3ec
        protected sealed override void Start()
        {
        }

        // PORTED_RVA: 0x7c7d3f0
        protected override void Update()
        {
            base.Update();
            if (IsInitialized)
                CheckResizing();
        }

        // PORTED_RVA: 0x7c7d448
        protected override void OnInitialized()
        {
            _MyPrevKnownTransvSize = GetMyCurrentTransversalSize();
            base.OnInitialized();
        }

        // PORTED_RVA: 0x7c7d488
        protected override void CollectItemsSizes(ItemCountChangeMode changeMode, int count, int indexIfInsertingOrRemoving, ItemsDescriptor itemsDesc)
        {
            base.CollectItemsSizes(changeMode, count, indexIfInsertingOrRemoving, itemsDesc);
            if (changeMode == ItemCountChangeMode.REMOVE || count == 0)
                return;

            int indexOfFirstItemThatWillChangeSize = changeMode == ItemCountChangeMode.RESET ? 0 : indexIfInsertingOrRemoving;
            int end = indexOfFirstItemThatWillChangeSize + count;

            itemsDesc.BeginChangingItemsSizes(indexOfFirstItemThatWillChangeSize);
            for (int i = indexOfFirstItemThatWillChangeSize; i < end; ++i)
            {
                float size = _ColumnsProvider.GetColumnState(i).CurrentSize;
                if (size == -1f)
                    size = _Params.DefaultItemSize;
                itemsDesc[i] = size;
            }
            itemsDesc.EndChangingItemsSizes();
        }

        // PORTED_RVA: 0x7c7d68c
        protected override TTupleValueViewsHolder CreateViewsHolder(int itemIndex)
        {
            var vh = new TTupleValueViewsHolder();
            vh.Init(_Params.ItemPrefab, _Params.Content, itemIndex, true, true);
            vh.SetClickListener(() => OnValueClicked(vh));
            vh.SetValueChangedFromInputListener(value => OnValueChangedFromInput(vh, value));

            if (_Params.ResizingMode == TableResizingMode.NONE)
                vh.TextComponent.RT.MatchParentSize(true);

            return vh;
        }

        // PORTED_RVA: 0x7c7d884
        protected override void UpdateViewsHolder(TTupleValueViewsHolder newOrRecycled)
        {
            object value = _CurrentTuple == null ? null : _CurrentTuple.GetValue(newOrRecycled.ItemIndex);
            newOrRecycled.UpdateViews(value, _ColumnsProvider);
        }

        // PORTED_RVA: 0x7c7d978
        protected override void OnBeforeDestroyViewsHolder(TTupleValueViewsHolder vh, bool isActive)
        {
            vh.SetValueChangedFromInputListener(null);
            base.OnBeforeDestroyViewsHolder(vh, isActive);
        }

        // PORTED_RVA: 0x7c7d9e0
        protected override void OnBeforeRecycleOrDisableViewsHolder(TTupleValueViewsHolder inRecycleBinOrVisible, int newItemIndex)
        {
            base.OnBeforeRecycleOrDisableViewsHolder(inRecycleBinOrVisible, newItemIndex);
            if (_Params.ResizingMode == TableResizingMode.AUTO_FIT_TUPLE_CONTENT)
                inRecycleBinOrVisible.HasPendingTransversalSizeChanges = newItemIndex >= 0;
        }

        // PORTED_RVA: 0x7c7da48
        protected virtual void OnValueClicked(TTupleValueViewsHolder vh)
        {
            if (ValueClicked != null)
                ValueClicked(vh);
        }

        // PORTED_RVA: 0x7c7da64
        protected virtual void OnValueChangedFromInput(TTupleValueViewsHolder vh, object newValue)
        {
            if (ValueChangedFromInput != null)
                ValueChangedFromInput(vh, newValue);
        }

        // PORTED_RVA: 0x7c7da80
        void ITupleAdapter.ForceUpdateValueViewsHolderIfVisible(int withItemIndex)
        {
            var vh = GetItemViewsHolderIfVisible(withItemIndex);
            if (vh != null)
                UpdateViewsHolder(vh);
        }

        // PORTED_RVA: 0x7c7dac8
        void ITupleAdapter.ForceUpdateValueViewsHolder(TupleValueViewsHolder vh)
        {
            UpdateViewsHolder(vh as TTupleValueViewsHolder);
        }

        // PORTED_RVA: 0x7c7db2c
        void ITupleAdapter.OnWillBeRecycled(float newSize)
        {
            float transvPadding = (float)_InternalState.layoutInfo.transversalPaddingStartPlusEnd;
            var mode = _Params.ResizingMode;
            int axis = 1 - _InternalState.hor0_vert1;
            float itemNewSize = newSize - transvPadding;

            for (int i = 0; i < VisibleItemsCount; i++)
            {
                var vh = GetItemViewsHolder(i);
                OnBeforeRecycleOrDisableViewsHolder(vh, -1);
                if (mode == TableResizingMode.AUTO_FIT_TUPLE_CONTENT)
                    vh.root.SetSizeFromParentEdgeWithCurrentAnchors(_Params.Content, _InternalState.transvStartEdge, itemNewSize);
            }

            if (mode == TableResizingMode.AUTO_FIT_TUPLE_CONTENT)
            {
                for (int i = 0; i < RecyclableItemsCount; i++)
                    _RecyclableItems[i].root.SetSizeWithCurrentAnchors((RectTransform.Axis)axis, itemNewSize);

                for (int i = 0; i < BufferedRecyclableItemsCount; i++)
                    _BufferredRecyclableItems[i].root.SetSizeWithCurrentAnchors((RectTransform.Axis)axis, itemNewSize);
            }
        }

        // PORTED_RVA: 0x7c7dd90
        private float GetMyCurrentTransversalSize()
        {
            return _Params.ScrollViewRT.rect.size[1 - _InternalState.hor0_vert1];
        }

        // PORTED_RVA: 0x7c7de8c
        private void CheckResizing()
        {
            float curSize = GetMyCurrentTransversalSize();
            bool mySizeChanged = curSize != _MyPrevKnownTransvSize;
            if (mySizeChanged)
                _MyPrevKnownTransvSize = curSize;

            double transvPaddingStart = _InternalState.layoutInfo.transversalPaddingContentStart;
            float transvPaddingStartPlusEnd = (float)_InternalState.layoutInfo.transversalPaddingStartPlusEnd;

            float newSize = curSize;
            float maxSize = 0f;
            bool anyLarger = false;
            int largestVHIndex = -1;

            for (int i = 0; i < VisibleItemsCount; i++)
            {
                var vh = GetItemViewsHolder(i);
                RebuildVHIfNeeded(vh);

                float itemSize = vh.root.rect.size[1 - _InternalState.hor0_vert1] + transvPaddingStartPlusEnd;
                if (itemSize > newSize)
                {
                    newSize = itemSize;
                    largestVHIndex = i;
                    anyLarger = true;
                }

                if (itemSize > maxSize)
                    maxSize = itemSize;
            }

            var smallerVHs = new List<TTupleValueViewsHolder>();
            for (int i = 0; i < VisibleItemsCount; i++)
            {
                var vh = GetItemViewsHolder(i);
                if (vh.root.rect.size[1 - _InternalState.hor0_vert1] + transvPaddingStartPlusEnd < newSize)
                    smallerVHs.Add(vh);
            }

            bool sizeChangedOrLarger = mySizeChanged || anyLarger;
            bool shouldShrink = maxSize > 0f && !sizeChangedOrLarger && (curSize - maxSize) > 1f;
            float targetSize = shouldShrink ? maxSize : newSize;

            if (_Params.ResizingMode == TableResizingMode.AUTO_FIT_TUPLE_CONTENT)
            {
                for (int i = 0; i < smallerVHs.Count; i++)
                {
                    if (i != largestVHIndex)
                    {
                        smallerVHs[i].root.SetInsetAndSizeFromParentEdgeWithCurrentAnchors(
                            _InternalState.layoutInfo.transvStartEdge,
                            (float)transvPaddingStart,
                            targetSize - transvPaddingStartPlusEnd);
                    }
                }
            }

            if ((shouldShrink || sizeChangedOrLarger) && SizeHandler != null)
                SizeHandler.RequestChangeTransversalSize(this, targetSize);
        }

        // PORTED_RVA: 0x7c7e364
        private void RebuildVHIfNeeded(TTupleValueViewsHolder vh)
        {
            if (!vh.HasPendingTransversalSizeChanges)
                return;

            if (_Params.ResizingMode == TableResizingMode.AUTO_FIT_TUPLE_CONTENT)
            {
                if (_ColumnsProvider.GetColumnState(vh.ItemIndex).Info.ValueType == TableValueType.STRING)
                {
                    if (vh.CSF)
                        ForceRebuildViewsHolder(vh);
                }
            }

            vh.HasPendingTransversalSizeChanges = false;
        }

        // PORTED_RVA: 0x7c7e59c
        protected TupleAdapter()
        {
        }
    }
}

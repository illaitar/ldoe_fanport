// PORTED_CLASS: Com.ForbiddenByte.OSA.CustomAdapters.GridView.GridAdapter`2
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using frame8.Logic.Misc.Other.Extensions;
using Com.ForbiddenByte.OSA.Core;
using Com.ForbiddenByte.OSA.Core.SubComponents;

namespace Com.ForbiddenByte.OSA.CustomAdapters.GridView
{
    public abstract class GridAdapter<TParams, TCellVH> : OSA<TParams, CellGroupViewsHolder<TCellVH>> where TParams : GridParams where TCellVH : CellViewsHolder, new()
    {
        private Action<int, int> _CellsRefreshed;
        protected int _CellsCount;
        private int _PrevCellsCount;
        private int _LastKnownUsedNumCellsPerGroup;

        public override event Action<int, int> ItemsRefreshed
        {
            // PORTED_RVA: 0x6c0c390
            add { _CellsRefreshed += value; }
            // PORTED_RVA: 0x6c0c438
            remove { _CellsRefreshed -= value; }
        }

        public override bool InsertAtIndexSupported
        {
            // PORTED_RVA: 0x6c0c4e0
            get { return false; }
        }

        public override bool RemoveFromIndexSupported
        {
            // PORTED_RVA: 0x6c0c4e8
            get { return false; }
        }

        public int CellsCount
        {
            // PORTED_RVA: 0x6c0c4f0
            get { return _CellsCount; }
        }

        // PORTED_RVA: 0x6c0c4f8
        public sealed override void InsertItems(int index, int itemsCount, bool contentPanelEndEdgeStationary = false, bool keepVelocity = false)
        {
            throw new OSAException("Cannot use InsertItems() with a GridAdapter yet. Use ResetItems() instead.");
        }

        // PORTED_RVA: 0x6c0c540
        public sealed override void RemoveItems(int index, int itemsCount, bool contentPanelEndEdgeStationary = false, bool keepVelocity = false)
        {
            throw new OSAException("Cannot use RemoveItems() with a GridAdapter yet. Use ResetItems() instead.");
        }

        // PORTED_RVA: 0x6c0c588
        public override void ChangeItemsCount(ItemCountChangeMode changeMode, int cellsCount, int indexIfAppendingOrRemoving = -1, bool contentPanelEndEdgeStationary = false, bool keepVelocity = false)
        {
            if (changeMode != ItemCountChangeMode.RESET)
                throw new OSAException("Only ItemCountChangeMode.RESET is supported with a GridAdapter for now");

            _PrevCellsCount = _CellsCount;
            _CellsCount = cellsCount;
            int groupsCount = _Params.GetNumberOfRequiredGroups(_CellsCount);
            base.ChangeItemsCount(changeMode, groupsCount, indexIfAppendingOrRemoving, contentPanelEndEdgeStationary, keepVelocity);
        }

        // PORTED_RVA: 0x6c0c648
        public sealed override AbstractViewsHolder GetViewsHolderClosestToViewportLongitudinalNormalizedAbstractPoint(Canvas c, RectTransform canvasRectTransform, float viewportPoint01, float itemPoint01, out float distance)
        {
            var groupVH = base.GetViewsHolderClosestToViewportLongitudinalNormalizedAbstractPoint(c, canvasRectTransform, viewportPoint01, itemPoint01, out distance) as CellGroupViewsHolder<TCellVH>;
            if (groupVH == null)
                return null;
            if (groupVH.NumActiveCells == 0)
                return null;

            return groupVH.ContainingCellViewsHolders[groupVH.NumActiveCells / 2];
        }

        // PORTED_RVA: 0x6c0c700
        public sealed override void ScrollTo(int cellIndex, float normalizedOffsetFromViewportStart = 0f, float normalizedPositionOfItemPivotToUse = 0f)
        {
            int groupIndex = _Params.GetGroupIndex(cellIndex);
            float originalPivot = normalizedPositionOfItemPivotToUse;
            bool groupVisible = ScrollTo_ConvertItemPivotToUseIfPossible(groupIndex, cellIndex, ref normalizedPositionOfItemPivotToUse);

            int prevSizeChanges = _InternalState.totalNumberOfSizeChanges;
            ScrollToGroup(groupIndex, normalizedOffsetFromViewportStart, normalizedPositionOfItemPivotToUse);

            if (groupVisible)
            {
                if (prevSizeChanges == _InternalState.totalNumberOfSizeChanges)
                    return;
                normalizedPositionOfItemPivotToUse = originalPivot;
            }

            int prevSizeChanges2 = _InternalState.totalNumberOfSizeChanges;
            groupVisible = ScrollTo_ConvertItemPivotToUseIfPossible(groupIndex, cellIndex, ref normalizedPositionOfItemPivotToUse);
            ScrollToGroup(groupIndex, normalizedOffsetFromViewportStart, normalizedPositionOfItemPivotToUse);

            if (groupVisible)
            {
                if (prevSizeChanges2 == _InternalState.totalNumberOfSizeChanges)
                    return;
                normalizedPositionOfItemPivotToUse = originalPivot;
            }

            ScrollTo_ConvertItemPivotToUseIfPossible(groupIndex, cellIndex, ref normalizedPositionOfItemPivotToUse);
            ScrollToGroup(groupIndex, normalizedOffsetFromViewportStart, normalizedPositionOfItemPivotToUse);
        }

        // PORTED_RVA: 0x6c0c898
        // PORTED_RVA: 0x69b7508
        // PORTED_RVA: 0x69b7510
        // PORTED_RVA: 0x69b7538
        // PORTED_RVA: 0x69b763c
        public sealed override bool SmoothScrollTo(int cellIndex, float duration, float normalizedOffsetFromViewportStart = 0f, float normalizedPositionOfItemPivotToUse = 0f, Func<float, bool> onProgress = null, Action onDone = null, bool overrideAnyCurrentScrollingAnimation = false)
        {
            int groupIndex = _Params.GetGroupIndex(cellIndex);
            bool groupVisible = ScrollTo_ConvertItemPivotToUseIfPossible(groupIndex, cellIndex, ref normalizedPositionOfItemPivotToUse);

            var newOnProgress = onProgress;
            var newOnDone = onDone;
            if (!groupVisible)
            {
                duration /= 2f;
                if (onProgress != null)
                    newOnProgress = p => onProgress == null ? true : onProgress(p / 2f);

                if (onDone != null)
                {
                    newOnDone = () =>
                    {
                        if (newOnProgress != null)
                            newOnProgress = p => onProgress == null ? true : onProgress(0.5f + p / 2f);

                        groupVisible = ScrollTo_ConvertItemPivotToUseIfPossible(groupIndex, cellIndex, ref normalizedPositionOfItemPivotToUse);
                        SmoothScrollToGroup(groupIndex, duration, normalizedOffsetFromViewportStart, normalizedPositionOfItemPivotToUse, newOnProgress, onDone, overrideAnyCurrentScrollingAnimation);
                    };
                }
            }

            return SmoothScrollToGroup(groupIndex, duration, normalizedOffsetFromViewportStart, normalizedPositionOfItemPivotToUse, newOnProgress, newOnDone, overrideAnyCurrentScrollingAnimation);
        }

        // PORTED_RVA: 0x6c0cab8
        public override bool SmoothBringToView(int cellIndex, float duration, float? spacingFromViewportEdge = null, Func<float, bool> onProgress = null, Action onDone = null, bool overrideCurrentScrollingAnimation = false)
        {
            int groupIndex = _Params.GetGroupIndex(cellIndex);
            float normalizedOffsetFromViewportStart, normalizedPositionOfItemPivotToUse;
            if (!BringToView_CalculateParameters(groupIndex, spacingFromViewportEdge, out normalizedOffsetFromViewportStart, out normalizedPositionOfItemPivotToUse))
                return false;

            return SmoothScrollToGroup(groupIndex, duration, normalizedOffsetFromViewportStart, normalizedPositionOfItemPivotToUse, null, null, overrideCurrentScrollingAnimation);
        }

        // PORTED_RVA: 0x6c0cb7c
        public override void BringToView(int cellIndex, float? spacingFromViewportEdge = null)
        {
            int groupIndex = _Params.GetGroupIndex(cellIndex);
            float normalizedOffsetFromViewportStart, normalizedPositionOfItemPivotToUse;
            if (!BringToView_CalculateParameters(groupIndex, spacingFromViewportEdge, out normalizedOffsetFromViewportStart, out normalizedPositionOfItemPivotToUse))
                return;

            ScrollToGroup(groupIndex, normalizedOffsetFromViewportStart, normalizedPositionOfItemPivotToUse);
        }

        // PORTED_RVA: 0x6c0cc0c
        public override void Refresh(bool contentPanelEndEdgeStationary = false, bool keepVelocity = false)
        {
            ChangeItemsCount(ItemCountChangeMode.RESET, _CellsCount, -1, contentPanelEndEdgeStationary, keepVelocity);
        }

        // PORTED_RVA: 0x6c0cc30
        public sealed override int GetItemsCount()
        {
            return _CellsCount;
        }

        // PORTED_RVA: 0x6c0cc38
        public virtual int GetCellGroupsCount()
        {
            return base.GetItemsCount();
        }

        // PORTED_RVA: 0x6c0cc54
        public virtual int GetNumVisibleCells()
        {
            if (VisibleItemsCount == 0)
                return 0;

            return (VisibleItemsCount - 1) * _Params.CurrentUsedNumCellsPerGroup + GetItemViewsHolder(VisibleItemsCount - 1).NumActiveCells;
        }

        // PORTED_RVA: 0x6c0ccb0
        public virtual TCellVH GetCellViewsHolder(int cellViewsHolderIndex)
        {
            if (VisibleItemsCount == 0)
                return null;

            if (cellViewsHolderIndex > GetNumVisibleCells() - 1)
                return null;

            return GetItemViewsHolder(_Params.GetGroupIndex(cellViewsHolderIndex)).ContainingCellViewsHolders[cellViewsHolderIndex % _Params.CurrentUsedNumCellsPerGroup];
        }

        // PORTED_RVA: 0x6c0cd70
        public virtual TCellVH GetCellViewsHolderIfVisible(int withCellItemIndex)
        {
            var groupVH = GetItemViewsHolderIfVisible(_Params.GetGroupIndex(withCellItemIndex));
            if (groupVH == null)
                return null;

            return GetCellViewsHolderIfVisible(groupVH, withCellItemIndex);
        }

        // PORTED_RVA: 0x6c0cde8
        public virtual TCellVH GetCellViewsHolderIfVisible(CellGroupViewsHolder<TCellVH> groupVH, int withCellItemIndex)
        {
            int indexOfFirstCellInGroup = groupVH.ItemIndex * _Params.CurrentUsedNumCellsPerGroup;
            if (withCellItemIndex < indexOfFirstCellInGroup + groupVH.NumActiveCells)
                return groupVH.ContainingCellViewsHolders[withCellItemIndex - indexOfFirstCellInGroup];

            return null;
        }

        // PORTED_RVA: 0x6c0ce6c
        public virtual TCellVH GetCellViewsHolderIfVisible(RectTransform withRoot)
        {
            for (int i = 0; i < VisibleItemsCount; ++i)
            {
                var groupVH = GetItemViewsHolder(i);
                for (int j = 0; j < groupVH.NumActiveCells; ++j)
                {
                    var cellVH = groupVH.ContainingCellViewsHolders[j];
                    if (cellVH.root == withRoot)
                        return cellVH;
                }
            }

            return null;
        }

        // PORTED_RVA: 0x6c0cf88
        public bool ForceUpdateCellViewsHolderIfVisible(int cellItemIndex)
        {
            var vh = GetCellViewsHolderIfVisible(cellItemIndex);
            if (vh == null)
                return false;

            UpdateCellViewsHolder(vh);
            return true;
        }

        // PORTED_RVA: 0x6c0cfd8
        public virtual void ScrollToGroup(int groupIndex, float normalizedOffsetFromViewportStart = 0f, float normalizedPositionOfItemPivotToUse = 0f)
        {
            base.ScrollTo(groupIndex, normalizedOffsetFromViewportStart, normalizedPositionOfItemPivotToUse);
        }

        // PORTED_RVA: 0x6c0cff4
        public virtual bool SmoothScrollToGroup(int groupIndex, float duration, float normalizedOffsetFromViewportStart = 0f, float normalizedPositionOfItemPivotToUse = 0f, Func<float, bool> onProgress = null, Action onDone = null, bool overrideAnyCurrentScrollingAnimation = false)
        {
            return base.SmoothScrollTo(groupIndex, duration, normalizedOffsetFromViewportStart, normalizedPositionOfItemPivotToUse, onProgress, onDone, overrideAnyCurrentScrollingAnimation);
        }

        // PORTED_RVA: 0x6c0d014
        protected override NavigationManager<TParams, CellGroupViewsHolder<TCellVH>> CreateNavigationManager()
        {
            return new GridNavigationManager<TParams, TCellVH>(this);
        }

        // PORTED_RVA: 0x6c0d084
        protected override void OnInitialized()
        {
            base.OnInitialized();
            _LastKnownUsedNumCellsPerGroup = _Params.CurrentUsedNumCellsPerGroup;
        }

        // PORTED_RVA: 0x6c0d0bc
        protected sealed override void OnItemsRefreshed(int prevCount, int newCount)
        {
            base.OnItemsRefreshed(prevCount, newCount);
            OnCellGroupsRefreshed(prevCount, newCount);
        }

        // PORTED_RVA: 0x6c0d10c
        protected override CellGroupViewsHolder<TCellVH> CreateViewsHolder(int itemIndex)
        {
            var instance = GetNewCellGroupViewsHolder();
            instance.Init(_Params.GetGroupPrefab(itemIndex).gameObject, _Params.Content, itemIndex, _Params.Grid.CellPrefab, _Params.CurrentUsedNumCellsPerGroup);

            for (int i = 0; i < instance.ContainingCellViewsHolders.Length; ++i)
                OnCellViewsHolderCreated(instance.ContainingCellViewsHolders[i], instance);

            ConfigureCellsLayoutForGroup(instance);
            return instance;
        }

        // PORTED_RVA: 0x6c0d214
        protected override void UpdateViewsHolder(CellGroupViewsHolder<TCellVH> newOrRecycled)
        {
            int activeCellsForThisGroup;
            if (newOrRecycled.ItemIndex + 1 == GetCellGroupsCount())
            {
                int totalCellsBeforeThisGroup = 0;
                if (newOrRecycled.ItemIndex > 0)
                    totalCellsBeforeThisGroup = newOrRecycled.ItemIndex * _Params.CurrentUsedNumCellsPerGroup;

                activeCellsForThisGroup = _CellsCount - totalCellsBeforeThisGroup;
            }
            else
                activeCellsForThisGroup = _Params.CurrentUsedNumCellsPerGroup;

            newOrRecycled.NumActiveCells = activeCellsForThisGroup;
            for (int i = 0; i < activeCellsForThisGroup; ++i)
                UpdateCellViewsHolder(newOrRecycled.ContainingCellViewsHolders[i]);
        }

        // PORTED_RVA: 0x6c0d338
        protected virtual CellGroupViewsHolder<TCellVH> GetNewCellGroupViewsHolder()
        {
            return new CellGroupViewsHolder<TCellVH>();
        }

        // PORTED_RVA: 0x6c0d380
        protected virtual void OnCellViewsHolderCreated(TCellVH cellVH, CellGroupViewsHolder<TCellVH> cellGroup)
        {
        }

        protected abstract void UpdateCellViewsHolder(TCellVH viewsHolder);

        // PORTED_RVA: 0x6c0d384
        protected sealed override void OnBeforeRecycleOrDisableViewsHolder(CellGroupViewsHolder<TCellVH> inRecycleBinOrVisible, int newItemIndex)
        {
            base.OnBeforeRecycleOrDisableViewsHolder(inRecycleBinOrVisible, newItemIndex);

            for (int i = 0; i < inRecycleBinOrVisible.NumActiveCells; ++i)
            {
                var cellVH = inRecycleBinOrVisible.ContainingCellViewsHolders[i];
                int newCellIndex;
                if (newItemIndex == -1)
                    newCellIndex = -1;
                else
                    newCellIndex = newItemIndex * _Params.CurrentUsedNumCellsPerGroup + i;

                OnBeforeRecycleOrDisableCellViewsHolder(cellVH, newCellIndex);
            }
        }

        // PORTED_RVA: 0x6c0d43c
        protected override void OnItemIndexChangedDueInsertOrRemove(CellGroupViewsHolder<TCellVH> shiftedViewsHolder, int oldIndex, bool wasInsert, int removeOrInsertIndex)
        {
            base.OnItemIndexChangedDueInsertOrRemove(shiftedViewsHolder, oldIndex, wasInsert, removeOrInsertIndex);
        }

        // PORTED_RVA: 0x6c0d45c
        protected override void RebuildLayoutDueToScrollViewSizeChange()
        {
            base.RebuildLayoutDueToScrollViewSizeChange();

            int prevCellsPerGroup = _LastKnownUsedNumCellsPerGroup;
            _LastKnownUsedNumCellsPerGroup = _Params.CurrentUsedNumCellsPerGroup;
            if (prevCellsPerGroup != _LastKnownUsedNumCellsPerGroup)
            {
                ClearVisibleItems();
                ClearCachedRecyclableItems(true);
            }
            else
            {
                ConfigureCellsLayoutOfCellGroups(_VisibleItems);
                ConfigureCellsLayoutOfCellGroups(_RecyclableItems);
                ConfigureCellsLayoutOfCellGroups(_BufferredRecyclableItems);
            }
        }

        // PORTED_RVA: 0x6c0d524
        protected virtual void OnBeforeRecycleOrDisableCellViewsHolder(TCellVH viewsHolder, int newItemIndex)
        {
            viewsHolder.OnBeforeRecycleOrDisable(newItemIndex);
        }

        // PORTED_RVA: 0x6c0d548
        protected virtual void OnCellGroupsRefreshed(int prevGroupsCount, int curGroupsCount)
        {
            if (_CellsRefreshed != null)
                _CellsRefreshed(_PrevCellsCount, _CellsCount);
        }

        // PORTED_RVA: 0x6c0d570
        protected bool ScrollTo_ConvertItemPivotToUseIfPossible(int groupIndex, int cellIndex, ref float normalizedPositionOfItemPivotToUse)
        {
            var groupVH = GetItemViewsHolderIfVisible(groupIndex);
            if (groupVH != null)
            {
                var cellVH = GetCellViewsHolderIfVisible(groupVH, cellIndex);
                if (cellVH == null)
                    throw new OSAException("GetItemViewsHolderIfVisible " + groupIndex + " got group vh, but GetCellViewsHolderIfVisible " + cellIndex + " got null ?. Please report this bug");

                float groupSize = groupVH.root.rect.size[_InternalState.layoutInfo.hor0_vert1];
                float cellSize = cellVH.root.rect.size[_InternalState.layoutInfo.hor0_vert1];
                float cellInsetFromGroupStart = cellVH.root.GetInsetFromParentEdge(groupVH.root, _InternalState.layoutInfo.startEdge);
                normalizedPositionOfItemPivotToUse = (cellInsetFromGroupStart + normalizedPositionOfItemPivotToUse * cellSize) / groupSize;
                return true;
            }

            return false;
        }

        // PORTED_RVA: 0x6c0d838
        private void ConfigureCellsLayoutOfCellGroups(List<CellGroupViewsHolder<TCellVH>> groups)
        {
            for (int i = 0; i < groups.Count; ++i)
                ConfigureCellsLayoutForGroup(groups[i]);
        }

        // PORTED_RVA: 0x6c0d8ac
        private void ConfigureCellsLayoutForGroup(CellGroupViewsHolder<TCellVH> cellGroup)
        {
            bool changed = false;
            for (int i = 0; i < cellGroup.ContainingCellViewsHolders.Length; ++i)
                changed |= _Params.ConfigureCellViewsHolderAspectRatio(cellGroup.ContainingCellViewsHolders[i]);

            if (changed)
                LayoutRebuilder.ForceRebuildLayoutImmediate(cellGroup.root);
        }

        // PORTED_RVA: 0x6c0d980
        protected GridAdapter()
        {
        }
    }
}

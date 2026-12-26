// PORTED_CLASS: Com.ForbiddenByte.OSA.Core.SubComponents.ComputeVisibilityManager`2
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;

namespace Com.ForbiddenByte.OSA.Core.SubComponents
{
    internal class ComputeVisibilityManager<TParams, TItemViewsHolder>
        where TParams : BaseParams
        where TItemViewsHolder : BaseItemViewsHolder
    {
        private OSA<TParams, TItemViewsHolder> _Adapter;
        private TParams _Params;
        private InternalState<TItemViewsHolder> _InternalState;
        private ItemsDescriptor _ItemsDesc;
        private string debugString;
        private bool negativeScroll;
        private double vpSize;
        private RectTransform.Edge negStartEdge_posEndEdge;
        private TItemViewsHolder nlvHolder;
        private int endItemIndexInView;
        private int neg1_posMinus1;
        private int neg1_pos0;
        private int neg0_pos1;
        private double ctVrtInsetFromVPS;
        private int itemsCount;
        private bool thereWereVisibletems;
        private double currentItemRealInset_negStart_posEnd;
        private bool negNLVCandidateIsBeforeVP_posNLVCandidateIsAfterVP;
        private TItemViewsHolder startingLVHolder;
        private double negCTVrtInsetFromVPS_posCTVrtInsetFromVPE;
        private int nlvIndexInView;
        private double nlvSize;
        private double nlvSizePlusSpacing;
        private double currentRealInsetToUseForNLV_negFromCTS_posFromCTE;

        // PORTED_RVA: 0x823a3f0
        public ComputeVisibilityManager(OSA<TParams, TItemViewsHolder> adapter)
        {
            _Adapter = adapter;
            _Params = _Adapter.Parameters;
            _InternalState = _Adapter._InternalState;
            _ItemsDesc = _Adapter._ItemsDesc;
        }

        // PORTED_RVA: 0x823a478
        public void ComputeVisibility(double abstractDelta)
        {
            debugString = null;
            negativeScroll = abstractDelta <= 0d;
            vpSize = _InternalState.vpSize;
            neg1_posMinus1 = negativeScroll ? 1 : -1;
            negStartEdge_posEndEdge = negativeScroll ? _InternalState.startEdge : _InternalState.endEdge;
            neg1_pos0 = (neg1_posMinus1 + 1) / 2;
            neg0_pos1 = 1 - neg1_pos0;
            thereWereVisibletems = _Adapter.VisibleItemsCount > 0;
            itemsCount = _ItemsDesc.itemsCount;
            endItemIndexInView = (itemsCount - 1) * neg1_pos0;
            ctVrtInsetFromVPS = _InternalState.ctVirtualInsetFromVPS_Cached;
            negCTVrtInsetFromVPS_posCTVrtInsetFromVPE = negativeScroll
                ? ctVrtInsetFromVPS
                : (_InternalState.vpSize - _InternalState.ctVirtualSize) - ctVrtInsetFromVPS;

            int startingVHIndexInView;
            if (thereWereVisibletems)
                PrepareOutsideItemsForPotentialRecycleAndGetNextFirstVisibleIndexInView(out startingVHIndexInView);
            else
                startingVHIndexInView = (itemsCount - 1) * neg0_pos1;

            if (itemsCount > 0)
            {
                bool inferred = false;
                if (!thereWereVisibletems || Math.Abs(abstractDelta) > _InternalState.vpSize * 2d)
                {
                    double estimatedAVGVisibleItems = Math.Min(_InternalState.vpSize / (_Params.DefaultItemSize + _InternalState.spacing), _Adapter._AVGVisibleItemsCount);
                    if (itemsCount > estimatedAVGVisibleItems)
                        inferred = InferFirstVisibleVHIndexInViewAndInset(ref startingVHIndexInView, estimatedAVGVisibleItems);
                }

                bool withinBounds = negativeScroll
                    ? startingVHIndexInView <= endItemIndexInView
                    : startingVHIndexInView >= endItemIndexInView;

                if (withinBounds)
                {
                    if (!inferred)
                    {
                        currentItemRealInset_negStart_posEnd = negativeScroll
                            ? _InternalState.GetItemInferredRealInsetFromParentStart(startingVHIndexInView)
                            : _InternalState.GetItemInferredRealInsetFromParentEnd(startingVHIndexInView);
                    }

                    while (FindCorrectNLVFromCurrent(startingVHIndexInView))
                    {
                        int realIndex = _ItemsDesc.GetItemRealIndexFromViewIndex(nlvIndexInView);
                        nlvHolder = _Adapter.ExtractRecyclableViewsHolderOrCreateNew(realIndex, nlvSize);
                        _Adapter.AddViewsHolderAndMakeVisible(
                            nlvHolder,
                            _Adapter.VisibleItemsCount * neg1_pos0,
                            realIndex,
                            nlvIndexInView,
                            currentItemRealInset_negStart_posEnd,
                            negStartEdge_posEndEdge,
                            nlvSize);

                        startingVHIndexInView = nlvIndexInView + neg1_posMinus1;
                        currentItemRealInset_negStart_posEnd += nlvSizePlusSpacing;

                        if (negativeScroll)
                        {
                            if (startingVHIndexInView > endItemIndexInView)
                                break;
                        }
                        else
                        {
                            if (startingVHIndexInView < endItemIndexInView)
                                break;
                        }
                    }
                }

                if (debugString != null)
                    Debug.Log("OSA.ComputeVisibility(" + abstractDelta + "): " + debugString);
            }

            if (_Adapter.VisibleItemsCount > _ItemsDesc.maxVisibleItemsSeenSinceLastScrollViewSizeChange)
                _ItemsDesc.maxVisibleItemsSeenSinceLastScrollViewSizeChange = _Adapter.VisibleItemsCount;

            PostComputeVisibilityCleanRecyclableItems();
            _Adapter._AVGVisibleItemsCount = _Adapter._AVGVisibleItemsCount * 0.9d + _Adapter.VisibleItemsCount * 0.1d;
        }

        // PORTED_RVA: 0x823a980
        private bool FindCorrectNLVFromCurrent(int currentLVItemIndexInView)
        {
            nlvIndexInView = currentLVItemIndexInView;
            while (true)
            {
                nlvSize = _ItemsDesc[nlvIndexInView];
                nlvSizePlusSpacing = nlvSize + _InternalState.spacing;
                currentRealInsetToUseForNLV_negFromCTS_posFromCTE = currentItemRealInset_negStart_posEnd;
                negNLVCandidateIsBeforeVP_posNLVCandidateIsAfterVP = currentItemRealInset_negStart_posEnd <= -nlvSize;
                if (!negNLVCandidateIsBeforeVP_posNLVCandidateIsAfterVP)
                {
                    if (currentItemRealInset_negStart_posEnd > vpSize)
                        return false;
                    return true;
                }

                if (nlvIndexInView == endItemIndexInView)
                    return false;

                nlvIndexInView += neg1_posMinus1;
                currentItemRealInset_negStart_posEnd += nlvSizePlusSpacing;
            }
        }

        // PORTED_RVA: 0x823aa44
        private void PrepareOutsideItemsForPotentialRecycleAndGetNextFirstVisibleIndexInView(out int startingVHIndexInView)
        {
            startingLVHolder = _Adapter._VisibleItems[(_Adapter.VisibleItemsCount - 1) * neg1_pos0];
            startingVHIndexInView = startingLVHolder.itemIndexInView + neg1_posMinus1;

            int curIndex = (_Adapter.VisibleItemsCount - 1) * neg0_pos1;
            var curVH = _Adapter._VisibleItems[curIndex];
            double curInset = negativeScroll
                ? _InternalState.GetItemVirtualInsetFromParentStartUsingItemIndexInView(curVH.itemIndexInView)
                : _InternalState.GetItemVirtualInsetFromParentEndUsingItemIndexInView(curVH.itemIndexInView);

            while (true)
            {
                curInset += _ItemsDesc[curVH.itemIndexInView] + _InternalState.spacing;
                if (-curInset < negCTVrtInsetFromVPS_posCTVrtInsetFromVPE)
                    return;

                _Adapter._RecyclableItems.Add(curVH);
                _Adapter._VisibleItems.RemoveAt(curIndex);
                _Adapter.VisibleItemsCount--;
                if (_Adapter.VisibleItemsCount == 0)
                    return;

                curIndex -= neg0_pos1;
                curVH = _Adapter._VisibleItems[curIndex];
            }
        }

        // PORTED_RVA: 0x823ac84
        private bool InferFirstVisibleVHIndexInViewAndInset(ref int currentInferredFirstVisibleVHIndexInView, double estimatedAVGVisibleItems)
        {
            double normPos = _InternalState.GetVirtualAbstractNormalizedScrollPosition();
            double inferredIndexDouble = (1d - normPos) * ((itemsCount - 1) - neg1_pos0 * estimatedAVGVisibleItems);
            int index = (int)Math.Round(inferredIndexDouble);
            index = Math.Max(0, Math.Min(itemsCount - 1, index));
            int initialIndex = index;

            double itemSize = _ItemsDesc.GetItemSizeOrDefault(index);
            double itemInset = negativeScroll
                ? _InternalState.GetItemInferredRealInsetFromParentStart(index)
                : _InternalState.GetItemInferredRealInsetFromParentEnd(index);

            int limit = neg0_pos1 * itemsCount - neg1_pos0;
            if (itemInset <= -itemSize)
            {
                do
                {
                    int nextIndex = index + neg1_posMinus1;
                    if (nextIndex == limit)
                        break;
                    itemSize = _ItemsDesc.GetItemSizeOrDefault(nextIndex);
                    itemInset += itemSize + _InternalState.spacing;
                    index = nextIndex;
                }
                while (itemInset <= -itemSize);
            }

            if (index == initialIndex)
            {
                int prevIndex = index - neg1_posMinus1;
                while (prevIndex != limit)
                {
                    itemSize = _ItemsDesc.GetItemSizeOrDefault(prevIndex);
                    double prevInset = itemInset - (itemSize + _InternalState.spacing);
                    if (prevInset <= -itemSize)
                        break;
                    itemInset = prevInset;
                    index = prevIndex;
                    prevIndex -= neg1_posMinus1;
                }

                if (index < 0)
                    throw new OSAException("index " + index + ", currentInferredFirstVisibleVHIndexInView " + currentInferredFirstVisibleVHIndexInView);
                if (index >= itemsCount)
                    throw new OSAException("index " + index + " >= itemsCount " + itemsCount + ", currentInferredFirstVisibleVHIndexInView " + currentInferredFirstVisibleVHIndexInView);
            }

            if (thereWereVisibletems)
            {
                if (negativeScroll)
                {
                    if (index < currentInferredFirstVisibleVHIndexInView)
                        return false;
                }
                else
                {
                    if (index > currentInferredFirstVisibleVHIndexInView)
                        return false;
                }
            }

            currentInferredFirstVisibleVHIndexInView = index;
            currentItemRealInset_negStart_posEnd = itemInset;
            return true;
        }

        // PORTED_RVA: 0x823b104
        private void PostComputeVisibilityCleanRecyclableItems()
        {
            var recyclable = _Adapter._RecyclableItems;
            for (int i = recyclable.Count - 1; i >= 0; i--)
            {
                var vh = recyclable[i];
                if (_Adapter.IsViewsHolderEnabled(vh))
                {
                    _Adapter.InternalOnBeforeRecycleOrDisableViewsHolder(vh, -1);
                    _Adapter.SetViewsHolderDisabled(vh);
                }
                recyclable.RemoveAt(i);
                int excess = _Adapter.GetNumExcessRecycleableItems();
                if (_Adapter.InternalShouldDestroyRecyclableItem(vh, excess > 0))
                {
                    _Adapter.InternalDestroyRecyclableItem(vh, false);
                    _ItemsDesc.destroyedItemsSinceLastScrollViewSizeChange++;
                }
                else
                {
                    _Adapter.AddBufferredRecycleableItem(vh);
                }
            }
        }
    }
}

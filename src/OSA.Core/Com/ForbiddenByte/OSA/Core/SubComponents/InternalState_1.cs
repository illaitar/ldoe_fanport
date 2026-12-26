// PORTED_CLASS: Com.ForbiddenByte.OSA.Core.SubComponents.InternalState`1
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using frame8.Logic.Misc.Other;
using frame8.Logic.Misc.Other.Extensions;

namespace Com.ForbiddenByte.OSA.Core.SubComponents
{
    public class InternalState<TItemViewsHolder> where TItemViewsHolder : BaseItemViewsHolder
    {
        public LayoutInfo layoutInfo = new LayoutInfo();
        public double lastProcessedCTVirtualInsetFromVPS;
        public double ctVirtualSize;
        public bool computeVisibilityTwinPassScheduled;
        public bool preferKeepingCTEndEdgeStationaryInNextComputeVisibilityTwinPass;
        public int totalNumberOfSizeChanges;
        public int totalNumberOfSizeChangesLastFrame;
        private ItemsDescriptor _ItemsDesc;
        private BaseParams _SourceParams;

        public double ProximityToLimitNeeded01ToResetPos
        {
            // PORTED_RVA: 0x6de0a9c
            get => _SourceParams.effects.ElasticMovement ? 1d : 0.9999995d;
        }

        public double vpSize
        {
            // PORTED_RVA: 0x6de0ad4
            get => layoutInfo.vpSize;
        }

        public double paddingContentStart
        {
            // PORTED_RVA: 0x6de0aec
            get => layoutInfo.paddingContentStart;
        }

        public double transversalPaddingContentStart
        {
            // PORTED_RVA: 0x6de0b04
            get => layoutInfo.transversalPaddingContentStart;
        }

        public double paddingContentEnd
        {
            // PORTED_RVA: 0x6de0b1c
            get => layoutInfo.paddingContentEnd;
        }

        public double paddingStartPlusEnd
        {
            // PORTED_RVA: 0x6de0b34
            get => layoutInfo.paddingStartPlusEnd;
        }

        public double spacing
        {
            // PORTED_RVA: 0x6de0b4c
            get => layoutInfo.spacing;
        }

        public RectTransform.Edge startEdge
        {
            // PORTED_RVA: 0x6de0b64
            get => layoutInfo.startEdge;
        }

        public RectTransform.Edge endEdge
        {
            // PORTED_RVA: 0x6de0b7c
            get => layoutInfo.endEdge;
        }

        public RectTransform.Edge transvStartEdge
        {
            // PORTED_RVA: 0x6de0b94
            get => layoutInfo.transvStartEdge;
        }

        public int hor0_vert1
        {
            // PORTED_RVA: 0x6de0bac
            get => layoutInfo.hor0_vert1;
        }

        public int hor1_vertMinus1
        {
            // PORTED_RVA: 0x6de0bc4
            get => layoutInfo.hor1_vertMinus1;
        }

        // PORTED_RVA: 0x6de0bdc
        // PORTED_RVA: 0x6de0be4
        public double ctVirtualInsetFromVPS_Cached { get; private set; }

        public Vector2 scrollViewSize
        {
            // PORTED_RVA: 0x6de0bec
            get => layoutInfo.scrollViewSize;
        }

        public bool HasScrollViewSizeChanged
        {
            // PORTED_RVA: 0x6de0c04
            get
            {
                Rect rect = _SourceParams.ScrollViewRT.rect;
                if (_SourceParams.ItemTransversalSize == -1f && layoutInfo.transversalPaddingContentStart != -1d)
                {
                    if (layoutInfo.scrollViewSize[layoutInfo.hor0_vert1] != rect.size[layoutInfo.hor0_vert1])
                        return true;
                }
                else
                {
                    if (layoutInfo.scrollViewSize != rect.size)
                        return true;
                }

                return _SourceParams.Viewport.rect.size[layoutInfo.hor0_vert1] != (float)layoutInfo.vpSize;
            }
        }

        public double CTVirtualInsetFromVPE_Cached
        {
            // PORTED_RVA: 0x6de0e28
            get => (layoutInfo.vpSize - ctVirtualSize) - ctVirtualInsetFromVPS_Cached;
        }

        public double VirtualScrollableArea
        {
            // PORTED_RVA: 0x6de0e4c
            get => ctVirtualSize - layoutInfo.vpSize;
        }

        public double AbstractPivot01
        {
            // PORTED_RVA: 0x6de0e6c
            get => _SourceParams.Content.pivot[layoutInfo.hor0_vert1] * layoutInfo.hor1_vertMinus1 + layoutInfo.hor0_vert1;
        }

        // PORTED_RVA: 0x6de0f24
        public static InternalState<TItemViewsHolder> CreateFromSourceParamsOrThrow(BaseParams sourceParams, ItemsDescriptor itemsDescriptor)
        {
            return new InternalState<TItemViewsHolder>(sourceParams, itemsDescriptor);
        }

        // PORTED_RVA: 0x6de0fac
        protected InternalState(BaseParams sourceParams, ItemsDescriptor itemsDescriptor)
        {
            _SourceParams = sourceParams;
            _ItemsDesc = itemsDescriptor;

            var lg = _SourceParams.Content.GetComponent<LayoutGroup>();
            if (lg && lg.enabled)
            {
                lg.enabled = false;
                Debug.Log("LayoutGroup on GameObject " + lg.name + " has beed disabled in order to use OSA");
            }

            var csf = _SourceParams.Content.GetComponent<ContentSizeFitter>();
            if (csf && csf.enabled)
            {
                csf.enabled = false;
                Debug.Log("ContentSizeFitter on GameObject " + csf.name + " has beed disabled in order to use OSA");
            }

            var le = _SourceParams.Content.GetComponent<LayoutElement>();
            if (le)
            {
                UnityEngine.Object.Destroy(le);
                Debug.Log("LayoutElement on GameObject " + _SourceParams.Content.name + " has beed DESTROYED in order to use OSA");
            }
        }

        // PORTED_RVA: 0x6de1328
        public void CacheScrollViewInfo()
        {
            layoutInfo.CacheScrollViewInfo(_SourceParams);
        }

        // PORTED_RVA: 0x6de1348
        public Vector2 GetPointerPositionInCTSpace(PointerEventData currentPointerEventData)
        {
            return UIUtils8.Instance.ScreenPointToLocalPointInRectangle(_SourceParams.Content, currentPointerEventData);
        }

        // PORTED_RVA: 0x6de13fc
        public double GetCTAbstractSpaceVectorLongitudinalComponentFromCTSpaceVector(Vector2 vectorCTSpace)
        {
            return vectorCTSpace[layoutInfo.hor0_vert1] * (double)layoutInfo.hor1_vertMinus1;
        }

        // PORTED_RVA: 0x6de1480
        public double CalculateContentVirtualSize()
        {
            return _ItemsDesc.CumulatedSizeOfAllItems
                + layoutInfo.spacing * Math.Max(0, _ItemsDesc.itemsCount - 1)
                + layoutInfo.paddingStartPlusEnd;
        }

        // PORTED_RVA: 0x6de1534
        public void CorrectPositions(List<TItemViewsHolder> vhs, bool alsoCorrectTransversalPositioning)
        {
            int count = vhs.Count;
            double curInset = GetItemVirtualInsetFromParentStartUsingItemIndexInView(vhs[0].itemIndexInView) + ctVirtualInsetFromVPS_Cached;
            for (int i = 0; i < count; i++)
            {
                var vh = vhs[i];
                double size = _ItemsDesc[vh.itemIndexInView];
                vh.root.SetInsetAndSizeFromParentEdgeWithCurrentAnchors(layoutInfo.startEdge, (float)curInset, (float)size);
                double sp = layoutInfo.spacing;
                if (alsoCorrectTransversalPositioning)
                {
                    float transvInsetStart;
                    float transvSize;
                    GetTransversalInsetStartAndSizeToUse(vh, out transvInsetStart, out transvSize);
                    vh.root.SetInsetAndSizeFromParentEdgeWithCurrentAnchors(layoutInfo.transvStartEdge, transvInsetStart, transvSize);
                }
                curInset += size + sp;
            }
        }

        // PORTED_RVA: 0x6de16f0
        public void UpdateLastProcessedCTVirtualInsetFromVPStart()
        {
            lastProcessedCTVirtualInsetFromVPS = ctVirtualInsetFromVPS_Cached;
        }

        // PORTED_RVA: 0x6de16fc
        public double GetVirtualAbstractNormalizedScrollPosition()
        {
            double vsa = ctVirtualSize - layoutInfo.vpSize;
            if (vsa <= 0d)
                return 1d;
            return Math.Min(0d, ctVirtualInsetFromVPS_Cached) / vsa + 1d;
        }

        // PORTED_RVA: 0x6de1798
        public void UpdateCachedCTVirtInsetFromVPS(double virtualInset, bool allowOutsideBounds)
        {
            if (!allowOutsideBounds)
            {
                double vsa = ctVirtualSize - layoutInfo.vpSize;
                double min = -vsa;
                double max = 0d;
                if (vsa < 0d)
                {
                    min = max = AbstractPivot01 * min;
                }
                virtualInset = Math.Max(min, Math.Min(max, virtualInset));
            }
            ctVirtualInsetFromVPS_Cached = virtualInset;
            if (_SourceParams.optimization.ForceLayoutRebuildOnDrag)
                RebuildLayoutImmediateCompat(_SourceParams.ScrollViewRT);
        }

        // PORTED_RVA: 0x6de1894
        public double GetItemVirtualInsetFromParentStartUsingItemIndexInView(int itemIndexInView)
        {
            double inset = 0d;
            if (itemIndexInView > 0)
                inset = _ItemsDesc.GetItemSizeCumulative(itemIndexInView - 1, true) + layoutInfo.spacing * itemIndexInView;
            return inset + layoutInfo.paddingContentStart;
        }

        // PORTED_RVA: 0x6de1900
        public double GetItemVirtualInsetFromParentEndUsingItemIndexInView(int itemIndexInView)
        {
            return ctVirtualSize - GetItemVirtualInsetFromParentStartUsingItemIndexInView(itemIndexInView) - _ItemsDesc[itemIndexInView];
        }

        // PORTED_RVA: 0x6de1950
        public double GetItemInferredRealInsetFromParentStart(int itemIndexInView)
        {
            return GetItemVirtualInsetFromParentStartUsingItemIndexInView(itemIndexInView) + ctVirtualInsetFromVPS_Cached;
        }

        // PORTED_RVA: 0x6de196c
        public double GetItemInferredRealInsetFromParentEnd(int itemIndexInView)
        {
            return (layoutInfo.vpSize - (GetItemVirtualInsetFromParentStartUsingItemIndexInView(itemIndexInView) + ctVirtualInsetFromVPS_Cached)) - _ItemsDesc[itemIndexInView];
        }

        // PORTED_RVA: 0x6de19c8
        public double GetContentInferredRealInsetFromVPS(TItemViewsHolder firstVH)
        {
            return firstVH.root.GetInsetFromParentEdge(_SourceParams.Content, layoutInfo.startEdge) - layoutInfo.paddingContentStart;
        }

        // PORTED_RVA: 0x6de1a70
        public double GetContentInferredRealInsetFromVPE(TItemViewsHolder lastVH)
        {
            return lastVH.root.GetInsetFromParentEdge(_SourceParams.Content, layoutInfo.endEdge) - layoutInfo.paddingContentEnd;
        }

        // PORTED_RVA: 0x6de1b18
        public double ConvertItemInsetFromParentStart_FromVirtualToInferredReal(double virtualInsetFromParrentStart)
        {
            return ctVirtualInsetFromVPS_Cached + virtualInsetFromParrentStart;
        }

        // PORTED_RVA: 0x6de1b24
        public double GetTargetCTVirtualInsetFromVPSWhenCTSmallerThanVP()
        {
            return -((ctVirtualSize - layoutInfo.vpSize) * AbstractPivot01);
        }

        // PORTED_RVA: 0x6de1b58
        public double GetTargetCTVirtualInsetFromVPSWhenCTSmallerThanVP(double emptyAreaWhenCTSmallerThanVP)
        {
            return AbstractPivot01 * emptyAreaWhenCTSmallerThanVP;
        }

        // PORTED_RVA: 0x6de1b78
        public void GetTransversalInsetStartAndSizeToUse(TItemViewsHolder vh, out float insetStart, out float size)
        {
            float itemTransversalSize = _SourceParams.ItemTransversalSize;
            if (itemTransversalSize == 0f)
            {
                size = (float)layoutInfo.itemsConstantTransversalSize;
                insetStart = (float)layoutInfo.transversalPaddingContentStart;
                return;
            }

            if (itemTransversalSize == -1f)
                size = vh.root.rect.size[1 - layoutInfo.hor0_vert1];
            else
                size = itemTransversalSize;

            if (layoutInfo.transversalPaddingStartPlusEnd == -1d)
                insetStart = (float)((layoutInfo.transversalContentSize - size) * 0.5d);
            else
                insetStart = (float)layoutInfo.transversalPaddingContentStart;
        }

        // PORTED_RVA: 0x6de1cec
        public void CorrectParametersOnCTSizeChange(bool contentPanelEndEdgeStationary, out double? ctInsetFromVPSOverride, ref double additionalCTDragAbstrDelta, double newCTSize, double deltaSize)
        {
            if (deltaSize >= 0d)
            {
                ctInsetFromVPSOverride = null;
                return;
            }

            double vp = layoutInfo.vpSize;
            if (newCTSize - vp < 0d)
            {
                ctInsetFromVPSOverride = -((newCTSize - vp) * AbstractPivot01);
                return;
            }

            if (contentPanelEndEdgeStationary)
            {
                double insetFromVPS = ctVirtualInsetFromVPS_Cached;
                if (insetFromVPS > 0d)
                {
                    ctInsetFromVPSOverride = 0d;
                    additionalCTDragAbstrDelta = deltaSize - insetFromVPS;
                }
                else
                {
                    double afterInset = insetFromVPS - deltaSize;
                    if (afterInset >= 0d)
                    {
                        ctInsetFromVPSOverride = 0d;
                        additionalCTDragAbstrDelta = -afterInset;
                    }
                    else
                    {
                        ctInsetFromVPSOverride = null;
                    }
                }
            }
            else
            {
                double insetFromVPE = (vp - ctVirtualSize) - ctVirtualInsetFromVPS_Cached;
                if (insetFromVPE > 0d)
                {
                    ctInsetFromVPSOverride = vp - newCTSize;
                    additionalCTDragAbstrDelta = insetFromVPE - deltaSize;
                }
                else
                {
                    double afterInset = insetFromVPE - deltaSize;
                    if (afterInset >= 0d)
                    {
                        ctInsetFromVPSOverride = vp - newCTSize;
                        additionalCTDragAbstrDelta = afterInset;
                    }
                    else
                    {
                        ctInsetFromVPSOverride = null;
                    }
                }
            }
        }

        // PORTED_RVA: 0x6de1e90
        public void RebuildLayoutImmediateCompat(RectTransform rectTransform)
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
        }

        // PORTED_RVA: 0x6de1ee8
        public bool ConsumeFlag_computeVisibilityTwinPassScheduled()
        {
            bool prev = computeVisibilityTwinPassScheduled;
            computeVisibilityTwinPassScheduled = false;
            return prev;
        }

        // PORTED_RVA: 0x6de1ef8
        public bool ConsumeFlag_preferKeepingCTEndEdgeStationaryInNextComputeVisibilityTwinPass()
        {
            bool prev = preferKeepingCTEndEdgeStationaryInNextComputeVisibilityTwinPass;
            preferKeepingCTEndEdgeStationaryInNextComputeVisibilityTwinPass = false;
            return prev;
        }
    }
}

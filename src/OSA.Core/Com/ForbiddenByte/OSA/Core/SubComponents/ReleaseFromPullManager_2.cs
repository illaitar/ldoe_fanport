// PORTED_CLASS: Com.ForbiddenByte.OSA.Core.SubComponents.ReleaseFromPullManager`2
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using frame8.Logic.Misc.Other.Extensions;

namespace Com.ForbiddenByte.OSA.Core.SubComponents
{
    internal class ReleaseFromPullManager<TParams, TItemViewsHolder>
        where TParams : BaseParams
        where TItemViewsHolder : BaseItemViewsHolder
    {
        public bool inProgress;
        public double targetCTInsetFromVPS;
        private OSA<TParams, TItemViewsHolder> _Adapter;
        private ComputeVisibilityParams _ComputeVisibilityParams_Reusable = new ComputeVisibilityParams();

        // PORTED_RVA: 0x7a43214
        public ReleaseFromPullManager(OSA<TParams, TItemViewsHolder> adapter)
        {
            _Adapter = adapter;
        }

        // PORTED_RVA: 0x7a4329c
        public double CalculateFirstItemTargetInsetFromVPS()
        {
            return targetCTInsetFromVPS + _Adapter._InternalState.paddingContentStart;
        }

        // PORTED_RVA: 0x7a432e0
        public double CalculateFirstItemInsetFromVPS()
        {
            var firstVH = _Adapter.GetItemViewsHolder(0);
            double firstItemInsetFromVPS = firstVH.root.GetInsetFromParentEdge(_Adapter.Parameters.Content, _Adapter._InternalState.startEdge);
            if (firstVH.itemIndexInView > 0)
                firstItemInsetFromVPS -= _Adapter._InternalState.GetItemVirtualInsetFromParentStartUsingItemIndexInView(firstVH.itemIndexInView) - _Adapter._InternalState.paddingContentStart;
            return firstItemInsetFromVPS;
        }

        // PORTED_RVA: 0x7a43420
        public void FinishNowByDraggingItems(bool computeVisibility)
        {
            if (!inProgress)
                return;

            double delta = CalculateFirstItemTargetInsetFromVPS() - CalculateFirstItemInsetFromVPS();
            if (delta != 0d)
                _Adapter.DragVisibleItemsRangeUnchecked(0, _Adapter.VisibleItemsCount, delta, true, computeVisibility, true, true);

            inProgress = false;
        }

        // PORTED_RVA: 0x7a434bc
        public void FinishNowBySettingContentInset(bool computeVisibility)
        {
            _ComputeVisibilityParams_Reusable.overrideDelta = targetCTInsetFromVPS - _Adapter._InternalState.ctVirtualInsetFromVPS_Cached;
            var p = new ContentSizeOrPositionChangeParams
            {
                cancelSnappingIfAny = true,
                fireScrollPositionChangedEvent = true,
                keepVelocity = true,
                allowOutsideBounds = false,
                contentEndEdgeStationary = false,
                computeVisibilityParams = computeVisibility ? _ComputeVisibilityParams_Reusable : null,
            };
            bool looped;
            _Adapter.SetContentVirtualInsetFromViewportStart(targetCTInsetFromVPS, ref p, out looped);
            inProgress = false;
        }

        // PORTED_RVA: 0x7a435cc
        public bool IsPulled()
        {
            return _Adapter._InternalState.ctVirtualInsetFromVPS_Cached > 0.00001d
                || _Adapter._InternalState.CTVirtualInsetFromVPE_Cached > 0.00001d;
        }
    }
}

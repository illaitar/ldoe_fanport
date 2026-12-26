// PORTED_CLASS: Com.ForbiddenByte.OSA.Core.IOSA
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Com.ForbiddenByte.OSA.Core
{
    public interface IOSA : global::frame8.Logic.Misc.Visual.UI.IScrollRectProxy, global::UnityEngine.EventSystems.IInitializePotentialDragHandler, global::UnityEngine.EventSystems.IEventSystemHandler, global::UnityEngine.EventSystems.IBeginDragHandler, global::UnityEngine.EventSystems.IDragHandler, global::UnityEngine.EventSystems.IEndDragHandler, global::UnityEngine.EventSystems.IScrollHandler
    {
        event global::System.Action Initialized;
        event global::System.Action<int, int> ItemsRefreshed;
        event global::System.Action ScrollViewSizeChanged;
        global::Com.ForbiddenByte.OSA.Core.BaseParams BaseParameters { get; }
        global::UnityEngine.MonoBehaviour AsMonoBehaviour { get; }
        double ContentVirtualInsetFromViewportStart { get; }
        double ContentVirtualInsetFromViewportEnd { get; }
        int VisibleItemsCount { get; }
        int RecyclableItemsCount { get; }
        int BufferedRecyclableItemsCount { get; }
        bool IsDragging { get; }
        bool InsertAtIndexSupported { get; }
        bool RemoveFromIndexSupported { get; }
        float Time { get; }
        float DeltaTime { get; }
        void Init();
        void ChangeItemsCount(global::Com.ForbiddenByte.OSA.Core.ItemCountChangeMode changeMode, int itemsCount, int indexIfAppendingOrRemoving = -1, bool contentPanelEndEdgeStationary = false, bool keepVelocity = false);
        void Refresh(bool contentPanelEndEdgeStationary = false, bool keepVelocity = false);
        void ResetItems(int itemsCount, bool contentPanelEndEdgeStationary = false, bool keepVelocity = false);
        void InsertItems(int index, int itemsCount, bool contentPanelEndEdgeStationary = false, bool keepVelocity = false);
        void RemoveItems(int index, int itemsCount, bool contentPanelEndEdgeStationary = false, bool keepVelocity = false);
        double SetVirtualAbstractNormalizedScrollPosition(double pos, bool computeVisibilityNow, out bool looped, bool keepVelocity = false);
        int GetItemsCount();
        void ScrollTo(int itemIndex, float normalizedOffsetFromViewportStart = 0f, float normalizedPositionOfItemPivotToUse = 0f);
        bool SmoothScrollTo(int itemIndex, float duration, float normalizedOffsetFromViewportStart = 0f, float normalizedPositionOfItemPivotToUse = 0f, global::System.Func<float, bool> onProgress = default, global::System.Action onDone = default, bool overrideCurrentScrollingAnimation = false);
        void BringToView(int itemIndex, global::System.Nullable<float> spacingFromViewportEdge = default);
        bool SmoothBringToView(int itemIndex, float duration, global::System.Nullable<float> spacingFromViewportEdge = default, global::System.Func<float, bool> onProgress = default, global::System.Action onDone = default, bool overrideCurrentScrollingAnimation = false);
        global::Com.ForbiddenByte.OSA.Core.AbstractViewsHolder GetViewsHolderClosestToViewportLongitudinalNormalizedAbstractPoint(global::UnityEngine.Canvas canvas, global::UnityEngine.RectTransform canvasRectTransform, float viewportPoint01, float itemPoint01, out float distance);
        global::Com.ForbiddenByte.OSA.Core.LayoutInfo GetLayoutInfoReadonly();
        float GetItemRealInsetFromParentStart(global::UnityEngine.RectTransform withRoot);
        float GetItemRealInsetFromParentEnd(global::UnityEngine.RectTransform withRoot);
        global::Com.ForbiddenByte.OSA.Core.BaseItemViewsHolder GetBaseItemViewsHolder(int vhIndex);
        global::Com.ForbiddenByte.OSA.Core.BaseItemViewsHolder GetBaseItemViewsHolderIfVisible(int withItemIndex);
        global::Com.ForbiddenByte.OSA.Core.BaseItemViewsHolder GetBaseItemViewsHolderIfVisible(global::UnityEngine.RectTransform withRoot);
        global::System.Type GetViewsHolderType();
        void ScheduleForceRebuildLayout();
        void ForceRebuildLayoutNow();
        global::Com.ForbiddenByte.OSA.Core.SubComponents.BaseNavigationManager GetBaseNavigationManager();
    }
}

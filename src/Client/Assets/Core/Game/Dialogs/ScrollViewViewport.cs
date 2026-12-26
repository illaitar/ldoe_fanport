// PORTED_CLASS: Assets.Core.Game.Dialogs.ScrollViewViewport
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    public sealed class ScrollViewViewport : IVirtualListViewport, IDeferredCallHandler
    {
        private readonly ScrollView _scroll;
        private readonly Scroller _scroller;
        private readonly DeferredCall _scheduled;

        public IVirtualListViewportHandler Handler { get; set; }
        public VirtualListAxis Axis { get; }

        // PORTED_RVA: 0x4d51a80
        public float Offset => Axis == VirtualListAxis.Horizontal ? _scroll.scrollOffset.x : _scroll.scrollOffset.y;

        // PORTED_RVA: 0x4d51abc
        public float Extent => Axis == VirtualListAxis.Horizontal ? _scroll.contentViewport.layout.width : _scroll.contentViewport.layout.height;

        public VisualElement Container { get; }

        // PORTED_RVA: 0x4d5187c
        public ScrollViewViewport(ScrollView scroll, VirtualListAxis axis, VisualElement container = null)
        {
            _scroll = scroll;
            Axis = axis;
            Container = container ?? scroll.contentContainer;
            _scroller = axis == VirtualListAxis.Horizontal ? scroll.horizontalScroller : scroll.verticalScroller;
            _scheduled = new DeferredCall(scroll) { Handler = this };
            _scroller.valueChanged += OnScrollerValueChanged;
            _scroll.contentViewport.RegisterCallback<GeometryChangedEvent>(OnGeometryChanged);
        }

        // PORTED_RVA: 0x4d51b4c
        public void Schedule()
        {
            _scheduled.Request();
        }

        // PORTED_RVA: 0x4d51b64
        public void CancelSchedule()
        {
            _scheduled.Cancel();
        }

        // PORTED_RVA: 0x4d51b7c
        public void OnDeferredCall(DeferredCall call)
        {
            Handler?.OnViewportScheduled();
        }

        // PORTED_RVA: 0x4d51c28
        private void OnScrollerValueChanged(float value)
        {
            Handler?.OnViewportChanged();
        }

        // PORTED_RVA: 0x4d51cd0
        private void OnGeometryChanged(GeometryChangedEvent evt)
        {
            Handler?.OnViewportChanged();
        }
    }
}

// PORTED_CLASS: Com.ForbiddenByte.OSA.Util.ScrollViews.UnityScrollRectProxy
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using frame8.Logic.Misc.Other.Extensions;
using frame8.Logic.Misc.Visual.UI;

namespace Com.ForbiddenByte.OSA.Util.ScrollViews
{
    [global::UnityEngine.RequireComponent(typeof(global::UnityEngine.UI.ScrollRect))]
    public class UnityScrollRectProxy : global::UnityEngine.MonoBehaviour, global::frame8.Logic.Misc.Visual.UI.IScrollRectProxy
    {
        private global::UnityEngine.UI.ScrollRect _ScrollRect;
        public event global::System.Action<double> ScrollPositionChanged;

        // PORTED_RVA: 0x903e114
        public bool IsInitialized
        {
            get => ScrollRect != null;
        }

        public global::UnityEngine.Vector2 Velocity
        {
            // PORTED_RVA: 0x903e21c
            get => ScrollRect.velocity;
            // PORTED_RVA: 0x903e238
            set => ScrollRect.velocity = value;
        }

        // PORTED_RVA: 0x903e264
        public bool IsHorizontal
        {
            get => ScrollRect.horizontal;
        }

        // PORTED_RVA: 0x903e280
        public bool IsVertical
        {
            get => ScrollRect.vertical;
        }

        // PORTED_RVA: 0x903e29c
        public global::UnityEngine.RectTransform Content
        {
            get => ScrollRect.content;
        }

        // PORTED_RVA: 0x903e2b8
        public global::UnityEngine.RectTransform Viewport
        {
            get => ScrollRect.viewport;
        }

        // PORTED_RVA: 0x903e2d4
        public double ContentInsetFromViewportStart
        {
            get => ScrollRect.content.GetInsetFromParentEdge(ScrollRect.viewport, this.GetStartEdge());
        }

        // PORTED_RVA: 0x903e37c
        public double ContentInsetFromViewportEnd
        {
            get => ScrollRect.content.GetInsetFromParentEdge(ScrollRect.viewport, this.GetEndEdge());
        }

        // PORTED_RVA: 0x903e180
        private global::UnityEngine.UI.ScrollRect ScrollRect
        {
            get
            {
                if (!_ScrollRect)
                    _ScrollRect = GetComponent<global::UnityEngine.UI.ScrollRect>();
                return _ScrollRect;
            }
        }

        // PORTED_RVA: 0x903e8b8
        global::UnityEngine.GameObject global::frame8.Logic.Misc.Visual.UI.IScrollRectProxy.gameObject
        {
            get => gameObject;
        }

        // PORTED_RVA: 0x903e424
        private void Awake()
        {
            if (ScrollRect == null)
                throw new global::UnityEngine.UnityException(GetType().Name + ": No ScrollRect component found");
        }

        // PORTED_RVA: 0x903e678
        public void SetNormalizedPosition(double normalizedPosition)
        {
            if (IsHorizontal)
                ScrollRect.horizontalNormalizedPosition = (float)normalizedPosition;
            else
                ScrollRect.verticalNormalizedPosition = (float)normalizedPosition;
        }

        // PORTED_RVA: 0x903e6dc
        public double GetNormalizedPosition()
        {
            if (IsHorizontal)
                return ScrollRect.horizontalNormalizedPosition;
            return ScrollRect.verticalNormalizedPosition;
        }

        // PORTED_RVA: 0x903e72c
        public double GetContentSize()
        {
            if (IsHorizontal)
                return ScrollRect.content.rect.width;
            return ScrollRect.content.rect.height;
        }

        // PORTED_RVA: 0x903e7dc
        public double GetViewportSize()
        {
            if (IsHorizontal)
                return ScrollRect.viewport.rect.width;
            return ScrollRect.viewport.rect.height;
        }

        // PORTED_RVA: 0x903e88c
        public void StopMovement()
        {
            ScrollRect.StopMovement();
        }

        // PORTED_RVA: 0x903e8b0
        public UnityScrollRectProxy()
        {
        }
    }
}

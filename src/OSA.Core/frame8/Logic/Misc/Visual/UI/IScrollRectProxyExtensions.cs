// PORTED_CLASS: frame8.Logic.Misc.Visual.UI.IScrollRectProxyExtensions
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;

namespace frame8.Logic.Misc.Visual.UI
{
    public static class IScrollRectProxyExtensions
    {
        // PORTED_RVA: 0x9021bfc
        public static double GetScrollableArea(this IScrollRectProxy proxy)
        {
            return proxy.GetContentSize() - proxy.GetViewportSize();
        }

        // PORTED_RVA: 0x9021d0c
        public static double GetContentSizeToViewportRatio(this IScrollRectProxy proxy)
        {
            return proxy.GetContentSize() / proxy.GetViewportSize();
        }

        // PORTED_RVA: 0x9021e1c
        public static RectTransform.Edge GetStartEdge(this IScrollRectProxy proxy)
        {
            return proxy.IsHorizontal ? RectTransform.Edge.Left : RectTransform.Edge.Top;
        }

        // PORTED_RVA: 0x9021ecc
        public static RectTransform.Edge GetEndEdge(this IScrollRectProxy proxy)
        {
            return proxy.IsHorizontal ? RectTransform.Edge.Right : RectTransform.Edge.Bottom;
        }
    }
}

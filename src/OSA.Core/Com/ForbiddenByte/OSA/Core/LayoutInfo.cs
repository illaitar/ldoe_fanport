// PORTED_CLASS: Com.ForbiddenByte.OSA.Core.LayoutInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;

namespace Com.ForbiddenByte.OSA.Core
{
    public class LayoutInfo
    {
        public readonly Vector2 constantAnchorPosForAllItems = new Vector2(0f, 1f);

        // PORTED_RVA: 0x902e0c8
        // PORTED_RVA: 0x902e0d0
        public Vector2 scrollViewSize { get; private set; }

        // PORTED_RVA: 0x902e0d8
        // PORTED_RVA: 0x902e0e0
        public double vpSize { get; private set; }

        // PORTED_RVA: 0x902e0e8
        // PORTED_RVA: 0x902e0f0
        public double transversalContentSize { get; private set; }

        // PORTED_RVA: 0x902e0f8
        // PORTED_RVA: 0x902e100
        public double paddingContentStart { get; private set; }

        // PORTED_RVA: 0x902e108
        // PORTED_RVA: 0x902e110
        public double transversalPaddingContentStart { get; private set; }

        // PORTED_RVA: 0x902e118
        // PORTED_RVA: 0x902e120
        public double transversalPaddingContentEnd { get; private set; }

        // PORTED_RVA: 0x902e128
        // PORTED_RVA: 0x902e130
        public double paddingContentEnd { get; private set; }

        // PORTED_RVA: 0x902e138
        // PORTED_RVA: 0x902e140
        public double paddingStartPlusEnd { get; private set; }

        // PORTED_RVA: 0x902e148
        // PORTED_RVA: 0x902e150
        public double transversalPaddingStartPlusEnd { get; private set; }

        // PORTED_RVA: 0x902e158
        // PORTED_RVA: 0x902e160
        public double spacing { get; private set; }

        // PORTED_RVA: 0x902e168
        // PORTED_RVA: 0x902e170
        public double itemsConstantTransversalSize { get; private set; }

        // PORTED_RVA: 0x902e178
        // PORTED_RVA: 0x902e180
        public RectTransform.Edge startEdge { get; private set; }

        // PORTED_RVA: 0x902e188
        // PORTED_RVA: 0x902e190
        public RectTransform.Edge endEdge { get; private set; }

        // PORTED_RVA: 0x902e198
        // PORTED_RVA: 0x902e1a0
        public RectTransform.Edge transvStartEdge { get; private set; }

        // PORTED_RVA: 0x902e1a8
        // PORTED_RVA: 0x902e1b0
        public int hor0_vert1 { get; private set; }

        // PORTED_RVA: 0x902e1b8
        // PORTED_RVA: 0x902e1c0
        public int hor1_vertMinus1 { get; private set; }

        // PORTED_RVA: 0x902e1c8
        internal void CacheScrollViewInfo(BaseParams parameters)
        {
            scrollViewSize = parameters.ScrollViewRT.rect.size;
            Rect viewportRect = parameters.Viewport.rect;
            Rect contentRect = parameters.Content.rect;
            if (parameters.IsHorizontal)
            {
                startEdge = RectTransform.Edge.Left;
                endEdge = RectTransform.Edge.Right;
                transvStartEdge = RectTransform.Edge.Top;
                hor0_vert1 = 0;
                hor1_vertMinus1 = 1;
                vpSize = viewportRect.size.x;
                paddingContentStart = parameters.ContentPadding.left;
                paddingContentEnd = parameters.ContentPadding.right;
                transversalPaddingContentStart = parameters.ContentPadding.top;
                transversalPaddingContentEnd = parameters.ContentPadding.bottom;
            }
            else
            {
                startEdge = RectTransform.Edge.Top;
                endEdge = RectTransform.Edge.Bottom;
                transvStartEdge = RectTransform.Edge.Left;
                hor0_vert1 = 1;
                hor1_vertMinus1 = -1;
                vpSize = viewportRect.size.y;
                paddingContentStart = parameters.ContentPadding.top;
                paddingContentEnd = parameters.ContentPadding.bottom;
                transversalPaddingContentStart = parameters.ContentPadding.left;
                transversalPaddingContentEnd = parameters.ContentPadding.right;
            }

            transversalContentSize = contentRect.size[1 - hor0_vert1];

            if (transversalPaddingContentStart == -1d || transversalPaddingContentEnd == -1d)
            {
                if (parameters.ItemTransversalSize == 0f)
                    throw new OSAException("ItemTransversalSize is 0, meaning the item should fill the available space transversally, but the transversal padding is not specified (it's -1, which is a reserved value)");

                transversalPaddingContentStart = -1d;
                transversalPaddingContentEnd = -1d;
                transversalPaddingStartPlusEnd = -1d;
                itemsConstantTransversalSize = -1d;
            }
            else
            {
                transversalPaddingStartPlusEnd = transversalPaddingContentStart + transversalPaddingContentEnd;
                itemsConstantTransversalSize = transversalContentSize - transversalPaddingStartPlusEnd;
            }

            spacing = parameters.ContentSpacing;
            if (parameters.effects.LoopItems && (paddingContentStart != spacing || paddingContentEnd != spacing))
                throw new OSAException("When looping is active, the content padding should be the same as content spacing. This is handled automatically in Params.InitIfNeeded(). If you overrode method, please call base's implementation first");

            paddingStartPlusEnd = paddingContentStart + paddingContentEnd;
        }

        // PORTED_RVA: 0x902e500
        public LayoutInfo()
        {
        }
    }
}

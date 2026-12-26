// PORTED_CLASS: frame8.Logic.Misc.Other.Extensions.RectTransformExtensions
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;

namespace frame8.Logic.Misc.Other.Extensions
{
    public static class RectTransformExtensions
    {
        // PORTED_RVA: 0x9027004
        private static Func<RectTransform, RectTransform, float>[] _GetInsetFromParentEdge_MappedActions = new Func<RectTransform, RectTransform, float>[]
        {
            GetInsetFromParentLeftEdge,
            GetInsetFromParentRightEdge,
            GetInsetFromParentTopEdge,
            GetInsetFromParentBottomEdge,
        };

        // PORTED_RVA: 0x9025f6c
        public static bool IsLocalPointInRect(this RectTransform rt, Vector2 localPoint)
        {
            return rt.ConvertLocalPointToPointNormalizedBySize(localPoint).HasComponentsWithin01();
        }

        // PORTED_RVA: 0x9025524
        public static Vector2 GetBottomLeftCornerDisplacementFromParentBottomLeftCorner(this RectTransform rt)
        {
            Rect rect = rt.rect;
            Rect parentRect = (rt.parent as RectTransform).rect;
            Vector3 localPos = rt.localPosition;
            return new Vector2(rect.x - parentRect.x + localPos.x, rect.y - parentRect.y + localPos.y);
        }

        // PORTED_RVA: 0x9025ff4
        public static Vector2 ConvertLocalPointToPointNormalizedBySize(this RectTransform rt, Vector2 localPoint)
        {
            Vector2 size = rt.rect.size;
            Vector2 pivot = rt.pivot;
            return new Vector2((localPoint.x + size.x * pivot.x) / size.x, (localPoint.y + size.y * pivot.y) / size.y);
        }

        // PORTED_RVA: 0x9024fa4
        public static Vector2 ConvertPointNormalizedBySizeToLocalPoint(this RectTransform rt, Vector2 normalizedBySize01)
        {
            Vector2 size = rt.rect.size;
            Vector2 pivot = rt.pivot;
            return new Vector2(normalizedBySize01.x * size.x - size.x * pivot.x, normalizedBySize01.y * size.y - size.y * pivot.y);
        }

        // PORTED_RVA: 0x90260b8
        public static float GetInsetFromParentLeftEdge(this RectTransform child, RectTransform parentHint)
        {
            Vector2 pivot = parentHint.pivot;
            Rect rect = parentHint.rect;
            return child.GetInsetFromParentLeftEdge(ref pivot, ref rect);
        }

        // PORTED_RVA: 0x9026158
        public static float GetInsetFromParentLeftEdge(this RectTransform child, ref Vector2 parentPivot, ref Rect parentRect)
        {
            return child.localPosition.x + parentPivot.x * parentRect.width + child.rect.x;
        }

        // PORTED_RVA: 0x9026200
        public static float GetInsetFromParentRightEdge(this RectTransform child, RectTransform parentHint)
        {
            Vector2 pivot = parentHint.pivot;
            Rect rect = parentHint.rect;
            return child.GetInsetFromParentRightEdge(ref pivot, ref rect);
        }

        // PORTED_RVA: 0x90262a0
        public static float GetInsetFromParentRightEdge(this RectTransform child, ref Vector2 parentPivot, ref Rect parentRect)
        {
            return (1f - parentPivot.x) * parentRect.width - (child.rect.width + child.rect.x) - child.localPosition.x;
        }

        // PORTED_RVA: 0x9026354
        public static float GetInsetFromParentTopEdge(this RectTransform child, RectTransform parentHint)
        {
            Vector2 pivot = parentHint.pivot;
            Rect rect = parentHint.rect;
            return child.GetInsetFromParentTopEdge(ref pivot, ref rect);
        }

        // PORTED_RVA: 0x90263f4
        public static float GetInsetFromParentTopEdge(this RectTransform child, ref Vector2 parentPivot, ref Rect parentRect)
        {
            return (1f - parentPivot.y) * parentRect.height - (child.rect.height + child.rect.y) - child.localPosition.y;
        }

        // PORTED_RVA: 0x90264a8
        public static float GetInsetFromParentBottomEdge(this RectTransform child, RectTransform parentHint)
        {
            Vector2 pivot = parentHint.pivot;
            Rect rect = parentHint.rect;
            return child.GetInsetFromParentBottomEdge(ref pivot, ref rect);
        }

        // PORTED_RVA: 0x9026548
        public static float GetInsetFromParentBottomEdge(this RectTransform child, ref Vector2 parentPivot, ref Rect parentRect)
        {
            return child.localPosition.y + parentPivot.y * parentRect.height + child.rect.y;
        }

        // PORTED_RVA: 0x90222d0
        public static float GetInsetFromParentEdge(this RectTransform child, RectTransform parentHint, RectTransform.Edge parentEdge)
        {
            return _GetInsetFromParentEdge_MappedActions[(int)parentEdge](child, parentHint);
        }

        // PORTED_RVA: 0x90265f0
        public static void SetInsetAndSizeFromParentLeftEdgeWithCurrentAnchors(this RectTransform child, float newInset, float newSize)
        {
            child.SetInsetAndSizeFromParentEdgeWithCurrentAnchors(RectTransform.Edge.Left, newInset, newSize);
        }

        // PORTED_RVA: 0x9026804
        public static void SetInsetAndSizeFromParentRightEdgeWithCurrentAnchors(this RectTransform child, float newInset, float newSize)
        {
            child.SetInsetAndSizeFromParentEdgeWithCurrentAnchors(RectTransform.Edge.Right, newInset, newSize);
        }

        // PORTED_RVA: 0x9026874
        public static void SetInsetAndSizeFromParentTopEdgeWithCurrentAnchors(this RectTransform child, float newInset, float newSize)
        {
            child.SetInsetAndSizeFromParentEdgeWithCurrentAnchors(RectTransform.Edge.Top, newInset, newSize);
        }

        // PORTED_RVA: 0x90268e4
        public static void SetInsetAndSizeFromParentBottomEdgeWithCurrentAnchors(this RectTransform child, float newInset, float newSize)
        {
            child.SetInsetAndSizeFromParentEdgeWithCurrentAnchors(RectTransform.Edge.Bottom, newInset, newSize);
        }

        // PORTED_RVA: 0x9026954
        private static void AfterSetInsetAndSizeFromParentEdgeWithCurrentAnchors_RestoreAnchorsIfNeeded(RectTransform child, int axisIndex, Vector2 origSizeDelta, ref Vector2 origAnchorMin, ref Vector2 origAnchorMax, float sizeChange)
        {
            Vector3 localPosition = child.localPosition;
            bool changed = false;
            if (child.anchorMin != origAnchorMin)
            {
                child.anchorMin = origAnchorMin;
                changed = true;
            }
            if (child.anchorMax != origAnchorMax)
            {
                child.anchorMax = origAnchorMax;
                changed = true;
            }
            if (!changed)
                return;

            child.localPosition = localPosition;
            origSizeDelta[axisIndex] += sizeChange;
            child.sizeDelta = origSizeDelta;
        }

        // PORTED_RVA: 0x9026b10
        public static void SetSizeFromParentEdgeWithCurrentAnchors(this RectTransform child, RectTransform parentCached, RectTransform.Edge fixedEdge, float newSize)
        {
            float inset = child.GetInsetFromParentEdge(parentCached, fixedEdge);
            child.SetInsetAndSizeFromParentEdgeWithCurrentAnchors(fixedEdge, inset, newSize);
        }

        // PORTED_RVA: 0x9026660
        public static void SetInsetAndSizeFromParentEdgeWithCurrentAnchors(this RectTransform child, RectTransform.Edge fixedEdge, float newInset, float newSize)
        {
            int axisIndex = (int)fixedEdge / 2;
            Vector2 origAnchorMin = child.anchorMin;
            Vector2 origAnchorMax = child.anchorMax;
            Vector2 origSizeDelta = child.sizeDelta;
            float origSize = child.rect.size[axisIndex];
            child.SetInsetAndSizeFromParentEdge(fixedEdge, newInset, newSize);
            AfterSetInsetAndSizeFromParentEdgeWithCurrentAnchors_RestoreAnchorsIfNeeded(child, axisIndex, origSizeDelta, ref origAnchorMin, ref origAnchorMax, newSize - origSize);
        }

        // PORTED_RVA: 0x9026b98
        public static void MatchParentSize(this RectTransform rt, bool preservePivot)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.sizeDelta = Vector3.zero;
            Vector2 pivot = rt.pivot;
            rt.pivot = Vector2.one * 0.5f;
            rt.anchoredPosition = Vector3.zero;
            if (preservePivot)
                rt.pivot = pivot;
        }

        // PORTED_RVA: 0x9026d40
        public static void TryClampPositionToParentBoundary(this RectTransform rt)
        {
            Canvas rootCanvas = null;
            Transform cur = rt;
            while ((cur = cur.parent))
            {
                var c = cur.GetComponent<Canvas>();
                if (c)
                    rootCanvas = c;
            }
            if (!rootCanvas)
                return;

            RectTransform canvasRT = rootCanvas.transform as RectTransform;
            Vector3[] canvasCorners = new Vector3[4];
            Vector3[] rtCorners = new Vector3[4];
            canvasRT.GetWorldCorners(canvasCorners);
            rt.GetWorldCorners(rtCorners);

            if (rtCorners[0].y <= canvasCorners[0].y)
                rt.SetInsetAndSizeFromParentEdgeWithCurrentAnchors(RectTransform.Edge.Bottom, 20f, rt.rect.size.y);
            else if (rtCorners[1].y >= canvasCorners[1].y)
                rt.SetInsetAndSizeFromParentEdgeWithCurrentAnchors(RectTransform.Edge.Top, 20f, rt.rect.size.y);
        }
    }
}

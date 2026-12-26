// PORTED_CLASS: UnityEngine.UI.Extensions.FlowLayoutGroup
using System.Collections.Generic;

namespace UnityEngine.UI.Extensions
{
    [AddComponentMenu("Layout/Extensions/Flow Layout Group")]
    public class FlowLayoutGroup : LayoutGroup
    {
        public float SpacingX;
        public float SpacingY;
        public bool ExpandHorizontalSpacing;
        public bool ChildForceExpandWidth;
        public bool ChildForceExpandHeight;
        private float _layoutHeight;
        private readonly IList<RectTransform> _rowList = new List<RectTransform>();

        protected bool IsCenterAlign
        {
            // PORTED_RVA: 0x956589c
            get
            {
                return childAlignment == TextAnchor.LowerCenter || childAlignment == TextAnchor.MiddleCenter || childAlignment == TextAnchor.UpperCenter;
            }
        }

        protected bool IsRightAlign
        {
            // PORTED_RVA: 0x95658b8
            get
            {
                return childAlignment == TextAnchor.LowerRight || childAlignment == TextAnchor.MiddleRight || childAlignment == TextAnchor.UpperRight;
            }
        }

        protected bool IsMiddleAlign
        {
            // PORTED_RVA: 0x95658d4
            get
            {
                return childAlignment == TextAnchor.MiddleLeft || childAlignment == TextAnchor.MiddleRight || childAlignment == TextAnchor.MiddleCenter;
            }
        }

        protected bool IsLowerAlign
        {
            // PORTED_RVA: 0x95658e8
            get
            {
                return childAlignment == TextAnchor.LowerLeft || childAlignment == TextAnchor.LowerRight || childAlignment == TextAnchor.LowerCenter;
            }
        }

        // PORTED_RVA: 0x95650a0
        public override void CalculateLayoutInputHorizontal()
        {
            base.CalculateLayoutInputHorizontal();
            float totalMin = GetGreatestMinimumChildWidth() + (float)padding.left + (float)padding.right;
            SetLayoutInputForAxis(totalMin, -1f, -1f, 0);
        }

        // PORTED_RVA: 0x95651c4
        public override void SetLayoutHorizontal()
        {
            SetLayout(rectTransform.rect.width, 0, false);
        }

        // PORTED_RVA: 0x95657a4
        public override void SetLayoutVertical()
        {
            SetLayout(rectTransform.rect.width, 1, false);
        }

        // PORTED_RVA: 0x956581c
        public override void CalculateLayoutInputVertical()
        {
            _layoutHeight = SetLayout(rectTransform.rect.width, 1, true);
        }

        // PORTED_RVA: 0x956523c
        public float SetLayout(float width, int axis, bool layoutInput)
        {
            float height = rectTransform.rect.height;
            float num = rectTransform.rect.width - (float)padding.left - (float)padding.right;
            float num2 = IsLowerAlign ? ((float)padding.bottom) : ((float)padding.top);
            float num3 = 0f;
            float num4 = 0f;
            for (int i = 0; i < rectChildren.Count; i++)
            {
                int index = IsLowerAlign ? (rectChildren.Count - 1 - i) : i;
                RectTransform rect = rectChildren[index];
                float num5 = LayoutUtility.GetPreferredSize(rect, 0);
                float preferredSize = LayoutUtility.GetPreferredSize(rect, 1);
                num5 = Mathf.Min(num5, num);
                if (num3 + num5 > num)
                {
                    num3 -= SpacingX;
                    if (!layoutInput)
                    {
                        float yOffset = CalculateRowVerticalOffset(height, num2, num4);
                        LayoutRow(_rowList, num3, num4, num, padding.left, yOffset, axis);
                    }
                    _rowList.Clear();
                    num2 += num4;
                    num2 += SpacingY;
                    num4 = 0f;
                    num3 = 0f;
                }
                num3 += num5;
                _rowList.Add(rect);
                if (preferredSize > num4)
                {
                    num4 = preferredSize;
                }
                if (i < rectChildren.Count - 1)
                {
                    num3 += SpacingX;
                }
            }
            if (!layoutInput)
            {
                float yOffset2 = CalculateRowVerticalOffset(height, num2, num4);
                num3 -= SpacingX;
                LayoutRow(_rowList, num3, num4, num - ((_rowList.Count > 1) ? SpacingX : 0f), padding.left, yOffset2, axis);
            }
            _rowList.Clear();
            num2 += num4;
            num2 += (float)(IsLowerAlign ? padding.top : padding.bottom);
            if (layoutInput && axis == 1)
            {
                SetLayoutInputForAxis(num2, num2, -1f, axis);
            }
            return num2;
        }

        // PORTED_RVA: 0x95658fc
        private float CalculateRowVerticalOffset(float groupHeight, float yOffset, float currentRowHeight)
        {
            if (IsLowerAlign)
            {
                return groupHeight - yOffset - currentRowHeight;
            }
            if (IsMiddleAlign)
            {
                return groupHeight * 0.5f - _layoutHeight * 0.5f + yOffset;
            }
            return yOffset;
        }

        // PORTED_RVA: 0x9565944
        protected void LayoutRow(IList<RectTransform> contents, float rowWidth, float rowHeight, float maxWidth, float xOffset, float yOffset, int axis)
        {
            float num = xOffset;
            if (!ChildForceExpandWidth && IsCenterAlign)
            {
                num += (maxWidth - rowWidth) * 0.5f;
            }
            else if (!ChildForceExpandWidth && IsRightAlign)
            {
                num += maxWidth - rowWidth;
            }
            float num2 = 0f;
            float num3 = 0f;
            if (ChildForceExpandWidth)
            {
                num2 = (maxWidth - rowWidth) / (float)_rowList.Count;
            }
            else if (ExpandHorizontalSpacing)
            {
                num3 = (maxWidth - rowWidth) / (float)(_rowList.Count - 1);
                if (_rowList.Count > 1)
                {
                    if (IsCenterAlign)
                    {
                        num -= num3 * 0.5f * (float)(_rowList.Count - 1);
                    }
                    else if (IsRightAlign)
                    {
                        num -= num3 * (float)(_rowList.Count - 1);
                    }
                }
            }
            for (int i = 0; i < _rowList.Count; i++)
            {
                int index = IsLowerAlign ? (_rowList.Count - 1 - i) : i;
                RectTransform rect = _rowList[index];
                float a = LayoutUtility.GetPreferredSize(rect, 0) + num2;
                float num4 = LayoutUtility.GetPreferredSize(rect, 1);
                if (ChildForceExpandHeight)
                {
                    num4 = rowHeight;
                }
                a = Mathf.Min(a, maxWidth);
                float num5 = yOffset;
                if (IsMiddleAlign)
                {
                    num5 += (rowHeight - num4) * 0.5f;
                }
                else if (IsLowerAlign)
                {
                    num5 += rowHeight - num4;
                }
                if (ExpandHorizontalSpacing && i > 0)
                {
                    num += num3;
                }
                if (axis == 0)
                {
                    SetChildAlongAxis(rect, 0, num, a);
                }
                else
                {
                    SetChildAlongAxis(rect, 1, num5, num4);
                }
                if (i < _rowList.Count - 1)
                {
                    num += a + SpacingX;
                }
            }
        }

        // PORTED_RVA: 0x9565124
        public float GetGreatestMinimumChildWidth()
        {
            float num = 0f;
            for (int i = 0; i < rectChildren.Count; i++)
            {
                float minWidth = LayoutUtility.GetMinWidth(rectChildren[i]);
                num = Mathf.Max(minWidth, num);
            }
            return num;
        }

        // PORTED_RVA: 0x9565f18
        public FlowLayoutGroup()
        {
        }
    }
}

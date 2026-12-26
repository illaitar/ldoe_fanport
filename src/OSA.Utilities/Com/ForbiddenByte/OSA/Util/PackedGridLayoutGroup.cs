// PORTED_CLASS: Com.ForbiddenByte.OSA.Util.PackedGridLayoutGroup
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Com.ForbiddenByte.OSA.Util
{
    [global::UnityEngine.AddComponentMenu("Layout/Packed Grid Layout Group", 153)]
    public class PackedGridLayoutGroup : global::UnityEngine.UI.LayoutGroup
    {
        public enum AxisOrNone
        {
            Horizontal = 0,
            Vertical = 1,
            None = 2,
        }

        private class ChildSetup
        {
            public global::UnityEngine.RectTransform child;
            public global::Com.ForbiddenByte.OSA.Util.Packer2DBox.Box box;

            // PORTED_RVA: 0x903c160
            public ChildSetup(double width, double height, global::UnityEngine.RectTransform child)
            {
                this.child = child;
                box = new global::Com.ForbiddenByte.OSA.Util.Packer2DBox.Box(width, height);
            }

            // PORTED_RVA: 0x903c5b4
            public void ReinitBox()
            {
                box = new global::Com.ForbiddenByte.OSA.Util.Packer2DBox.Box(box.width, box.height);
            }
        }

        [global::UnityEngine.SerializeField]
        protected float m_ForcedSpacing;
        [global::UnityEngine.TooltipAttribute("The specified axis will have the 'Preferred' size set based on children")]
        [global::UnityEngine.SerializeField]
        protected global::Com.ForbiddenByte.OSA.Util.PackedGridLayoutGroup.AxisOrNone m_childrenControlSize = global::Com.ForbiddenByte.OSA.Util.PackedGridLayoutGroup.AxisOrNone.Vertical;
        [global::UnityEngine.TooltipAttribute("If true, the layout will start with bigger children. The starting position is defined by the 'Child Alignment' property")]
        [global::UnityEngine.SerializeField]
        protected bool m_biggerChildrenFirst = true;
        [global::UnityEngine.TooltipAttribute("Set to as many as possible, if the FPS allows")]
        [global::UnityEngine.RangeAttribute(1f, 7f)]
        [global::UnityEngine.SerializeField]
        protected int m_numPasses = 7;

        public float ForcedSpacing
        {
            // PORTED_RVA: 0x903b09c
            get => m_ForcedSpacing;
            // PORTED_RVA: 0x903b0a4
            set => SetProperty(ref m_ForcedSpacing, value);
        }

        public global::Com.ForbiddenByte.OSA.Util.PackedGridLayoutGroup.AxisOrNone ChildrenControlSize
        {
            // PORTED_RVA: 0x903b100
            get => m_childrenControlSize;
            // PORTED_RVA: 0x903b108
            set => SetProperty(ref m_childrenControlSize, value);
        }

        public bool BiggerChildrenFirst
        {
            // PORTED_RVA: 0x903b164
            get => m_biggerChildrenFirst;
            // PORTED_RVA: 0x903b16c
            set => SetProperty(ref m_biggerChildrenFirst, value);
        }

        public int NumPasses
        {
            // PORTED_RVA: 0x903b1c8
            get => m_numPasses;
            // PORTED_RVA: 0x903b1d0
            set => SetProperty(ref m_numPasses, value);
        }

        // PORTED_RVA: 0x903b22c
        protected PackedGridLayoutGroup()
        {
        }

        // PORTED_RVA: 0x903b248
        public override void CalculateLayoutInputHorizontal()
        {
            base.CalculateLayoutInputHorizontal();
            float minW;
            float prefW;
            if (m_childrenControlSize == global::Com.ForbiddenByte.OSA.Util.PackedGridLayoutGroup.AxisOrNone.Horizontal)
            {
                GetChildSetups(out float width, out _);
                prefW = width + padding.horizontal;
                minW = prefW;
            }
            else
            {
                minW = minWidth;
                prefW = preferredWidth;
            }
            SetLayoutInputForAxis(minW, prefW, -1f, 0);
        }

        // PORTED_RVA: 0x903bc48
        public override void CalculateLayoutInputVertical()
        {
            float minH;
            float prefH;
            if (m_childrenControlSize == global::Com.ForbiddenByte.OSA.Util.PackedGridLayoutGroup.AxisOrNone.Vertical)
            {
                GetChildSetups(out _, out float height);
                prefH = height + padding.vertical;
                minH = prefH;
            }
            else
            {
                minH = minHeight;
                prefH = preferredHeight;
            }
            SetLayoutInputForAxis(minH, prefH, -1f, 1);
        }

        // PORTED_RVA: 0x903bcec
        public override void SetLayoutHorizontal()
        {
            LayoutChildren(true, false);
        }

        // PORTED_RVA: 0x903bf4c
        public override void SetLayoutVertical()
        {
            LayoutChildren(false, true);
        }

        // PORTED_RVA: 0x903bf58
        private void GetInsetAndEdges(float chWidth, float chHeight, out global::UnityEngine.RectTransform.Edge xInsetEdge, out global::UnityEngine.RectTransform.Edge yInsetEdge, out float xAddInset, out float yAddInset)
        {
            var rect = rectTransform.rect;
            xInsetEdge = global::UnityEngine.RectTransform.Edge.Left;
            yInsetEdge = global::UnityEngine.RectTransform.Edge.Top;
            xAddInset = 0f;
            yAddInset = 0f;

            if (m_childrenControlSize != global::Com.ForbiddenByte.OSA.Util.PackedGridLayoutGroup.AxisOrNone.Horizontal)
            {
                switch (childAlignment)
                {
                    case global::UnityEngine.TextAnchor.UpperLeft:
                    case global::UnityEngine.TextAnchor.MiddleLeft:
                    case global::UnityEngine.TextAnchor.LowerLeft:
                        xInsetEdge = global::UnityEngine.RectTransform.Edge.Left;
                        xAddInset = padding.left;
                        break;
                    case global::UnityEngine.TextAnchor.UpperCenter:
                    case global::UnityEngine.TextAnchor.MiddleCenter:
                    case global::UnityEngine.TextAnchor.LowerCenter:
                        xAddInset = global::UnityEngine.Mathf.Max(rect.width - chWidth, padding.horizontal) * 0.5f;
                        break;
                    case global::UnityEngine.TextAnchor.UpperRight:
                    case global::UnityEngine.TextAnchor.MiddleRight:
                    case global::UnityEngine.TextAnchor.LowerRight:
                        xInsetEdge = global::UnityEngine.RectTransform.Edge.Right;
                        xAddInset = padding.right;
                        break;
                }
            }

            if (m_childrenControlSize != global::Com.ForbiddenByte.OSA.Util.PackedGridLayoutGroup.AxisOrNone.Vertical)
            {
                switch (childAlignment)
                {
                    case global::UnityEngine.TextAnchor.UpperLeft:
                    case global::UnityEngine.TextAnchor.UpperCenter:
                    case global::UnityEngine.TextAnchor.UpperRight:
                        yInsetEdge = global::UnityEngine.RectTransform.Edge.Top;
                        yAddInset = padding.top;
                        break;
                    case global::UnityEngine.TextAnchor.MiddleLeft:
                    case global::UnityEngine.TextAnchor.MiddleCenter:
                    case global::UnityEngine.TextAnchor.MiddleRight:
                        yAddInset = global::UnityEngine.Mathf.Max(rect.height - chHeight, padding.vertical) * 0.5f;
                        break;
                    case global::UnityEngine.TextAnchor.LowerLeft:
                    case global::UnityEngine.TextAnchor.LowerCenter:
                    case global::UnityEngine.TextAnchor.LowerRight:
                        yInsetEdge = global::UnityEngine.RectTransform.Edge.Bottom;
                        yAddInset = padding.bottom;
                        break;
                }
            }
        }

        // PORTED_RVA: 0x903bcf8
        private void LayoutChildren(bool hor, bool vert)
        {
            var setups = GetChildSetups(out float chWidth, out float chHeight);
            GetInsetAndEdges(chWidth, chHeight, out var xInsetEdge, out var yInsetEdge, out float xAddInset, out float yAddInset);

            foreach (var setup in setups)
            {
                if (setup.box.position == null)
                    continue;

                if (hor)
                    setup.child.SetInsetAndSizeFromParentEdge(xInsetEdge, xAddInset + (float)setup.box.position.x, (float)setup.box.width - m_ForcedSpacing);
                if (vert)
                    setup.child.SetInsetAndSizeFromParentEdge(yInsetEdge, yAddInset + (float)setup.box.position.y, (float)setup.box.height - m_ForcedSpacing);
            }
        }

        // PORTED_RVA: 0x903b2f0
        private global::System.Collections.Generic.List<global::Com.ForbiddenByte.OSA.Util.PackedGridLayoutGroup.ChildSetup> GetChildSetups(out float width, out float height)
        {
            var setups = new global::System.Collections.Generic.List<global::Com.ForbiddenByte.OSA.Util.PackedGridLayoutGroup.ChildSetup>(rectChildren.Count);
            foreach (var child in rectChildren)
            {
                float w = global::UnityEngine.UI.LayoutUtility.GetPreferredSize(child, 0);
                float h = global::UnityEngine.UI.LayoutUtility.GetPreferredSize(child, 1);
                setups.Add(new global::Com.ForbiddenByte.OSA.Util.PackedGridLayoutGroup.ChildSetup(w, h, child));
            }

            if (m_biggerChildrenFirst)
            {
                setups.Sort((a, b) =>
                {
                    double maxA = global::System.Math.Max(a.box.width, a.box.height);
                    double maxB = global::System.Math.Max(b.box.width, b.box.height);
                    return (int)(maxA == maxB ? b.box.volume - a.box.volume : maxB - maxA);
                });
            }

            float containerW;
            float containerH;
            if (m_childrenControlSize == global::Com.ForbiddenByte.OSA.Util.PackedGridLayoutGroup.AxisOrNone.Vertical)
            {
                containerW = rectTransform.rect.width - padding.horizontal;
                containerH = float.MaxValue;
            }
            else if (m_childrenControlSize == global::Com.ForbiddenByte.OSA.Util.PackedGridLayoutGroup.AxisOrNone.Horizontal)
            {
                containerW = float.MaxValue;
                containerH = rectTransform.rect.height - padding.vertical;
            }
            else
            {
                containerH = rectTransform.rect.height - padding.vertical;
                containerW = rectTransform.rect.width - padding.horizontal;
            }

            var packer = new global::Com.ForbiddenByte.OSA.Util.Packer2DBox(containerW, containerH, 0.0);
            int passes = m_numPasses;
            var boxesPerPass = new global::System.Collections.Generic.List<global::Com.ForbiddenByte.OSA.Util.Packer2DBox.Box>[passes];
            var unpackedCounts = new int[passes];
            var totalWidths = new double[passes];
            var totalHeights = new double[passes];

            int bestPass = -1;
            for (int i = 0; i < passes; ++i)
            {
                var boxes = i == 0
                    ? setups.ConvertAll(c => c.box)
                    : setups.ConvertAll(c => { c.ReinitBox(); return c.box; });

                packer.Pack(boxes, false, (global::Com.ForbiddenByte.OSA.Util.Packer2DBox.NodeChoosingStrategy)i, out double totalW, out double totalH);

                int unpacked = 0;
                for (int j = 0; j < boxes.Count; ++j)
                {
                    if (boxes[j].position == null)
                        ++unpacked;
                }

                boxesPerPass[i] = boxes;
                unpackedCounts[i] = unpacked;
                totalWidths[i] = totalW;
                totalHeights[i] = totalH;

                if (bestPass == -1)
                {
                    bestPass = i;
                    if (unpacked == 0)
                        break;
                }
                else
                {
                    int bestUnpacked = unpackedCounts[bestPass];
                    if (unpacked < bestUnpacked || (unpacked == bestUnpacked && totalW * totalH < totalWidths[i] * totalHeights[i]))
                        bestPass = i;
                }
            }

            if (passes > 1)
            {
                var bestBoxes = boxesPerPass[bestPass];
                for (int i = 0; i < setups.Count; ++i)
                    setups[i].box = bestBoxes[i];
            }

            width = (float)totalWidths[bestPass];
            height = (float)totalHeights[bestPass];
            return setups;
        }
    }
}

// PORTED_CLASS: UnityEngine.UI.Extensions.UILineRenderer
using System;
using System.Collections.Generic;

namespace UnityEngine.UI.Extensions
{
    [AddComponentMenu("UI/Extensions/Primitives/UILineRenderer")]
    public class UILineRenderer : UIPrimitiveBase
    {
        private enum SegmentType
        {
            Start = 0,
            Middle = 1,
            End = 2
        }

        public enum JoinType
        {
            Bevel = 0,
            Miter = 1
        }

        public enum BezierType
        {
            None = 0,
            Quick = 1,
            Basic = 2,
            Improved = 3
        }

        private const float MIN_MITER_JOIN = 0.2617994f;

        private const float MIN_BEVEL_NICE_JOIN = 0.5235988f;

        private static readonly Vector2 UV_TOP_LEFT;

        private static readonly Vector2 UV_BOTTOM_LEFT;

        private static readonly Vector2 UV_TOP_CENTER;

        private static readonly Vector2 UV_BOTTOM_CENTER;

        private static readonly Vector2 UV_TOP_RIGHT;

        private static readonly Vector2 UV_BOTTOM_RIGHT;

        private static readonly Vector2[] startUvs;

        private static readonly Vector2[] middleUvs;

        private static readonly Vector2[] endUvs;

        [SerializeField]
        private Rect m_UVRect = new Rect(0f, 0f, 1f, 1f);

        [SerializeField]
        private Vector2[] m_points;

        public float LineThickness = 2f;

        public bool UseMargins;

        public Vector2 Margin;

        public bool relativeSize;

        public bool LineList;

        public bool LineCaps;

        public JoinType LineJoins;

        public BezierType BezierMode;

        public int BezierSegmentsPerCurve = 10;

        public Rect uvRect
        {
            // PORTED_RVA: 0x956d1f8
            get => m_UVRect;
            // PORTED_RVA: 0x956d204
            set
            {
                if (!(m_UVRect == value))
                {
                    m_UVRect = value;
                    SetVerticesDirty();
                }
            }
        }

        public Vector2[] Points
        {
            // PORTED_RVA: 0x956d2e0
            get => m_points;
            // PORTED_RVA: 0x956d2e8
            set
            {
                if (m_points != value)
                {
                    m_points = value;
                    SetAllDirty();
                }
            }
        }

        // PORTED_RVA: 0x956d324
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            if (m_points == null)
            {
                return;
            }
            Vector2[] array = m_points;
            if (BezierMode != BezierType.None && m_points.Length > 3)
            {
                BezierPath bezierPath = new BezierPath();
                bezierPath.SetControlPoints(array);
                bezierPath.SegmentsPerCurve = BezierSegmentsPerCurve;
                List<Vector2> list;
                switch (BezierMode)
                {
                    case BezierType.Basic:
                        list = bezierPath.GetDrawingPoints0();
                        break;
                    case BezierType.Improved:
                        list = bezierPath.GetDrawingPoints1();
                        break;
                    default:
                        list = bezierPath.GetDrawingPoints2();
                        break;
                }
                array = list.ToArray();
            }
            float num = rectTransform.rect.width;
            float num2 = rectTransform.rect.height;
            float num3 = (0f - rectTransform.pivot.x) * rectTransform.rect.width;
            float num4 = (0f - rectTransform.pivot.y) * rectTransform.rect.height;
            if (!relativeSize)
            {
                num = 1f;
                num2 = 1f;
            }
            if (UseMargins)
            {
                num -= Margin.x;
                num2 -= Margin.y;
                num3 += Margin.x / 2f;
                num4 += Margin.y / 2f;
            }
            vh.Clear();
            List<UIVertex[]> list2 = new List<UIVertex[]>();
            if (LineList)
            {
                for (int i = 1; i < array.Length; i += 2)
                {
                    Vector2 start = array[i - 1];
                    Vector2 end = array[i];
                    start = new Vector2(start.x * num + num3, start.y * num2 + num4);
                    end = new Vector2(end.x * num + num3, end.y * num2 + num4);
                    if (LineCaps)
                    {
                        list2.Add(CreateLineCap(start, end, SegmentType.Start));
                    }
                    list2.Add(CreateLineSegment(start, end, SegmentType.Middle));
                    if (LineCaps)
                    {
                        list2.Add(CreateLineCap(start, end, SegmentType.End));
                    }
                }
            }
            else
            {
                for (int j = 1; j < array.Length; j++)
                {
                    Vector2 start2 = array[j - 1];
                    Vector2 end2 = array[j];
                    start2 = new Vector2(start2.x * num + num3, start2.y * num2 + num4);
                    end2 = new Vector2(end2.x * num + num3, end2.y * num2 + num4);
                    if (LineCaps && j == 1)
                    {
                        list2.Add(CreateLineCap(start2, end2, SegmentType.Start));
                    }
                    list2.Add(CreateLineSegment(start2, end2, SegmentType.Middle));
                    if (LineCaps && j == array.Length - 1)
                    {
                        list2.Add(CreateLineCap(start2, end2, SegmentType.End));
                    }
                }
            }
            for (int k = 0; k < list2.Count; k++)
            {
                if (!LineList && k < list2.Count - 1)
                {
                    Vector3 vector = list2[k][1].position - list2[k][2].position;
                    Vector3 vector2 = list2[k + 1][2].position - list2[k + 1][1].position;
                    float num5 = Vector2.Angle(vector, vector2) * ((float)Math.PI / 180f);
                    float num6 = Mathf.Sign(Vector3.Cross(vector.normalized, vector2.normalized).z);
                    float num7 = LineThickness / (2f * Mathf.Tan(num5 / 2f));
                    Vector3 position = list2[k][2].position - vector.normalized * num7 * num6;
                    Vector3 position2 = list2[k][3].position + vector.normalized * num7 * num6;
                    JoinType joinType = LineJoins;
                    if (joinType == JoinType.Miter)
                    {
                        if (num7 < vector.magnitude / 2f && num7 < vector2.magnitude / 2f && num5 > 0.2617994f)
                        {
                            list2[k][2].position = position;
                            list2[k][3].position = position2;
                            list2[k + 1][0].position = position2;
                            list2[k + 1][1].position = position;
                        }
                        else
                        {
                            joinType = JoinType.Bevel;
                        }
                    }
                    if (joinType == JoinType.Bevel)
                    {
                        if (num7 < vector.magnitude / 2f && num7 < vector2.magnitude / 2f && num5 > 0.5235988f)
                        {
                            if (num6 < 0f)
                            {
                                list2[k][2].position = position;
                                list2[k + 1][1].position = position;
                            }
                            else
                            {
                                list2[k][3].position = position2;
                                list2[k + 1][0].position = position2;
                            }
                        }
                        UIVertex[] verts = new UIVertex[4]
                        {
                            list2[k][2],
                            list2[k][3],
                            list2[k + 1][0],
                            list2[k + 1][1]
                        };
                        vh.AddUIVertexQuad(verts);
                    }
                }
                vh.AddUIVertexQuad(list2[k]);
            }
        }

        // PORTED_RVA: 0x956e928
        private UIVertex[] CreateLineCap(Vector2 start, Vector2 end, SegmentType type)
        {
            if (type == SegmentType.Start)
            {
                Vector2 start2 = start - (end - start).normalized * LineThickness / 2f;
                return CreateLineSegment(start2, start, SegmentType.Start);
            }
            if (type == SegmentType.End)
            {
                Vector2 end2 = end + (end - start).normalized * LineThickness / 2f;
                return CreateLineSegment(end, end2, SegmentType.End);
            }
            Debug.LogError("Bad SegmentType passed in to CreateLineCap. Must be SegmentType.Start or SegmentType.End");
            return null;
        }

        // PORTED_RVA: 0x956ea74
        private UIVertex[] CreateLineSegment(Vector2 start, Vector2 end, SegmentType type)
        {
            Vector2[] uvs = middleUvs;
            if (type == SegmentType.Start)
            {
                uvs = startUvs;
            }
            else if (type == SegmentType.End)
            {
                uvs = endUvs;
            }
            Vector2 vector = new Vector2(start.y - end.y, end.x - start.x).normalized * LineThickness / 2f;
            Vector2 vector2 = start - vector;
            Vector2 vector3 = start + vector;
            Vector2 vector4 = end + vector;
            Vector2 vector5 = end - vector;
            return SetVbo(new Vector2[4] { vector2, vector3, vector4, vector5 }, uvs);
        }

        // PORTED_RVA: 0x956edc0
        public UILineRenderer()
        {
        }

        // PORTED_RVA: 0x956edfc
        static UILineRenderer()
        {
            UV_TOP_LEFT = Vector2.zero;
            UV_BOTTOM_LEFT = new Vector2(0f, 1f);
            UV_TOP_CENTER = new Vector2(0.5f, 0f);
            UV_BOTTOM_CENTER = new Vector2(0.5f, 1f);
            UV_TOP_RIGHT = new Vector2(1f, 0f);
            UV_BOTTOM_RIGHT = new Vector2(1f, 1f);
            startUvs = new Vector2[4] { UV_TOP_LEFT, UV_BOTTOM_LEFT, UV_BOTTOM_CENTER, UV_TOP_CENTER };
            middleUvs = new Vector2[4] { UV_TOP_CENTER, UV_BOTTOM_CENTER, UV_BOTTOM_CENTER, UV_TOP_CENTER };
            endUvs = new Vector2[4] { UV_TOP_CENTER, UV_BOTTOM_CENTER, UV_BOTTOM_RIGHT, UV_TOP_RIGHT };
        }
    }
}

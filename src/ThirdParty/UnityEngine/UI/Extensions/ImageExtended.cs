// PORTED_CLASS: UnityEngine.UI.Extensions.ImageExtended
using System;
using System.Collections.Generic;
using UnityEngine.Sprites;

namespace UnityEngine.UI.Extensions
{
    [AddComponentMenu("UI/Extensions/Image Extended")]
    public class ImageExtended : MaskableGraphic, ISerializationCallbackReceiver, ILayoutElement, ICanvasRaycastFilter
    {
        public enum Type
        {
            Simple = 0,
            Sliced = 1,
            Tiled = 2,
            Filled = 3,
        }

        public enum FillMethod
        {
            Horizontal = 0,
            Vertical = 1,
            Radial90 = 2,
            Radial180 = 3,
            Radial360 = 4,
        }

        public enum OriginHorizontal
        {
            Left = 0,
            Right = 1,
        }

        public enum OriginVertical
        {
            Bottom = 0,
            Top = 1,
        }

        public enum Origin90
        {
            BottomLeft = 0,
            TopLeft = 1,
            TopRight = 2,
            BottomRight = 3,
        }

        public enum Origin180
        {
            Bottom = 0,
            Left = 1,
            Top = 2,
            Right = 3,
        }

        public enum Origin360
        {
            Bottom = 0,
            Right = 1,
            Top = 2,
            Left = 3,
        }

        public enum Rotate
        {
            Rotate0 = 0,
            Rotate90 = 1,
            Rotate180 = 2,
            Rotate270 = 3,
        }

        [SerializeField]
        private Sprite m_Sprite;

        private Sprite m_OverrideSprite;

        [SerializeField]
        private Type m_Type;

        [SerializeField]
        private bool m_PreserveAspect;

        [SerializeField]
        private bool m_FillCenter = true;

        [SerializeField]
        private FillMethod m_FillMethod = FillMethod.Radial360;

        [Range(0f, 1f)]
        [SerializeField]
        private float m_FillAmount = 1f;

        [SerializeField]
        private bool m_FillClockwise = true;

        [SerializeField]
        private int m_FillOrigin;

        [SerializeField]
        private Rotate m_Rotate;

        private float m_EventAlphaThreshold = 1f;

        private static readonly Vector2[] s_VertScratch;

        private static readonly Vector2[] s_UVScratch;

        private static readonly Vector2[] s_UVTiled;

        private static readonly Vector3[] s_VertQuad;

        private static readonly Vector2[] s_UVQuad;

        private static readonly Vector2[] s_Xy;

        private static readonly Vector2[] s_Uv;

        // PORTED_RVA: 0x955d5a8
        static ImageExtended()
        {
            s_VertScratch = new Vector2[4];
            s_UVScratch = new Vector2[4];
            s_UVTiled = new Vector2[2];
            s_VertQuad = new Vector3[4];
            s_UVQuad = new Vector2[4];
            s_Xy = new Vector2[4];
            s_Uv = new Vector2[4];
        }

        public Sprite sprite
        {
            // PORTED_RVA: 0x9557dcc
            get
            {
                return m_Sprite;
            }
            // PORTED_RVA: 0x9557dd4
            set
            {
                if (SetPropertyUtility.SetClass(ref m_Sprite, value))
                {
                    SetAllDirty();
                }
            }
        }

        public Sprite overrideSprite
        {
            // PORTED_RVA: 0x9557e54
            get
            {
                return (m_OverrideSprite == null) ? m_Sprite : m_OverrideSprite;
            }
            // PORTED_RVA: 0x9557ecc
            set
            {
                if (SetPropertyUtility.SetClass(ref m_OverrideSprite, value))
                {
                    SetAllDirty();
                }
            }
        }

        public Type type
        {
            // PORTED_RVA: 0x9557f4c
            get
            {
                return m_Type;
            }
            // PORTED_RVA: 0x9557f54
            set
            {
                if (SetPropertyUtility.SetStruct(ref m_Type, value))
                {
                    SetVerticesDirty();
                }
            }
        }

        public bool preserveAspect
        {
            // PORTED_RVA: 0x9557fd4
            get
            {
                return m_PreserveAspect;
            }
            // PORTED_RVA: 0x9557fdc
            set
            {
                if (SetPropertyUtility.SetStruct(ref m_PreserveAspect, value))
                {
                    SetVerticesDirty();
                }
            }
        }

        public bool fillCenter
        {
            // PORTED_RVA: 0x955805c
            get
            {
                return m_FillCenter;
            }
            // PORTED_RVA: 0x9558064
            set
            {
                if (SetPropertyUtility.SetStruct(ref m_FillCenter, value))
                {
                    SetVerticesDirty();
                }
            }
        }

        public FillMethod fillMethod
        {
            // PORTED_RVA: 0x95580e4
            get
            {
                return m_FillMethod;
            }
            // PORTED_RVA: 0x95580ec
            set
            {
                if (SetPropertyUtility.SetStruct(ref m_FillMethod, value))
                {
                    SetVerticesDirty();
                    m_FillOrigin = 0;
                }
            }
        }

        public float fillAmount
        {
            // PORTED_RVA: 0x9558164
            get
            {
                return m_FillAmount;
            }
            // PORTED_RVA: 0x955816c
            set
            {
                if (SetPropertyUtility.SetStruct(ref m_FillAmount, Mathf.Clamp01(value)))
                {
                    SetVerticesDirty();
                }
            }
        }

        public bool fillClockwise
        {
            // PORTED_RVA: 0x9558200
            get
            {
                return m_FillClockwise;
            }
            // PORTED_RVA: 0x9558208
            set
            {
                if (SetPropertyUtility.SetStruct(ref m_FillClockwise, value))
                {
                    SetVerticesDirty();
                }
            }
        }

        public int fillOrigin
        {
            // PORTED_RVA: 0x9558288
            get
            {
                return m_FillOrigin;
            }
            // PORTED_RVA: 0x9558290
            set
            {
                if (SetPropertyUtility.SetStruct(ref m_FillOrigin, value))
                {
                    SetVerticesDirty();
                }
            }
        }

        public Rotate rotate
        {
            // PORTED_RVA: 0x9558310
            get
            {
                return m_Rotate;
            }
            // PORTED_RVA: 0x9558318
            set
            {
                if (SetPropertyUtility.SetStruct(ref m_Rotate, value))
                {
                    SetVerticesDirty();
                }
            }
        }

        public float eventAlphaThreshold
        {
            // PORTED_RVA: 0x9558398
            get
            {
                return m_EventAlphaThreshold;
            }
            // PORTED_RVA: 0x95583a0
            set
            {
                m_EventAlphaThreshold = value;
            }
        }

        public override Texture mainTexture
        {
            // PORTED_RVA: 0x95583d0
            get
            {
                return (overrideSprite == null) ? Graphic.s_WhiteTexture : overrideSprite.texture;
            }
        }

        public bool hasBorder
        {
            // PORTED_RVA: 0x9558494
            get
            {
                if (overrideSprite != null)
                {
                    return overrideSprite.border.sqrMagnitude > 0f;
                }
                return false;
            }
        }

        public float pixelsPerUnit
        {
            // PORTED_RVA: 0x955854c
            get
            {
                float num = 100f;
                if ((bool)sprite)
                {
                    num = sprite.pixelsPerUnit;
                }
                float num2 = 100f;
                if ((bool)canvas)
                {
                    num2 = canvas.referencePixelsPerUnit;
                }
                return num / num2;
            }
        }

        public virtual float minWidth
        {
            // PORTED_RVA: 0x955cc7c
            get
            {
                return 0f;
            }
        }

        public virtual float preferredWidth
        {
            // PORTED_RVA: 0x955cc84
            get
            {
                if (overrideSprite == null)
                {
                    return 0f;
                }
                if (type == Type.Sliced || type == Type.Tiled)
                {
                    return DataUtility.GetMinSize(overrideSprite).x / pixelsPerUnit;
                }
                return overrideSprite.rect.size.x / pixelsPerUnit;
            }
        }

        public virtual float flexibleWidth
        {
            // PORTED_RVA: 0x955cd70
            get
            {
                return -1f;
            }
        }

        public virtual float minHeight
        {
            // PORTED_RVA: 0x955cd78
            get
            {
                return 0f;
            }
        }

        public virtual float preferredHeight
        {
            // PORTED_RVA: 0x955cd80
            get
            {
                if (overrideSprite == null)
                {
                    return 0f;
                }
                if (type == Type.Sliced || type == Type.Tiled)
                {
                    return DataUtility.GetMinSize(overrideSprite).y / pixelsPerUnit;
                }
                return overrideSprite.rect.size.y / pixelsPerUnit;
            }
        }

        public virtual float flexibleHeight
        {
            // PORTED_RVA: 0x955ce6c
            get
            {
                return -1f;
            }
        }

        public virtual int layoutPriority
        {
            // PORTED_RVA: 0x955ce74
            get
            {
                return 0;
            }
        }

        // PORTED_RVA: 0x95583a8
        protected ImageExtended()
        {
        }

        // PORTED_RVA: 0x9558638
        public virtual void OnBeforeSerialize()
        {
        }

        // PORTED_RVA: 0x955863c
        public virtual void OnAfterDeserialize()
        {
            if (m_FillOrigin < 0)
            {
                m_FillOrigin = 0;
            }
            else if (m_FillMethod == FillMethod.Horizontal && m_FillOrigin > 1)
            {
                m_FillOrigin = 0;
            }
            else if (m_FillMethod == FillMethod.Vertical && m_FillOrigin > 1)
            {
                m_FillOrigin = 0;
            }
            else if (m_FillOrigin > 3)
            {
                m_FillOrigin = 0;
            }
            m_FillAmount = Mathf.Clamp(m_FillAmount, 0f, 1f);
        }

        // PORTED_RVA: 0x9558690
        private Vector4 GetDrawingDimensions(bool shouldPreserveAspect)
        {
            Vector4 padding = (overrideSprite == null) ? Vector4.zero : DataUtility.GetPadding(overrideSprite);
            Vector2 size = (overrideSprite == null) ? Vector2.zero : new Vector2(overrideSprite.rect.width, overrideSprite.rect.height);
            Rect pixelAdjustedRect = GetPixelAdjustedRect();
            int num = Mathf.RoundToInt(size.x);
            int num2 = Mathf.RoundToInt(size.y);
            Vector4 vector = (overrideSprite == null)
                ? new Vector4(0f, 0f, 1f, 1f)
                : new Vector4(padding.x / (float)num, padding.y / (float)num2, ((float)num - padding.z) / (float)num, ((float)num2 - padding.w) / (float)num2);
            if (shouldPreserveAspect && size.sqrMagnitude > 0f)
            {
                float num3 = size.x / size.y;
                float num4 = pixelAdjustedRect.width / pixelAdjustedRect.height;
                if (num3 > num4)
                {
                    float height = pixelAdjustedRect.height;
                    pixelAdjustedRect.height = pixelAdjustedRect.width * (1f / num3);
                    pixelAdjustedRect.y += (height - pixelAdjustedRect.height) * rectTransform.pivot.y;
                }
                else
                {
                    float width = pixelAdjustedRect.width;
                    pixelAdjustedRect.width = pixelAdjustedRect.height * num3;
                    pixelAdjustedRect.x += (width - pixelAdjustedRect.width) * rectTransform.pivot.x;
                }
            }
            return new Vector4(
                pixelAdjustedRect.x + pixelAdjustedRect.width * vector.x,
                pixelAdjustedRect.y + pixelAdjustedRect.height * vector.y,
                pixelAdjustedRect.x + pixelAdjustedRect.width * vector.z,
                pixelAdjustedRect.y + pixelAdjustedRect.height * vector.w);
        }

        // PORTED_RVA: 0x9558b5c
        public override void SetNativeSize()
        {
            if (overrideSprite != null)
            {
                float x = overrideSprite.rect.width / pixelsPerUnit;
                float y = overrideSprite.rect.height / pixelsPerUnit;
                rectTransform.anchorMax = rectTransform.anchorMin;
                rectTransform.sizeDelta = new Vector2(x, y);
                SetAllDirty();
            }
        }

        // PORTED_RVA: 0x9558ccc
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            List<UIVertex> list = new List<UIVertex>();
            vh.GetUIVertexStream(list);
            switch (type)
            {
                case Type.Simple:
                    GenerateSimpleSprite(list, m_PreserveAspect);
                    break;
                case Type.Sliced:
                    GenerateSlicedSprite(list);
                    break;
                case Type.Tiled:
                    GenerateTiledSprite(list);
                    break;
                case Type.Filled:
                    GenerateFilledSprite(list, m_PreserveAspect);
                    break;
            }
            vh.Clear();
            vh.AddUIVertexTriangleStream(list);
        }

        // PORTED_RVA: 0x9558ddc
        private void GenerateSimpleSprite(List<UIVertex> vbo, bool preserveAspect)
        {
            UIVertex simpleVert = UIVertex.simpleVert;
            simpleVert.color = color;
            Vector4 drawingDimensions = GetDrawingDimensions(preserveAspect);
            Vector4 vector = (overrideSprite != null) ? DataUtility.GetOuterUV(overrideSprite) : Vector4.zero;
            AddQuad(vbo, simpleVert, new Vector2(drawingDimensions.x, drawingDimensions.y), new Vector2(drawingDimensions.z, drawingDimensions.w), new Vector2(vector.x, vector.y), new Vector2(vector.z, vector.w));
        }

        // PORTED_RVA: 0x9558fc8
        private void GenerateSlicedSprite(List<UIVertex> vbo)
        {
            if (!hasBorder)
            {
                GenerateSimpleSprite(vbo, false);
                return;
            }
            Vector4 outer;
            Vector4 inner;
            Vector4 padding;
            Vector4 border;
            if (overrideSprite != null)
            {
                outer = DataUtility.GetOuterUV(overrideSprite);
                inner = DataUtility.GetInnerUV(overrideSprite);
                padding = DataUtility.GetPadding(overrideSprite);
                border = overrideSprite.border;
            }
            else
            {
                outer = Vector4.zero;
                inner = Vector4.zero;
                padding = Vector4.zero;
                border = Vector4.zero;
            }
            Rect pixelAdjustedRect = GetPixelAdjustedRect();
            border = GetAdjustedBorders(border / pixelsPerUnit, pixelAdjustedRect);
            float num = pixelsPerUnit;
            int num2 = 4 - (int)rotate;
            for (int i = 0; i < 4; i++)
            {
                int index = (num2 + i) % 4;
                s_VertScratch[(i < 2) ? 0 : 3][i % 2] = padding[index] / num;
                s_VertScratch[i / 2 + 1][i % 2] = border[index];
            }
            for (int j = 2; j < 4; j++)
            {
                s_VertScratch[j].x = pixelAdjustedRect.width - s_VertScratch[j].x;
                s_VertScratch[j].y = pixelAdjustedRect.height - s_VertScratch[j].y;
            }
            for (int k = 0; k < 4; k++)
            {
                s_VertScratch[k].x += pixelAdjustedRect.x;
                s_VertScratch[k].y += pixelAdjustedRect.y;
            }
            s_UVScratch[0] = new Vector2(outer.x, outer.y);
            s_UVScratch[1] = new Vector2(inner.x, inner.y);
            s_UVScratch[2] = new Vector2(inner.z, inner.w);
            s_UVScratch[3] = new Vector2(outer.z, outer.w);
            UIVertex simpleVert = UIVertex.simpleVert;
            simpleVert.color = color;
            for (int x = 0; x < 3; x++)
            {
                int x2 = x + 1;
                for (int y = 0; y < 3; y++)
                {
                    if (!m_FillCenter && x == 1 && y == 1)
                    {
                        continue;
                    }
                    int y2 = y + 1;
                    int num3 = x;
                    int num4 = x2;
                    int num5 = y;
                    int num6 = y2;
                    for (int l = 0; l < (int)rotate; l++)
                    {
                        int num7 = num3;
                        num3 = 3 - num5;
                        num5 = num7;
                        int num8 = num4;
                        num4 = 3 - num6;
                        num6 = num8;
                    }
                    int num9 = ((int)rotate < 2) ? x : x2;
                    int num10 = ((int)rotate < 2) ? x2 : x;
                    int num11 = (((int)rotate + 1) % 4 < 2) ? y : y2;
                    int num12 = (((int)rotate + 1) % 4 < 2) ? y2 : y;
                    if (!(Mathf.Abs(s_VertScratch[num3].x - s_VertScratch[num4].x) < Mathf.Epsilon) && !(Mathf.Abs(s_VertScratch[num5].y - s_VertScratch[num6].y) < Mathf.Epsilon))
                    {
                        AddQuad(vbo, simpleVert, new Vector2(s_VertScratch[num3].x, s_VertScratch[num5].y), new Vector2(s_VertScratch[num4].x, s_VertScratch[num6].y), new Vector2(s_UVScratch[num9].x, s_UVScratch[num11].y), new Vector2(s_UVScratch[num10].x, s_UVScratch[num12].y));
                    }
                }
            }
        }

        // PORTED_RVA: 0x955991c
        private void GenerateTiledSprite(List<UIVertex> vbo)
        {
            Vector4 outer;
            Vector4 inner;
            Vector4 border;
            Vector2 spriteSize;
            if (overrideSprite != null)
            {
                outer = DataUtility.GetOuterUV(overrideSprite);
                inner = DataUtility.GetInnerUV(overrideSprite);
                border = overrideSprite.border;
                spriteSize = overrideSprite.rect.size;
            }
            else
            {
                outer = Vector4.zero;
                inner = Vector4.zero;
                border = Vector4.zero;
                spriteSize = Vector2.one * 100f;
            }
            Rect pixelAdjustedRect = GetPixelAdjustedRect();
            float num = (spriteSize.x - border.x - border.z) / pixelsPerUnit;
            float num2 = (spriteSize.y - border.y - border.w) / pixelsPerUnit;
            border = GetAdjustedBorders(border / pixelsPerUnit, pixelAdjustedRect);
            int num3 = (4 - (int)rotate) % 4;
            int num4 = (5 - (int)rotate) % 4;
            int num5 = (6 - (int)rotate) % 4;
            int num6 = (7 - (int)rotate) % 4;
            UIVertex simpleVert = UIVertex.simpleVert;
            simpleVert.color = color;
            float num7 = border[num3];
            float num8 = pixelAdjustedRect.width - border[num5];
            float num9 = border[num4];
            float num10 = pixelAdjustedRect.height - border[num6];
            if (num8 - num7 > num * 100f || num10 - num9 > num2 * 100f)
            {
                num = (num8 - num7) / 100f;
                num2 = (num10 - num9) / 100f;
            }
            if ((int)rotate % 2 == 1)
            {
                float num11 = num;
                num = num2;
                num2 = num11;
            }
            if (m_FillCenter)
            {
                for (float num12 = num9; num12 < num10; num12 += num2)
                {
                    s_UVTiled[0] = new Vector2(inner.x, inner.y);
                    s_UVTiled[1] = new Vector2(inner.z, inner.w);
                    float num13 = num12 + num2;
                    if (num13 > num10)
                    {
                        int num14 = (int)rotate / 2;
                        int index = 1 - (int)rotate % 2;
                        s_UVTiled[1 - num14][index] = s_UVTiled[num14][index] + (num10 - num12) * (s_UVTiled[1 - num14][index] - s_UVTiled[num14][index]) / (num13 - num12);
                        num13 = num10;
                    }
                    for (float num15 = num7; num15 < num8; num15 += num)
                    {
                        float num16 = num15 + num;
                        if (num16 > num8)
                        {
                            int num17 = ((int)rotate + 3) % 4 / 2;
                            int index2 = (int)rotate % 2;
                            s_UVTiled[num17][index2] = s_UVTiled[1 - num17][index2] + (num8 - num15) * (s_UVTiled[num17][index2] - s_UVTiled[1 - num17][index2]) / (num16 - num15);
                            num16 = num8;
                        }
                        AddQuad(vbo, simpleVert, new Vector2(num15, num12) + pixelAdjustedRect.position, new Vector2(num16, num13) + pixelAdjustedRect.position, s_UVTiled[0], s_UVTiled[1]);
                    }
                }
            }
            if (!hasBorder)
            {
                return;
            }
            for (int i = 0; i < 2; i++)
            {
                float num18 = (i == 0) ? 0f : num10;
                float num19 = (i == 0) ? num9 : pixelAdjustedRect.height;
                if (Mathf.Abs(num18 - num19) < Mathf.Epsilon)
                {
                    continue;
                }
                s_UVTiled[0] = GetRotatedUV(inner, 0, (i == 0) ? outer : inner, (i == 0) ? 1 : 3);
                s_UVTiled[1] = GetRotatedUV(inner, 2, (i == 0) ? inner : outer, (i == 0) ? 1 : 3);
                RotatePairUV(s_UVTiled);
                for (float num20 = num7; num20 < num8; num20 += num)
                {
                    float num21 = num20 + num;
                    if (num21 > num8)
                    {
                        int num22 = ((int)rotate + 3) % 4 / 2;
                        int index3 = (int)rotate % 2;
                        s_UVTiled[num22][index3] = s_UVTiled[1 - num22][index3] + (num8 - num20) * (s_UVTiled[num22][index3] - s_UVTiled[1 - num22][index3]) / (num21 - num20);
                        num21 = num8;
                    }
                    AddQuad(vbo, simpleVert, new Vector2(num20, num18) + pixelAdjustedRect.position, new Vector2(num21, num19) + pixelAdjustedRect.position, s_UVTiled[0], s_UVTiled[1]);
                }
            }
            for (int j = 0; j < 2; j++)
            {
                float num23 = (j == 0) ? 0f : num8;
                float num24 = (j == 0) ? num7 : pixelAdjustedRect.width;
                if (Mathf.Abs(num23 - num24) < Mathf.Epsilon)
                {
                    continue;
                }
                s_UVTiled[0] = GetRotatedUV((j == 0) ? outer : inner, (j == 0) ? 0 : 2, inner, 1);
                s_UVTiled[1] = GetRotatedUV((j == 0) ? inner : outer, (j == 0) ? 0 : 2, inner, 3);
                RotatePairUV(s_UVTiled);
                for (float num25 = num9; num25 < num10; num25 += num2)
                {
                    float num26 = num25 + num2;
                    if (num26 > num10)
                    {
                        int num27 = (int)rotate / 2;
                        int index4 = 1 - (int)rotate % 2;
                        s_UVTiled[1 - num27][index4] = s_UVTiled[num27][index4] + (num10 - num25) * (s_UVTiled[1 - num27][index4] - s_UVTiled[num27][index4]) / (num26 - num25);
                        num26 = num10;
                    }
                    AddQuad(vbo, simpleVert, new Vector2(num23, num25) + pixelAdjustedRect.position, new Vector2(num24, num26) + pixelAdjustedRect.position, s_UVTiled[0], s_UVTiled[1]);
                }
            }
            if (Mathf.Abs(border[num3]) > Mathf.Epsilon && Mathf.Abs(border[num4]) > Mathf.Epsilon)
            {
                s_UVTiled[0] = GetRotatedUV(outer, 0, outer, 1);
                s_UVTiled[1] = GetRotatedUV(inner, 0, inner, 1);
                RotatePairUV(s_UVTiled);
                AddQuad(vbo, simpleVert, new Vector2(0f, 0f) + pixelAdjustedRect.position, new Vector2(num7, num9) + pixelAdjustedRect.position, s_UVTiled[0], s_UVTiled[1]);
            }
            if (Mathf.Abs(border[num5]) > Mathf.Epsilon && Mathf.Abs(border[num4]) > Mathf.Epsilon)
            {
                s_UVTiled[0] = GetRotatedUV(inner, 2, outer, 1);
                s_UVTiled[1] = GetRotatedUV(outer, 2, inner, 1);
                RotatePairUV(s_UVTiled);
                AddQuad(vbo, simpleVert, new Vector2(num8, 0f) + pixelAdjustedRect.position, new Vector2(pixelAdjustedRect.width, num9) + pixelAdjustedRect.position, s_UVTiled[0], s_UVTiled[1]);
            }
            if (Mathf.Abs(border[num3]) > Mathf.Epsilon && Mathf.Abs(border[num6]) > Mathf.Epsilon)
            {
                s_UVTiled[0] = GetRotatedUV(outer, 0, inner, 3);
                s_UVTiled[1] = GetRotatedUV(inner, 0, outer, 3);
                RotatePairUV(s_UVTiled);
                AddQuad(vbo, simpleVert, new Vector2(0f, num10) + pixelAdjustedRect.position, new Vector2(num7, pixelAdjustedRect.height) + pixelAdjustedRect.position, s_UVTiled[0], s_UVTiled[1]);
            }
            if (Mathf.Abs(border[num5]) > Mathf.Epsilon && Mathf.Abs(border[num6]) > Mathf.Epsilon)
            {
                s_UVTiled[0] = GetRotatedUV(inner, 2, inner, 3);
                s_UVTiled[1] = GetRotatedUV(outer, 2, outer, 3);
                RotatePairUV(s_UVTiled);
                AddQuad(vbo, simpleVert, new Vector2(num8, num10) + pixelAdjustedRect.position, new Vector2(pixelAdjustedRect.width, pixelAdjustedRect.height) + pixelAdjustedRect.position, s_UVTiled[0], s_UVTiled[1]);
            }
        }

        // PORTED_RVA: 0x955c5c4
        private Vector2 GetRotatedUV(Vector4 sX, int iX, Vector4 sY, int iY)
        {
            for (int i = 0; i < (int)rotate; i++)
            {
                Vector4 vector = sX;
                sX = sY;
                sY = vector;
                int num = iX;
                iX = iY - 1;
                iY = (num + 3) % 4;
            }
            return new Vector2(sX[iX], sY[iY]);
        }

        // PORTED_RVA: 0x955c6fc
        private void RotatePairUV(Vector2[] uv)
        {
            if (rotate == Rotate.Rotate180 || rotate == Rotate.Rotate270)
            {
                float x = uv[0].x;
                uv[0].x = uv[1].x;
                uv[1].x = x;
            }
            if (rotate == Rotate.Rotate90 || rotate == Rotate.Rotate180)
            {
                float y = uv[0].y;
                uv[0].y = uv[1].y;
                uv[1].y = y;
            }
        }

        // PORTED_RVA: 0x955c114
        private void AddQuad(List<UIVertex> vbo, UIVertex v, Vector2 posMin, Vector2 posMax, Vector2 uvMin, Vector2 uvMax)
        {
            s_VertQuad[0] = new Vector3(posMin.x, posMin.y, 0f);
            s_VertQuad[1] = new Vector3(posMin.x, posMax.y, 0f);
            s_VertQuad[2] = new Vector3(posMax.x, posMax.y, 0f);
            s_VertQuad[3] = new Vector3(posMax.x, posMin.y, 0f);
            s_UVQuad[0] = new Vector2(uvMin.x, uvMin.y);
            s_UVQuad[1] = new Vector2(uvMin.x, uvMax.y);
            s_UVQuad[2] = new Vector2(uvMax.x, uvMax.y);
            s_UVQuad[3] = new Vector2(uvMax.x, uvMin.y);
            int num = (int)rotate;
            for (int i = 0; i < 4; i++)
            {
                v.position = s_VertQuad[i];
                v.uv0 = s_UVQuad[(i + num) % 4];
                vbo.Add(v);
            }
        }

        // PORTED_RVA: 0x955c420
        private Vector4 GetAdjustedBorders(Vector4 border, Rect rect)
        {
            for (int i = 0; i <= 1; i++)
            {
                float num = border[i] + border[i + 2];
                float num2 = rect.size[(i + (int)rotate % 2) % 2];
                if (num2 < num && num != 0f)
                {
                    float num3 = num2 / num;
                    border[i] *= num3;
                    border[i + 2] *= num3;
                }
            }
            return border;
        }

        // PORTED_RVA: 0x955b008
        private void GenerateFilledSprite(List<UIVertex> vbo, bool preserveAspect)
        {
            if (m_FillAmount < 0.001f)
            {
                return;
            }
            Vector4 drawingDimensions = GetDrawingDimensions(preserveAspect);
            Vector4 outer = (overrideSprite != null) ? DataUtility.GetOuterUV(overrideSprite) : Vector4.zero;
            UIVertex simpleVert = UIVertex.simpleVert;
            simpleVert.color = color;
            int num = (4 - (int)rotate) % 4;
            int num2 = (5 - (int)rotate) % 4;
            int num3 = (6 - (int)rotate) % 4;
            int num4 = (7 - (int)rotate) % 4;
            if (m_FillMethod == FillMethod.Horizontal || m_FillMethod == FillMethod.Vertical)
            {
                if (fillMethod == FillMethod.Horizontal)
                {
                    float num5 = (outer[num3] - outer[num]) * m_FillAmount;
                    float num6 = (drawingDimensions.z - drawingDimensions.x) * m_FillAmount;
                    if (m_FillOrigin == 1)
                    {
                        drawingDimensions.x = drawingDimensions.z - num6;
                        outer[num] = outer[num3] - num5;
                    }
                    else
                    {
                        drawingDimensions.z = drawingDimensions.x + num6;
                        outer[num3] = outer[num] + num5;
                    }
                }
                else if (fillMethod == FillMethod.Vertical)
                {
                    float num7 = (outer[num4] - outer[num2]) * m_FillAmount;
                    float num8 = (drawingDimensions.w - drawingDimensions.y) * m_FillAmount;
                    if (m_FillOrigin == 1)
                    {
                        drawingDimensions.y = drawingDimensions.w - num8;
                        outer[num2] = outer[num4] - num7;
                    }
                    else
                    {
                        drawingDimensions.w = drawingDimensions.y + num8;
                        outer[num4] = outer[num2] + num7;
                    }
                }
            }
            s_Xy[0] = new Vector2(drawingDimensions.x, drawingDimensions.y);
            s_Xy[1] = new Vector2(drawingDimensions.x, drawingDimensions.w);
            s_Xy[2] = new Vector2(drawingDimensions.z, drawingDimensions.w);
            s_Xy[3] = new Vector2(drawingDimensions.z, drawingDimensions.y);
            s_Uv[num] = new Vector2(outer.x, outer.y);
            s_Uv[num2] = new Vector2(outer.x, outer.w);
            s_Uv[num3] = new Vector2(outer.z, outer.w);
            s_Uv[num4] = new Vector2(outer.z, outer.y);
            if (m_FillAmount < 1f)
            {
                if (fillMethod == FillMethod.Radial90)
                {
                    if (RadialCut(s_Xy, s_Uv, m_FillAmount, m_FillClockwise, m_FillOrigin))
                    {
                        for (int i = 0; i < 4; i++)
                        {
                            simpleVert.position = s_Xy[i];
                            simpleVert.uv0 = s_Uv[i];
                            vbo.Add(simpleVert);
                        }
                    }
                    return;
                }
                if (fillMethod == FillMethod.Radial180)
                {
                    for (int j = 0; j < 2; j++)
                    {
                        int num9 = (m_FillOrigin > 1) ? 1 : 0;
                        float t;
                        float t2;
                        float t3;
                        float t4;
                        if (m_FillOrigin == 0 || m_FillOrigin == 2)
                        {
                            t3 = 0f;
                            t4 = 1f;
                            if (j == num9)
                            {
                                t = 0f;
                                t2 = 0.5f;
                            }
                            else
                            {
                                t = 0.5f;
                                t2 = 1f;
                            }
                        }
                        else
                        {
                            t = 0f;
                            t2 = 1f;
                            if (j == num9)
                            {
                                t3 = 0.5f;
                                t4 = 1f;
                            }
                            else
                            {
                                t3 = 0f;
                                t4 = 0.5f;
                            }
                        }
                        s_Xy[0].x = Mathf.Lerp(drawingDimensions.x, drawingDimensions.z, t);
                        s_Xy[1].x = s_Xy[0].x;
                        s_Xy[2].x = Mathf.Lerp(drawingDimensions.x, drawingDimensions.z, t2);
                        s_Xy[3].x = s_Xy[2].x;
                        s_Xy[0].y = Mathf.Lerp(drawingDimensions.y, drawingDimensions.w, t3);
                        s_Xy[1].y = Mathf.Lerp(drawingDimensions.y, drawingDimensions.w, t4);
                        s_Xy[2].y = s_Xy[1].y;
                        s_Xy[3].y = s_Xy[0].y;
                        s_Uv[0].x = Mathf.Lerp(outer.x, outer.z, t);
                        s_Uv[1].x = s_Uv[0].x;
                        s_Uv[2].x = Mathf.Lerp(outer.x, outer.z, t2);
                        s_Uv[3].x = s_Uv[2].x;
                        s_Uv[0].y = Mathf.Lerp(outer.y, outer.w, t3);
                        s_Uv[1].y = Mathf.Lerp(outer.y, outer.w, t4);
                        s_Uv[2].y = s_Uv[1].y;
                        s_Uv[3].y = s_Uv[0].y;
                        float value = m_FillClockwise ? (fillAmount * 2f - (float)j) : (m_FillAmount * 2f - (float)(1 - j));
                        if (RadialCut(s_Xy, s_Uv, Mathf.Clamp01(value), m_FillClockwise, (j + m_FillOrigin + 3) % 4))
                        {
                            for (int k = 0; k < 4; k++)
                            {
                                simpleVert.position = s_Xy[k];
                                simpleVert.uv0 = s_Uv[k];
                                vbo.Add(simpleVert);
                            }
                        }
                    }
                    return;
                }
                if (fillMethod == FillMethod.Radial360)
                {
                    for (int l = 0; l < 4; l++)
                    {
                        float t5;
                        float t6;
                        if (l < 2)
                        {
                            t5 = 0f;
                            t6 = 0.5f;
                        }
                        else
                        {
                            t5 = 0.5f;
                            t6 = 1f;
                        }
                        float t7;
                        float t8;
                        if (l == 0 || l == 3)
                        {
                            t7 = 0f;
                            t8 = 0.5f;
                        }
                        else
                        {
                            t7 = 0.5f;
                            t8 = 1f;
                        }
                        s_Xy[0].x = Mathf.Lerp(drawingDimensions.x, drawingDimensions.z, t5);
                        s_Xy[1].x = s_Xy[0].x;
                        s_Xy[2].x = Mathf.Lerp(drawingDimensions.x, drawingDimensions.z, t6);
                        s_Xy[3].x = s_Xy[2].x;
                        s_Xy[0].y = Mathf.Lerp(drawingDimensions.y, drawingDimensions.w, t7);
                        s_Xy[1].y = Mathf.Lerp(drawingDimensions.y, drawingDimensions.w, t8);
                        s_Xy[2].y = s_Xy[1].y;
                        s_Xy[3].y = s_Xy[0].y;
                        s_Uv[0].x = Mathf.Lerp(outer.x, outer.z, t5);
                        s_Uv[1].x = s_Uv[0].x;
                        s_Uv[2].x = Mathf.Lerp(outer.x, outer.z, t6);
                        s_Uv[3].x = s_Uv[2].x;
                        s_Uv[0].y = Mathf.Lerp(outer.y, outer.w, t7);
                        s_Uv[1].y = Mathf.Lerp(outer.y, outer.w, t8);
                        s_Uv[2].y = s_Uv[1].y;
                        s_Uv[3].y = s_Uv[0].y;
                        float value2 = m_FillClockwise ? (m_FillAmount * 4f - (float)((l + m_FillOrigin) % 4)) : (m_FillAmount * 4f - (float)(3 - (l + m_FillOrigin) % 4));
                        if (RadialCut(s_Xy, s_Uv, Mathf.Clamp01(value2), m_FillClockwise, (l + 2) % 4))
                        {
                            for (int m = 0; m < 4; m++)
                            {
                                simpleVert.position = s_Xy[m];
                                simpleVert.uv0 = s_Uv[m];
                                vbo.Add(simpleVert);
                            }
                        }
                    }
                    return;
                }
            }
            for (int n = 0; n < 4; n++)
            {
                simpleVert.position = s_Xy[n];
                simpleVert.uv0 = s_Uv[n];
                vbo.Add(simpleVert);
            }
        }

        // PORTED_RVA: 0x955c778
        private static bool RadialCut(Vector2[] xy, Vector2[] uv, float fill, bool invert, int corner)
        {
            if (fill < 0.001f)
            {
                return false;
            }
            if ((corner & 1) == 1)
            {
                invert = !invert;
            }
            if (!invert && fill > 0.999f)
            {
                return true;
            }
            float num = Mathf.Clamp01(fill);
            if (invert)
            {
                num = 1f - num;
            }
            num *= (float)Math.PI / 2f;
            float cos = Mathf.Cos(num);
            float sin = Mathf.Sin(num);
            RadialCut(xy, cos, sin, invert, corner);
            RadialCut(uv, cos, sin, invert, corner);
            return true;
        }

        // PORTED_RVA: 0x955c8a8
        private static void RadialCut(Vector2[] xy, float cos, float sin, bool invert, int corner)
        {
            int num = (corner + 1) % 4;
            int num2 = (corner + 2) % 4;
            int num3 = (corner + 3) % 4;
            if ((corner & 1) == 1)
            {
                if (sin > cos)
                {
                    cos /= sin;
                    sin = 1f;
                    if (invert)
                    {
                        xy[num].x = Mathf.Lerp(xy[corner].x, xy[num2].x, cos);
                        xy[num2].x = xy[num].x;
                    }
                }
                else if (cos > sin)
                {
                    sin /= cos;
                    cos = 1f;
                    if (!invert)
                    {
                        xy[num2].y = Mathf.Lerp(xy[corner].y, xy[num2].y, sin);
                        xy[num3].y = xy[num2].y;
                    }
                }
                else
                {
                    cos = 1f;
                    sin = 1f;
                }
                if (!invert)
                {
                    xy[num3].x = Mathf.Lerp(xy[corner].x, xy[num2].x, cos);
                }
                else
                {
                    xy[num].y = Mathf.Lerp(xy[corner].y, xy[num2].y, sin);
                }
                return;
            }
            if (cos > sin)
            {
                sin /= cos;
                cos = 1f;
                if (!invert)
                {
                    xy[num].y = Mathf.Lerp(xy[corner].y, xy[num2].y, sin);
                    xy[num2].y = xy[num].y;
                }
            }
            else if (sin > cos)
            {
                cos /= sin;
                sin = 1f;
                if (invert)
                {
                    xy[num2].x = Mathf.Lerp(xy[corner].x, xy[num2].x, cos);
                    xy[num3].x = xy[num2].x;
                }
            }
            else
            {
                cos = 1f;
                sin = 1f;
            }
            if (invert)
            {
                xy[num3].y = Mathf.Lerp(xy[corner].y, xy[num2].y, sin);
            }
            else
            {
                xy[num].x = Mathf.Lerp(xy[corner].x, xy[num2].x, cos);
            }
        }

        // PORTED_RVA: 0x955cc74
        public virtual void CalculateLayoutInputHorizontal()
        {
        }

        // PORTED_RVA: 0x955cc78
        public virtual void CalculateLayoutInputVertical()
        {
        }

        // PORTED_RVA: 0x955ce7c
        public virtual bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
        {
            if (m_EventAlphaThreshold >= 1f)
            {
                return true;
            }
            Sprite sprite = overrideSprite;
            if (sprite == null)
            {
                return true;
            }
            RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, screenPoint, eventCamera, out Vector2 localPoint);
            Rect pixelAdjustedRect = GetPixelAdjustedRect();
            localPoint.x += rectTransform.pivot.x * pixelAdjustedRect.width;
            localPoint.y += rectTransform.pivot.y * pixelAdjustedRect.height;
            localPoint = MapCoordinate(localPoint, pixelAdjustedRect);
            Rect textureRect = sprite.textureRect;
            Vector2 vector = new Vector2(localPoint.x / textureRect.width, localPoint.y / textureRect.height);
            float u = Mathf.Lerp(textureRect.x, textureRect.xMax, vector.x) / (float)sprite.texture.width;
            float v = Mathf.Lerp(textureRect.y, textureRect.yMax, vector.y) / (float)sprite.texture.height;
            try
            {
                return sprite.texture.GetPixelBilinear(u, v).a >= m_EventAlphaThreshold;
            }
            catch (UnityException ex)
            {
                Debug.LogError("Using clickAlphaThreshold lower than 1 on Image whose sprite texture cannot be read. " + ex.Message + " Also make sure to disable sprite packing for this sprite.", this);
                return true;
            }
        }

        // PORTED_RVA: 0x955d24c
        private Vector2 MapCoordinate(Vector2 local, Rect rect)
        {
            Rect rect2 = sprite.rect;
            if (type == Type.Simple || type == Type.Filled)
            {
                return new Vector2(local.x * rect2.width / rect.width, local.y * rect2.height / rect.height);
            }
            Vector4 border = sprite.border;
            Vector4 adjustedBorders = GetAdjustedBorders(border / pixelsPerUnit, rect);
            for (int i = 0; i < 2; i++)
            {
                if (!(local[i] <= adjustedBorders[i]))
                {
                    if (rect.size[i] - local[i] <= adjustedBorders[i + 2])
                    {
                        local[i] -= rect.size[i] - rect2.size[i];
                    }
                    else if (type == Type.Sliced)
                    {
                        float t = Mathf.InverseLerp(adjustedBorders[i], rect.size[i] - adjustedBorders[i + 2], local[i]);
                        local[i] = Mathf.Lerp(border[i], rect2.size[i] - border[i + 2], t);
                    }
                    else
                    {
                        local[i] -= adjustedBorders[i];
                        local[i] = Mathf.Repeat(local[i], rect2.size[i] - border[i] - border[i + 2]);
                        local[i] += border[i];
                    }
                }
            }
            return local;
        }
    }
}

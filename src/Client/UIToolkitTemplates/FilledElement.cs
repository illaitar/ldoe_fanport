// PORTED_CLASS: UIToolkitTemplates.FilledElement
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;
using UnityEngine.Sprites;
using UnityEngine.UIElements;

namespace UIToolkitTemplates
{
    public class FilledElement : VisualElement
    {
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

        [Serializable]
        public class UxmlSerializedData : VisualElement.UxmlSerializedData
        {
            [SerializeField]
            private Sprite image;
            [SerializeField]
            private FillMethod fillMethod;
            [SerializeField]
            private float fillAmount;
            [SerializeField]
            private bool clockwise;
            [SerializeField]
            private bool preserveAspect;
            [SerializeField]
            private OriginHorizontal originHorizontal;
            [SerializeField]
            private OriginVertical originVertical;
            [SerializeField]
            private Origin90 origin90;
            [SerializeField]
            private Origin180 origin180;
            [SerializeField]
            private Origin360 origin360;
            [SerializeField]
            private Color tintColor;
            [SerializeField]
            [HideInInspector]
            private UxmlAttributeFlags image_UxmlAttributeFlags;
            [SerializeField]
            [HideInInspector]
            private UxmlAttributeFlags fillMethod_UxmlAttributeFlags;
            [SerializeField]
            [HideInInspector]
            private UxmlAttributeFlags fillAmount_UxmlAttributeFlags;
            [SerializeField]
            [HideInInspector]
            private UxmlAttributeFlags clockwise_UxmlAttributeFlags;
            [SerializeField]
            [HideInInspector]
            private UxmlAttributeFlags preserveAspect_UxmlAttributeFlags;
            [SerializeField]
            [HideInInspector]
            private UxmlAttributeFlags originHorizontal_UxmlAttributeFlags;
            [SerializeField]
            [HideInInspector]
            private UxmlAttributeFlags originVertical_UxmlAttributeFlags;
            [SerializeField]
            [HideInInspector]
            private UxmlAttributeFlags origin90_UxmlAttributeFlags;
            [SerializeField]
            [HideInInspector]
            private UxmlAttributeFlags origin180_UxmlAttributeFlags;
            [SerializeField]
            [HideInInspector]
            private UxmlAttributeFlags origin360_UxmlAttributeFlags;
            [SerializeField]
            [HideInInspector]
            private UxmlAttributeFlags tintColor_UxmlAttributeFlags;

            // PORTED_RVA: 0x51121b0
            public static void Register()
            {
                UxmlDescriptionCache.RegisterType(typeof(UxmlSerializedData), new UxmlAttributeNames[]
                {
                    new UxmlAttributeNames("fillMethod", "fill-method", null, Array.Empty<string>()),
                    new UxmlAttributeNames("fillAmount", "fill-amount", null, Array.Empty<string>()),
                    new UxmlAttributeNames("clockwise", "clockwise", null, Array.Empty<string>()),
                    new UxmlAttributeNames("preserveAspect", "preserve-aspect", null, Array.Empty<string>()),
                    new UxmlAttributeNames("originHorizontal", "origin-horizontal", null, Array.Empty<string>()),
                    new UxmlAttributeNames("originVertical", "origin-vertical", null, Array.Empty<string>()),
                    new UxmlAttributeNames("origin90", "origin-90", null, Array.Empty<string>()),
                    new UxmlAttributeNames("origin180", "origin-180", null, Array.Empty<string>()),
                    new UxmlAttributeNames("origin360", "origin-360", null, Array.Empty<string>()),
                    new UxmlAttributeNames("tintColor", "tint-color", null, Array.Empty<string>()),
                    new UxmlAttributeNames("image", "image", null, Array.Empty<string>()),
                }, false);
            }

            // PORTED_RVA: 0x5112ac4
            public override object CreateInstance() => new FilledElement();

            // PORTED_RVA: 0x5112b14
            public override void Deserialize(object obj)
            {
                base.Deserialize(obj);
                FilledElement element = (FilledElement)obj;
                if (ShouldWriteAttributeValue(fillMethod_UxmlAttributeFlags))
                {
                    if (element.m_FillMethod != fillMethod)
                    {
                        element.m_FillMethod = fillMethod;
                        element.MarkDirtyRepaint();
                    }
                }
                if (ShouldWriteAttributeValue(fillAmount_UxmlAttributeFlags))
                {
                    element.fillAmount = fillAmount;
                }
                if (ShouldWriteAttributeValue(clockwise_UxmlAttributeFlags))
                {
                    if (element.m_Clockwise != clockwise)
                    {
                        element.m_Clockwise = clockwise;
                        element.MarkDirtyRepaint();
                    }
                }
                if (ShouldWriteAttributeValue(preserveAspect_UxmlAttributeFlags))
                {
                    if (element.m_PreserveAspect != preserveAspect)
                    {
                        element.m_PreserveAspect = preserveAspect;
                        element.MarkDirtyRepaint();
                    }
                }
                if (ShouldWriteAttributeValue(originHorizontal_UxmlAttributeFlags))
                {
                    if (element.m_OriginHorizontal != originHorizontal)
                    {
                        element.m_OriginHorizontal = originHorizontal;
                        element.MarkDirtyRepaint();
                    }
                }
                if (ShouldWriteAttributeValue(originVertical_UxmlAttributeFlags))
                {
                    if (element.m_OriginVertical != originVertical)
                    {
                        element.m_OriginVertical = originVertical;
                        element.MarkDirtyRepaint();
                    }
                }
                if (ShouldWriteAttributeValue(origin90_UxmlAttributeFlags))
                {
                    if (element.m_Origin90 != origin90)
                    {
                        element.m_Origin90 = origin90;
                        element.MarkDirtyRepaint();
                    }
                }
                if (ShouldWriteAttributeValue(origin180_UxmlAttributeFlags))
                {
                    if (element.m_Origin180 != origin180)
                    {
                        element.m_Origin180 = origin180;
                        element.MarkDirtyRepaint();
                    }
                }
                if (ShouldWriteAttributeValue(origin360_UxmlAttributeFlags))
                {
                    if (element.m_Origin360 != origin360)
                    {
                        element.m_Origin360 = origin360;
                        element.MarkDirtyRepaint();
                    }
                }
                if (ShouldWriteAttributeValue(tintColor_UxmlAttributeFlags))
                {
                    element.tintColor = tintColor;
                }
                if (ShouldWriteAttributeValue(image_UxmlAttributeFlags))
                {
                    element.image = image;
                }
            }

            // PORTED_RVA: 0x51130c0
            public UxmlSerializedData()
            {
            }
        }

        private const int k_MaxQuads = 4;
        private static readonly CustomStyleProperty<Color> s_FillColorProperty;
        private static readonly CustomStyleProperty<Sprite> s_FillSpriteProperty;
        private static readonly CustomStyleProperty<Texture2D> s_FillImageProperty;
        private readonly Vector2[] m_Xy;
        private readonly Vector2[] m_Uv;
        private readonly Vector2[] m_QuadXy;
        private readonly Vector2[] m_QuadUv;
        private int m_QuadCount;
        private FillMethod m_FillMethod;
        private float m_FillAmount;
        private bool m_Clockwise;
        private bool m_PreserveAspect;
        private OriginHorizontal m_OriginHorizontal;
        private OriginVertical m_OriginVertical;
        private Origin90 m_Origin90;
        private Origin180 m_Origin180;
        private Origin360 m_Origin360;
        private Color m_TintColor;
        private Sprite m_Sprite;
        private Texture2D m_Texture;

        // PORTED_RVA: 0x5112040
        static FilledElement()
        {
            s_FillColorProperty = new CustomStyleProperty<Color>("--fill-color");
            s_FillSpriteProperty = new CustomStyleProperty<Sprite>("--fill-sprite");
            s_FillImageProperty = new CustomStyleProperty<Texture2D>("--fill-image");
        }

        public FillMethod fillMethod
        {
            // PORTED_RVA: 0x51100bc
            get => m_FillMethod;
            // PORTED_RVA: 0x51100c4
            set
            {
                if (m_FillMethod != value)
                {
                    m_FillMethod = value;
                    MarkDirtyRepaint();
                }
            }
        }

        public float fillAmount
        {
            // PORTED_RVA: 0x51100e4
            get => m_FillAmount;
            // PORTED_RVA: 0x51100ec
            set
            {
                float clamped = Mathf.Clamp01(value);
                if (!Mathf.Approximately(m_FillAmount, clamped))
                {
                    m_FillAmount = clamped;
                    MarkDirtyRepaint();
                }
            }
        }

        public bool clockwise
        {
            // PORTED_RVA: 0x51101b0
            get => m_Clockwise;
            // PORTED_RVA: 0x51101b8
            set
            {
                if (m_Clockwise != value)
                {
                    m_Clockwise = value;
                    MarkDirtyRepaint();
                }
            }
        }

        public bool preserveAspect
        {
            // PORTED_RVA: 0x51101d8
            get => m_PreserveAspect;
            // PORTED_RVA: 0x51101e0
            set
            {
                if (m_PreserveAspect != value)
                {
                    m_PreserveAspect = value;
                    MarkDirtyRepaint();
                }
            }
        }

        public OriginHorizontal originHorizontal
        {
            // PORTED_RVA: 0x5110200
            get => m_OriginHorizontal;
            // PORTED_RVA: 0x5110208
            set
            {
                if (m_OriginHorizontal != value)
                {
                    m_OriginHorizontal = value;
                    MarkDirtyRepaint();
                }
            }
        }

        public OriginVertical originVertical
        {
            // PORTED_RVA: 0x5110228
            get => m_OriginVertical;
            // PORTED_RVA: 0x5110230
            set
            {
                if (m_OriginVertical != value)
                {
                    m_OriginVertical = value;
                    MarkDirtyRepaint();
                }
            }
        }

        public Origin90 origin90
        {
            // PORTED_RVA: 0x5110250
            get => m_Origin90;
            // PORTED_RVA: 0x5110258
            set
            {
                if (m_Origin90 != value)
                {
                    m_Origin90 = value;
                    MarkDirtyRepaint();
                }
            }
        }

        public Origin180 origin180
        {
            // PORTED_RVA: 0x5110278
            get => m_Origin180;
            // PORTED_RVA: 0x5110280
            set
            {
                if (m_Origin180 != value)
                {
                    m_Origin180 = value;
                    MarkDirtyRepaint();
                }
            }
        }

        public Origin360 origin360
        {
            // PORTED_RVA: 0x51102a0
            get => m_Origin360;
            // PORTED_RVA: 0x51102a8
            set
            {
                if (m_Origin360 != value)
                {
                    m_Origin360 = value;
                    MarkDirtyRepaint();
                }
            }
        }

        public Color tintColor
        {
            // PORTED_RVA: 0x51102c8
            get => m_TintColor;
            // PORTED_RVA: 0x51102dc
            set
            {
                if (m_TintColor != value)
                {
                    m_TintColor = value;
                    MarkDirtyRepaint();
                }
            }
        }

        public Sprite image
        {
            // PORTED_RVA: 0x5110344
            get => m_Sprite;
            // PORTED_RVA: 0x511034c
            set
            {
                if (m_Sprite != value)
                {
                    m_Sprite = value;
                    MarkDirtyRepaint();
                }
            }
        }

        public Texture2D texture
        {
            // PORTED_RVA: 0x51103e8
            get => m_Texture;
            // PORTED_RVA: 0x51103f0
            set
            {
                if (m_Texture != value)
                {
                    m_Texture = value;
                    MarkDirtyRepaint();
                }
            }
        }

        public int fillOrigin
        {
            // PORTED_RVA: 0x511048c
            get
            {
                return m_FillMethod switch
                {
                    FillMethod.Horizontal => (int)m_OriginHorizontal,
                    FillMethod.Vertical => (int)m_OriginVertical,
                    FillMethod.Radial90 => (int)m_Origin90,
                    FillMethod.Radial180 => (int)m_Origin180,
                    _ => (int)m_Origin360,
                };
            }
            // PORTED_RVA: 0x51104e0
            set
            {
                switch (m_FillMethod)
                {
                    case FillMethod.Horizontal:
                    {
                        OriginHorizontal origin = (value > 0) ? OriginHorizontal.Right : OriginHorizontal.Left;
                        if (m_OriginHorizontal != origin)
                        {
                            m_OriginHorizontal = origin;
                            MarkDirtyRepaint();
                        }
                        break;
                    }
                    case FillMethod.Vertical:
                    {
                        OriginVertical origin = (value > 0) ? OriginVertical.Top : OriginVertical.Bottom;
                        if (m_OriginVertical != origin)
                        {
                            m_OriginVertical = origin;
                            MarkDirtyRepaint();
                        }
                        break;
                    }
                    case FillMethod.Radial90:
                    {
                        Origin90 origin = (Origin90)Mathf.Clamp(value, 0, 3);
                        if (m_Origin90 != origin)
                        {
                            m_Origin90 = origin;
                            MarkDirtyRepaint();
                        }
                        break;
                    }
                    case FillMethod.Radial180:
                    {
                        Origin180 origin = (Origin180)Mathf.Clamp(value, 0, 3);
                        if (m_Origin180 != origin)
                        {
                            m_Origin180 = origin;
                            MarkDirtyRepaint();
                        }
                        break;
                    }
                    default:
                    {
                        Origin360 origin = (Origin360)Mathf.Clamp(value, 0, 3);
                        if (m_Origin360 != origin)
                        {
                            m_Origin360 = origin;
                            MarkDirtyRepaint();
                        }
                        break;
                    }
                }
            }
        }

        // PORTED_RVA: 0x51105b0
        public FilledElement()
        {
            m_Xy = new Vector2[4];
            m_Uv = new Vector2[4];
            m_QuadXy = new Vector2[16];
            m_QuadUv = new Vector2[16];
            m_FillAmount = 1f;
            m_Clockwise = true;
            m_TintColor = Color.white;
            RegisterCallback<CustomStyleResolvedEvent>(OnCustomStyleResolved);
            generateVisualContent += OnGenerateVisualContent;
        }

        // PORTED_RVA: 0x51107bc
        private void OnCustomStyleResolved(CustomStyleResolvedEvent evt)
        {
            bool dirty = false;
            if (evt.customStyle.TryGetValue(s_FillColorProperty, out Color fillColor) && m_TintColor != fillColor)
            {
                m_TintColor = fillColor;
                dirty = true;
            }
            if (evt.customStyle.TryGetValue(s_FillSpriteProperty, out Sprite fillSprite) && m_Sprite != fillSprite)
            {
                m_Sprite = fillSprite;
                dirty = true;
            }
            if (evt.customStyle.TryGetValue(s_FillImageProperty, out Texture2D fillTexture) && m_Texture != fillTexture)
            {
                m_Texture = fillTexture;
                dirty = true;
            }
            if (dirty)
            {
                MarkDirtyRepaint();
            }
        }

        // PORTED_RVA: 0x5110b10
        private void OnGenerateVisualContent(MeshGenerationContext mgc)
        {
            Rect rect = contentRect;
            if (rect.width <= 0f || rect.height <= 0f || m_FillAmount < 0.001f)
            {
                return;
            }
            BuildQuads(rect);
            if (m_QuadCount == 0)
            {
                return;
            }
            Texture tex = (m_Sprite != null) ? m_Sprite.texture : m_Texture;
            MeshWriteData mwd = mgc.Allocate(m_QuadCount * 4, m_QuadCount * 6, tex);
            Color32 tint = m_TintColor;
            for (int q = 0; q < m_QuadCount; q++)
            {
                int baseIdx = q * 4;
                for (int j = 0; j < 4; j++)
                {
                    Vector2 xy = m_QuadXy[baseIdx + j];
                    mwd.SetNextVertex(new Vertex
                    {
                        position = new Vector3(rect.x + xy.x, rect.yMax - xy.y, Vertex.nearZ),
                        tint = tint,
                        uv = m_QuadUv[baseIdx + j]
                    });
                }
                ushort v0 = (ushort)(q * 4);
                mwd.SetNextIndex(v0);
                mwd.SetNextIndex((ushort)(v0 | 1));
                mwd.SetNextIndex((ushort)(v0 | 2));
                mwd.SetNextIndex((ushort)(v0 | 2));
                mwd.SetNextIndex((ushort)(v0 | 3));
                mwd.SetNextIndex(v0);
            }
        }

        // PORTED_RVA: 0x5110f40
        private void BuildQuads(Rect rect)
        {
            m_QuadCount = 0;
            Vector4 v = GetDrawingDimensions(rect);
            Vector4 uv = GetOuterUv();
            float tx0 = uv.x;
            float ty0 = uv.y;
            float tx1 = uv.z;
            float ty1 = uv.w;
            if (m_FillMethod == FillMethod.Vertical)
            {
                float dv = (ty1 - ty0) * m_FillAmount;
                float dy = (v.w - v.y) * m_FillAmount;
                if (m_OriginVertical == OriginVertical.Top)
                {
                    v.y = v.w - dy;
                    ty0 = ty1 - dv;
                }
                else
                {
                    v.w = v.y + dy;
                    ty1 = ty0 + dv;
                }
            }
            else if (m_FillMethod == FillMethod.Horizontal)
            {
                float du = (tx1 - tx0) * m_FillAmount;
                float dx = (v.z - v.x) * m_FillAmount;
                if (m_OriginHorizontal == OriginHorizontal.Right)
                {
                    v.x = v.z - dx;
                    tx0 = tx1 - du;
                }
                else
                {
                    v.z = v.x + dx;
                    tx1 = tx0 + du;
                }
            }

            m_Xy[0] = new Vector2(v.x, v.y);
            m_Xy[1] = new Vector2(v.x, v.w);
            m_Xy[2] = new Vector2(v.z, v.w);
            m_Xy[3] = new Vector2(v.z, v.y);
            m_Uv[0] = new Vector2(tx0, ty0);
            m_Uv[1] = new Vector2(tx0, ty1);
            m_Uv[2] = new Vector2(tx1, ty1);
            m_Uv[3] = new Vector2(tx1, ty0);

            if (m_FillAmount >= 1f || m_FillMethod < FillMethod.Radial90)
            {
                AddQuad();
                return;
            }

            if (m_FillMethod == FillMethod.Radial90)
            {
                if (RadialCut(m_Xy, m_Uv, m_FillAmount, m_Clockwise, (int)m_Origin90))
                {
                    AddQuad();
                }
                return;
            }

            if (m_FillMethod == FillMethod.Radial180)
            {
                for (int i = 0; i < 2; i++)
                {
                    float fx0;
                    float fx1;
                    float fy0;
                    float fy1;
                    int side = ((int)m_Origin180 > 1) ? 1 : 0;
                    if (m_Origin180 == Origin180.Bottom || m_Origin180 == Origin180.Top)
                    {
                        fy0 = 0f;
                        fy1 = 1f;
                        if (i == side)
                        {
                            fx0 = 0f;
                            fx1 = 0.5f;
                        }
                        else
                        {
                            fx0 = 0.5f;
                            fx1 = 1f;
                        }
                    }
                    else
                    {
                        fx0 = 0f;
                        fx1 = 1f;
                        if (i == side)
                        {
                            fy0 = 0.5f;
                            fy1 = 1f;
                        }
                        else
                        {
                            fy0 = 0f;
                            fy1 = 0.5f;
                        }
                    }

                    SetSubQuad(v, tx0, ty0, tx1, ty1, fx0, fx1, fy0, fy1);
                    float subFill = Mathf.Clamp01(m_FillAmount * 2f - (m_Clockwise ? i : 1 - i));
                    if (RadialCut(m_Xy, m_Uv, subFill, m_Clockwise, ((int)m_Origin180 + 3 + i) % 4))
                    {
                        AddQuad();
                    }
                }
                return;
            }

            if (m_FillMethod == FillMethod.Radial360)
            {
                for (int i = 0; i < 4; i++)
                {
                    float fx0 = (i < 2) ? 0f : 0.5f;
                    float fx1 = (i < 2) ? 0.5f : 1f;
                    float fy0 = (i == 0 || i == 3) ? 0f : 0.5f;
                    float fy1 = (i == 0 || i == 3) ? 0.5f : 1f;

                    SetSubQuad(v, tx0, ty0, tx1, ty1, fx0, fx1, fy0, fy1);
                    int corner = ((int)m_Origin360 + i) % 4;
                    int fillIndex = m_Clockwise ? corner : 3 - corner;
                    float subFill = Mathf.Clamp01(m_FillAmount * 4f - fillIndex);
                    if (RadialCut(m_Xy, m_Uv, subFill, m_Clockwise, i ^ 2))
                    {
                        AddQuad();
                    }
                }
            }
        }

        // PORTED_RVA: 0x51118f0
        private void SetSubQuad(Vector4 v, float tx0, float ty0, float tx1, float ty1, float fx0, float fx1, float fy0, float fy1)
        {
            float cx0 = Mathf.Clamp01(fx0);
            float cx1 = Mathf.Clamp01(fx1);
            float cy0 = Mathf.Clamp01(fy0);
            float cy1 = Mathf.Clamp01(fy1);
            float x0 = Mathf.Lerp(v.x, v.z, cx0);
            float x1 = Mathf.Lerp(v.x, v.z, cx1);
            float y0 = Mathf.Lerp(v.y, v.w, cy0);
            float y1 = Mathf.Lerp(v.y, v.w, cy1);
            m_Xy[0] = new Vector2(x0, y0);
            m_Xy[1] = new Vector2(x0, y1);
            m_Xy[2] = new Vector2(x1, y1);
            m_Xy[3] = new Vector2(x1, y0);
            float u0 = Mathf.Lerp(tx0, tx1, cx0);
            float u1 = Mathf.Lerp(tx0, tx1, cx1);
            float v0 = Mathf.Lerp(ty0, ty1, cy0);
            float v1 = Mathf.Lerp(ty0, ty1, cy1);
            m_Uv[0] = new Vector2(u0, v0);
            m_Uv[1] = new Vector2(u0, v1);
            m_Uv[2] = new Vector2(u1, v1);
            m_Uv[3] = new Vector2(u1, v0);
        }

        // PORTED_RVA: 0x5111704
        private void AddQuad()
        {
            if (m_QuadCount >= k_MaxQuads)
            {
                return;
            }
            int baseIdx = m_QuadCount * 4;
            for (int i = 0; i < 4; i++)
            {
                m_QuadXy[baseIdx + i] = m_Xy[i];
                m_QuadUv[baseIdx + i] = m_Uv[i];
            }
            m_QuadCount++;
        }

        // PORTED_RVA: 0x5111434
        private Vector4 GetDrawingDimensions(Rect localRect)
        {
            Rect r = new Rect(0f, 0f, localRect.width, localRect.height);
            Vector4 padding = (m_Sprite != null) ? DataUtility.GetPadding(m_Sprite) : Vector4.zero;
            Vector2 size = GetSourceSize();
            if (size.sqrMagnitude > 0f)
            {
                padding = new Vector4(padding.x / size.x, padding.y / size.y, (size.x - padding.z) / size.x, (size.y - padding.w) / size.y);
                if (m_PreserveAspect)
                {
                    PreserveAspectRatio(ref r, size);
                }
            }
            else
            {
                padding = new Vector4(0f, 0f, 1f, 1f);
            }
            return new Vector4(r.x + r.width * padding.x, r.y + r.height * padding.y, r.x + r.width * padding.z, r.y + r.height * padding.w);
        }

        // PORTED_RVA: 0x5111a44
        private Vector2 GetSourceSize()
        {
            if (m_Sprite != null)
            {
                return m_Sprite.rect.size;
            }
            if (m_Texture != null)
            {
                return new Vector2(m_Texture.width, m_Texture.height);
            }
            return Vector2.zero;
        }

        // PORTED_RVA: 0x5111618
        private Vector4 GetOuterUv()
        {
            if (m_Sprite != null)
            {
                return DataUtility.GetOuterUV(m_Sprite);
            }
            if (m_Texture != null)
            {
                return new Vector4(0f, 0f, 1f, 1f);
            }
            return Vector4.zero;
        }

        // PORTED_RVA: 0x5111ba4
        private static void PreserveAspectRatio(ref Rect rect, Vector2 sourceSize)
        {
            float spriteRatio = sourceSize.x / sourceSize.y;
            float rectRatio = rect.width / rect.height;
            if (spriteRatio > rectRatio)
            {
                float oldHeight = rect.height;
                rect.height = rect.width * (1f / spriteRatio);
                rect.y += (oldHeight - rect.height) * 0.5f;
            }
            else
            {
                float oldWidth = rect.width;
                rect.width = rect.height * spriteRatio;
                rect.x += (oldWidth - rect.width) * 0.5f;
            }
        }

        // PORTED_RVA: 0x51117c0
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
            float angle = Mathf.Clamp01(fill);
            if (invert)
            {
                angle = 1f - angle;
            }
            angle *= Mathf.PI * 0.5f;
            float cos = Mathf.Cos(angle);
            float sin = Mathf.Sin(angle);
            RadialCut(xy, cos, sin, invert, corner);
            RadialCut(uv, cos, sin, invert, corner);
            return true;
        }

        // PORTED_RVA: 0x5111c74
        private static void RadialCut(Vector2[] xy, float cos, float sin, bool invert, int corner)
        {
            int t0 = corner;
            int t1 = (corner + 1) % 4;
            int t2 = (corner + 2) % 4;
            int t3 = (corner + 3) % 4;
            if ((corner & 1) == 1)
            {
                if (sin > cos)
                {
                    cos /= sin;
                    if (!invert)
                    {
                        xy[t3].x = Mathf.Lerp(xy[t0].x, xy[t2].x, cos);
                        return;
                    }
                    sin = 1f;
                    xy[t2].x = xy[t3].x = Mathf.Lerp(xy[t0].x, xy[t2].x, cos);
                    xy[t3].y = Mathf.Lerp(xy[t0].y, xy[t2].y, sin);
                    return;
                }
                else if (cos > sin)
                {
                    sin /= cos;
                    if (!invert)
                    {
                        cos = 1f;
                        xy[t2].y = xy[t3].y = Mathf.Lerp(xy[t0].y, xy[t2].y, sin);
                        xy[t3].x = Mathf.Lerp(xy[t0].x, xy[t2].x, cos);
                        return;
                    }
                    xy[t1].x = Mathf.Lerp(xy[t0].x, xy[t2].x, cos);
                    return;
                }
                else
                {
                    cos = 1f;
                    sin = 1f;
                    if (!invert)
                    {
                        xy[t3].x = Mathf.Lerp(xy[t0].x, xy[t2].x, cos);
                        return;
                    }
                    xy[t1].x = Mathf.Lerp(xy[t0].x, xy[t2].x, cos);
                    return;
                }
            }
            else
            {
                if (cos > sin)
                {
                    sin /= cos;
                    if (invert)
                    {
                        xy[t3].y = Mathf.Lerp(xy[t0].y, xy[t2].y, sin);
                        return;
                    }
                    cos = 1f;
                    xy[t1].y = xy[t2].y = Mathf.Lerp(xy[t0].y, xy[t2].y, sin);
                    xy[t1].x = Mathf.Lerp(xy[t0].x, xy[t2].x, cos);
                    return;
                }
                else if (sin > cos)
                {
                    cos /= sin;
                    if (invert)
                    {
                        sin = 1f;
                        xy[t1].x = xy[t2].x = Mathf.Lerp(xy[t0].x, xy[t2].x, cos);
                        xy[t1].y = Mathf.Lerp(xy[t0].y, xy[t2].y, sin);
                        return;
                    }
                    xy[t1].x = Mathf.Lerp(xy[t0].x, xy[t2].x, cos);
                    return;
                }
                else
                {
                    cos = 1f;
                    sin = 1f;
                    if (invert)
                    {
                        xy[t3].y = Mathf.Lerp(xy[t0].y, xy[t2].y, sin);
                        return;
                    }
                    xy[t1].x = Mathf.Lerp(xy[t0].x, xy[t2].x, cos);
                    return;
                }
            }
        }
    }
}

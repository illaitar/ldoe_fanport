// PORTED_CLASS: UnityEngine.UI.Extensions.UIPrimitiveBase

namespace UnityEngine.UI.Extensions
{
    public class UIPrimitiveBase : MaskableGraphic, ILayoutElement, ICanvasRaycastFilter
    {
        [SerializeField]
        private Sprite m_Sprite;

        private Sprite m_OverrideSprite;

        internal float m_EventAlphaThreshold = 1f;

        public Sprite sprite
        {
            // PORTED_RVA: 0x95703c4
            get => m_Sprite;
            // PORTED_RVA: 0x95703cc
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
            // PORTED_RVA: 0x957044c
            get => (m_OverrideSprite == null) ? sprite : m_OverrideSprite;
            // PORTED_RVA: 0x95704c4
            set
            {
                if (SetPropertyUtility.SetClass(ref m_OverrideSprite, value))
                {
                    SetAllDirty();
                }
            }
        }

        public float eventAlphaThreshold
        {
            // PORTED_RVA: 0x9570544
            get => m_EventAlphaThreshold;
            // PORTED_RVA: 0x957054c
            set => m_EventAlphaThreshold = value;
        }

        public override Texture mainTexture
        {
            // PORTED_RVA: 0x9570554
            get
            {
                if (overrideSprite == null)
                {
                    if (material != null && material.mainTexture != null)
                    {
                        return material.mainTexture;
                    }
                    return Graphic.s_WhiteTexture;
                }
                return overrideSprite.texture;
            }
        }

        public float pixelsPerUnit
        {
            // PORTED_RVA: 0x95706cc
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
            // PORTED_RVA: 0x95707c0
            get => 0f;
        }

        public virtual float preferredWidth
        {
            // PORTED_RVA: 0x95707c8
            get
            {
                if (overrideSprite == null)
                {
                    return 0f;
                }
                return overrideSprite.rect.size.x / pixelsPerUnit;
            }
        }

        public virtual float flexibleWidth
        {
            // PORTED_RVA: 0x9570894
            get => -1f;
        }

        public virtual float minHeight
        {
            // PORTED_RVA: 0x957089c
            get => 0f;
        }

        public virtual float preferredHeight
        {
            // PORTED_RVA: 0x95708a4
            get
            {
                if (overrideSprite == null)
                {
                    return 0f;
                }
                return overrideSprite.rect.size.y / pixelsPerUnit;
            }
        }

        public virtual float flexibleHeight
        {
            // PORTED_RVA: 0x9570970
            get => -1f;
        }

        public virtual int layoutPriority
        {
            // PORTED_RVA: 0x9570978
            get => 0;
        }

        // PORTED_RVA: 0x956ec24
        protected UIVertex[] SetVbo(Vector2[] vertices, Vector2[] uvs)
        {
            UIVertex[] array = new UIVertex[4];
            for (int i = 0; i < vertices.Length; i++)
            {
                UIVertex simpleVert = UIVertex.simpleVert;
                simpleVert.color = color;
                simpleVert.position = vertices[i];
                simpleVert.uv0 = uvs[i];
                array[i] = simpleVert;
            }
            return array;
        }

        // PORTED_RVA: 0x95707b8
        public virtual void CalculateLayoutInputHorizontal()
        {
        }

        // PORTED_RVA: 0x95707bc
        public virtual void CalculateLayoutInputVertical()
        {
        }

        // PORTED_RVA: 0x9570980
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

        // PORTED_RVA: 0x9570d50
        private Vector2 MapCoordinate(Vector2 local, Rect rect)
        {
            Rect rect2 = sprite.rect;
            return new Vector2(local.x * rect2.width / rect.width, local.y * rect2.height / rect.height);
        }

        // PORTED_RVA: 0x9570df4
        private Vector4 GetAdjustedBorders(Vector4 border, Rect rect)
        {
            for (int i = 0; i <= 1; i++)
            {
                float num = border[i] + border[i + 2];
                if (rect.size[i] < num && num != 0f)
                {
                    float num2 = rect.size[i] / num;
                    border[i] *= num2;
                    border[i + 2] *= num2;
                }
            }
            return border;
        }

        // PORTED_RVA: 0x956edec
        public UIPrimitiveBase()
        {
        }
    }
}

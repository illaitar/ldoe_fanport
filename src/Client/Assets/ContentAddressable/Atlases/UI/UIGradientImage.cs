// PORTED_CLASS: Assets.ContentAddressable.Atlases.UI.UIGradientImage
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;
using UnityEngine.Sprites;

namespace Assets.ContentAddressable.Atlases.UI
{
    [RequireComponent(typeof(CanvasRenderer))]
    public class UIGradientImage : GradientRect
    {
        [Header("Texture")]
        [SerializeField]
        protected Sprite _sprite;

        [Header("Layout")]
        [SerializeField]
        private bool _preserveAspect;

        public bool PreserveAspect
        {
            // PORTED_RVA: 0x53cc57c
            get => _preserveAspect;
            // PORTED_RVA: 0x53cc584
            set
            {
                if (_preserveAspect != value)
                {
                    _preserveAspect = value;
                    SetVerticesDirty();
                }
            }
        }

        public Sprite Sprite
        {
            // PORTED_RVA: 0x53cc5ac
            get => _sprite;
            // PORTED_RVA: 0x53cc5b4
            set
            {
                if (_sprite != value)
                {
                    _sprite = value;
                    SetVerticesDirty();
                    SetMaterialDirty();
                }
            }
        }

        public override Texture mainTexture
        {
            // PORTED_RVA: 0x53cc670
            get
            {
                if (_sprite == null)
                {
                    if (material != null && material.mainTexture != null)
                    {
                        return material.mainTexture;
                    }

                    return s_WhiteTexture;
                }

                return _sprite.texture;
            }
        }

        // PORTED_RVA: 0x53ccb04
        public UIGradientImage()
        {
        }

        // PORTED_RVA: 0x53cc7d8
        protected override Rect GetDrawingRect()
        {
            Rect rect = GetPixelAdjustedRect();
            if (_preserveAspect)
            {
                float spriteW;
                float spriteH;
                if (_sprite != null)
                {
                    Rect spriteRect = _sprite.rect;
                    spriteW = spriteRect.width;
                    spriteH = spriteRect.height;
                }
                else
                {
                    Texture tex = material != null ? material.mainTexture : null;
                    if (tex == null)
                    {
                        return rect;
                    }

                    spriteW = tex.width;
                    spriteH = tex.height;
                }

                if (spriteH > 0f && spriteW > 0f && rect.width > 0f && rect.height > 0f)
                {
                    float spriteRatio = spriteW / spriteH;
                    float rectRatio = rect.width / rect.height;
                    if (spriteRatio > rectRatio)
                    {
                        float oldH = rect.height;
                        rect.height = rect.width / spriteRatio;
                        rect.y += (oldH - rect.height) * 0.5f;
                    }
                    else
                    {
                        float oldW = rect.width;
                        rect.width = rect.height * spriteRatio;
                        rect.x += (oldW - rect.width) * 0.5f;
                    }
                }
            }

            return rect;
        }

        // PORTED_RVA: 0x53cca3c
        protected override Vector2 GetUVForNormalizedPosition(Vector2 position)
        {
            if (_sprite)
            {
                Vector4 uv = DataUtility.GetOuterUV(_sprite);
                return new Vector2(Mathf.Lerp(uv.x, uv.z, position.x), Mathf.Lerp(uv.y, uv.w, position.y));
            }

            return position;
        }
    }
}

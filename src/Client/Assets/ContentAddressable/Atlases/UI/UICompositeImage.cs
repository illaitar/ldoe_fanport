// PORTED_CLASS: Assets.ContentAddressable.Atlases.UI.UICompositeImage
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;
using UnityEngine.Sprites;
using UnityEngine.UI;

namespace Assets.ContentAddressable.Atlases.UI
{
    [RequireComponent(typeof(CanvasRenderer))]
    public class UICompositeImage : Image
    {
        [Header("Composite params")]
        [SerializeField]
        private int _count;

        [SerializeField]
        private int _amount;

        [SerializeField]
        private int _offset;

        [SerializeField]
        private Sprite _overrideSprite;

        // PORTED_RVA: 0x53cc524
        public UICompositeImage()
        {
        }

        // PORTED_RVA: 0x53cb9a0
        protected override void OnPopulateMesh(VertexHelper toFill)
        {
            toFill.Clear();
            Rect rect = GetPixelAdjustedRect();
            for (int i = 0; i < _count; i++)
            {
                GenerateSimpleSprite(toFill, rect, overrideSprite, i);
                if (i < _amount && _overrideSprite != null)
                {
                    GenerateSimpleSprite(toFill, rect, _overrideSprite, i);
                }
            }
        }

        // PORTED_RVA: 0x53cbd88
        public override void SetNativeSize()
        {
            if (overrideSprite != null)
            {
                float w = (overrideSprite.rect.width * _count) / pixelsPerUnit + Mathf.Max(0, _count - 1) * _offset;
                float h = overrideSprite.rect.height / pixelsPerUnit;
                rectTransform.anchorMax = rectTransform.anchorMin;
                rectTransform.sizeDelta = new Vector2(w, h);
                SetAllDirty();
            }
            else
            {
                base.SetNativeSize();
            }
        }

        // PORTED_RVA: 0x53cbad4
        private void GenerateSimpleSprite(VertexHelper vh, Rect rect, Sprite targetSprite, int index)
        {
            int vertCount = vh.currentVertCount;
            Vector4 dims = GetDrawingDimensions(rect, targetSprite, index);
            Vector4 uv = targetSprite != null ? DataUtility.GetOuterUV(targetSprite) : Vector4.zero;
            Color32 color32 = color;

            vh.AddVert(new Vector3(dims.x, dims.y), color32, new Vector2(uv.x, uv.y));
            vh.AddVert(new Vector3(dims.x, dims.w), color32, new Vector2(uv.x, uv.w));
            vh.AddVert(new Vector3(dims.z, dims.w), color32, new Vector2(uv.z, uv.w));
            vh.AddVert(new Vector3(dims.z, dims.y), color32, new Vector2(uv.z, uv.y));

            vh.AddTriangle(vertCount, vertCount + 1, vertCount + 2);
            vh.AddTriangle(vertCount + 2, vertCount + 3, vertCount);
        }

        // PORTED_RVA: 0x53cbf54
        private Vector4 GetDrawingDimensions(Rect rect, Sprite targetSprite, int index)
        {
            Vector4 padding = targetSprite == null ? Vector4.zero : DataUtility.GetPadding(targetSprite);
            Vector2 size = targetSprite == null ? Vector2.zero : new Vector2(targetSprite.rect.width, targetSprite.rect.height);

            int spriteW = Mathf.RoundToInt(size.x);
            int spriteH = Mathf.RoundToInt(size.y);

            Rect r = new Rect(
                rect.x,
                rect.y,
                (rect.width - Mathf.Max(0, _count - 1) * _offset) / _count,
                rect.height);

            if (overrideSprite == null)
            {
                PreserveSpriteAspectRatio(ref r, Vector2.zero);
            }
            else
            {
                PreserveSpriteAspectRatio(ref r, overrideSprite.rect.size);
            }

            float w = Mathf.RoundToInt(size.x);
            return new Vector4(
                r.x + r.width * index + (padding.x / spriteW) * r.width + _offset * index,
                r.y + (padding.y / spriteH) * r.height,
                r.x + r.width * index + ((spriteW - padding.z) / spriteW) * r.width + _offset * index,
                r.y + ((spriteH - padding.w) / spriteH) * r.height);
        }

        // PORTED_RVA: 0x53cc404
        private void PreserveSpriteAspectRatio(ref Rect rect, Vector2 spriteSize)
        {
            float spriteRatio = spriteSize.x / spriteSize.y;
            float rectRatio = rect.width / rect.height;

            if (spriteRatio > rectRatio)
            {
                float oldH = rect.height;
                rect.height = rect.width * (1f / spriteRatio);
                rect.y += (oldH - rect.height) * rectTransform.pivot.y;
            }
            else
            {
                float oldW = rect.width;
                rect.width = rect.height * spriteRatio;
                rect.x += (oldW - rect.width) * rectTransform.pivot.x;
            }
        }
    }
}

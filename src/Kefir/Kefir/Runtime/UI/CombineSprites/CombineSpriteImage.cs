// PORTED_CLASS: Kefir.Runtime.UI.CombineSprites.CombineSpriteImage
using UnityEngine;
using UnityEngine.UI;

namespace Kefir.Runtime.UI.CombineSprites
{
    public class CombineSpriteImage : Image
    {
        [SerializeField]
        private int _drawingMask = -1;

        [SerializeField]
        private bool _autoSetNativeSize;

        // PORTED_RVA: 0x88ac6c4
        // PORTED_RVA: 0x88ac6cc
        public int DrawingMask
        {
            get => _drawingMask;
            set => _drawingMask = value;
        }

        // PORTED_RVA: 0x88ac6d4
        // PORTED_RVA: 0x88ac6dc
        public bool AutoSetNativeSize
        {
            get => _autoSetNativeSize;
            set => _autoSetNativeSize = value;
        }

        // PORTED_RVA: 0x88acd48
        public CombineSpriteImage()
        {
        }

        // PORTED_RVA: 0x88ac6e4
        protected override void OnPopulateMesh(VertexHelper vertexHelper)
        {
            if (overrideSprite != null && CombineSpriteUtility.IsCombinedSprite(overrideSprite))
            {
                vertexHelper.Clear();
                CombineSpriteUtility.AddCombineSprite(overrideSprite, color, rectTransform, vertexHelper, preserveAspect, _drawingMask);
            }
            else
            {
                base.OnPopulateMesh(vertexHelper);
            }
        }

        // PORTED_RVA: 0x88ac980
        public override void SetNativeSize()
        {
            if (overrideSprite != null && CombineSpriteUtility.IsCombinedSprite(overrideSprite))
            {
                SetNativeSizeWithCombineSprite();
                SetAllDirty();
            }
            else
            {
                base.SetNativeSize();
            }
        }

        // PORTED_RVA: 0x88aca78
        private void SetNativeSizeWithCombineSprite()
        {
            float x = overrideSprite.border.x / pixelsPerUnit;
            float y = overrideSprite.border.y / pixelsPerUnit;
            rectTransform.anchorMax = rectTransform.anchorMin;
            rectTransform.sizeDelta = new Vector2(x, y);
        }

        // PORTED_RVA: 0x88acb4c
        public override void SetAllDirty()
        {
            if (_autoSetNativeSize && overrideSprite != null)
            {
                if (CombineSpriteUtility.IsCombinedSprite(overrideSprite))
                {
                    SetNativeSizeWithCombineSprite();
                }
                else
                {
                    SetNativeSizeWithRegularSprite();
                }
            }

            base.SetAllDirty();
        }

        // PORTED_RVA: 0x88acc38
        private void SetNativeSizeWithRegularSprite()
        {
            float x = overrideSprite.rect.width / pixelsPerUnit;
            float y = overrideSprite.rect.height / pixelsPerUnit;
            rectTransform.anchorMax = rectTransform.anchorMin;
            rectTransform.sizeDelta = new Vector2(x, y);
        }
    }
}

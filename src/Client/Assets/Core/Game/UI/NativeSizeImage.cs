// PORTED_CLASS: Assets.Core.Game.UI.NativeSizeImage
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.UI
{
    public class NativeSizeImage : Image
    {
        // PORTED_RVA: 0x47fd734
        public override void SetAllDirty()
        {
            if (overrideSprite != null)
            {
                float width = overrideSprite.rect.width / pixelsPerUnit;
                float height = overrideSprite.rect.height / pixelsPerUnit;
                rectTransform.anchorMax = rectTransform.anchorMin;
                rectTransform.sizeDelta = new Vector2(width, height);
            }

            base.SetAllDirty();
        }

        // PORTED_RVA: 0x47fd89c
        public NativeSizeImage()
        {
        }
    }
}

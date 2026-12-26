// PORTED_CLASS: Assets.Core.Any.Tween.AlphaAnimationCustomText
using System.Collections.Generic;
using Assets.Core.Extensions;
using TMPro;
using UnityEngine.UI;

namespace Assets.Core.Any.Tween
{
    public class AlphaAnimationCustomText : AlphaAnimation
    {
        public List<CustomText> TextList;

        // PORTED_RVA: 0x5335008
        protected override void SetAlpha(float currentAlpha)
        {
            if (TweenGroup)
            {
                CanvasGroup.alpha = currentAlpha;
                return;
            }
            foreach (Graphic graphic in ImageList)
            {
                graphic.SetAlpha(currentAlpha);
            }
            foreach (CustomText text in TextList)
            {
                text.SetAlpha(currentAlpha);
            }
        }

        // PORTED_RVA: 0x5335284
        public AlphaAnimationCustomText()
        {
        }
    }
}

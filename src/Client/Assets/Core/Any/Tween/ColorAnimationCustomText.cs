// PORTED_CLASS: Assets.Core.Any.Tween.ColorAnimationCustomText
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Assets.Core.Any.Tween
{
    public class ColorAnimationCustomText : ColorAnimation
    {
        public List<CustomText> TextList;

        // PORTED_RVA: 0x53355ec
        protected override void SetColor(Color currentColor)
        {
            base.SetColor(currentColor);
            foreach (CustomText text in TextList)
            {
                text.color = currentColor;
            }
        }

        // PORTED_RVA: 0x5335764
        public ColorAnimationCustomText()
        {
        }
    }
}

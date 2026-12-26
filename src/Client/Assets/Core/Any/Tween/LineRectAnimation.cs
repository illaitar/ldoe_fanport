// PORTED_CLASS: Assets.Core.Any.Tween.LineRectAnimation
using UnityEngine;

namespace Assets.Core.Any.Tween
{
    public class LineRectAnimation : LineAnimation
    {
        // PORTED_RVA: 0x5335f60
        protected override void OnProcessImmediately()
        {
            ((RectTransform)_transform).anchoredPosition = _to;
        }

        // PORTED_RVA: 0x5335fc8
        protected override void OnProcessUpdate()
        {
            ((RectTransform)_transform).anchoredPosition = Evaluate();
        }

        // PORTED_RVA: 0x5336038
        public LineRectAnimation()
        {
        }
    }
}

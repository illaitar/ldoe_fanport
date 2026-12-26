// PORTED_CLASS: UIToolkit.Library.Tweens.OpacityTween
using System;
using UnityEngine.UIElements;

namespace UIToolkit.Library.Tweens
{
    [UxmlObject]
    public sealed class OpacityTween : FloatTween
    {
        [Serializable]
        public new sealed class UxmlSerializedData : FloatTween.UxmlSerializedData
        {
            // PORTED_RVA: 0x8c62a38
            public UxmlSerializedData()
            {
            }

            // PORTED_RVA: 0x8c629e8
            public override object CreateInstance()
            {
                return new OpacityTween();
            }
        }

        // PORTED_RVA: 0x8c629e4
        public OpacityTween()
        {
        }

        // PORTED_RVA: 0x8c62848
        public override void ResetTarget(VisualElement target)
        {
            target.style.opacity = StyleKeyword.Null;
        }

        // PORTED_RVA: 0x8c62910
        protected override void OnCurrentValue(VisualElement target, float currentValue)
        {
            target.style.opacity = currentValue;
        }
    }
}

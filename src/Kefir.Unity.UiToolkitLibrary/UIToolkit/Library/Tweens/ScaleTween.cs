// PORTED_CLASS: UIToolkit.Library.Tweens.ScaleTween
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace UIToolkit.Library.Tweens
{
    [UxmlObject]
    public sealed class ScaleTween : Vector3Tween
    {
        [Serializable]
        public new sealed class UxmlSerializedData : Vector3Tween.UxmlSerializedData
        {
            // PORTED_RVA: 0x8c62cbc
            public UxmlSerializedData()
            {
            }

            // PORTED_RVA: 0x8c62c6c
            public override object CreateInstance()
            {
                return new ScaleTween();
            }
        }

        // PORTED_RVA: 0x8c62c64
        public ScaleTween()
        {
        }

        // PORTED_RVA: 0x8c62a3c
        public override void ResetTarget(VisualElement target)
        {
            target.style.scale = StyleKeyword.Null;
        }

        // PORTED_RVA: 0x8c62b34
        protected override void OnCurrentValue(VisualElement target, Vector3 currentValue)
        {
            target.style.scale = new Scale(currentValue);
        }
    }
}

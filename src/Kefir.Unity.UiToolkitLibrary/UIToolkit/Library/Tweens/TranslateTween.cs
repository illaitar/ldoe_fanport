// PORTED_CLASS: UIToolkit.Library.Tweens.TranslateTween
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace UIToolkit.Library.Tweens
{
    [UxmlObject]
    public sealed class TranslateTween : Vector3Tween
    {
        [Serializable]
        public new sealed class UxmlSerializedData : Vector3Tween.UxmlSerializedData
        {
            // PORTED_RVA: 0x8c62f70
            public UxmlSerializedData()
            {
            }

            // PORTED_RVA: 0x8c62f20
            public override object CreateInstance()
            {
                return new TranslateTween();
            }
        }

        // PORTED_RVA: 0x8c62f1c
        public TranslateTween()
        {
        }

        // PORTED_RVA: 0x8c62cc4
        public override void ResetTarget(VisualElement target)
        {
            target.style.translate = StyleKeyword.Null;
        }

        // PORTED_RVA: 0x8c62dbc
        protected override void OnCurrentValue(VisualElement target, Vector3 currentValue)
        {
            target.style.translate = new Translate(currentValue.x, currentValue.y, currentValue.z);
        }
    }
}

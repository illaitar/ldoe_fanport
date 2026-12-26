// PORTED_CLASS: UIToolkit.Library.Tweens.Vector3Tween
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace UIToolkit.Library.Tweens
{
    [UxmlObject]
    public abstract class Vector3Tween : VisualElementTween
    {
        [Serializable]
        public new abstract class UxmlSerializedData : VisualElementTween.UxmlSerializedData
        {
            [SerializeField]
            private Vector3 From;

            [SerializeField]
            private Vector3 To;

            [HideInInspector]
            [SerializeField]
            [UxmlIgnore]
            private UxmlAttributeFlags From_UxmlAttributeFlags;

            [HideInInspector]
            [SerializeField]
            [UxmlIgnore]
            private UxmlAttributeFlags To_UxmlAttributeFlags;

            // PORTED_RVA: 0x8c62cc0
            protected UxmlSerializedData()
            {
            }

            // PORTED_RVA: 0x8c66ce4
            public override void Deserialize(object obj)
            {
                base.Deserialize(obj);
                Vector3Tween e = (Vector3Tween)obj;
                if (ShouldWriteAttributeValue(From_UxmlAttributeFlags))
                {
                    e.From = From;
                }
                if (ShouldWriteAttributeValue(To_UxmlAttributeFlags))
                {
                    e.To = To;
                }
            }
        }

        protected Vector3 _from;
        protected Vector3 _to;

        // PORTED_RVA: 0x8c66bbc
        // PORTED_RVA: 0x8c66bc8
        [UxmlAttribute]
        public Vector3 From { get; set; }

        // PORTED_RVA: 0x8c66bd4
        // PORTED_RVA: 0x8c66be0
        [UxmlAttribute]
        public Vector3 To { get; set; }

        // PORTED_RVA: 0x8c66bec
        // PORTED_RVA: 0x8c66bf8
        public Vector3 CurrentValue { get; protected set; }

        // PORTED_RVA: 0x8c62c68
        protected Vector3Tween()
        {
        }

        // PORTED_RVA: 0x8c66c04
        protected override void OnPlay()
        {
            _from = From;
            _to = To;
        }

        // PORTED_RVA: 0x8c66c18
        protected override void OnPlayInvert()
        {
            _from = To;
            _to = From;
        }

        // PORTED_RVA: 0x8c66c3c
        protected override void OnPinPong()
        {
            Vector3 tmp = _from;
            _from = _to;
            _to = tmp;
        }

        // PORTED_RVA: 0x8c66c68
        protected override void Apply(VisualElement target, float curveValue)
        {
            CurrentValue = Evaluate(curveValue);
            OnCurrentValue(target, CurrentValue);
        }

        // PORTED_RVA: 0x8c66cb4
        protected virtual Vector3 Evaluate(float curveValue)
        {
            return Vector3.LerpUnclamped(_from, _to, curveValue);
        }

        protected abstract void OnCurrentValue(VisualElement target, Vector3 currentValue);
    }
}

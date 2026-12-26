// PORTED_CLASS: UIToolkit.Library.Tweens.FloatTween
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace UIToolkit.Library.Tweens
{
    [UxmlObject]
    public abstract class FloatTween : VisualElementTween
    {
        [Serializable]
        public new abstract class UxmlSerializedData : VisualElementTween.UxmlSerializedData
        {
            [SerializeField]
            private float From;

            [SerializeField]
            private float To;

            [HideInInspector]
            [SerializeField]
            [UxmlIgnore]
            private UxmlAttributeFlags From_UxmlAttributeFlags;

            [HideInInspector]
            [SerializeField]
            [UxmlIgnore]
            private UxmlAttributeFlags To_UxmlAttributeFlags;

            // PORTED_RVA: 0x8c627ec
            protected UxmlSerializedData()
            {
            }

            // PORTED_RVA: 0x8c62234
            public override void Deserialize(object obj)
            {
                base.Deserialize(obj);
                FloatTween e = (FloatTween)obj;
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

        protected float _from;
        protected float _to;

        // PORTED_RVA: 0x8c6208c
        // PORTED_RVA: 0x8c62094
        [UxmlAttribute]
        public float From { get; set; }

        // PORTED_RVA: 0x8c6209c
        // PORTED_RVA: 0x8c620a4
        [UxmlAttribute]
        public float To { get; set; }

        // PORTED_RVA: 0x8c620ac
        // PORTED_RVA: 0x8c620b4
        public float CurrentValue { get; protected set; }

        // PORTED_RVA: 0x8c6210c
        protected FloatTween()
        {
        }

        // PORTED_RVA: 0x8c620bc
        protected override void OnPlay()
        {
            _from = From;
            _to = To;
        }

        // PORTED_RVA: 0x8c620c8
        protected override void OnPlayInvert()
        {
            _from = To;
            _to = From;
        }

        // PORTED_RVA: 0x8c620d8
        protected override void OnPinPong()
        {
            float tmp = _from;
            _from = _to;
            _to = tmp;
        }

        // PORTED_RVA: 0x8c620e8
        protected override void Apply(VisualElement target, float curveValue)
        {
            CurrentValue = _from + (_to - _from) * curveValue;
            OnCurrentValue(target, CurrentValue);
        }

        protected abstract void OnCurrentValue(VisualElement target, float currentValue);
    }
}

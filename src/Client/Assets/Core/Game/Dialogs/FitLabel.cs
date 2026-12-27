// PORTED_CLASS: Assets.Core.Game.Dialogs.FitLabel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    [UxmlElement]
    public class FitLabel : Label
    {
        [Serializable]
        public new class UxmlSerializedData : Label.UxmlSerializedData
        {
            [SerializeField]
            private float MinFontSize;
            [SerializeField]
            private float MaxFontSize;
            [SerializeField]
            [HideInInspector]
            [UxmlIgnore]
            private UxmlAttributeFlags MinFontSize_UxmlAttributeFlags;
            [SerializeField]
            [HideInInspector]
            [UxmlIgnore]
            private UxmlAttributeFlags MaxFontSize_UxmlAttributeFlags;

            // PORTED_RVA: 0x4d3f3e4
            [Conditional("UNITY_EDITOR")]
            [RegisterUxmlCache]
            public static void Register()
            {
                UxmlDescriptionCache.RegisterType(typeof(UxmlSerializedData), new[]
                {
                    new UxmlAttributeNames("MinFontSize", "min-font-size", null),
                    new UxmlAttributeNames("MaxFontSize", "max-font-size", null)
                });
            }

            // PORTED_RVA: 0x4d3f658
            public override object CreateInstance()
            {
                return new FitLabel();
            }

            // PORTED_RVA: 0x4d3f6a8
            public override void Deserialize(object obj)
            {
                base.Deserialize(obj);
                FitLabel target = (FitLabel)obj;
                if (ShouldWriteAttributeValue(MinFontSize_UxmlAttributeFlags))
                {
                    target.MinFontSize = MinFontSize;
                }

                if (ShouldWriteAttributeValue(MaxFontSize_UxmlAttributeFlags))
                {
                    target.MaxFontSize = MaxFontSize;
                }
            }

            // PORTED_RVA: 0x4d3f83c
            public UxmlSerializedData()
            {
            }
        }

        private const float DefaultMinFontSize = 18f;
        private const float DefaultMaxFontSize = 72f;
        private readonly LabelFontFit _fontFit;

        // PORTED_RVA: 0x4d3ef24
        // PORTED_RVA: 0x4d3ef3c
        [UxmlAttribute]
        public float MinFontSize
        {
            get => _fontFit.MinFontSize;
            set => _fontFit.SetRange(value, _fontFit.MaxFontSize);
        }

        // PORTED_RVA: 0x4d3ef5c
        // PORTED_RVA: 0x4d3ef74
        [UxmlAttribute]
        public float MaxFontSize
        {
            get => _fontFit.MaxFontSize;
            set => _fontFit.SetRange(_fontFit.MinFontSize, value);
        }

        // PORTED_RVA: 0x4d3ef8c
        // PORTED_RVA: 0x4d3ef94
        public override string text
        {
            get => base.text;
            set
            {
                base.text = value;
                _fontFit?.Apply();
            }
        }

        // PORTED_RVA: 0x4d3f220
        public FitLabel()
        {
            _fontFit = new LabelFontFit(this, DefaultMinFontSize, DefaultMaxFontSize);
        }
    }
}

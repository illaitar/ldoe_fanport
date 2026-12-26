// PORTED_CLASS: Assets.Core.Game.Dialogs.LocalizedLabel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    [UxmlElement]
    public class LocalizedLabel : Label, ILocalizedElement
    {
        [Serializable]
        public new class UxmlSerializedData : Label.UxmlSerializedData
        {
            [SerializeField]
            private bool IsUppercase;
            [LocalizationTerm]
            [SerializeField]
            private string Term;
            [SerializeField]
            private bool IsFontFit;
            [SerializeField]
            private float MinFontSize;
            [SerializeField]
            private float MaxFontSize;
            [SerializeField]
            [HideInInspector]
            [UxmlIgnore]
            private UxmlAttributeFlags IsUppercase_UxmlAttributeFlags;
            [SerializeField]
            [HideInInspector]
            [UxmlIgnore]
            private UxmlAttributeFlags Term_UxmlAttributeFlags;
            [SerializeField]
            [HideInInspector]
            [UxmlIgnore]
            private UxmlAttributeFlags IsFontFit_UxmlAttributeFlags;
            [SerializeField]
            [HideInInspector]
            [UxmlIgnore]
            private UxmlAttributeFlags MinFontSize_UxmlAttributeFlags;
            [SerializeField]
            [HideInInspector]
            [UxmlIgnore]
            private UxmlAttributeFlags MaxFontSize_UxmlAttributeFlags;

            // PORTED_RVA: 0x4d44820
            [Conditional("UNITY_EDITOR")]
            [RegisterUxmlCache]
            public static void Register()
            {
                UxmlDescriptionCache.RegisterType(typeof(UxmlSerializedData), new[]
                {
                    new UxmlAttributeNames("IsUppercase", "is-uppercase", null),
                    new UxmlAttributeNames("Term", "term", null),
                    new UxmlAttributeNames("IsFontFit", "is-font-fit", null),
                    new UxmlAttributeNames("MinFontSize", "min-font-size", null),
                    new UxmlAttributeNames("MaxFontSize", "max-font-size", null)
                });
            }

            // PORTED_RVA: 0x4d44cd4
            public override object CreateInstance()
            {
                return new LocalizedLabel();
            }

            // PORTED_RVA: 0x4d44d24
            public override void Deserialize(object obj)
            {
                base.Deserialize(obj);
                LocalizedLabel target = (LocalizedLabel)obj;
                if (ShouldWriteAttributeValue(IsUppercase_UxmlAttributeFlags))
                {
                    target.IsUppercase = IsUppercase;
                }

                if (ShouldWriteAttributeValue(Term_UxmlAttributeFlags))
                {
                    target.Term = Term;
                }

                if (ShouldWriteAttributeValue(IsFontFit_UxmlAttributeFlags))
                {
                    target.IsFontFit = IsFontFit;
                }

                if (ShouldWriteAttributeValue(MinFontSize_UxmlAttributeFlags))
                {
                    target.MinFontSize = MinFontSize;
                }

                if (ShouldWriteAttributeValue(MaxFontSize_UxmlAttributeFlags))
                {
                    target.MaxFontSize = MaxFontSize;
                }
            }

            // PORTED_RVA: 0x4d44ff0
            public UxmlSerializedData()
            {
            }
        }

        private const float DefaultMinFontSize = 18f;
        private const float DefaultMaxFontSize = 72f;
        private readonly LocalizedTextBinding _localization;
        private LabelFontFit _fontFit;
        private float _minFontSize;
        private float _maxFontSize;

        // PORTED_RVA: 0x4d44668
        // PORTED_RVA: 0x4d44670
        [UxmlAttribute]
        public bool IsUppercase { get; set; }

        // PORTED_RVA: 0x4d44670
        // PORTED_RVA: 0x4d44688
        [LocalizationTerm]
        [UxmlAttribute]
        public string Term
        {
            get => _localization.Term;
            set => _localization.Term = value;
        }

        // PORTED_RVA: 0x4d446b0
        // PORTED_RVA: 0x4d446c0
        [UxmlAttribute]
        public bool IsFontFit
        {
            get => _fontFit != null;
            set
            {
                if (value)
                {
                    if (_fontFit == null)
                    {
                        _fontFit = new LabelFontFit(this, _minFontSize, _maxFontSize);
                    }

                    return;
                }

                if (_fontFit != null)
                {
                    _fontFit.Dispose();
                    _fontFit = null;
                }
            }
        }

        // PORTED_RVA: 0x4d447a0
        // PORTED_RVA: 0x4d447a8
        [UxmlAttribute]
        public float MinFontSize
        {
            get => _minFontSize;
            set
            {
                _minFontSize = value;
                _fontFit?.SetRange(_minFontSize, _maxFontSize);
            }
        }

        // PORTED_RVA: 0x4d447c8
        // PORTED_RVA: 0x4d447d0
        [UxmlAttribute]
        public float MaxFontSize
        {
            get => _maxFontSize;
            set
            {
                _maxFontSize = value;
                _fontFit?.SetRange(_minFontSize, _maxFontSize);
            }
        }

        // PORTED_RVA: 0x4d447f0
        // PORTED_RVA: 0x4d447f8
        public override string text
        {
            get => base.text;
            set
            {
                base.text = value;
                _fontFit?.Apply();
            }
        }

        // PORTED_RVA: 0x4d44c5c
        public LocalizedLabel()
        {
            _minFontSize = DefaultMinFontSize;
            _maxFontSize = DefaultMaxFontSize;
            _localization = new LocalizedTextBinding(this);
        }
    }
}

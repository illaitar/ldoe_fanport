// PORTED_CLASS: Assets.Core.Game.Dialogs.LocalizedButton
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    [UxmlElement]
    public class LocalizedButton : Button, ILocalizedElement
    {
        [Serializable]
        public new class UxmlSerializedData : Button.UxmlSerializedData
        {
            [SerializeField]
            private bool IsUppercase;
            [LocalizationTerm]
            [SerializeField]
            private string Term;
            [SerializeField]
            [HideInInspector]
            [UxmlIgnore]
            private UxmlAttributeFlags IsUppercase_UxmlAttributeFlags;
            [SerializeField]
            [HideInInspector]
            [UxmlIgnore]
            private UxmlAttributeFlags Term_UxmlAttributeFlags;

            // PORTED_RVA: 0x4d4417c
            [Conditional("UNITY_EDITOR")]
            [RegisterUxmlCache]
            public static void Register()
            {
                UxmlDescriptionCache.RegisterType(typeof(UxmlSerializedData), new[]
                {
                    new UxmlAttributeNames("IsUppercase", "is-uppercase", null),
                    new UxmlAttributeNames("Term", "term", null)
                });
            }

            // PORTED_RVA: 0x4d443f0
            public override object CreateInstance()
            {
                return new LocalizedButton();
            }

            // PORTED_RVA: 0x4d44440
            public override void Deserialize(object obj)
            {
                base.Deserialize(obj);
                LocalizedButton target = (LocalizedButton)obj;
                if (ShouldWriteAttributeValue(IsUppercase_UxmlAttributeFlags))
                {
                    target.IsUppercase = IsUppercase;
                }

                if (ShouldWriteAttributeValue(Term_UxmlAttributeFlags))
                {
                    target.Term = Term;
                }
            }

            // PORTED_RVA: 0x4d44660
            public UxmlSerializedData()
            {
            }
        }

        private readonly LocalizedTextBinding _localization;

        // PORTED_RVA: 0x4d44110
        // PORTED_RVA: 0x4d44118
        [UxmlAttribute]
        public bool IsUppercase { get; set; }

        // PORTED_RVA: 0x4d44120
        // PORTED_RVA: 0x4d44138
        [LocalizationTerm]
        [UxmlAttribute]
        public string Term
        {
            get => _localization.Term;
            set => _localization.Term = value;
        }

        // PORTED_RVA: 0x4d43f3c
        public LocalizedButton()
        {
            _localization = new LocalizedTextBinding(this);
        }
    }
}

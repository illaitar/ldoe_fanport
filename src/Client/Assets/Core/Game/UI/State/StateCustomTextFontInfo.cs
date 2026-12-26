// PORTED_CLASS: Assets.Core.Game.UI.State.StateCustomTextFontInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.UI.State
{
    [Serializable]
    public class StateCustomTextFontInfo : StateBehaviourInfoBase<CustomText>
    {
        [SerializeField]
        private float FontSize;

        [SerializeField]
        private Color Color;

        [SerializeField]
        private TextAlignmentOptions Alignment;

        [SerializeField]
        private bool Bold;

        [SerializeField]
        private bool Italic;

        [SerializeField]
        private bool LowerCase;

        [SerializeField]
        private bool UpperCase;

        [SerializeField]
        private bool Strikethrough;

        // PORTED_RVA: 0x47ff7c8
        public override void Apply(CustomText target)
        {
            base.Apply(target);
            target.fontSize = FontSize;
            target.color = Color;
            target.alignment = Alignment;

            FontStyles styles = FontStyles.Normal;
            if (Bold)
            {
                styles |= FontStyles.Bold;
            }
            if (Italic)
            {
                styles |= FontStyles.Italic;
            }
            if (LowerCase)
            {
                styles |= FontStyles.LowerCase;
            }
            if (UpperCase)
            {
                styles |= FontStyles.UpperCase;
            }
            if (Strikethrough)
            {
                styles |= FontStyles.Strikethrough;
            }

            target.fontStyle = styles;
        }

        // PORTED_RVA: 0x47ff8a0
        public override void Take(CustomText target)
        {
            base.Take(target);
            FontSize = target.fontSize;
            Color = target.color;
            Alignment = target.alignment;
        }

        // PORTED_RVA: 0x47ff91c
        public StateCustomTextFontInfo()
        {
        }
    }
}

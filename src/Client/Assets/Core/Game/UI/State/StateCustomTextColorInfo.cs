// PORTED_CLASS: Assets.Core.Game.UI.State.StateCustomTextColorInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.UI.State
{
    [Serializable]
    public class StateCustomTextColorInfo : StateBehaviourInfoBase<CustomText>
    {
        [SerializeField]
        private Color _color;

        // PORTED_RVA: 0x47ff640
        // PORTED_RVA: 0x47ff64c
        public Color Color
        {
            get => _color;
            set => _color = value;
        }

        // PORTED_RVA: 0x47ff658
        public override void Apply(CustomText target)
        {
            base.Apply(target);
            target.color = _color;
        }

        // PORTED_RVA: 0x47ff6cc
        public override void Take(CustomText target)
        {
            base.Take(target);
            _color = target.color;
        }

        // PORTED_RVA: 0x47ff738
        public StateCustomTextColorInfo()
        {
        }
    }
}

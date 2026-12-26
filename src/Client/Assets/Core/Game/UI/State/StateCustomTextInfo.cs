// PORTED_CLASS: Assets.Core.Game.UI.State.StateCustomTextInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.UI.State
{
    [Serializable]
    public class StateCustomTextInfo : StateBehaviourInfoBase<CustomText>
    {
        [SerializeField]
        private Material _material;

        [SerializeField]
        private Color _color;

        [SerializeField]
        private bool _raycastTarget;

        // PORTED_RVA: 0x47ff964
        // PORTED_RVA: 0x47ff96c
        public Material Material
        {
            get => _material;
            set => _material = value;
        }

        // PORTED_RVA: 0x47ff974
        // PORTED_RVA: 0x47ff980
        public Color Color
        {
            get => _color;
            set => _color = value;
        }

        // PORTED_RVA: 0x47ff98c
        // PORTED_RVA: 0x47ff994
        public bool RaycastTarget
        {
            get => _raycastTarget;
            set => _raycastTarget = value;
        }

        // PORTED_RVA: 0x47ff99c
        public override void Apply(CustomText target)
        {
            base.Apply(target);
            target.material = _material;
            target.color = _color;
            target.raycastTarget = _raycastTarget;
        }

        // PORTED_RVA: 0x47ffa40
        public override void Take(CustomText target)
        {
            base.Take(target);
            _material = target.material;
            _color = target.color;
            _raycastTarget = target.raycastTarget;
        }

        // PORTED_RVA: 0x47ffaec
        public StateCustomTextInfo()
        {
        }
    }
}

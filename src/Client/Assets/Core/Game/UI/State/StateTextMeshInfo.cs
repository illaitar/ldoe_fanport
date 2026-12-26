// PORTED_CLASS: Assets.Core.Game.UI.State.StateTextMeshInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.UI.State
{
    [Serializable]
    public class StateTextMeshInfo : StateBehaviourInfoBase<CustomText>
    {
        [SerializeField]
        private Material _material;

        [SerializeField]
        private Color _color;

        [SerializeField]
        private bool _raycastTarget;

        [SerializeField]
        private bool _useGradient;

        [SerializeField]
        private VertexGradient _gradient;

        // PORTED_RVA: 0x4805a8c
        // PORTED_RVA: 0x4805a94
        public Material Material
        {
            get => _material;
            set => _material = value;
        }

        // PORTED_RVA: 0x4805a9c
        // PORTED_RVA: 0x4805aa8
        public Color Color
        {
            get => _color;
            set => _color = value;
        }

        // PORTED_RVA: 0x4805ab4
        // PORTED_RVA: 0x4805abc
        public bool RaycastTarget
        {
            get => _raycastTarget;
            set => _raycastTarget = value;
        }

        // PORTED_RVA: 0x4805ac4
        // PORTED_RVA: 0x4805acc
        public bool UseGradient
        {
            get => _useGradient;
            set => _useGradient = value;
        }

        // PORTED_RVA: 0x4805ad4
        public VertexGradient Gradient => _gradient;

        // PORTED_RVA: 0x4805af0
        public override void Apply(CustomText target)
        {
            base.Apply(target);
            target.material = _material;
            target.color = _color;
            target.raycastTarget = _raycastTarget;
            target.enableVertexGradient = _useGradient;
            target.colorGradient = _gradient;
        }

        // PORTED_RVA: 0x4805bd8
        public override void Take(CustomText target)
        {
            base.Take(target);
            _material = target.material;
            _color = target.color;
            _raycastTarget = target.raycastTarget;
            _useGradient = target.enableVertexGradient;
            _gradient = target.colorGradient;
        }

        // PORTED_RVA: 0x4805cac
        public StateTextMeshInfo()
        {
        }
    }
}

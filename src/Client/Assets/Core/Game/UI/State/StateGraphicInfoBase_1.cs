// PORTED_CLASS: Assets.Core.Game.UI.State.StateGraphicInfoBase`1
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.UI.State
{
    public abstract class StateGraphicInfoBase<TGraphic> : StateBehaviourInfoBase<TGraphic> where TGraphic : Graphic
    {
        [SerializeField]
        private Material _material;

        [SerializeField]
        private Color _color;

        [SerializeField]
        private bool _raycastTarget;

        // PORTED_RVA: 0x7b6f014
        // PORTED_RVA: 0x7b6f01c
        public Material Material
        {
            get => _material;
            set => _material = value;
        }

        // PORTED_RVA: 0x7b6f024
        // PORTED_RVA: 0x7b6f030
        public Color Color
        {
            get => _color;
            set => _color = value;
        }

        // PORTED_RVA: 0x7b6f03c
        // PORTED_RVA: 0x7b6f044
        public bool RaycastTarget
        {
            get => _raycastTarget;
            set => _raycastTarget = value;
        }

        // PORTED_RVA: 0x7b6f04c
        public override void Apply(TGraphic target)
        {
            base.Apply(target);
            target.material = _material;
            target.TrySetPreparedColor(_color);
            target.raycastTarget = _raycastTarget;
        }

        // PORTED_RVA: 0x7b6f0b8
        public override void Take(TGraphic target)
        {
            base.Take(target);
            _material = target.material;
            _color = target.color;
            _raycastTarget = target.raycastTarget;
        }

        // PORTED_RVA: 0x7b6f150
        protected StateGraphicInfoBase()
        {
        }
    }
}

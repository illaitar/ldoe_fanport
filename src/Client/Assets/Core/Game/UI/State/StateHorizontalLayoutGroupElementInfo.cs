// PORTED_CLASS: Assets.Core.Game.UI.State.StateHorizontalLayoutGroupElementInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.UI.State
{
    [Serializable]
    public class StateHorizontalLayoutGroupElementInfo : StateBehaviourInfoBase<HorizontalLayoutGroup>
    {
        [SerializeField]
        private RectOffset _padding;

        [SerializeField]
        private TextAnchor _anchor;

        [SerializeField]
        private float _spacing;

        // PORTED_RVA: 0x4800ff4
        public override void Apply(HorizontalLayoutGroup target)
        {
            base.Apply(target);
            target.padding = _padding;
            target.childAlignment = _anchor;
            target.spacing = _spacing;
        }

        // PORTED_RVA: 0x4801084
        public override void Take(HorizontalLayoutGroup target)
        {
            base.Take(target);
            _padding = target.padding;
            _anchor = target.childAlignment;
            _spacing = target.spacing;
        }

        // PORTED_RVA: 0x4801108
        public StateHorizontalLayoutGroupElementInfo()
        {
        }
    }
}

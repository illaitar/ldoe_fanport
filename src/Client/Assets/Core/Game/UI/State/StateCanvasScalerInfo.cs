// PORTED_CLASS: Assets.Core.Game.UI.State.StateCanvasScalerInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.UI.State
{
    [Serializable]
    public class StateCanvasScalerInfo : StateInfo<CanvasScaler>
    {
        [SerializeField]
        private float _matchValue;

        // PORTED_RVA: 0x47ff488
        public override void Apply(CanvasScaler target)
        {
            target.matchWidthOrHeight = _matchValue;
        }

        // PORTED_RVA: 0x47ff4a0
        public override void Take(CanvasScaler target)
        {
            _matchValue = target.matchWidthOrHeight;
        }

        // PORTED_RVA: 0x47ff4b8
        public StateCanvasScalerInfo()
        {
            _matchValue = 0.5f;
        }
    }
}

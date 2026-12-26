// PORTED_CLASS: Assets.Core.Game.UI.State.CanvasGroupStateInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;

namespace Assets.Core.Game.UI.State
{
    [Serializable]
    public class CanvasGroupStateInfo : StateInfo<CanvasGroup>
    {
        [SerializeField]
        private float _alpha;

        // PORTED_RVA: 0x47fe96c
        public float Alpha => _alpha;

        // PORTED_RVA: 0x47fe974
        public override void Apply(CanvasGroup target)
        {
            target.alpha = _alpha;
        }

        // PORTED_RVA: 0x47fe990
        public override void Take(CanvasGroup target)
        {
            _alpha = target.alpha;
        }

        // PORTED_RVA: 0x47fe9b8
        public CanvasGroupStateInfo()
        {
        }
    }
}

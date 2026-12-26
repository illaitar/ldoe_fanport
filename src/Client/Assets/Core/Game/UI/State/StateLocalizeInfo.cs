// PORTED_CLASS: Assets.Core.Game.UI.State.StateLocalizeInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.UI.State
{
    [Serializable]
    [RequireComponent(typeof(Localize))]
    public class StateLocalizeInfo : StateBehaviourInfoBase<Localize>
    {
        [SerializeField]
        private string _term;

        // PORTED_RVA: 0x48024dc
        public override void Apply(Localize target)
        {
            base.Apply(target);
            if (!string.IsNullOrEmpty(_term))
            {
                target.SetTerm(_term);
            }
        }

        // PORTED_RVA: 0x480254c
        public override void Take(Localize target)
        {
            base.Take(target);
            _term = target.Term;
        }

        // PORTED_RVA: 0x48025bc
        public StateLocalizeInfo()
        {
        }
    }
}

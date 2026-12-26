// PORTED_CLASS: Assets.Core.Game.UI.State.StateNameInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;

namespace Assets.Core.Game.UI.State
{
    [Serializable]
    public class StateNameInfo : StateInfo<StateElementBase>
    {
        [SerializeField]
        private string _stateName;

        // PORTED_RVA: 0x48052e8
        // PORTED_RVA: 0x48052f0
        public string StateName
        {
            get => _stateName;
            set => _stateName = value;
        }

        // PORTED_RVA: 0x48052f8
        public override void Apply(StateElementBase target)
        {
            target.SetState(_stateName);
        }

        // PORTED_RVA: 0x480531c
        public override void Take(StateElementBase target)
        {
            _stateName = target.StateName;
        }

        // PORTED_RVA: 0x4805354
        public StateNameInfo()
        {
        }
    }
}

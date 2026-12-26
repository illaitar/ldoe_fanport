// PORTED_CLASS: Assets.Core.Game.UI.State.StateIndexInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;

namespace Assets.Core.Game.UI.State
{
    [Serializable]
    public class StateIndexInfo : StateInfo<StateElementBase>
    {
        [SerializeField]
        private int _state;

        // PORTED_RVA: 0x4801364
        // PORTED_RVA: 0x480136c
        public int State
        {
            get => _state;
            set => _state = value;
        }

        // PORTED_RVA: 0x4801374
        public override void Apply(StateElementBase target)
        {
            target.State = _state;
        }

        // PORTED_RVA: 0x4801398
        public override void Take(StateElementBase target)
        {
            _state = target.State;
        }

        // PORTED_RVA: 0x48013c8
        public StateIndexInfo()
        {
        }
    }
}

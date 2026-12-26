// PORTED_CLASS: Assets.Core.Game.UI.State.StateAnimatorInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;

namespace Assets.Core.Game.UI.State
{
    [Serializable]
    public class StateAnimatorInfo : StateInfo<Animator>
    {
        [SerializeField]
        private RuntimeAnimatorController _controller;

        // PORTED_RVA: 0x47fedfc
        public override void Apply(Animator target)
        {
            target.runtimeAnimatorController = _controller;
        }

        // PORTED_RVA: 0x47fee1c
        public override void Take(Animator target)
        {
            _controller = target.runtimeAnimatorController;
        }

        // PORTED_RVA: 0x47fee4c
        public StateAnimatorInfo()
        {
        }
    }
}

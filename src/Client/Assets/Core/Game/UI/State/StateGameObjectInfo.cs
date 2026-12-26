// PORTED_CLASS: Assets.Core.Game.UI.State.StateGameObjectInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;

namespace Assets.Core.Game.UI.State
{
    [Serializable]
    public class StateGameObjectInfo : StateInfo<GameObject>
    {
        [SerializeField]
        private bool _active;

        // PORTED_RVA: 0x47ffed8
        // PORTED_RVA: 0x47ffee0
        public bool Active
        {
            get => _active;
            set => _active = value;
        }

        // PORTED_RVA: 0x47ffee8
        public override void Apply(GameObject target)
        {
            target.SetActive(_active);
        }

        // PORTED_RVA: 0x47fff08
        public override void Take(GameObject target)
        {
            _active = target.activeSelf;
        }

        // PORTED_RVA: 0x47fff34
        public StateGameObjectInfo()
        {
        }
    }
}

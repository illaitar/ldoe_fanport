// PORTED_CLASS: Assets.Core.Game.UI.State.StateInteractableInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.UI.State
{
    [Serializable]
    public class StateInteractableInfo : StateInfo<Selectable>
    {
        [SerializeField]
        private bool _interactable;

        // PORTED_RVA: 0x4801458
        public override void Apply(Selectable target)
        {
            target.interactable = _interactable;
        }

        // PORTED_RVA: 0x4801478
        public override void Take(Selectable target)
        {
            _interactable = target.interactable;
        }

        // PORTED_RVA: 0x4801490
        public StateInteractableInfo()
        {
        }
    }
}

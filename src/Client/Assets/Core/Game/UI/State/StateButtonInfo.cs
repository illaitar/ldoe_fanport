// PORTED_CLASS: Assets.Core.Game.UI.State.StateButtonInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.UI.State
{
    [Serializable]
    public class StateButtonInfo : StateBehaviourInfoBase<Button>
    {
        [SerializeField]
        private bool _interactable;

        // PORTED_RVA: 0x47fefb4
        // PORTED_RVA: 0x47fefbc
        public bool Interactable
        {
            get => _interactable;
            set => _interactable = value;
        }

        // PORTED_RVA: 0x47fefc4
        public override void Apply(Button target)
        {
            base.Apply(target);
            target.interactable = _interactable;
        }

        // PORTED_RVA: 0x47fefe4
        public override void Take(Button target)
        {
            base.Take(target);
            _interactable = target.interactable;
        }

        // PORTED_RVA: 0x47feffc
        public StateButtonInfo()
        {
        }
    }
}

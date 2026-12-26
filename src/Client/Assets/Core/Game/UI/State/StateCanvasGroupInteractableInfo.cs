// PORTED_CLASS: Assets.Core.Game.UI.State.StateCanvasGroupInteractableInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;

namespace Assets.Core.Game.UI.State
{
    [Serializable]
    public class StateCanvasGroupInteractableInfo : StateInfo<CanvasGroup>
    {
        [SerializeField]
        private bool _interactable;

        [SerializeField]
        private bool _blocksRaycasts;

        [SerializeField]
        private bool _ignoreParentGroups;

        // PORTED_RVA: 0x47ff348
        public override void Apply(CanvasGroup target)
        {
            target.interactable = _interactable;
            target.blocksRaycasts = _blocksRaycasts;
            target.ignoreParentGroups = _ignoreParentGroups;
        }

        // PORTED_RVA: 0x47ff398
        public override void Take(CanvasGroup target)
        {
            _interactable = target.interactable;
            _blocksRaycasts = target.blocksRaycasts;
            _ignoreParentGroups = target.ignoreParentGroups;
        }

        // PORTED_RVA: 0x47ff3f8
        public StateCanvasGroupInteractableInfo()
        {
        }
    }
}

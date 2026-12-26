// PORTED_CLASS: Assets.Core.Game.UI.State.StateCanvasGroupInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;

namespace Assets.Core.Game.UI.State
{
    [Serializable]
    public class StateCanvasGroupInfo : StateInfo<CanvasGroup>
    {
        [SerializeField]
        private float _alpha;

        [SerializeField]
        private bool _interactable;

        [SerializeField]
        private bool _blocksRaycasts;

        [SerializeField]
        private bool _ignoreParentGroups;

        // PORTED_RVA: 0x47ff1e8
        public override void Apply(CanvasGroup target)
        {
            target.alpha = _alpha;
            target.interactable = _interactable;
            target.blocksRaycasts = _blocksRaycasts;
            target.ignoreParentGroups = _ignoreParentGroups;
        }

        // PORTED_RVA: 0x47ff248
        public override void Take(CanvasGroup target)
        {
            _alpha = target.alpha;
            _interactable = target.interactable;
            _blocksRaycasts = target.blocksRaycasts;
            _ignoreParentGroups = target.ignoreParentGroups;
        }

        // PORTED_RVA: 0x47ff2b8
        public StateCanvasGroupInfo()
        {
        }
    }
}

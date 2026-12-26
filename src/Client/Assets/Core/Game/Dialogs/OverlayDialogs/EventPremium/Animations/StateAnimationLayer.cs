// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.EventPremium.Animations.StateAnimationLayer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Game.UI.State;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.EventPremium.Animations
{
    [Serializable]
    public struct StateAnimationLayer
    {
        [SerializeField]
        private StateElementBase _stateElement;

        [SerializeField]
        private List<SimpleAnimationLayer> _simpleLayers;

        public float Length
        {
            // PORTED_RVA: 0x4f92bcc
            get => _simpleLayers[_stateElement.State].Length;
        }

        // PORTED_RVA: 0x4f92e98
        public void Play()
        {
            _simpleLayers[_stateElement.State].Play();
        }
    }
}

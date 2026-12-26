// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.EventPremium.Animations.AnimationMetadata
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.EventPremium.Animations
{
    [Serializable]
    public struct AnimationMetadata
    {
        [SerializeField]
        private bool _inverse;

        [SerializeField]
        private float _delay;

        [SerializeField]
        private float _duration;

        public bool Inverse
        {
            // PORTED_RVA: 0x4f92f34
            get => _inverse;
        }

        public float Delay
        {
            // PORTED_RVA: 0x4f92f3c
            get => _delay;
        }

        public float Duration
        {
            // PORTED_RVA: 0x4f92f44
            get => _duration;
        }

        public float Length
        {
            // PORTED_RVA: 0x4f92a70
            get => _delay + _duration;
        }
    }
}

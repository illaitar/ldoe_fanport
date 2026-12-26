// PORTED_CLASS: Com.ForbiddenByte.OSA.Core.Data.Animations.AnimationCancelling
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;

namespace Com.ForbiddenByte.OSA.Core.Data.Animations
{
    [Serializable]
    public class AnimationCancelling
    {
        [SerializeField]
        [Tooltip("This decides whether or not to stop an existing SmoothScrollTo animation on certain events")]
        private SmoothScrollCancellingEvents _SmoothScroll = new SmoothScrollCancellingEvents();
        [SerializeField]
        [Tooltip("Custom animations you may have. This decides whether or not to call CancelUserAnimations() on certain events, which you can override to comply")]
        private UserAnimationsCancellingEvents _UserAnimations = new UserAnimationsCancellingEvents();

        public SmoothScrollCancellingEvents SmoothScroll
        {
            // PORTED_RVA: 0x9033674
            get => _SmoothScroll;
            // PORTED_RVA: 0x903367c
            set => _SmoothScroll = value;
        }

        public UserAnimationsCancellingEvents UserAnimations
        {
            // PORTED_RVA: 0x9033684
            get => _UserAnimations;
            // PORTED_RVA: 0x903368c
            set => _UserAnimations = value;
        }

        // PORTED_RVA: 0x9033694
        public AnimationCancelling()
        {
        }
    }
}

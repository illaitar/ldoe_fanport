// PORTED_CLASS: Com.ForbiddenByte.OSA.Core.Data.Animations.UserAnimationsCancellingEvents
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;

namespace Com.ForbiddenByte.OSA.Core.Data.Animations
{
    [Serializable]
    public class UserAnimationsCancellingEvents : AnimationCancellingEvents
    {
        [SerializeField]
        [Tooltip("Whether to cancel on OSA.SmoothScrollTo")]
        private bool _OnBeginSmoothScroll = true;

        public bool OnBeginSmoothScroll
        {
            // PORTED_RVA: 0x90337f8
            get => _OnBeginSmoothScroll;
            // PORTED_RVA: 0x9033800
            set => _OnBeginSmoothScroll = value;
        }

        // PORTED_RVA: 0x9033770
        public UserAnimationsCancellingEvents()
        {
        }
    }
}

// PORTED_CLASS: Com.ForbiddenByte.OSA.Core.Data.Animations.AnimationCancellingEvents
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;

namespace Com.ForbiddenByte.OSA.Core.Data.Animations
{
    [Serializable]
    public abstract class AnimationCancellingEvents
    {
        [SerializeField]
        [Tooltip("Whether to cancel on any count change event: Insert/Remove/Reset")]
        private bool _OnCountChanges = true;
        [SerializeField]
        [Tooltip("Whether to cancel on any event that changes sizes of the items or content")]
        private bool _OnSizeChanges = true;
        [SerializeField]
        [Tooltip("Whether to cancel on OSA.ScrollTo")]
        private bool _OnScrollTo = true;

        public bool OnCountChanges
        {
            // PORTED_RVA: 0x9033780
            get => _OnCountChanges;
            // PORTED_RVA: 0x9033788
            set => _OnCountChanges = value;
        }

        public bool OnSizeChanges
        {
            // PORTED_RVA: 0x9033790
            get => _OnSizeChanges;
            // PORTED_RVA: 0x9033798
            set => _OnSizeChanges = value;
        }

        public bool OnScrollTo
        {
            // PORTED_RVA: 0x90337a0
            get => _OnScrollTo;
            // PORTED_RVA: 0x90337a8
            set => _OnScrollTo = value;
        }

        // PORTED_RVA: 0x90337b0
        protected AnimationCancellingEvents()
        {
        }
    }
}

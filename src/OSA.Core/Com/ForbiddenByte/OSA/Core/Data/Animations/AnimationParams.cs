// PORTED_CLASS: Com.ForbiddenByte.OSA.Core.Data.Animations.AnimationParams
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;

namespace Com.ForbiddenByte.OSA.Core.Data.Animations
{
    [Serializable]
    public class AnimationParams
    {
        [SerializeField]
        private AnimationFunctionType _SmoothScrollType;
        [SerializeField]
        private AnimationCancelling _Cancel = new AnimationCancelling();
        [SerializeField]
        private bool _OnDoneWhenCancelled;

        public AnimationFunctionType SmoothScrollType
        {
            // PORTED_RVA: 0x90337c8
            get => _SmoothScrollType;
            // PORTED_RVA: 0x90337d0
            set => _SmoothScrollType = value;
        }

        public AnimationCancelling Cancel
        {
            // PORTED_RVA: 0x90337d8
            get => _Cancel;
            // PORTED_RVA: 0x90337e0
            set => _Cancel = value;
        }

        public bool CallDoneOnScrollCancel
        {
            // PORTED_RVA: 0x90337e8
            get => _OnDoneWhenCancelled;
            // PORTED_RVA: 0x90337f0
            set => _OnDoneWhenCancelled = value;
        }

        // PORTED_RVA: 0x902b930
        public AnimationParams()
        {
        }
    }
}

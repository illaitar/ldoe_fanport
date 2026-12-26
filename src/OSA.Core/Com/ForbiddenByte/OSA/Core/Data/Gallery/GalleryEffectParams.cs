// PORTED_CLASS: Com.ForbiddenByte.OSA.Core.Data.Gallery.GalleryEffectParams
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;

namespace Com.ForbiddenByte.OSA.Core.Data.Gallery
{
    [Serializable]
    public class GalleryEffectParams
    {
        [Range(0f, 1f)]
        [SerializeField]
        [Tooltip("The amount of the gallery effect itself, independent of the amounts of individual animation types. 0=disabled")]
        private float _OverallAmount;
        [SerializeField]
        private GalleryScale _Scale = new GalleryScale();
        [SerializeField]
        private GalleryRotation _Rotation = new GalleryRotation();

        public float OverallAmount
        {
            // PORTED_RVA: 0x9033424
            get => _OverallAmount;
            // PORTED_RVA: 0x903342c
            set => _OverallAmount = value;
        }

        public GalleryScale Scale
        {
            // PORTED_RVA: 0x9033434
            get => _Scale;
            // PORTED_RVA: 0x903343c
            set => _Scale = value;
        }

        public GalleryRotation Rotation
        {
            // PORTED_RVA: 0x9033444
            get => _Rotation;
            // PORTED_RVA: 0x903344c
            set => _Rotation = value;
        }

        // PORTED_RVA: 0x902c3ac
        public GalleryEffectParams()
        {
        }
    }
}

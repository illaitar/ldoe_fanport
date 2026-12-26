// PORTED_CLASS: Com.ForbiddenByte.OSA.Core.Data.Gallery.GalleryScale
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace Com.ForbiddenByte.OSA.Core.Data.Gallery
{
    [Serializable]
    public class GalleryScale : GalleryAnimation
    {
        [FormerlySerializedAs("_MinScale")]
        [Range(0f, 1f)]
        [SerializeField]
        [Tooltip("No item will have its scale smaller than this")]
        private float _MinValue;
        [FormerlySerializedAs("_ScaleSpace")]
        [SerializeField]
        [Tooltip("From which to which value to interpolate the scale, per component")]
        private Vector3Space _TransformSpace = new Vector3Space(Vector3.zero, Vector3.one);

        public float MinValue
        {
            // PORTED_RVA: 0x9033654
            get => _MinValue;
            // PORTED_RVA: 0x903365c
            set => _MinValue = value;
        }

        public override Vector3Space TransformSpace
        {
            // PORTED_RVA: 0x9033664
            get => _TransformSpace;
            // PORTED_RVA: 0x903366c
            set => _TransformSpace = value;
        }

        // PORTED_RVA: 0x9033454
        public GalleryScale()
        {
            Amount = 1f;
        }
    }
}

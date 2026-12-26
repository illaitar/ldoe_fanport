// PORTED_CLASS: Com.ForbiddenByte.OSA.Core.Data.Gallery.GalleryRotation
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace Com.ForbiddenByte.OSA.Core.Data.Gallery
{
    [Serializable]
    public class GalleryRotation : GalleryAnimation
    {
        [FormerlySerializedAs("_ScaleSpace")]
        [SerializeField]
        [Tooltip("From which to which value to interpolate the rotation, per component")]
        private Vector3Space _TransformSpace = new Vector3Space(Vector3.zero, Vector3.zero);

        public override Vector3Space TransformSpace
        {
            // PORTED_RVA: 0x9033644
            get => _TransformSpace;
            // PORTED_RVA: 0x903364c
            set => _TransformSpace = value;
        }

        // PORTED_RVA: 0x9033570
        public GalleryRotation()
        {
        }
    }
}

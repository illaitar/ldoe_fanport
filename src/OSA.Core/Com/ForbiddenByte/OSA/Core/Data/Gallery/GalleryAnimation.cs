// PORTED_CLASS: Com.ForbiddenByte.OSA.Core.Data.Gallery.GalleryAnimation
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;

namespace Com.ForbiddenByte.OSA.Core.Data.Gallery
{
    [Serializable]
    public abstract class GalleryAnimation
    {
        [Serializable]
        public class Vector3Space
        {
            [SerializeField]
            [Tooltip("Value for the furthest items from pivot, per component. In other words, the 'lowest' value")]
            private Vector3 _From = Vector3.zero;
            [SerializeField]
            [Tooltip("Value for the closest items to pivot, per component. In other words, the 'biggest' value")]
            private Vector3 _To = Vector3.zero;

            public Vector3 From
            {
                // PORTED_RVA: 0x9033284
                get => _From;
                // PORTED_RVA: 0x9033290
                set => _From = value;
            }

            public Vector3 To
            {
                // PORTED_RVA: 0x903329c
                get => _To;
                // PORTED_RVA: 0x90332a8
                set => _To = value;
            }

            // PORTED_RVA: 0x90332b4
            public Vector3Space()
            {
            }

            // PORTED_RVA: 0x9033328
            public Vector3Space(Vector3 from, Vector3 to)
            {
                _From = from;
                _To = to;
            }

            // PORTED_RVA: 0x90333dc
            public Vector3 Transform(float amount01)
            {
                return Vector3.Lerp(_From, _To, amount01);
            }
        }

        public const float MAX_EFFECT_EXPONENT = 50f;

        [Range(0f, 1f)]
        [SerializeField]
        [Tooltip("Applies 'biggest' value for the item in the middle and gradually 'lowers' the value of the side items. \n0=no effect, 1=the most sideways items will have the 'lowest' value. \nViewportPivot can be used to set the weight in other place than the middle.")]
        private float _Amount;
        [Range(-1f, 2f)]
        [SerializeField]
        [Tooltip("0=start; 1=end; -1=point situated at <viewportSize> units before start; 2=point situated at <viewportSize> units after end")]
        private float _ViewportPivot = 0.5f;
        [Range(1f, 50f)]
        [SerializeField]
        [Tooltip("1=linear. The bigger the exponent, the faster the value is lowered for the items that are far from pivot (see ViewportPivot)")]
        private float _Exponent = 1f;

        public float Amount
        {
            // PORTED_RVA: 0x9033240
            get => _Amount;
            // PORTED_RVA: 0x9033248
            set => _Amount = value;
        }

        public float ViewportPivot
        {
            // PORTED_RVA: 0x9033250
            get => _ViewportPivot;
            // PORTED_RVA: 0x9033258
            set => _ViewportPivot = value;
        }

        public float Exponent
        {
            // PORTED_RVA: 0x9033260
            get => _Exponent;
            // PORTED_RVA: 0x9033268
            set => _Exponent = value;
        }

        public abstract Vector3Space TransformSpace { get; set; }

        // PORTED_RVA: 0x9033270
        protected GalleryAnimation()
        {
        }
    }
}

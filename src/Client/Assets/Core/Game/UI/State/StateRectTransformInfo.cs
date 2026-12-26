// PORTED_CLASS: Assets.Core.Game.UI.State.StateRectTransformInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;

namespace Assets.Core.Game.UI.State
{
    [Serializable]
    public class StateRectTransformInfo : StateInfo<RectTransform>
    {
        [SerializeField]
        private Vector3 _localPosition;

        [SerializeField]
        private Vector2 _anchorMin;

        [SerializeField]
        private Vector2 _anchorMax;

        [SerializeField]
        private Vector2 _anchoredPosition;

        [SerializeField]
        private Vector2 _sizeDelta;

        [SerializeField]
        private Vector2 _pivot;

        [SerializeField]
        private Quaternion _localRotation;

        [SerializeField]
        private Vector3 _localVector3Rotation;

        [SerializeField]
        private Vector3 _localScale;

        [SerializeField]
        private bool _useVectorRotation;

        // PORTED_RVA: 0x48053e4
        // PORTED_RVA: 0x48053f0
        public Vector3 LocalPosition
        {
            get => _localPosition;
            set => _localPosition = value;
        }

        // PORTED_RVA: 0x48053fc
        // PORTED_RVA: 0x4805404
        public Vector2 AnchorMin
        {
            get => _anchorMin;
            set => _anchorMin = value;
        }

        // PORTED_RVA: 0x480540c
        // PORTED_RVA: 0x4805414
        public Vector2 AnchorMax
        {
            get => _anchorMax;
            set => _anchorMax = value;
        }

        // PORTED_RVA: 0x480541c
        // PORTED_RVA: 0x4805424
        public Vector2 AnchoredPosition
        {
            get => _anchoredPosition;
            set => _anchoredPosition = value;
        }

        // PORTED_RVA: 0x480542c
        // PORTED_RVA: 0x4805434
        public Vector2 SizeDelta
        {
            get => _sizeDelta;
            set => _sizeDelta = value;
        }

        // PORTED_RVA: 0x480543c
        // PORTED_RVA: 0x4805444
        public Vector2 Pivot
        {
            get => _pivot;
            set => _pivot = value;
        }

        // PORTED_RVA: 0x480544c
        // PORTED_RVA: 0x4805458
        public Quaternion LocalRotation
        {
            get => _localRotation;
            set => _localRotation = value;
        }

        // PORTED_RVA: 0x4805464
        // PORTED_RVA: 0x4805470
        public Vector3 LocalScale
        {
            get => _localScale;
            set => _localScale = value;
        }

        // PORTED_RVA: 0x480547c
        public override void Apply(RectTransform target)
        {
            target.localPosition = _localPosition;
            target.anchorMin = _anchorMin;
            target.anchorMax = _anchorMax;
            target.anchoredPosition = _anchoredPosition;
            target.sizeDelta = _sizeDelta;
            target.pivot = _pivot;
            target.localRotation = _useVectorRotation ? Quaternion.Euler(_localVector3Rotation) : _localRotation;
            target.localScale = _localScale;
        }

        // PORTED_RVA: 0x4805578
        public override void Take(RectTransform target)
        {
            _localPosition = target.localPosition;
            _anchorMin = target.anchorMin;
            _anchorMax = target.anchorMax;
            _anchoredPosition = target.anchoredPosition;
            _sizeDelta = target.sizeDelta;
            _pivot = target.pivot;
            _localRotation = target.localRotation;
            _localVector3Rotation = _localRotation.eulerAngles;
            _localScale = target.localScale;
        }

        // PORTED_RVA: 0x4805658
        public StateRectTransformInfo()
        {
        }
    }
}

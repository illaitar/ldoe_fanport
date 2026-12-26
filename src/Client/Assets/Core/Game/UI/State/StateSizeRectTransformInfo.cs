// PORTED_CLASS: Assets.Core.Game.UI.State.StateSizeRectTransformInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;

namespace Assets.Core.Game.UI.State
{
    [Serializable]
    public class StateSizeRectTransformInfo : StateInfo<RectTransform>
    {
        [SerializeField]
        private Vector2 _sizeDelta;

        // PORTED_RVA: 0x48056e8
        // PORTED_RVA: 0x48056f0
        public Vector2 SizeDelta
        {
            get => _sizeDelta;
            set => _sizeDelta = value;
        }

        // PORTED_RVA: 0x48056f8
        public override void Apply(RectTransform target)
        {
            target.sizeDelta = _sizeDelta;
        }

        // PORTED_RVA: 0x4805714
        public override void Take(RectTransform target)
        {
            _sizeDelta = target.sizeDelta;
        }

        // PORTED_RVA: 0x480573c
        public StateSizeRectTransformInfo()
        {
        }
    }
}

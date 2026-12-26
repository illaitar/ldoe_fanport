// PORTED_CLASS: UIToolkit.Library.Tweens.TweenCurve
using System;
using UnityEngine;

namespace UIToolkit.Library.Tweens
{
    [Serializable]
    public sealed class TweenCurve
    {
        [SerializeField]
        private AnimationCurve _value;

        // PORTED_RVA: 0x8c65974
        public AnimationCurve Value => _value;

        // PORTED_RVA: 0x8c6597c
        public TweenCurve()
        {
            _value = new AnimationCurve();
        }

        // PORTED_RVA: 0x8c659e8
        public TweenCurve(AnimationCurve value)
        {
            _value = value;
        }
    }
}

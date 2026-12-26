// PORTED_CLASS: Assets.Core.Any.Tween.RotateAroundAxisAnimation
using UnityEngine;

namespace Assets.Core.Any.Tween
{
    public class RotateAroundAxisAnimation : TweenAnimation
    {
        private float _currentAngles;

        // PORTED_RVA: 0x5336844
        public float Angles { get; set; }

        // PORTED_RVA: 0x5336854
        public Vector3 Axis { get; set; }

        // PORTED_RVA: 0x533686c
        protected override void OnProcessImmediately()
        {
            transform.Rotate(Axis, Angles);
            _currentAngles = Angles;
        }

        // PORTED_RVA: 0x53368a4
        protected override void OnProcessUpdate()
        {
            float delta = Evaluate();
            transform.Rotate(Axis, delta);
            _currentAngles += delta;
        }

        // PORTED_RVA: 0x5336910
        private float Evaluate()
        {
            return Angles * EvaluateCurrentProgress() - _currentAngles;
        }

        // PORTED_RVA: 0x533693c
        protected override void PinPongReset()
        {
            _currentAngles = 0f;
            Angles = -Angles;
        }

        // PORTED_RVA: 0x5336950
        protected override void Reset()
        {
            if (transform != null)
            {
                transform.Rotate(Axis, -_currentAngles);
                _currentAngles = 0f;
            }
        }

        // PORTED_RVA: 0x53369f4
        protected override void OnStartAnimation()
        {
            _currentAngles = 0f;
        }

        // PORTED_RVA: 0x5336a00
        public RotateAroundAxisAnimation()
        {
        }
    }
}

// PORTED_CLASS: Com.ForbiddenByte.OSA.Util.Animations.ExpandCollapseAnimationState
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;
using Com.ForbiddenByte.OSA.Core;
using Com.ForbiddenByte.OSA.Core.Data.Animations;

namespace Com.ForbiddenByte.OSA.Util.Animations
{
    public class ExpandCollapseAnimationState
    {
        public readonly float expandingStartTime;
        public float initialExpandedAmount;
        public float targetExpandedAmount;
        public float duration;
        public int itemIndex;
        private bool _ForcefullyFinished;
        private readonly bool _UseUnscaledTime;
        private readonly Func<double, double> _Fn;

        public float CurrentExpandedAmount
        {
            // PORTED_RVA: 0x9028010
            get => Mathf.Lerp(initialExpandedAmount, targetExpandedAmount, CurrentAnimationElapsedTimeSmooth01);
        }

        public float CurrentExpandedAmountInverse
        {
            // PORTED_RVA: 0x9028054
            get => Mathf.Lerp(targetExpandedAmount, initialExpandedAmount, CurrentAnimationElapsedTimeSmooth01);
        }

        public float Progress01
        {
            // PORTED_RVA: 0x9028050
            get => CurrentAnimationElapsedTimeSmooth01;
        }

        public bool IsDone
        {
            // PORTED_RVA: 0x90280dc
            get => CurrentAnimationElapsedTime01 == 1f;
        }

        public bool IsExpanding
        {
            // PORTED_RVA: 0x902815c
            get => targetExpandedAmount > initialExpandedAmount;
        }

        private float CurrentAnimationElapsedTime01
        {
            // PORTED_RVA: 0x90280f8
            get
            {
                if (_ForcefullyFinished)
                    return 1f;
                if (duration == 0f)
                    return 1f;
                float t = (Time - expandingStartTime) / duration;
                return t < 1f ? t : 1f;
            }
        }

        private float CurrentAnimationElapsedTimeSmooth01
        {
            // PORTED_RVA: 0x9028094
            get
            {
                float t = CurrentAnimationElapsedTime01;
                if (t == 1f)
                    return 1f;
                return (float)_Fn(t);
            }
        }

        private float Time
        {
            // PORTED_RVA: 0x902816c
            get => _UseUnscaledTime ? UnityEngine.Time.unscaledTime : UnityEngine.Time.time;
        }

        // PORTED_RVA: 0x9028184
        public ExpandCollapseAnimationState(bool useUnscaledTime, AnimationFunctionType animationFunctionType = AnimationFunctionType.SLOW_OUT)
        {
            _UseUnscaledTime = useUnscaledTime;
            _Fn = OSAMath.GetLerpFunction(animationFunctionType);
            expandingStartTime = Time;
        }

        // PORTED_RVA: 0x902830c
        public void ForceFinish()
        {
            _ForcefullyFinished = true;
        }
    }
}

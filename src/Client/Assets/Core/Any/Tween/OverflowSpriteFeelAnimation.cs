// PORTED_CLASS: Assets.Core.Any.Tween.OverflowSpriteFeelAnimation
using System;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Any.Tween
{
    public class OverflowSpriteFeelAnimation : MonoBehaviour
    {
        [SerializeField]
        private AnimationCurve _durationCurve;

        [SerializeField]
        private Image _progress;

        [SerializeField]
        private float _duration = 1f;

        private (float, Action) _positionalCallback;
        private float _overallProgress;
        private float _consumedProgress;
        private float _counter;
        private float _previousValue;
        private bool _isPlaying;

        // PORTED_RVA: 0x5336070
        public void PlayImmediately(float progress)
        {
            StopAndReset();
            _progress.fillAmount = Mathf.Clamp01(progress);
        }

        // PORTED_RVA: 0x53360c8
        public void Play(float addedProgress, (float, Action) positionalCallback = default)
        {
            float continuation = GetAnimationContinuation(addedProgress);
            StopAndReset();
            _positionalCallback = positionalCallback;
            _overallProgress = Mathf.Max(0f, continuation);
            _isPlaying = true;
        }

        // PORTED_RVA: 0x53360b4
        public void StopAndReset()
        {
            _isPlaying = false;
            _counter = 0f;
            _previousValue = 0f;
            _overallProgress = 0f;
            _consumedProgress = 0f;
            _positionalCallback = default;
        }

        // PORTED_RVA: 0x5336134
        private void Update()
        {
            if (!_isPlaying)
            {
                return;
            }
            if (_counter < _duration)
            {
                _counter += Time.deltaTime;
                float t = Mathf.Clamp01(_counter / _duration);
                float currentValue = _durationCurve.Evaluate(t) * _overallProgress;
                float delta = currentValue - _previousValue;
                _progress.fillAmount = Frac(_progress.fillAmount + delta);
                _previousValue = currentValue;
                _consumedProgress += delta;
                CallPositionalCallback(t);
                return;
            }
            StopAndReset();
        }

        // PORTED_RVA: 0x5336228
        private void CallPositionalCallback(float normalizedPositionInTime)
        {
            if (_positionalCallback.Item1 == 0f && _positionalCallback.Item2 == null)
            {
                return;
            }
            if (_positionalCallback.Item1 <= normalizedPositionInTime)
            {
                _positionalCallback.Item2?.Invoke();
                _positionalCallback = default;
            }
        }

        // PORTED_RVA: 0x533611c
        private float GetAnimationContinuation(float addedProgress)
        {
            return _overallProgress - _consumedProgress + addedProgress;
        }

        // PORTED_RVA: 0x533621c
        private float Frac(float value)
        {
            return value - Mathf.Floor(value);
        }

        // PORTED_RVA: 0x5336298
        public OverflowSpriteFeelAnimation()
        {
        }
    }
}

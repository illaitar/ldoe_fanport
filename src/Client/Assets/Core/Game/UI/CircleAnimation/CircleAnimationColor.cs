// PORTED_CLASS: Assets.Core.Game.UI.CircleAnimation.CircleAnimationColor
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;

namespace Assets.Core.Game.UI.CircleAnimation
{
    public class CircleAnimationColor
    {
        private readonly AnimationGroupConfig _mainConfig;
        private AnimatedColorConfig _config;
        private bool _isPlay;
        private float _currentProgress;
        private Color _currentColorValue;
        private float _reverseValue = 1f;

        // PORTED_RVA: 0x4808ba4
        public Color Value => _currentColorValue;

        // PORTED_RVA: 0x4808bb0
        public bool IsPlayed => _isPlay;

        // PORTED_RVA: 0x4808bb8
        public CircleAnimationColor(AnimationGroupConfig mainConfig, AnimatedColorConfig config)
        {
            _mainConfig = mainConfig;
            _config = config;
            _currentColorValue = _config.from;
        }

        // PORTED_RVA: 0x4808c20
        public void SetConfig(AnimatedColorConfig config)
        {
            _config = config;
        }

        // PORTED_RVA: 0x4808c28
        public void Play()
        {
            if (!_isPlay)
            {
                _isPlay = true;
            }
        }

        // PORTED_RVA: 0x4808c40
        public void Stop()
        {
            if (_isPlay)
            {
                _isPlay = false;
            }
        }

        // PORTED_RVA: 0x4808c50
        public void Reset()
        {
            _currentProgress = 0f;
            _reverseValue = 1f;
            _currentColorValue = _config.from;
        }

        // PORTED_RVA: 0x4808c78
        public void Update()
        {
            if (!_isPlay)
            {
                return;
            }

            float speed = _config.useOverride && _config.overrideSpeed ? _config.speed : _mainConfig.speed;
            _currentProgress += speed * Time.deltaTime * _reverseValue;

            bool isPingPong = _config.useOverride && _config.overrideDirection ? _config.isPingPong : _mainConfig.isPingPong;
            if (!isPingPong)
            {
                if (_currentProgress > 1f)
                {
                    _currentProgress -= 1f;
                }
            }
            else if (_currentProgress > 1f || _currentProgress < 0f)
            {
                _reverseValue = _currentProgress >= 0f ? -1f : 1f;
            }

            AnimationCurve curve = _config.useOverride && _config.overrideCurve ? _config.curve : _mainConfig.curve;
            float t = curve.Evaluate(_currentProgress);
            _currentColorValue = Color.Lerp(_config.from, _config.to, t);
        }
    }
}

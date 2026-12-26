using Assets.Core.Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace Client.UI.Common
{
    public class BarAnimation : MonoBehaviour
    {
        [Space]
        public Image Bar;
        public Image BarBack;

        [Space]
        public Color DecColor;
        public Color IncColor;

        [Space]
        public float Speed = 3f;
        public float SpeedLimitMin = 0.1f;
        public float SpeedLimitMax = 2f;

        private float _currentPercent;
        private float _currentBlinkLevel;
        private bool _isAnimate;
        private Color _barBackColor;
        private Color _whiteColor = Color.white;

        public void SetValue(float value, bool isAnimated = false)
        {
            _currentPercent = value;
            if (isAnimated)
            {
                AnimateValue(value);
                return;
            }
            SetValue(value);
        }

        private void SetValue(float value)
        {
            _isAnimate = false;
            Bar.fillAmount = _currentPercent;
            BarBack.fillAmount = _currentPercent;
        }

        private void AnimateValue(float value)
        {
            if (!_isAnimate)
            {
                _isAnimate = true;
                _currentBlinkLevel = 1f;
            }
        }

        private void Update()
        {
            if (!_isAnimate)
            {
                return;
            }

            float barFill = Bar.fillAmount;
            float barBackFill = BarBack.fillAmount;
            if (_currentPercent > barFill)
            {
                BarBack.fillAmount = _currentPercent;
                _barBackColor = IncColor;
                barFill = Mathf.MoveTowards(barFill, _currentPercent, GetSpeed(barFill));
                Bar.fillAmount = barFill;
            }
            else if (_currentPercent < barBackFill)
            {
                Bar.fillAmount = _currentPercent;
                _barBackColor = DecColor;
                barBackFill = Mathf.MoveTowards(barBackFill, _currentPercent, GetSpeed(barBackFill));
                BarBack.fillAmount = barBackFill;
            }

            if (Mathf.Approximately(_currentPercent, barFill) && Mathf.Approximately(_currentPercent, barBackFill))
            {
                _isAnimate = false;
            }

            Color color;
            if (_currentBlinkLevel > 0f)
            {
                _currentBlinkLevel = Mathf.MoveTowards(_currentBlinkLevel, 0f, Time.deltaTime);
                _ = BarBack.color;
                color = Color.LerpUnclamped(_barBackColor, _whiteColor, _currentBlinkLevel);
            }
            else
            {
                color = _barBackColor;
            }

            BarBack.SetPreparedColor(color);
        }

        private float GetSpeed(float pos)
        {
            return Time.deltaTime * Mathf.Clamp(Speed * Mathf.Abs(pos - _currentPercent), SpeedLimitMin, SpeedLimitMax);
        }

        public void Stop()
        {
            _isAnimate = false;
        }
    }
}

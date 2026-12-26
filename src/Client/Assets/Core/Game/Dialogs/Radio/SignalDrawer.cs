// PORTED_CLASS: Assets.Core.Game.Dialogs.Radio.SignalDrawer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;
using UnityEngine.UI.Extensions;

namespace Assets.Core.Game.Dialogs.Radio
{
    public class SignalDrawer
    {
        private const int _resolution = 100;
        private const float _signalSpeed = 10f;
        private const float _powerfulNoiseFrequency = 0.7f;
        private const float _nonPowerfulMinFrequency = 0.2f;
        private const float _nonPowerfulMaxFrequency = 0.65f;
        private readonly UILineRenderer _renderer;
        private readonly Rect _contentRect;

        // PORTED_RVA: 0x4ecd40c
        public SignalDrawer(UILineRenderer renderer)
        {
            _renderer = renderer;
            _contentRect = ((RectTransform)_renderer.transform).rect;
            _renderer.Points = new Vector2[_resolution];
        }

        // PORTED_RVA: 0x4ece184
        public void Draw(bool isPowerfulSignal, float offset)
        {
            float freq = isPowerfulSignal
                ? _powerfulNoiseFrequency
                : Mathf.Lerp(_nonPowerfulMinFrequency, _nonPowerfulMaxFrequency, offset);
            float time = Time.time * _signalSpeed;
            float step = _contentRect.width * 0.01f;
            float x = 0f;
            for (int i = 0; i < _resolution; i++)
            {
                x += step;
                float sin = Mathf.Sin((time + x) * 0.1f);
                float cos = Mathf.Cos(freq * (time * 0.5f + x));
                float envelope = Mathf.Abs(Mathf.Abs(i - 50f) - 50f);
                _renderer.Points[i] = new Vector2(x, cos * envelope * sin + _contentRect.height * 0.5f);
            }

            _renderer.SetAllDirty();
        }
    }
}

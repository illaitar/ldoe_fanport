// PORTED_CLASS: Assets.Core.Any.BuildExtensions.DevSaveResetGestureController
using System.Threading.Tasks;
using Assets.Core.Extensions;
using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Core.Any.BuildExtensions
{
    public sealed class DevSaveResetGestureController : BaseCoreController
    {
        private const int _tapCount = 10;
        private const int _hintAfterTaps = 5;
        private const float _tapWindowSeconds = 2f;
        private const int _quitDelayMs = 1500;
        private readonly Label _label;
        private int _taps;
        private float _lastTapTime;
        private bool _requested;

        // PORTED_RVA: 0x5348110
        public DevSaveResetGestureController(Label label)
        {
            _label = label;
        }

        // PORTED_RVA: 0x5348140
        protected override void OnActivate()
        {
            _label?.RegisterCallback<ClickEvent>(OnTap);
        }

        // PORTED_RVA: 0x53481f4
        protected override void OnDeactivate()
        {
            _label?.UnregisterCallback<ClickEvent>(OnTap);
        }

        // PORTED_RVA: 0x53482a8
        private void OnTap(ClickEvent clickEvent)
        {
            if (_requested)
            {
                return;
            }

            float now = Time.unscaledTime;
            if (now - _lastTapTime > _tapWindowSeconds)
            {
                _lastTapTime = now;
                _taps = 1;
                return;
            }

            _lastTapTime = now;
            _taps++;
            if (_taps >= _tapCount)
            {
                _requested = true;
                ResetProgressIntent.Request();
                SetLabel("save reset on next start, quitting");
                QuitAfterDelay();
            }
            else if (_taps >= _hintAfterTaps)
            {
                SetLabel(string.Format("save reset: {0} more taps", _tapCount - _taps));
            }
        }

        // PORTED_RVA: 0x53483d8
        private void SetLabel(string text)
        {
            if (_label != null)
            {
                _label.text = text;
            }
        }

        // PORTED_RVA: 0x5348468
        private static async void QuitAfterDelay()
        {
            await Task.Delay(_quitDelayMs).ContinueInMainThread();
            ApplicationQuitCaller.HardQuit();
        }
    }
}

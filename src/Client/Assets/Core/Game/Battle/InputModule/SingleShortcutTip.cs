// PORTED_CLASS: Assets.Core.Game.Battle.InputModule.SingleShortcutTip
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.InputModule
{
    public class SingleShortcutTip : global::Assets.Core.Game.Battle.InputModule.ShortcutTip
    {
        [global::UnityEngine.SerializeField]
        private global::TMPro.CustomText _text;
        private global::UnityEngine.UI.Graphic[] _keyboardGraphics;
        private bool[] _keyboardEnabled;
        private global::Assets.Core.Game.Battle.InputModule.GamepadShortcutGraphic _gamepadGraphic;
        private bool _hasKeyboardText;
        private string _keyboardText;

        // PORTED_RVA: 0x4aa4d04
        public void SetGamepadControl(string control, bool playStation, global::Assets.Core.Game.Battle.InputModule.GamepadSettings settings)
        {
            if (_gamepadGraphic == null)
            {
                _keyboardGraphics = GetComponentsInChildren<global::UnityEngine.UI.Graphic>(true);
                _keyboardEnabled = new bool[_keyboardGraphics.Length];
                for (int i = 0; i < _keyboardGraphics.Length; i++)
                {
                    _keyboardEnabled[i] = _keyboardGraphics[i].enabled;
                }

                var go = new global::UnityEngine.GameObject(
                    "Gamepad glyph",
                    typeof(global::UnityEngine.RectTransform),
                    typeof(global::UnityEngine.UI.LayoutElement),
                    typeof(global::Assets.Core.Game.Battle.InputModule.GamepadShortcutGraphic));
                go.transform.SetParent(transform, false);
                go.GetComponent<global::UnityEngine.UI.LayoutElement>().ignoreLayout = true;
                _gamepadGraphic = go.GetComponent<global::Assets.Core.Game.Battle.InputModule.GamepadShortcutGraphic>();
            }

            for (int i = 0; i < _keyboardGraphics.Length; i++)
            {
                _keyboardGraphics[i].enabled = false;
            }

            _gamepadGraphic.gameObject.SetActive(true);
            _gamepadGraphic.rectTransform.sizeDelta = settings.ShortcutSize;
            _gamepadGraphic.SetControl(control, playStation, settings);
        }

        // PORTED_RVA: 0x4aa5618
        protected override void OnInit()
        {
            _text.Prepare();
            _inputSource.ShortcutsManager.RegisterShortcutTip(_inputActionId, this);
        }

        // PORTED_RVA: 0x4aa514c
        public void SetText(string text)
        {
            if (_gamepadGraphic != null)
            {
                _gamepadGraphic.gameObject.SetActive(false);
                for (int i = 0; i < _keyboardGraphics.Length; i++)
                {
                    _keyboardGraphics[i].enabled = _keyboardEnabled[i];
                }
            }

            if (string.IsNullOrEmpty(text))
            {
                SetActive(false);
            }

            if (_hasKeyboardText && _keyboardText == text)
            {
                return;
            }

            _keyboardText = text;
            _hasKeyboardText = true;
            _needForUpdate = true;
            _text.text = text;
        }

        // PORTED_RVA: 0x4aa5654
        protected override void OnDispose()
        {
            _hasKeyboardText = false;
            _text.Release();
            _inputSource.ShortcutsManager.UnregisterShortcutTip(_inputActionId, this);
        }

        // PORTED_RVA: 0x4aa5694
        public SingleShortcutTip()
        {
        }
    }
}

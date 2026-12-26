// PORTED_CLASS: Assets.Core.Game.Battle.InputModule.ShortcutsManager
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.InputModule
{
    public class ShortcutsManager
    {
        private sealed class ShortcutBinding
        {
            public readonly global::UnityEngine.InputSystem.InputAction Action;
            public readonly global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.InputModule.SingleShortcutTip> Tips = new global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.InputModule.SingleShortcutTip>();
            public bool Resolved;
            public string KeyboardText;
            public string GamepadControl;

            // PORTED_RVA: 0x4aa4280
            public ShortcutBinding(global::UnityEngine.InputSystem.InputAction action)
            {
                Action = action;
            }
        }

        private global::Assets.Core.Game.Battle.InputModule.GamepadSettings _gamepadSettings;
        private readonly global::Assets.Core.Game.Battle.InputModule.InputController _inputController;
        private readonly global::Assets.Core.Game.Battle.InputModule.UnifiedInputSource _inputSource;
        private readonly global::System.Collections.Generic.Dictionary<string, global::Assets.Core.Game.Battle.InputModule.ShortcutsManager.ShortcutBinding> _singleShortcutTips;
        private readonly global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.InputModule.StaticShortcutTip> _staticShortcutTips = new global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.InputModule.StaticShortcutTip>();

        // PORTED_RVA: 0x4aa4638
        private bool KeyboardTipsVisible => _inputController.IsShortcutsEnabled && _inputController.IsKeyboardInputEnabled && _inputController.IsKeyboardUsed && _inputController.Gamepad.Device == null;

        // PORTED_RVA: 0x4aa4684
        private bool KeyboardTipsAllowed => _inputController.IsKeyboardInputEnabled && _inputController.IsKeyboardUsed;

        // PORTED_RVA: 0x4a9b960
        public ShortcutsManager(global::Assets.Core.Game.Battle.InputModule.InputController inputController, global::Assets.Core.Game.Battle.InputModule.UnifiedInputSource inputSource, int effectiveCapacity)
        {
            _inputController = inputController;
            _inputSource = inputSource;
            _singleShortcutTips = new global::System.Collections.Generic.Dictionary<string, ShortcutBinding>(effectiveCapacity);
            inputController.PcInputSettings.ControlDeviceSettings.DeviceSwitched += InvalidateBindings;
            inputController.PcInputSettings.InputRebinder.RebindingStopped += OnRebindingCompleted;
            inputController.PcInputSettings.InputRebinder.BindingChanged += OnBindingChanged;
            inputController.PcInputSettings.InputRebinder.BindingsReset += InvalidateBindings;
            inputController.ShortcutsEnabled += OnTipVisibilityChanged;
            inputController.KeyboardInputEnabled += OnTipVisibilityChanged;
            inputController.KeyboardUsed += OnTipVisibilityChanged;
            inputController.Gamepad.DeviceChanged += InvalidateBindings;
            inputSource.InputStateMachine.Changed += OnInputStateChanged;
        }

        // PORTED_RVA: 0x4aa3ca8
        public void SetGamepadSettings(global::Assets.Core.Game.Battle.InputModule.GamepadSettings settings)
        {
            if (settings == null)
            {
                throw new global::System.ArgumentNullException("settings");
            }

            _gamepadSettings = settings;
            RefreshShortcuts();
        }

        // PORTED_RVA: 0x4aa40cc
        public void RegisterShortcutTip(string inputActionId, global::Assets.Core.Game.Battle.InputModule.SingleShortcutTip tip)
        {
            if (!_singleShortcutTips.TryGetValue(inputActionId, out ShortcutBinding binding))
            {
                global::UnityEngine.InputSystem.InputAction action = _inputSource.FindAction(inputActionId);
                if (action == null)
                {
                    return;
                }

                binding = new ShortcutBinding(action);
                _singleShortcutTips.Add(inputActionId, binding);
            }

            if (!binding.Tips.Contains(tip))
            {
                binding.Tips.Add(tip);
            }

            RefreshTip(inputActionId, binding, tip);
        }

        // PORTED_RVA: 0x4aa4544
        public void RegisterShortcutTip(global::Assets.Core.Game.Battle.InputModule.StaticShortcutTip tip)
        {
            if (!_staticShortcutTips.Contains(tip))
            {
                _staticShortcutTips.Add(tip);
            }

            tip.SetActive(KeyboardTipsVisible);
        }

        // PORTED_RVA: 0x4aa46b4
        public void UnregisterShortcutTip(string inputActionId, global::Assets.Core.Game.Battle.InputModule.SingleShortcutTip tip)
        {
            if (!_singleShortcutTips.TryGetValue(inputActionId, out ShortcutBinding binding))
            {
                return;
            }

            binding.Tips.Remove(tip);
            if (binding.Tips.Count == 0)
            {
                _singleShortcutTips.Remove(inputActionId);
            }
        }

        // PORTED_RVA: 0x4aa47a4
        public void UnregisterShortcutTip(global::Assets.Core.Game.Battle.InputModule.StaticShortcutTip tip)
        {
            _staticShortcutTips.Remove(tip);
        }

        // PORTED_RVA: 0x4aa47fc
        public string GetShortcutText(string id)
        {
            return GetShortcutText(_inputSource.FindAction(id));
        }

        // PORTED_RVA: 0x4aa49f0
        public static bool TryGetGamepadControl(global::UnityEngine.InputSystem.InputAction action, global::UnityEngine.InputSystem.Gamepad pad, out string control)
        {
            foreach (global::UnityEngine.InputSystem.InputBinding binding in action.bindings)
            {
                if (binding.isComposite || binding.isPartOfComposite || string.IsNullOrEmpty(binding.effectivePath))
                {
                    continue;
                }

                global::UnityEngine.InputSystem.InputControl found = global::UnityEngine.InputSystem.InputControlPath.TryFindControl(pad, binding.effectivePath);
                if (found != null)
                {
                    control = found.path.Substring(pad.path.Length + 1);
                    return true;
                }
            }

            control = null;
            return false;
        }

        // PORTED_RVA: 0x4aa4824
        public string GetShortcutText(global::UnityEngine.InputSystem.InputAction action)
        {
            global::UnityEngine.InputSystem.Gamepad pad = _inputController.Gamepad.Device;
            if (pad != null)
            {
                if (_gamepadSettings != null && TryGetGamepadControl(action, pad, out string control))
                {
                    return _gamepadSettings.GetButtonLabel(control, pad is global::UnityEngine.InputSystem.DualShock.DualShockGamepad);
                }

                return string.Empty;
            }

            if (_inputController.PcInputSettings.ControlDeviceSettings.TryGetSingleBindingIndex(action, out int index))
            {
                return action.bindings[index].ToDisplayString();
            }

            return string.Empty;
        }

        // PORTED_RVA: 0x4aa4c90
        private void ResolveBinding(global::Assets.Core.Game.Battle.InputModule.ShortcutsManager.ShortcutBinding binding, global::UnityEngine.InputSystem.Gamepad pad)
        {
            if (binding.Resolved)
            {
                return;
            }

            if (pad == null)
            {
                binding.KeyboardText = GetShortcutText(binding.Action);
            }
            else
            {
                TryGetGamepadControl(binding.Action, pad, out string control);
                binding.GamepadControl = control;
            }

            binding.Resolved = true;
        }

        // PORTED_RVA: 0x4aa431c
        private void RefreshTip(string id, global::Assets.Core.Game.Battle.InputModule.ShortcutsManager.ShortcutBinding binding, global::Assets.Core.Game.Battle.InputModule.SingleShortcutTip tip)
        {
            global::UnityEngine.InputSystem.Gamepad pad = _inputController.Gamepad.Device;
            ResolveBinding(binding, pad);
            bool visible;
            if (pad == null)
            {
                visible = KeyboardTipsAllowed && !string.IsNullOrEmpty(binding.KeyboardText);
                tip.SetText(binding.KeyboardText);
            }
            else
            {
                global::Assets.Core.Manager.GameManager manager = global::Assets.Core.Manager.GameManager.Instance;
                if (_gamepadSettings != null &&
                    binding.Action.enabled &&
                    global::Assets.Core.Game.Battle.InputModule.GamepadHudBindings.IsAllowed(id, manager != null && manager.IsSyncScene) &&
                    binding.GamepadControl != null)
                {
                    tip.SetGamepadControl(binding.GamepadControl, pad is global::UnityEngine.InputSystem.DualShock.DualShockGamepad, _gamepadSettings);
                    visible = true;
                }
                else
                {
                    visible = false;
                }
            }

            tip.SetActive(visible && _inputController.IsShortcutsEnabled);
        }

        // PORTED_RVA: 0x4aa52bc
        private void OnRebindingCompleted(bool success, global::UnityEngine.InputSystem.InputAction action)
        {
            if (success)
            {
                InvalidateBindings();
            }
        }

        // PORTED_RVA: 0x4aa5420
        private void OnBindingChanged(global::UnityEngine.InputSystem.InputAction action, int index)
        {
            string key = action.actionMap.name + "/" + action.name;
            if (!_singleShortcutTips.TryGetValue(key, out ShortcutBinding binding))
            {
                return;
            }

            binding.Resolved = false;
            foreach (global::Assets.Core.Game.Battle.InputModule.SingleShortcutTip tip in binding.Tips)
            {
                RefreshTip(key, binding, tip);
            }
        }

        // PORTED_RVA: 0x4aa55e4
        private void OnTipVisibilityChanged(bool _)
        {
            RefreshShortcuts();
        }

        // PORTED_RVA: 0x4aa55e8
        private void OnInputStateChanged()
        {
            if (_inputController.Gamepad.Device != null)
            {
                RefreshShortcuts();
            }
        }

        // PORTED_RVA: 0x4aa52c8
        private void InvalidateBindings()
        {
            foreach (ShortcutBinding binding in _singleShortcutTips.Values)
            {
                binding.Resolved = false;
            }

            RefreshShortcuts();
        }

        // PORTED_RVA: 0x4aa3d1c
        private void RefreshShortcuts()
        {
            foreach (global::System.Collections.Generic.KeyValuePair<string, ShortcutBinding> pair in _singleShortcutTips)
            {
                foreach (global::Assets.Core.Game.Battle.InputModule.SingleShortcutTip tip in pair.Value.Tips)
                {
                    RefreshTip(pair.Key, pair.Value, tip);
                }
            }

            foreach (global::Assets.Core.Game.Battle.InputModule.StaticShortcutTip tip in _staticShortcutTips)
            {
                tip.SetActive(KeyboardTipsVisible);
            }
        }

        // PORTED_RVA: 0x4a9d00c
        public void Dispose()
        {
            _inputController.PcInputSettings.ControlDeviceSettings.DeviceSwitched -= InvalidateBindings;
            _inputController.PcInputSettings.InputRebinder.RebindingStopped -= OnRebindingCompleted;
            _inputController.PcInputSettings.InputRebinder.BindingChanged -= OnBindingChanged;
            _inputController.PcInputSettings.InputRebinder.BindingsReset -= InvalidateBindings;
            _inputController.ShortcutsEnabled -= OnTipVisibilityChanged;
            _inputController.KeyboardInputEnabled -= OnTipVisibilityChanged;
            _inputController.KeyboardUsed -= OnTipVisibilityChanged;
            _inputController.Gamepad.DeviceChanged -= InvalidateBindings;
            _inputSource.InputStateMachine.Changed -= OnInputStateChanged;
            _singleShortcutTips.Clear();
            _staticShortcutTips.Clear();
        }
    }
}

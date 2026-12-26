// PORTED_CLASS: Assets.Core.Game.Battle.InputModule.InputController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.InputModule
{
    public class InputController : global::UnityEngine.MonoBehaviour
    {
        private global::Assets.Core.Game.Battle.InputModule.AndroidKeyboardChecker _androidKeyboardChecker;
        private global::System.IDisposable _inputSystemSubscription;
        private readonly global::Assets.Core.Game.Battle.InputModule.InputBlocker _inputBlocker = new global::Assets.Core.Game.Battle.InputModule.InputBlocker();
        private bool _applicationPaused;
        private bool _applicationUnfocused;
        private bool _showShortcuts = true;
        public event global::System.Action<bool> AnyDeviceEnabled;
        public event global::System.Action<bool> KeyboardEnabled;
        public event global::System.Action<bool> GamepadEnabled;
        public event global::System.Action<bool> ShortcutsEnabled;
        public event global::System.Action<bool> KeyboardInputEnabled;
        public event global::System.Action<bool> KeyboardUsed;
        public event global::System.Action<bool> ExternalControlDeviceEnabled;
        public event global::System.Action InputAvailabilityChanged;
        public global::Assets.Core.Game.Battle.InputModule.InputModel InputModel { get; private set; }
        public global::Assets.Core.Game.Battle.InputModule.PlayerInputControls Controls { get; private set; }
        public global::Assets.Core.Game.Battle.InputModule.UnifiedInputSource InputSource { get; private set; }
        public global::Assets.Core.Game.Battle.InputModule.GamepadUiController GamepadUi { get; private set; }
        public global::Assets.Core.Game.Battle.InputModule.GamepadInputModule Gamepad { get; private set; }
        public global::Core.Game.Input.PcInputSettings PcInputSettings { get; private set; }
        public bool Inited { get; private set; }
        public bool CursorCanMove { get; private set; }
        public bool IsAnyDeviceEnabled { get; private set; }
        public bool IsKeyboardEnabled { get; private set; }
        public bool IsGamepadEnabled { get; private set; }
        public bool IsKeyboardInputEnabled { get; private set; }
        public bool IsExternalControlDeviceEnabled { get; private set; }
        public bool IsKeyboardUsed { get; private set; }
        public global::Assets.Core.Game.Battle.InputModule.ShortcutsEnabledStateHandler IsShortcutsEnabled { get; private set; }
        public bool ExternalInputPreferred { get; private set; }

        // PORTED_RVA: 0x4a83c5c
        public bool IsApplicationInputActive => !_applicationPaused && !_applicationUnfocused;

        // PORTED_RVA: 0x4a83c7c
        public bool CanProcessExternalInput => IsExternalControlDeviceEnabled && !_inputBlocker.IsBlocked && !_applicationPaused && !_applicationUnfocused;

        // PORTED_RVA: 0x4a83ce0
        public bool CanProcessKeyboardInput => IsKeyboardInputEnabled && !_inputBlocker.IsBlocked && !_applicationPaused && !_applicationUnfocused;

        // PORTED_RVA: 0x4a83cc0
        // PORTED_RVA: 0x4a83d24
        public bool EnableInputPolling
        {
            get => !_inputBlocker.IsBlocked;
            set => _inputBlocker.SetBlocked(!value);
        }

        // PORTED_RVA: 0x4a86058
        public bool IsTouching
        {
            get
            {
                global::UnityEngine.InputSystem.Touchscreen touchscreen = global::UnityEngine.InputSystem.Touchscreen.current;
                if (touchscreen == null)
                {
                    return false;
                }

                foreach (global::UnityEngine.InputSystem.Controls.TouchControl touch in touchscreen.touches)
                {
                    if (touch.isInProgress)
                    {
                        return true;
                    }
                }

                return false;
            }
        }

        // PORTED_RVA: 0x4a86218
        public bool IsPointerPressed
        {
            get
            {
                if (IsTouching)
                {
                    return true;
                }

                global::UnityEngine.InputSystem.Mouse mouse = global::UnityEngine.InputSystem.Mouse.current;
                return mouse != null && mouse.leftButton.isPressed;
            }
        }

        // PORTED_RVA: 0x4a83d40
        public global::System.IDisposable BlockInput()
        {
            return _inputBlocker.Acquire();
        }

        // PORTED_RVA: 0x4a83d54
        public void Init(global::Assets.Core.Manager.GameManager manager)
        {
            if (Inited)
            {
                return;
            }

            Inited = true;
            CursorCanMove = true;
            InputModel = manager.Context.InputModel;
            Controls = new global::Assets.Core.Game.Battle.InputModule.PlayerInputControls();
            _androidKeyboardChecker = new global::Assets.Core.Game.Battle.InputModule.AndroidKeyboardChecker();
            _androidKeyboardChecker.Init();
            Gamepad = new global::Assets.Core.Game.Battle.InputModule.GamepadInputModule(Controls.asset, this);
            CheckInputDevices();
            _showShortcuts = global::Utils.LdoePlayerPrefs.GetInt("shortcuts", 0) == 0;
            ExternalInputPreferred = global::Utils.LdoePlayerPrefs.GetInt("external input", 0) == 0;
            IsKeyboardUsed = global::Utils.LdoePlayerPrefs.GetInt("keyboard used", 0) == 1;
            RefreshExternalInput();
            PcInputSettings = new global::Core.Game.Input.PcInputSettings(this, manager);
            InputSource = new global::Assets.Core.Game.Battle.InputModule.UnifiedInputSource(Controls, this, manager);
            GamepadUi = new global::Assets.Core.Game.Battle.InputModule.GamepadUiController(this, manager);
            _inputBlocker.Changed += OnInputAvailabilityChanged;
            global::UnityEngine.InputSystem.InputSystem.onDeviceChange += OnInputDeviceChanged;
            _inputSystemSubscription = global::Assets.Core.Game.Battle.InputModule.InputSessionSubscriptions.Register(() =>
                global::UnityEngine.InputSystem.InputSystem.onDeviceChange -= OnInputDeviceChanged);
        }

        // PORTED_RVA: 0x4a858b4
        public void SetGamepadSettings(global::Assets.Core.Game.Battle.InputModule.GamepadSettings settings)
        {
            GamepadUi.SetSettings(settings);
            InputSource.ShortcutsManager.SetGamepadSettings(settings);
        }

        // PORTED_RVA: 0x4a858fc
        public void Dispose()
        {
            _inputSystemSubscription?.Dispose();
            Gamepad?.StopTrackingDevices();
            if (!Inited)
            {
                return;
            }

            Inited = false;
            _inputBlocker.Changed -= OnInputAvailabilityChanged;
            GamepadUi.Dispose();
            InputSource.Dispose();
            InputModel.Dispose();
            Gamepad?.Dispose();
            Controls.Dispose();
            _androidKeyboardChecker.Dispose();
        }

        // PORTED_RVA: 0x4a85b30
        private void OnDestroy()
        {
            Dispose();
        }

        // PORTED_RVA: 0x4a85b34
        public void FreezeCursor()
        {
            CursorCanMove = false;
        }

        // PORTED_RVA: 0x4a85b3c
        public void UnfreezeCursor()
        {
            CursorCanMove = true;
        }

        // PORTED_RVA: 0x4a85b48
        public void Update()
        {
            if (!Inited)
            {
                return;
            }

            Gamepad.Update();
            if (!_inputBlocker.IsBlocked && !_applicationPaused && !_applicationUnfocused)
            {
                InputSource.Update();
            }

            GamepadUi.Update();
        }

        // PORTED_RVA: 0x4a85bbc
        public void SetExternalControlDeviceEnable(bool enabled, bool saveInPrefs = true)
        {
            ExternalInputPreferred = enabled;
            if (saveInPrefs)
            {
                global::Utils.LdoePlayerPrefs.SetInt("external input", enabled ? 0 : 1);
            }

            RefreshExternalInput();
        }

        // PORTED_RVA: 0x4a85c58
        public void RegisterKeyboardInput()
        {
            if (IsKeyboardUsed)
            {
                return;
            }

            IsKeyboardUsed = true;
            global::Utils.LdoePlayerPrefs.SetInt("keyboard used", 1);
            KeyboardUsed?.Invoke(true);
        }

        // PORTED_RVA: 0x4a856ec
        private void RefreshExternalInput()
        {
            bool keyboardInput = ExternalInputPreferred && IsKeyboardEnabled;
            bool externalDevice = keyboardInput || IsGamepadEnabled;
            bool changed = false;

            if (keyboardInput != IsKeyboardInputEnabled)
            {
                IsKeyboardInputEnabled = keyboardInput;
                KeyboardInputEnabled?.Invoke(keyboardInput);
                changed = true;
            }

            if (externalDevice != IsExternalControlDeviceEnabled)
            {
                IsExternalControlDeviceEnabled = externalDevice;
                ExternalControlDeviceEnabled?.Invoke(externalDevice);
                changed = true;
            }

            if (changed)
            {
                InputAvailabilityChanged?.Invoke();
            }

            RefreshShortcutVisibility();
        }

        // PORTED_RVA: 0x4a85d70
        public void SetShortcutsEnable(bool enabled, bool saveInPrefs = true)
        {
            _showShortcuts = enabled;
            if (saveInPrefs)
            {
                global::Utils.LdoePlayerPrefs.SetInt("shortcuts", enabled ? 0 : 1);
            }

            RefreshShortcutVisibility();
        }

        // PORTED_RVA: 0x4a85d1c
        private void RefreshShortcutVisibility()
        {
            bool visible = _showShortcuts && IsExternalControlDeviceEnabled;
            if (visible == (bool)IsShortcutsEnabled)
            {
                return;
            }

            IsShortcutsEnabled = visible;
            ShortcutsEnabled?.Invoke(visible);
        }

        // PORTED_RVA: 0x4a85d00
        private void OnInputAvailabilityChanged()
        {
            InputAvailabilityChanged?.Invoke();
        }

        // PORTED_RVA: 0x4a85e14
        private void OnApplicationPause(bool paused)
        {
            _applicationPaused = paused;
            if (!Inited)
            {
                return;
            }

            if (!paused)
            {
                CheckInputDevices();
                RefreshExternalInput();
            }

            InputAvailabilityChanged?.Invoke();
        }

        // PORTED_RVA: 0x4a85e60
        private void OnApplicationFocus(bool focused)
        {
            _applicationUnfocused = !focused;
            if (!Inited)
            {
                return;
            }

            if (focused)
            {
                CheckInputDevices();
                RefreshExternalInput();
            }

            InputAvailabilityChanged?.Invoke();
        }

        // PORTED_RVA: 0x4a855f8
        private void CheckInputDevices()
        {
            bool keyboard = _androidKeyboardChecker.CheckKeyboardAvaliable();
            if (keyboard != IsKeyboardEnabled)
            {
                IsKeyboardEnabled = keyboard;
                KeyboardEnabled?.Invoke(keyboard);
            }

            bool gamepad = Gamepad.HasDevice;
            if (gamepad != IsGamepadEnabled)
            {
                IsGamepadEnabled = gamepad;
                GamepadEnabled?.Invoke(gamepad);
            }

            bool any = keyboard || gamepad;
            if (any != IsAnyDeviceEnabled)
            {
                IsAnyDeviceEnabled = any;
                AnyDeviceEnabled?.Invoke(any);
            }
        }

        // PORTED_RVA: 0x4a85eb0
        private void OnInputDeviceChanged(global::UnityEngine.InputSystem.InputDevice device, global::UnityEngine.InputSystem.InputDeviceChange inputDeviceChange)
        {
            if (device is global::UnityEngine.InputSystem.Gamepad &&
                (inputDeviceChange == global::UnityEngine.InputSystem.InputDeviceChange.Removed ||
                 inputDeviceChange == global::UnityEngine.InputSystem.InputDeviceChange.Disconnected ||
                 inputDeviceChange == global::UnityEngine.InputSystem.InputDeviceChange.Disabled ||
                 inputDeviceChange == global::UnityEngine.InputSystem.InputDeviceChange.SoftReset ||
                 inputDeviceChange == global::UnityEngine.InputSystem.InputDeviceChange.HardReset))
            {
                InputAvailabilityChanged?.Invoke();
            }

            Gamepad?.RefreshDevices();
            CheckInputDevices();
            RefreshExternalInput();
        }

        // PORTED_RVA: 0x4a85f7c
        public global::UnityEngine.Vector2 GetCurrentPointerPosition()
        {
            if (GamepadUi != null && GamepadUi.Active)
            {
                return GamepadUi.Position;
            }

            global::UnityEngine.InputSystem.Pointer pointer = global::UnityEngine.InputSystem.Pointer.current;
            return pointer != null ? pointer.position.ReadValue() : global::UnityEngine.Vector2.zero;
        }

        // PORTED_RVA: 0x4a86288
        public InputController()
        {
        }
    }
}

// PORTED_CLASS: Assets.Core.Game.Battle.InputModule.GamepadInputModule
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Linq;

namespace Assets.Core.Game.Battle.InputModule
{
    public sealed class GamepadInputModule : global::System.IDisposable
    {
        private readonly global::UnityEngine.InputSystem.InputActionAsset _asset;
        private readonly global::Assets.Core.Game.Battle.InputModule.InputController _owner;
        private readonly global::Assets.Core.Game.Battle.InputModule.GamepadDeviceTracker _devices;

        // PORTED_RVA: 0x4a9e7b8
        // PORTED_RVA: 0x4a9e854
        public event global::System.Action DeviceChanged;

        // PORTED_RVA: 0x4a9e8f0
        // PORTED_RVA: 0x4a9e8f8
        public global::UnityEngine.InputSystem.Gamepad Device { get; private set; }

        // PORTED_RVA: 0x4a9e900
        // PORTED_RVA: 0x4a9e908
        public bool Ready { get; private set; }

        // PORTED_RVA: 0x4a9e910
        public bool HasDevice => _devices.HasRealGamepad;

        // PORTED_RVA: 0x4a9e928
        public GamepadInputModule(global::UnityEngine.InputSystem.InputActionAsset asset, global::Assets.Core.Game.Battle.InputModule.InputController owner)
        {
            _devices = new global::Assets.Core.Game.Battle.InputModule.GamepadDeviceTracker();
            _asset = asset;
            _owner = owner;
            RefreshDevices();
        }

        // PORTED_RVA: 0x4a9e9c8
        public void RefreshDevices()
        {
            var previous = Device;
            Device = _devices.Current;
            if (previous != Device)
            {
                _owner.InputSource?.CancelAllActions();
                Ready = false;
            }

            _asset.devices = new global::UnityEngine.InputSystem.Utilities.ReadOnlyArray<global::UnityEngine.InputSystem.InputDevice>(
                global::UnityEngine.InputSystem.InputSystem.devices.Where(device => !(device is global::UnityEngine.InputSystem.Gamepad) || device == Device).ToArray());
            _asset.bindingMask = null;

            if (previous != Device)
            {
                DeviceChanged?.Invoke();
            }
        }

        // PORTED_RVA: 0x4a9ec08
        public void RequireNeutral()
        {
            Ready = false;
        }

        // PORTED_RVA: 0x4a9ec10
        public void Update()
        {
            if (Device != _devices.Current)
            {
                RefreshDevices();
            }

            if (_owner.CanProcessExternalInput && Device != null && Device.added && Device.enabled)
            {
                if (!Ready && IsNeutral(Device))
                {
                    Ready = true;
                }

                return;
            }

            Ready = false;
        }

        // PORTED_RVA: 0x4a9c138
        public bool CanRead(global::UnityEngine.InputSystem.InputControl control)
        {
            if (control?.device is global::UnityEngine.InputSystem.Gamepad pad)
            {
                return pad == Device && Ready && _owner.CanProcessExternalInput;
            }

            return true;
        }

        // PORTED_RVA: 0x4a9e1bc
        public static bool IsNeutral(global::UnityEngine.InputSystem.Gamepad pad)
        {
            if (pad.leftStick.ReadValue().sqrMagnitude > 0.0001f)
            {
                return false;
            }

            if (pad.rightStick.ReadValue().sqrMagnitude > 0.0001f)
            {
                return false;
            }

            foreach (var control in pad.allControls)
            {
                if (control is global::UnityEngine.InputSystem.Controls.ButtonControl button && button.isPressed)
                {
                    return false;
                }
            }

            return true;
        }

        // PORTED_RVA: 0x4a9eca4
        public void StopTrackingDevices()
        {
            _devices.Dispose();
        }

        // PORTED_RVA: 0x4a9ecb8
        public void Dispose()
        {
            _devices.Dispose();
            Device = null;
            Ready = false;
            _asset.devices = null;
        }
    }
}

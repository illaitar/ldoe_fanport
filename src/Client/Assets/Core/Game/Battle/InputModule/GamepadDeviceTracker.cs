// PORTED_CLASS: Assets.Core.Game.Battle.InputModule.GamepadDeviceTracker
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.InputModule
{
    public sealed class GamepadDeviceTracker : global::System.IDisposable
    {
        [global::System.Serializable]
        private sealed class AndroidCapabilities
        {
            public int[] motionAxes;

            // PORTED_RVA: 0x4a9e7b0
            public AndroidCapabilities()
            {
            }
        }

        private const string AndroidInterface = "Android";
        private const int AndroidAxisX = 0;
        private const int AndroidAxisY = 1;
        private readonly global::System.Collections.Generic.List<global::UnityEngine.InputSystem.Gamepad> _reported = new global::System.Collections.Generic.List<global::UnityEngine.InputSystem.Gamepad>();
        private readonly global::System.Collections.Generic.HashSet<global::UnityEngine.InputSystem.Gamepad> _realGamepads = new global::System.Collections.Generic.HashSet<global::UnityEngine.InputSystem.Gamepad>();
        private readonly global::System.IDisposable _subscription;
        private bool _trackingReports;

        // PORTED_RVA: 0x4a9d5f8
        // PORTED_RVA: 0x4a9d600
        public global::UnityEngine.InputSystem.Gamepad Current { get; private set; }

        // PORTED_RVA: 0x4a9d608
        // PORTED_RVA: 0x4a9d610
        public bool HasRealGamepad { get; private set; }

        // PORTED_RVA: 0x4a9d618
        public GamepadDeviceTracker()
        {
            foreach (var pad in global::UnityEngine.InputSystem.Gamepad.all)
            {
                Classify(pad);
            }

            global::UnityEngine.InputSystem.InputSystem.onDeviceChange += OnDeviceChange;
            RefreshReportTracking();
            _subscription = global::Assets.Core.Game.Battle.InputModule.InputSessionSubscriptions.Register(Unsubscribe);
        }

        // PORTED_RVA: 0x4a9dd34
        private static bool IsRealGamepad(in global::UnityEngine.InputSystem.Layouts.InputDeviceDescription description)
        {
            if (description.interfaceName != AndroidInterface)
            {
                return true;
            }

            if (string.IsNullOrEmpty(description.capabilities))
            {
                return false;
            }

            var capabilities = global::UnityEngine.JsonUtility.FromJson<AndroidCapabilities>(description.capabilities);
            if (capabilities == null || capabilities.motionAxes == null)
            {
                return false;
            }

            return global::System.Array.IndexOf(capabilities.motionAxes, AndroidAxisX) >= 0 &&
                   global::System.Array.IndexOf(capabilities.motionAxes, AndroidAxisY) >= 0;
        }

        // PORTED_RVA: 0x4a9d924
        private void Classify(global::UnityEngine.InputSystem.Gamepad pad)
        {
            var description = pad.description;
            if (IsRealGamepad(in description))
            {
                _realGamepads.Add(pad);
            }
        }

        // PORTED_RVA: 0x4a9d9cc
        private void RefreshReportTracking()
        {
            bool hasReal = false;
            foreach (var pad in _realGamepads)
            {
                if (pad.added && pad.enabled)
                {
                    hasReal = true;
                    break;
                }
            }

            HasRealGamepad = hasReal;
            if (_trackingReports == hasReal)
            {
                return;
            }

            _trackingReports = hasReal;
            if (hasReal)
            {
                global::UnityEngine.InputSystem.InputSystem.onEvent += OnEvent;
                global::UnityEngine.InputSystem.InputSystem.onAfterUpdate += AfterUpdate;
            }
            else
            {
                global::UnityEngine.InputSystem.InputSystem.onEvent -= OnEvent;
                global::UnityEngine.InputSystem.InputSystem.onAfterUpdate -= AfterUpdate;
                _reported.Clear();
                Current = null;
            }
        }

        // PORTED_RVA: 0x4a9de14
        private void OnEvent(global::UnityEngine.InputSystem.LowLevel.InputEventPtr inputEvent, global::UnityEngine.InputSystem.InputDevice device)
        {
            if (device is global::UnityEngine.InputSystem.Gamepad pad &&
                _realGamepads.Contains(pad) &&
                (inputEvent.IsA<global::UnityEngine.InputSystem.LowLevel.StateEvent>() ||
                 inputEvent.IsA<global::UnityEngine.InputSystem.LowLevel.DeltaStateEvent>()))
            {
                _reported.Remove(pad);
                _reported.Add(pad);
            }
        }

        // PORTED_RVA: 0x4a9dfac
        private void AfterUpdate()
        {
            if (Current != null && (!Current.added || !Current.enabled))
            {
                Current = null;
            }

            foreach (var pad in _reported)
            {
                if (pad != Current && pad.added && pad.enabled && (Current == null || !global::Assets.Core.Game.Battle.InputModule.GamepadInputModule.IsNeutral(pad)))
                {
                    Current = pad;
                }
            }

            _reported.Clear();
        }

        // PORTED_RVA: 0x4a9e3e8
        private void OnDeviceChange(global::UnityEngine.InputSystem.InputDevice device, global::UnityEngine.InputSystem.InputDeviceChange change)
        {
            if (!(device is global::UnityEngine.InputSystem.Gamepad pad))
            {
                return;
            }

            switch (change)
            {
                case global::UnityEngine.InputSystem.InputDeviceChange.Added:
                    Classify(pad);
                    break;
                case global::UnityEngine.InputSystem.InputDeviceChange.Removed:
                    _realGamepads.Remove(pad);
                    _reported.Remove(pad);
                    if (Current == pad)
                    {
                        Current = null;
                    }
                    break;
                case global::UnityEngine.InputSystem.InputDeviceChange.Disconnected:
                case global::UnityEngine.InputSystem.InputDeviceChange.Disabled:
                    _reported.Remove(pad);
                    if (Current == pad)
                    {
                        Current = null;
                    }
                    break;
            }

            RefreshReportTracking();
        }

        // PORTED_RVA: 0x4a9e524
        public void Dispose()
        {
            _subscription.Dispose();
        }

        // PORTED_RVA: 0x4a9e5c4
        private void Unsubscribe()
        {
            global::UnityEngine.InputSystem.InputSystem.onEvent -= OnEvent;
            global::UnityEngine.InputSystem.InputSystem.onAfterUpdate -= AfterUpdate;
            global::UnityEngine.InputSystem.InputSystem.onDeviceChange -= OnDeviceChange;
            _trackingReports = false;
            _reported.Clear();
            _realGamepads.Clear();
            Current = null;
            HasRealGamepad = false;
        }
    }
}

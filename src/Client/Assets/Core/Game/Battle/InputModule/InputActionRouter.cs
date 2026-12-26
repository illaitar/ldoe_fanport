// PORTED_CLASS: Assets.Core.Game.Battle.InputModule.InputActionRouter
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.InputModule
{
    public sealed class InputActionRouter : global::System.IDisposable
    {
        private readonly global::UnityEngine.InputSystem.InputAction _action;
        private readonly global::Assets.Core.Game.Battle.InputModule.EventsInfo _events;
        private readonly global::Assets.Core.Game.Battle.InputModule.EventsInfo _aggregate;
        private readonly global::System.Func<global::UnityEngine.InputSystem.InputControl, bool> _canRead;
        private bool _pressed;

        // PORTED_RVA: 0x4a864c4
        public InputActionRouter(global::UnityEngine.InputSystem.InputAction action, global::Assets.Core.Game.Battle.InputModule.EventsInfo events, global::Assets.Core.Game.Battle.InputModule.EventsInfo aggregate = default, global::System.Func<global::UnityEngine.InputSystem.InputControl, bool> canRead = default)
        {
            _action = action;
            _events = events;
            _aggregate = aggregate;
            _canRead = canRead;
            _action.performed += OnPerformed;
            _action.canceled += OnReleased;
        }

        // PORTED_RVA: 0x4a8660c
        private void OnPerformed(global::UnityEngine.InputSystem.InputAction.CallbackContext context)
        {
            if (_pressed)
            {
                return;
            }

            if (_canRead != null && !_canRead(context.control))
            {
                return;
            }

            _pressed = true;
            _events.IsPressed = true;
            _events.ButtonDownEventSource.CallDefault();
            if (_pressed && _aggregate != null)
            {
                _aggregate.ButtonDownEventSource.CallDefault();
            }
        }

        // PORTED_RVA: 0x4a866b4
        private void OnReleased(global::UnityEngine.InputSystem.InputAction.CallbackContext context)
        {
            if (!_pressed)
            {
                return;
            }

            if (!context.control.device.added || !context.control.device.enabled)
            {
                Cancel();
                return;
            }

            _pressed = false;
            _events.IsPressed = false;
            _events.ButtonUpEventSource.CallDefault();
            if (_aggregate != null)
            {
                _aggregate.ButtonUpEventSource.CallDefault();
            }
        }

        // PORTED_RVA: 0x4a86768
        public void Cancel()
        {
            if (!_pressed)
            {
                return;
            }

            _pressed = false;
            _events.IsPressed = false;
            _events.ButtonCanceledEventSource.CallDefault();
            if (_aggregate != null)
            {
                _aggregate.ButtonCanceledEventSource.CallDefault();
            }
        }

        // PORTED_RVA: 0x4a867c0
        public void Dispose()
        {
            Cancel();
            _action.performed -= OnPerformed;
            _action.canceled -= OnReleased;
        }
    }
}

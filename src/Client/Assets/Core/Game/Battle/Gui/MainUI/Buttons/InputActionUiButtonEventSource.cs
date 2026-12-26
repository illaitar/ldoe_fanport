// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.InputActionUiButtonEventSource
using System;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons
{
    public class InputActionUiButtonEventSource : IUiButtonEventSource
    {
        // PORTED_RVA: 0x4d06e00
        // PORTED_RVA: 0x4d06eb0
        public event Action<PointerEventData> Callback;

        // PORTED_RVA: 0x4d06f60
        public void Call(PointerEventData eventData)
        {
            Callback?.Invoke(eventData);
        }

        // PORTED_RVA: 0x4d06f7c
        public void CallDefault(InputAction.CallbackContext context)
        {
            Callback?.Invoke(null);
        }

        // PORTED_RVA: 0x4d06f9c
        public void CallDefault()
        {
            Callback?.Invoke(null);
        }

        // PORTED_RVA: 0x4d06fbc
        public void Dispose()
        {
            Callback = null;
        }

        // PORTED_RVA: 0x4d06fc8
        public InputActionUiButtonEventSource()
        {
        }
    }
}

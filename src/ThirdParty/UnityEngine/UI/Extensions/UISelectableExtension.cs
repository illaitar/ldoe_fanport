// PORTED_CLASS: UnityEngine.UI.Extensions.UISelectableExtension
using System;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace UnityEngine.UI.Extensions
{
    [AddComponentMenu("UI/Extensions/UI Selectable Extension")]
    [RequireComponent(typeof(Selectable))]
    public class UISelectableExtension : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
    {
        [Serializable]
        public class UIButtonEvent : UnityEvent<PointerEventData.InputButton>
        {
            // PORTED_RVA: 0x9580d94
            public UIButtonEvent()
            {
            }
        }

        [Tooltip("Event that fires when a button is initially pressed down")]
        public UIButtonEvent OnButtonPress;
        [Tooltip("Event that fires when a button is released")]
        public UIButtonEvent OnButtonRelease;
        [Tooltip("Event that continually fires while a button is held down")]
        public UIButtonEvent OnButtonHeld;
        private bool _pressed;
        private PointerEventData _heldEventData;

        // PORTED_RVA: 0x9580c20
        void IPointerDownHandler.OnPointerDown(PointerEventData eventData)
        {
            if (OnButtonPress != null)
            {
                OnButtonPress.Invoke(eventData.button);
            }
            _pressed = true;
            _heldEventData = eventData;
        }

        // PORTED_RVA: 0x9580c94
        void IPointerUpHandler.OnPointerUp(PointerEventData eventData)
        {
            if (OnButtonRelease != null)
            {
                OnButtonRelease.Invoke(eventData.button);
            }
            _pressed = false;
            _heldEventData = null;
        }

        // PORTED_RVA: 0x9580d04
        private void Update()
        {
            if (_pressed && OnButtonHeld != null)
            {
                OnButtonHeld.Invoke(_heldEventData.button);
            }
        }

        // PORTED_RVA: 0x9580d74
        public void TestClicked()
        {
        }

        // PORTED_RVA: 0x9580d78
        public void TestPressed()
        {
        }

        // PORTED_RVA: 0x9580d7c
        public void TestReleased()
        {
        }

        // PORTED_RVA: 0x9580d80
        public void TestHold()
        {
        }

        // PORTED_RVA: 0x9580d84
        private void OnDisable()
        {
            _pressed = false;
        }

        // PORTED_RVA: 0x9580d8c
        public UISelectableExtension()
        {
        }
    }
}

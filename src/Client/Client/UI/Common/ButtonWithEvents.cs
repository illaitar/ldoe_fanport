using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Client.UI.Common
{
    public class ButtonWithEvents : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
    {
        [SerializeField]
        private Button _targetButton;

        // PORTED_RVA: 0x48eb6c8
        // PORTED_RVA: 0x48eb778
        public event Action<PointerEventData> PointerDown;

        // PORTED_RVA: 0x48eb828
        // PORTED_RVA: 0x48eb8d8
        public event Action<PointerEventData> PointerUp;

        // PORTED_RVA: 0x48eb988
        public void OnPointerDown(PointerEventData eventData)
        {
            PointerDown?.Invoke(eventData);
        }

        // PORTED_RVA: 0x48eb9a4
        public void OnPointerUp(PointerEventData eventData)
        {
            PointerUp?.Invoke(eventData);
        }

        // PORTED_RVA: 0x48eb9c0
        public ButtonWithEvents()
        {
        }
    }
}

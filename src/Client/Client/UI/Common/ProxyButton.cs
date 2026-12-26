using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Client.UI.Common
{
    [RequireComponent(typeof(Graphic))]
    public sealed class ProxyButton : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler
    {
        [SerializeField]
        private Button _targetButton;

        // PORTED_RVA: 0x48ebfc8
        public void OnPointerEnter(PointerEventData eventData)
        {
            _targetButton.OnPointerEnter(eventData);
        }

        // PORTED_RVA: 0x48ebfe8
        public void OnPointerExit(PointerEventData eventData)
        {
            _targetButton.OnPointerExit(eventData);
        }

        // PORTED_RVA: 0x48ec008
        public void OnPointerDown(PointerEventData eventData)
        {
            _targetButton.OnPointerDown(eventData);
        }

        // PORTED_RVA: 0x48ec028
        public void OnPointerUp(PointerEventData eventData)
        {
            _targetButton.OnPointerUp(eventData);
        }

        // PORTED_RVA: 0x48ec048
        public void OnPointerClick(PointerEventData eventData)
        {
            _targetButton.OnPointerClick(eventData);
        }

        // PORTED_RVA: 0x48ec068
        public ProxyButton()
        {
        }
    }
}

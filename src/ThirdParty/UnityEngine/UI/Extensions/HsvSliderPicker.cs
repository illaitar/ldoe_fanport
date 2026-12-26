// PORTED_CLASS: UnityEngine.UI.Extensions.HsvSliderPicker
using UnityEngine.EventSystems;

namespace UnityEngine.UI.Extensions
{
    public class HsvSliderPicker : MonoBehaviour, IDragHandler, IEventSystemHandler, IPointerDownHandler
    {
        public HSVPicker picker;

        // PORTED_RVA: 0x9564bac
        private void PlacePointer(PointerEventData eventData)
        {
            Vector2 vector = new Vector2(eventData.position.x - picker.hsvSlider.rectTransform.position.x, picker.hsvSlider.rectTransform.position.y - eventData.position.y);
            vector.y /= picker.hsvSlider.rectTransform.rect.height * picker.hsvSlider.gameObject.transform.lossyScale.y;
            vector.y = Mathf.Clamp(vector.y, 0f, 1f);
            picker.MovePointer(vector.y);
        }

        // PORTED_RVA: 0x9564cf0
        public void OnDrag(PointerEventData eventData)
        {
            PlacePointer(eventData);
        }

        // PORTED_RVA: 0x9564cf4
        public void OnPointerDown(PointerEventData eventData)
        {
            PlacePointer(eventData);
        }

        // PORTED_RVA: 0x9564cf8
        public HsvSliderPicker()
        {
        }
    }
}

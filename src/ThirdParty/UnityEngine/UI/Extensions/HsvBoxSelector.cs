// PORTED_CLASS: UnityEngine.UI.Extensions.HsvBoxSelector
using UnityEngine.EventSystems;

namespace UnityEngine.UI.Extensions
{
    public class HsvBoxSelector : MonoBehaviour, IDragHandler, IEventSystemHandler, IPointerDownHandler
    {
        public HSVPicker picker;

        // PORTED_RVA: 0x956496c
        private void PlaceCursor(PointerEventData eventData)
        {
            Vector2 vector = new Vector2(eventData.position.x - picker.hsvImage.rectTransform.position.x, picker.hsvImage.rectTransform.rect.height * picker.hsvImage.transform.lossyScale.y - (picker.hsvImage.rectTransform.position.y - eventData.position.y));
            vector.x /= picker.hsvImage.rectTransform.rect.width * picker.hsvImage.transform.lossyScale.x;
            vector.y /= picker.hsvImage.rectTransform.rect.height * picker.hsvImage.transform.lossyScale.y;
            vector.x = Mathf.Clamp(vector.x, 0f, 0.9999f);
            vector.y = Mathf.Clamp(vector.y, 0f, 0.9999f);
            picker.MoveCursor(vector.x, vector.y);
        }

        // PORTED_RVA: 0x9564b9c
        public void OnDrag(PointerEventData eventData)
        {
            PlaceCursor(eventData);
        }

        // PORTED_RVA: 0x9564ba0
        public void OnPointerDown(PointerEventData eventData)
        {
            PlaceCursor(eventData);
        }

        // PORTED_RVA: 0x9564ba4
        public HsvBoxSelector()
        {
        }
    }
}

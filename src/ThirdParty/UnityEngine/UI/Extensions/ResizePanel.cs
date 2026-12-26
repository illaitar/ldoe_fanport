// PORTED_CLASS: UnityEngine.UI.Extensions.ResizePanel
using UnityEngine.EventSystems;

namespace UnityEngine.UI.Extensions
{
    [AddComponentMenu("UI/Extensions/RescalePanels/ResizePanel")]
    public class ResizePanel : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IDragHandler
    {
        public Vector2 minSize;
        public Vector2 maxSize;
        private RectTransform rectTransform;
        private Vector2 currentPointerPosition;
        private Vector2 previousPointerPosition;
        private float ratio;

        // PORTED_RVA: 0x9573634
        private void Awake()
        {
            rectTransform = transform.parent.GetComponent<RectTransform>();
            float width = rectTransform.rect.width;
            float height = rectTransform.rect.height;
            ratio = height / width;
            minSize = new Vector2(0.1f * width, 0.1f * height);
            maxSize = new Vector2(10f * width, 10f * height);
        }

        // PORTED_RVA: 0x9573724
        public void OnPointerDown(PointerEventData data)
        {
            rectTransform.SetAsLastSibling();
            RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, data.position, data.pressEventCamera, out previousPointerPosition);
        }

        // PORTED_RVA: 0x95737d8
        public void OnDrag(PointerEventData data)
        {
            if (!(rectTransform == null))
            {
                Vector2 sizeDelta = rectTransform.sizeDelta;
                RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, data.position, data.pressEventCamera, out currentPointerPosition);
                Vector2 vector = currentPointerPosition - previousPointerPosition;
                sizeDelta += new Vector2(vector.x, ratio * vector.x);
                sizeDelta = new Vector2(Mathf.Clamp(sizeDelta.x, minSize.x, maxSize.x), Mathf.Clamp(sizeDelta.y, minSize.y, maxSize.y));
                rectTransform.sizeDelta = sizeDelta;
                previousPointerPosition = currentPointerPosition;
            }
        }

        // PORTED_RVA: 0x957392c
        public ResizePanel()
        {
        }
    }
}

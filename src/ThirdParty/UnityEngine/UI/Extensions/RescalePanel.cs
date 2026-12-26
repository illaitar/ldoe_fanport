// PORTED_CLASS: UnityEngine.UI.Extensions.RescalePanel
using UnityEngine.EventSystems;

namespace UnityEngine.UI.Extensions
{
    [AddComponentMenu("UI/Extensions/RescalePanels/RescalePanel")]
    public class RescalePanel : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IDragHandler
    {
        public Vector2 minSize;
        public Vector2 maxSize;
        private RectTransform rectTransform;
        private Transform goTransform;
        private Vector2 currentPointerPosition;
        private Vector2 previousPointerPosition;
        private RectTransform thisRectTransform;
        private Vector2 sizeDelta;

        // PORTED_RVA: 0x957330c
        private void Awake()
        {
            rectTransform = transform.parent.GetComponent<RectTransform>();
            goTransform = transform.parent;
            thisRectTransform = GetComponent<RectTransform>();
            sizeDelta = thisRectTransform.sizeDelta;
        }

        // PORTED_RVA: 0x95733e0
        public void OnPointerDown(PointerEventData data)
        {
            rectTransform.SetAsLastSibling();
            RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, data.position, data.pressEventCamera, out previousPointerPosition);
        }

        // PORTED_RVA: 0x9573494
        public void OnDrag(PointerEventData data)
        {
            if (!(rectTransform == null))
            {
                Vector3 localScale = goTransform.localScale;
                RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, data.position, data.pressEventCamera, out currentPointerPosition);
                Vector2 vector = currentPointerPosition - previousPointerPosition;
                localScale += new Vector3((0f - vector.y) * 0.001f, (0f - vector.y) * 0.001f, 0f);
                localScale = new Vector3(Mathf.Clamp(localScale.x, minSize.x, maxSize.x), Mathf.Clamp(localScale.y, minSize.y, maxSize.y), 1f);
                goTransform.localScale = localScale;
                previousPointerPosition = currentPointerPosition;
                float num = sizeDelta.x / goTransform.localScale.x;
                Vector2 vector2 = new Vector2(num, num);
                thisRectTransform.sizeDelta = vector2;
            }
        }

        // PORTED_RVA: 0x957362c
        public RescalePanel()
        {
        }
    }
}

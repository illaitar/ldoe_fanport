// PORTED_CLASS: UnityEngine.UI.Extensions.UIWindowBase
using System;
using UnityEngine.EventSystems;

namespace UnityEngine.UI.Extensions
{
    [RequireComponent(typeof(RectTransform))]
    [AddComponentMenu("UI/Extensions/UI Window Base")]
    public class UIWindowBase : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
    {
        private RectTransform m_transform;
        private bool _isDragging;
        public static bool ResetCoords;
        private Vector3 m_originalCoods = Vector3.zero;
        private Canvas m_canvas;
        private RectTransform m_canvasRectTransform;
        public int KeepWindowInCanvas = 5;

        // PORTED_RVA: 0x9577440
        private void Start()
        {
            m_transform = GetComponent<RectTransform>();
            m_originalCoods = m_transform.position;
            m_canvas = GetComponentInParent<Canvas>();
            m_canvasRectTransform = m_canvas.GetComponent<RectTransform>();
        }

        // PORTED_RVA: 0x957750c
        private void Update()
        {
            if (ResetCoords)
            {
                resetCoordinatePosition();
            }
        }

        // PORTED_RVA: 0x95775d4
        public void OnDrag(PointerEventData eventData)
        {
            if (_isDragging)
            {
                Vector3 vector = ScreenToCanvas(eventData.position) - ScreenToCanvas(eventData.position - eventData.delta);
                m_transform.localPosition += vector;
            }
        }

        // PORTED_RVA: 0x9577ac4
        public void OnBeginDrag(PointerEventData eventData)
        {
            if (!(eventData.pointerCurrentRaycast.gameObject == null) && eventData.pointerCurrentRaycast.gameObject.name == name)
            {
                _isDragging = true;
            }
        }

        // PORTED_RVA: 0x9577b74
        public void OnEndDrag(PointerEventData eventData)
        {
            _isDragging = false;
        }

        // PORTED_RVA: 0x957756c
        private void resetCoordinatePosition()
        {
            m_transform.position = m_originalCoods;
            ResetCoords = false;
        }

        // PORTED_RVA: 0x9577698
        private Vector3 ScreenToCanvas(Vector3 screenPosition)
        {
            Vector2 sizeDelta = m_canvasRectTransform.sizeDelta;
            Vector3 result;
            Vector2 vector;
            Vector2 vector2;
            if (m_canvas.renderMode == RenderMode.ScreenSpaceOverlay || (m_canvas.renderMode == RenderMode.ScreenSpaceCamera && m_canvas.worldCamera == null))
            {
                result = screenPosition;
                vector = Vector2.zero;
                vector2 = sizeDelta;
            }
            else
            {
                Ray ray = m_canvas.worldCamera.ScreenPointToRay(screenPosition);
                float enter;
                if (!new Plane(m_canvasRectTransform.forward, m_canvasRectTransform.position).Raycast(ray, out enter))
                {
                    throw new Exception("Is it practically possible?");
                }
                Vector3 position = ray.origin + ray.direction * enter;
                result = m_canvasRectTransform.InverseTransformPoint(position);
                vector = -Vector2.Scale(sizeDelta, m_canvasRectTransform.pivot);
                vector2 = Vector2.Scale(sizeDelta, Vector2.one - m_canvasRectTransform.pivot);
            }
            result.x = Mathf.Clamp(result.x, vector.x + (float)KeepWindowInCanvas, vector2.x - (float)KeepWindowInCanvas);
            result.y = Mathf.Clamp(result.y, vector.y + (float)KeepWindowInCanvas, vector2.y - (float)KeepWindowInCanvas);
            return result;
        }

        // PORTED_RVA: 0x9577b7c
        public UIWindowBase()
        {
        }
    }
}

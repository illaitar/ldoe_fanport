// PORTED_CLASS: UnityEngine.UI.Extensions.BoundTooltipTrigger
using UnityEngine.EventSystems;

namespace UnityEngine.UI.Extensions
{
    [AddComponentMenu("UI/Extensions/Bound Tooltip/Tooltip Trigger")]
    public class BoundTooltipTrigger : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
    {
        [TextArea]
        public string text;

        public bool useMousePosition;

        public Vector3 offset;

        // PORTED_RVA: 0x95762e0
        public void OnPointerEnter(PointerEventData eventData)
        {
            if (useMousePosition)
            {
                StartHover(new Vector3(eventData.position.x, eventData.position.y, 0f));
            }
            else
            {
                StartHover(transform.position + offset);
            }
        }

        // PORTED_RVA: 0x9576388
        public void OnSelect(BaseEventData eventData)
        {
            StartHover(transform.position);
        }

        // PORTED_RVA: 0x95763b4
        public void OnPointerExit(PointerEventData eventData)
        {
            StopHover();
        }

        // PORTED_RVA: 0x95763d0
        public void OnDeselect(BaseEventData eventData)
        {
            StopHover();
        }

        // PORTED_RVA: 0x9576340
        private void StartHover(Vector3 position)
        {
            BoundTooltipItem.Instance.ShowTooltip(text, position);
        }

        // PORTED_RVA: 0x95763b8
        private void StopHover()
        {
            BoundTooltipItem.Instance.HideTooltip();
        }

        // PORTED_RVA: 0x95763d4
        public BoundTooltipTrigger()
        {
        }
    }
}

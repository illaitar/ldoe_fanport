// PORTED_CLASS: UnityEngine.UI.ReturnKeyTriggersButton
using UnityEngine.EventSystems;

namespace UnityEngine.UI
{
    [RequireComponent(typeof(InputField))]
    [AddComponentMenu("UI/Extensions/Return Key Trigger")]
    public class ReturnKeyTriggersButton : MonoBehaviour, ISubmitHandler, IEventSystemHandler
    {
        private EventSystem _system;
        public Button button;
        private bool highlight = true;
        public float highlightDuration = 0.2f;

        // PORTED_RVA: 0x95521f4
        private void Start()
        {
            _system = EventSystem.current;
        }

        // PORTED_RVA: 0x9552258
        private void RemoveHighlight()
        {
            button.OnPointerExit(new PointerEventData(_system));
        }

        // PORTED_RVA: 0x95522d8
        public void OnSubmit(BaseEventData eventData)
        {
            if (highlight)
            {
                button.OnPointerEnter(new PointerEventData(_system));
            }
            button.OnSubmit(new PointerEventData(_system));
            if (highlight)
            {
                Invoke("RemoveHighlight", highlightDuration);
            }
        }

        // PORTED_RVA: 0x95523d8
        public ReturnKeyTriggersButton()
        {
        }
    }
}

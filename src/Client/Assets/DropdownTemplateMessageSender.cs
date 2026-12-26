// PORTED_CLASS: Assets.DropdownTemplateMessageSender
using UnityEngine;
using UnityEngine.Events;

namespace Assets
{
    public class DropdownTemplateMessageSender : MonoBehaviour
    {
        public UnityEvent Created;
        public UnityEvent Destroyed;

        // PORTED_RVA: 0x53c9558
        private void Start()
        {
            Created?.Invoke();
        }

        // PORTED_RVA: 0x53c956c
        private void OnDestroy()
        {
            Destroyed?.Invoke();
        }

        // PORTED_RVA: 0x53c9580
        public DropdownTemplateMessageSender()
        {
        }
    }
}

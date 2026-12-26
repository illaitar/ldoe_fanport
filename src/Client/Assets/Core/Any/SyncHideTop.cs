// PORTED_CLASS: Assets.Core.Any.SyncHideTop
using UnityEngine;

namespace Assets.Core.Any
{
    public class SyncHideTop : MonoBehaviour
    {
        private Renderer[] _rend;

        // PORTED_RVA: 0x532b628
        public void Start()
        {
            _rend = gameObject.GetComponentsInChildren<Renderer>();
            ToggleVisibility(true);
        }

        // PORTED_RVA: 0x532b70c
        public void OnTriggerStay(Collider other)
        {
            ToggleVisibility(false);
        }

        // PORTED_RVA: 0x532b714
        public void OnTriggerExit(Collider other)
        {
            ToggleVisibility(true);
        }

        // PORTED_RVA: 0x532b69c
        private void ToggleVisibility(bool state)
        {
            for (int i = 0; i < _rend.Length; i++)
            {
                _rend[i].enabled = state;
            }
        }

        // PORTED_RVA: 0x532b71c
        public SyncHideTop()
        {
        }
    }
}

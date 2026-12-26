// PORTED_CLASS: Assets.Core.Any.ComponentDisable
using UnityEngine;

namespace Assets.Core.Any
{
    public class ComponentDisable : MonoBehaviour
    {
        // PORTED_RVA: 0x5317bac
        public void Start()
        {
            gameObject.SetActive(false);
        }

        // PORTED_RVA: 0x5317bd0
        [ContextMenu("DisableComponents")]
        private void DisableObjects()
        {
            MonoBehaviour[] behaviours = GetComponentsInChildren<MonoBehaviour>();
            for (int i = 0; i < behaviours.Length; i++)
            {
                behaviours[i].enabled = false;
            }

            Collider[] colliders = GetComponentsInChildren<Collider>();
            for (int i = 0; i < colliders.Length; i++)
            {
                colliders[i].enabled = false;
            }

            Renderer[] renderers = GetComponentsInChildren<Renderer>();
            for (int i = 0; i < renderers.Length; i++)
            {
                renderers[i].enabled = false;
            }
        }

        // PORTED_RVA: 0x5317d44
        public ComponentDisable()
        {
        }
    }
}

// PORTED_CLASS: Assets.Core.Any.TriggerColliderEvent
using System;
using UnityEngine;

namespace Assets.Core.Any
{
    [RequireComponent(typeof(BoxCollider))]
    public class TriggerColliderEvent : MonoBehaviour
    {
        // PORTED_RVA: 0x532e334
        public event Action<Collider> TriggerEnter;

        // PORTED_RVA: 0x532e494
        private void OnTriggerEnter(Collider other)
        {
            TriggerEnter?.Invoke(other);
        }

        // PORTED_RVA: 0x532e4b0
        public TriggerColliderEvent()
        {
        }
    }
}

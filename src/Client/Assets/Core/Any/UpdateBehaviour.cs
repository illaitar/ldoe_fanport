// PORTED_CLASS: Assets.Core.Any.UpdateBehaviour
using System;
using UnityEngine;

namespace Assets.Core.Any
{
    public class UpdateBehaviour : MonoBehaviour
    {
        // PORTED_RVA: 0x532e800
        public event Action OnUpdate;

        // PORTED_RVA: 0x532e938
        private void Update()
        {
            OnUpdate?.Invoke();
        }

        // PORTED_RVA: 0x532e954
        public UpdateBehaviour()
        {
        }
    }
}

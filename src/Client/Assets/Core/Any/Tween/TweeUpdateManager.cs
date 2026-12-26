// PORTED_CLASS: Assets.Core.Any.Tween.TweeUpdateManager
using System;
using UnityEngine;

namespace Assets.Core.Any.Tween
{
    public class TweeUpdateManager : MonoBehaviour
    {
        // PORTED_RVA: 0x53377e4
        public event Action OnLateUpdate;

        // PORTED_RVA: 0x5337c78
        private void LateUpdate()
        {
            OnLateUpdate?.Invoke();
        }

        // PORTED_RVA: 0x5337c94
        public TweeUpdateManager()
        {
        }
    }
}

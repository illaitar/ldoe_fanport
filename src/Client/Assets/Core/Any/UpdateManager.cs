// PORTED_CLASS: Assets.Core.Any.UpdateManager
using System;
using UnityEngine;

namespace Assets.Core.Any
{
    public static class UpdateManager
    {
        // PORTED_RVA: 0x532e95c
        public static event Action OnUpdate;

        // PORTED_RVA: 0x532eacc
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            OnUpdate = null;
        }

        // PORTED_RVA: 0x532eb20
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Init()
        {
            GameObject gameObject = new GameObject("UpdateManager");
            gameObject.hideFlags = HideFlags.HideInHierarchy;
            UnityEngine.Object.DontDestroyOnLoad(gameObject);
            gameObject.AddComponent<UpdateBehaviour>().OnUpdate += Update;
        }

        // PORTED_RVA: 0x532ec50
        private static void Update()
        {
            OnUpdate?.Invoke();
        }
    }
}

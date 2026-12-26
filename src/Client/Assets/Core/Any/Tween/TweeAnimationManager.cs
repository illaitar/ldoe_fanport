// PORTED_CLASS: Assets.Core.Any.Tween.TweeAnimationManager
using System;
using System.Diagnostics;
using UnityEngine;

namespace Assets.Core.Any.Tween
{
    public static class TweeAnimationManager
    {
        private static TweeUpdateManager _instance;

        // PORTED_RVA: 0x53374e0
        public static event Action OnLateUpdate;

        // PORTED_RVA: 0x5337650
        public static void Init()
        {
            if (_instance != null)
            {
                return;
            }
            GameObject go = new GameObject("TweeAnimationManager");
            go.hideFlags = HideFlags.HideInHierarchy;
            UnityEngine.Object.DontDestroyOnLoad(go);
            _instance = go.AddComponent<TweeUpdateManager>();
            _instance.OnLateUpdate += LateUpdate;
        }

        // PORTED_RVA: 0x5337880
        private static void LateUpdate()
        {
            OnLateUpdate?.Invoke();
        }

        // PORTED_RVA: 0x53378e4
        [Conditional("UNITY_EDITOR")]
        private static void AttachToEditor()
        {
            Application.quitting += Dispose;
        }

        // PORTED_RVA: 0x5337984
        [Conditional("UNITY_EDITOR")]
        private static void DetachFromEditor()
        {
            Application.quitting -= Dispose;
        }

        // PORTED_RVA: 0x5337a24
        public static void Dispose()
        {
            if (_instance == null)
            {
                return;
            }
            _instance.OnLateUpdate -= LateUpdate;
            UnityEngine.Object.DestroyImmediate(_instance);
            _instance = null;
            OnLateUpdate = null;
        }

        // PORTED_RVA: 0x5337c10
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            OnLateUpdate = null;
            _instance = null;
        }
    }
}

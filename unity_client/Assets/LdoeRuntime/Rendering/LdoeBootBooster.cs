using System;
using Assets.Core.Manager;
using UnityEngine;
using UnityEngine.Scripting;

namespace Ldoe.Runtime.Rendering
{
    /// <summary>
    /// Accelerates LDOE cold boot & scene transitions by boosting background AssetBundle loading
    /// priority and GPU async upload bandwidth during loading screens, and deferring stop-the-world
    /// GC pauses while deserializing the 35 MB refs.dec file — then cleanly restoring low-latency
    /// gameplay settings once loaded for a razor-flat frametime graph.
    /// </summary>
    public sealed class LdoeBootBooster : MonoBehaviour
    {
        private static LdoeBootBooster _instance;
        private bool _boostActive;
        private bool _gcDeferred;
        private float _bootStartTime;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Bootstrap()
        {
            if (_instance != null) return;
            GameObject go = new GameObject("[LdoeBootBooster]");
            DontDestroyOnLoad(go);
            _instance = go.AddComponent<LdoeBootBooster>();
        }

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
            _bootStartTime = Time.realtimeSinceStartup;
            EnableLoadingBoost(deferGc: true);
        }

        private void OnDestroy()
        {
            DisableLoadingBoost(collectGc: false);
            if (_instance == this) _instance = null;
        }

        private void Update()
        {
            GameManager gm = GameManager.Instance;
            bool isBooting = (gm == null || !gm.LoadCompleted);
            bool isSceneLoading = (gm != null && gm.GameSceneManager != null && gm.GameSceneManager.IsLoading);

            // Safety cap: never keep GC disabled beyond 12s even if something stalls
            if (_gcDeferred && (!isBooting || Time.realtimeSinceStartup - _bootStartTime > 12f))
            {
                RestoreGc(collectNow: true);
            }

            bool wantBoost = isBooting || isSceneLoading;
            if (wantBoost && !_boostActive)
            {
                EnableLoadingBoost(deferGc: false);
            }
            else if (!wantBoost && _boostActive)
            {
                DisableLoadingBoost(collectGc: false);
            }
        }

        private void EnableLoadingBoost(bool deferGc)
        {
            _boostActive = true;
            Application.backgroundLoadingPriority = ThreadPriority.High;
            QualitySettings.asyncUploadTimeSlice = 16;
            QualitySettings.asyncUploadBufferSize = 32;
            QualitySettings.asyncUploadPersistentBuffer = true;

#if !UNITY_EDITOR
            if (deferGc && !_gcDeferred)
            {
                try
                {
                    GarbageCollector.GCMode = GarbageCollector.Mode.Disabled;
                    _gcDeferred = true;
                }
                catch { }
            }
#endif
        }

        private void DisableLoadingBoost(bool collectGc)
        {
            _boostActive = false;
            Application.backgroundLoadingPriority = ThreadPriority.Normal;
            QualitySettings.asyncUploadTimeSlice = 2;
            QualitySettings.asyncUploadBufferSize = 16;
            if (_gcDeferred)
            {
                RestoreGc(collectNow: collectGc);
            }
        }

        private void RestoreGc(bool collectNow)
        {
            _gcDeferred = false;
#if !UNITY_EDITOR
            try
            {
                GarbageCollector.GCMode = GarbageCollector.Mode.Enabled;
                if (collectNow)
                {
                    GC.Collect();
                }
            }
            catch { }
#endif
        }
    }
}

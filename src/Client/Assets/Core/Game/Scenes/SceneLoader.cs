// PORTED_CLASS: Assets.Core.Game.Scenes.SceneLoader
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Assets.Core.Extensions;
using Assets.Core.KefirLogo;
using Assets.Core.Manager;
using Framework.Legacy.Core.Awaiter;
using Models.Unit;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.Exceptions;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

namespace Assets.Core.Game.Scenes
{
    public static class SceneLoader
    {
        private static readonly Dictionary<string, AsyncOperationHandle<SceneInstance>> _loaders = new Dictionary<string, AsyncOperationHandle<SceneInstance>>();

        // PORTED_RVA: 0x48287a4
        public static IEnumerator LoadScenesAsync(IEnumerable<string> names, LoadingScreensManager loadManager)
        {
            string[] sceneNames = names.ToArray();
            int count = sceneNames.Length;
            if (count == 0)
            {
                yield break;
            }

            // LDOE_PATCH: load all additive sub-scenes in parallel instead of serially to overlap I/O & deserialization
            AsyncOperationHandle<SceneInstance>[] handles = new AsyncOperationHandle<SceneInstance>[count];
            for (int i = 0; i < count; i++)
            {
                AsyncOperationHandle<SceneInstance> loader = Addressables.LoadSceneAsync(sceneNames[i], LoadSceneMode.Additive, true, 100);
                _loaders[sceneNames[i]] = loader;
                handles[i] = loader;
            }

            while (true)
            {
                float progressSum = 0f;
                bool allDone = true;
                for (int i = 0; i < count; i++)
                {
                    if (!handles[i].IsDone)
                    {
                        allDone = false;
                        progressSum += handles[i].PercentComplete;
                    }
                    else
                    {
                        progressSum += 1f;
                    }
                }
                loadManager.SetProgress((progressSum / count) * 0.85f);
                if (allDone)
                {
                    break;
                }
                yield return null;
            }
        }

        // PORTED_RVA: 0x4828854
        public static IEnumerator UnloadScenesAsync(IEnumerable<string> names)
        {
            List<AsyncOperationHandle<SceneInstance>> handles = new List<AsyncOperationHandle<SceneInstance>>();
            foreach (string name in names)
            {
                if (_loaders.TryGetValue(name, out AsyncOperationHandle<SceneInstance> loader))
                {
                    _loaders.Remove(name);
                    handles.Add(Addressables.UnloadSceneAsync(loader, true));
                }
            }

            while (handles.Any(unload => !unload.IsDone))
            {
                yield return null;
            }
        }

        // PORTED_RVA: 0x48288e8
        public static async IAwaiter<Unit> LoadStartSceneAsync(float kefirLogoShowTimeout)
        {
            // LDOE_PATCH: skip KefirLogo intro scene completely (faster boot + zero third-party branding)
            AsyncOperationHandle<SceneInstance> startHandle = Addressables.LoadSceneAsync("Start", LoadSceneMode.Single, false, 100);
            await startHandle.Task.ContinueInMainThread();
            ActivateStartSceneAsync(startHandle);
            return Unit.unit;
        }

        // PORTED_RVA: 0x48289b4
        private static void ActivateStartSceneAsync(AsyncOperationHandle<SceneInstance> startSceneLoadHandle)
        {
            if (startSceneLoadHandle.Status != AsyncOperationStatus.Succeeded)
            {
                throw new OperationException("'Start' scene wasn't loaded successfully");
            }

            startSceneLoadHandle.Result.ActivateAsync();
        }

        // PORTED_RVA: 0x4828a90
        private static IAwaiter<Unit> PlayKefirLogoAsync(AsyncOperationHandle<SceneInstance> kefirLogoSceneLoadHandle)
        {
            if (kefirLogoSceneLoadHandle.Status == AsyncOperationStatus.Succeeded && kefirLogoSceneLoadHandle.Result.Scene.IsValid())
            {
                return GetRootKefirLogoPlayerOnScene(kefirLogoSceneLoadHandle.Result.Scene).PlayOnceAsync();
            }

            return CompletedAwaiter.Default<Unit>();
        }

        // PORTED_RVA: 0x4828be8
        private static KefirLogoPlayer GetRootKefirLogoPlayerOnScene(Scene kefirLogoScene)
        {
            GameObject[] roots = kefirLogoScene.GetRootGameObjects();
            for (int i = 0; i < roots.Length; i++)
            {
                if (roots[i].TryGetComponent(out KefirLogoPlayer player))
                {
                    return player;
                }
            }

            return null;
        }

        // PORTED_RVA: 0x4828ca0
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _loaders.Clear();
        }
    }
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Factory;
using Assets.Core.Game.Dialogs;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Game.Scenes;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Scene;
using Assets.Core.Models.Scene.View;
using Framework.Legacy.Core.Awaiter;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;
using Unit = global::Models.Unit.Unit;

namespace Assets.Core.Manager
{
    public class GameSceneManager : MonoManagerBase
    {
        private readonly Dictionary<string, GameSceneModelBase> _sceneModels = new Dictionary<string, GameSceneModelBase>();
        private readonly HashSet<GameSceneModelBase> _loadingScenes = new HashSet<GameSceneModelBase>();
        private readonly Queue<ValueTuple<RequestScene, DateTime>> _sceneLoadings = new Queue<ValueTuple<RequestScene, DateTime>>();
        private readonly YieldInstruction _frameWaiter = new WaitForEndOfFrame();
        private GameManager _manager;
        private RequestScene _currentLoadRequest;
        private IReward _showSceneReward;
        private IReward _hideSceneReward;
        // LDOE_PATCH: periodic cleanup counter for fast high-memory scene switching on iOS/macOS
        private int _highPerfSwitchCount;

        public event Action OnSceneLoaded;
        public event Action OnUnloadScene;

        public GameSceneModelBase CurrentScene { get; private set; }
        public bool IsLoading => (_currentLoadRequest != null && !_currentLoadRequest.IsCompleted) || _sceneLoadings.Count != 0;
        public DateTime StartSwitchLevelTs { get; private set; }

        public GameSceneManager()
        {
        }

        public override IAwaiter<Unit> Init(GameManager manager, IDictionary<string, object> data = default)
        {
            _manager = manager;
            foreach (KeyValuePair<string, GameSceneView> pair in manager.References.SceneViews)
            {
                _sceneModels[pair.Key] = FactoryManager.Factory.Build<GameSceneModelBase>(
                    pair.Value.Type,
                    new object[] { manager, pair.Value });
            }

            _showSceneReward = _manager.References.Rewards["show_scene_reward"].Reward;
            _hideSceneReward = _manager.References.Rewards["hide_scene_reward"].Reward;
            return CompletedAwaiter.Default<Unit>();
        }

        public IAwaiter<bool> SwitchLevel(string id, IDictionary<string, object> param = default)
        {
            RequestScene requestScene = new RequestScene(id, param);
            _sceneLoadings.Enqueue(new ValueTuple<RequestScene, DateTime>(requestScene, DateTime.Now));
            return requestScene;
        }

        private void Update()
        {
            if (_currentLoadRequest == null && _sceneLoadings.Count > 0)
            {
                StartCoroutine(StartSwitchLevel());
            }
        }

        private IEnumerator StartSwitchLevel()
        {
            _manager.Player.ClearStateTriggers();
            bool isLoadingFromStart = CurrentScene == null;
            ValueTuple<RequestScene, DateTime> queued = _sceneLoadings.Dequeue();
            _currentLoadRequest = queued.Item1;
            _manager.LocationsManager.FreeNonSerializableLocations();

            // LDOE_PATCH: enable high-performance scene switching on iPhone/macOS (>= 3.3 GB RAM) instead of Editor-only
            if (!SystemRequirementHelper.LowMemory())
            {
                yield return SwitchLevelHighPerformance(_currentLoadRequest);
            }
            else
            {
                yield return SwitchLevelLowPerformance(_currentLoadRequest);
            }

            _manager.AnalyticsManager.SendSceneLoadTime(
                isLoadingFromStart,
                queued.Item2,
                _manager.LocationsManager.Current?.Id,
                _manager.LocationsManager.LastVisitedLocation?.Id);
            _currentLoadRequest = null;
        }

        private bool IsExtraLargeLocation()
        {
            GlobalMapLocationDescription mapLocation = _manager.Player.GlobalMapMovement.GlobalMapLocationDescription;
            if (mapLocation == null)
            {
                return false;
            }

            string locationId = mapLocation.Levels[_manager.Player.GlobalMapMovement.CurrentLevel].Id;
            return _manager.References.LocationsView[locationId].ExtraLargeLocation;
        }

        private IEnumerator SwitchLevelLowPerformance(RequestScene requestScene)
        {
            GameSceneModelBase prevScene = CurrentScene;
            string sceneId = requestScene.Id;
            StartSwitchLevelTs = DateTime.Now;

            yield return _manager.LoadingScreensManager.ShowLoaderPreview().WaitByRoutine();

            if (!string.IsNullOrEmpty(sceneId))
            {
                CurrentScene = _sceneModels[sceneId];
                CurrentScene.SetParam(requestScene.Param);
            }

            if (prevScene != null)
            {
                prevScene.Dispose();
                _showSceneReward.Award(_manager.Player);
                IEnumerable<GameSceneModelBase> unloadScenes = GetSceneModels(
                    prevScene.SceneUnloadResolver.GetUnloadSceneIds(prevScene, string.IsNullOrEmpty(sceneId) ? null : CurrentScene));
                OnScenesUnload(unloadScenes);
                yield return SceneLoader.UnloadScenesAsync(GetSceneNames(unloadScenes));
                TextPool.SceneUnload();
                UiToolkitPreviewRigPool.SceneUnload();
                yield return Saving();
            }

            LightmapSettings.lightmaps = Array.Empty<LightmapData>();

            bool lowMemory = SystemRequirementHelper.LowMemory();
            _manager.LoadManager.GetLoader(LoaderType.Other).ReleaseAll();
            _manager.LoadManager.GetLoader(LoaderType.Generators).ReleaseAll();
            _manager.LoadManager.GetLoader(LoaderType.Shop).ReleaseOnlyUnused();
            _manager.LoadManager.GetLoader(LoaderType.DynamicSprites).ReleaseOnlyUnused();
            if (lowMemory || string.IsNullOrEmpty(sceneId))
            {
                _manager.LoadManager.GetLoader(LoaderType.Music).ReleaseAll();
                _manager.LoadManager.GetLoader(LoaderType.Audio).ReleaseAll();
                _manager.LoadManager.GetLoader(LoaderType.Sfx).ReleaseAll();
                _manager.LoadManager.GetLoader(LoaderType.Shaders).ReleaseAll();
                _manager.LoadManager.GetLoader(LoaderType.Character).ReleaseAll();
                _manager.LoadManager.GetLoader(LoaderType.Builder).ReleaseAll();
            }

            if (prevScene != null)
            {
                yield return UnloadUnusedAssets("SwitchLevelLowPerformance.ReleaseAll");
                if (lowMemory)
                {
                    yield return GarbageCollect();
                }
            }

            if (string.IsNullOrEmpty(sceneId))
            {
                CurrentScene = null;
                requestScene.Complete(false);
                OnUnloadScene?.Invoke();
                yield break;
            }

            List<GameSceneModelBase> loadScenes = GetSceneModelsForLoad(CurrentScene.SceneModelIDs);
            yield return SceneLoader.LoadScenesAsync(GetSceneNames(loadScenes), _manager.LoadingScreensManager);
            OnScenesLoad(loadScenes);
            _hideSceneReward.Award(_manager.Player);
            yield return CurrentScene.Show();
            yield return ShowCompleteRoutine(requestScene);
        }

        private IEnumerator SwitchLevelHighPerformance(RequestScene requestScene)
        {
            GameSceneModelBase prevScene = CurrentScene;
            string sceneId = requestScene.Id;
            StartSwitchLevelTs = DateTime.Now;
            Stopwatch watch = Stopwatch.StartNew();
            Stopwatch.StartNew();

            yield return _manager.LoadingScreensManager.ShowLoaderPreview().WaitByRoutine();
            LogSwitchLevelPhase(watch, null);

            if (!string.IsNullOrEmpty(sceneId))
            {
                CurrentScene = _sceneModels[sceneId];
                CurrentScene.SetParam(requestScene.Param);
            }

            if (prevScene != null)
            {
                prevScene.Dispose();
                _showSceneReward.Award(_manager.Player);
                IEnumerable<GameSceneModelBase> unloadScenes = GetSceneModels(
                    prevScene.SceneUnloadResolver.GetUnloadSceneIds(prevScene, string.IsNullOrEmpty(sceneId) ? null : CurrentScene));
                OnScenesUnload(unloadScenes);
                yield return SceneLoader.UnloadScenesAsync(GetSceneNames(unloadScenes));
                TextPool.SceneUnload();
                UiToolkitPreviewRigPool.SceneUnload();
                yield return Saving();
                LogSwitchLevelPhase(watch, null);
            }

            LightmapSettings.lightmaps = Array.Empty<LightmapData>();
            LogSwitchLevelPhase(watch, null);

            _manager.LoadManager.GetLoader(LoaderType.Other).ReleaseAll();
            _manager.LoadManager.GetLoader(LoaderType.Shop).ReleaseOnlyUnused();
            _manager.LoadManager.GetLoader(LoaderType.DynamicSprites).ReleaseOnlyUnused();
            _manager.LoadManager.GetLoader(LoaderType.Generators).ReleaseAll();
            if (string.IsNullOrEmpty(sceneId))
            {
                _manager.LoadManager.GetLoader(LoaderType.Music).ReleaseAll();
                _manager.LoadManager.GetLoader(LoaderType.Audio).ReleaseAll();
                _manager.LoadManager.GetLoader(LoaderType.Sfx).ReleaseAll();
                _manager.LoadManager.GetLoader(LoaderType.Shaders).ReleaseAll();
                _manager.LoadManager.GetLoader(LoaderType.Character).ReleaseAll();
                _manager.LoadManager.GetLoader(LoaderType.Builder).ReleaseAll();
            }
            LogSwitchLevelPhase(watch, null);

            if (prevScene != null)
            {
                _highPerfSwitchCount++;
                // LDOE_PATCH: run Resources.UnloadUnusedAssets every 5th switch or on extra-large locations to keep iOS memory bounded without stalling every transition
                if (_highPerfSwitchCount >= 5 || IsExtraLargeLocation())
                {
                    _highPerfSwitchCount = 0;
                    yield return UnloadUnusedAssets("SwitchLevelHighPerformance.Periodic");
                }
            }

            if (string.IsNullOrEmpty(sceneId))
            {
                CurrentScene = null;
                requestScene.Complete(false);
                OnUnloadScene?.Invoke();
                yield break;
            }

            List<GameSceneModelBase> loadScenes = GetSceneModelsForLoad(CurrentScene.SceneModelIDs);
            yield return SceneLoader.LoadScenesAsync(GetSceneNames(loadScenes), _manager.LoadingScreensManager);
            LogSwitchLevelPhase(watch, null);
            OnScenesLoad(loadScenes);
            LogSwitchLevelPhase(watch, null);
            _hideSceneReward.Award(_manager.Player);
            yield return CurrentScene.Show();
            LogSwitchLevelPhase(watch, null);
            yield return ShowCompleteRoutine(requestScene);
            LogSwitchLevelPhase(watch, null);
        }

        private static void LogSwitchLevelPhase(Stopwatch watch, string phase)
        {
            watch.Restart();
        }

        private IEnumerator Saving()
        {
            CryptoManager.SetForcedSave();
            while (!CryptoManager.Locked && (CryptoManager.Dirty || _manager.CryptoManager.SaveInProgress))
            {
                yield return null;
            }
        }

        private IEnumerator GarbageCollect()
        {
            yield return GCHelper.CollectGeneration(2, "GameSceneManager.GarbageCollect", true, true);
        }

        private IEnumerator UnloadUnusedAssetsAndCollect(string reason)
        {
            yield return WaitForResourceCleanupSafePoint(reason);
            yield return GarbageCollect();
            yield return UnloadUnusedAssets(reason);
            yield return GarbageCollect();
        }

        private IEnumerator UnloadUnusedAssets(string reason)
        {
            yield return GCHelper.UnloadUnusedAssets(reason, false, false);
        }

        private IEnumerator WaitForResourceCleanupSafePoint(string reason)
        {
            bool waited = false;
            while (Platform.CurrentEnvironment == Platform.Environment.Runtime && !Application.isBatchMode && !Application.isFocused)
            {
                if (!waited)
                {
                    waited = true;
                }

                yield return Application.isBatchMode ? null : _frameWaiter;
            }

            yield return Application.isBatchMode ? null : _frameWaiter;
        }

        private IEnumerator ShowCompleteRoutine(RequestScene requestScene)
        {
            if (Platform.CurrentEnvironment == Platform.Environment.Runtime && SystemRequirementHelper.LowMemory())
            {
                yield return GarbageCollect();
            }

            OnSceneLoaded?.Invoke();
            // LDOE_PATCH: single frame handoff instead of double frame stall
            yield return Application.isBatchMode ? null : _frameWaiter;
            _manager.LoadingScreensManager.Hide();
            requestScene.Complete(true);
        }

        public IAwaiter<bool> UnloadScene()
        {
            _sceneLoadings.Clear();
            RequestScene requestScene = new RequestScene(string.Empty, null);
            _sceneLoadings.Enqueue(new ValueTuple<RequestScene, DateTime>(requestScene, DateTime.Now));
            return requestScene;
        }

        private IEnumerable<GameSceneModelBase> GetSceneModels(ICollection<string> sceneIds)
        {
            return sceneIds.Select(sceneId => _sceneModels[sceneId]);
        }

        private List<GameSceneModelBase> GetSceneModelsForLoad(List<string> sceneIds)
        {
            List<GameSceneModelBase> result = new List<GameSceneModelBase>();
            for (int i = 0; i < sceneIds.Count; i++)
            {
                GameSceneModelBase sceneModel = _sceneModels[sceneIds[i]];
                if (!_loadingScenes.Contains(sceneModel))
                {
                    result.Add(sceneModel);
                }
            }

            return result;
        }

        private IEnumerable<string> GetSceneNames(IEnumerable<GameSceneModelBase> sceneModels)
        {
            return sceneModels.Select(scene => scene.GetSceneName());
        }

        private void OnScenesLoad(List<GameSceneModelBase> scenes)
        {
            for (int i = 0; i < scenes.Count; i++)
            {
                GameSceneModelBase scene = scenes[i];
                scene.GetSceneController().OnSceneLoad(_manager, scene.GetSceneName());
                _loadingScenes.Add(scene);
            }
        }

        private void OnScenesUnload(IEnumerable<GameSceneModelBase> scenes)
        {
            foreach (GameSceneModelBase scene in scenes)
            {
                scene.GetSceneController().OnSceneUnload();
                _loadingScenes.Remove(scene);
            }
        }

        public override void Dispose()
        {
            StopAllCoroutines();
            if (_manager != null && !_manager.IsQuitting)
            {
                foreach (KeyValuePair<string, GameSceneModelBase> pair in _sceneModels)
                {
                    pair.Value.Dispose();
                }
            }

            _sceneModels.Clear();
            CurrentScene = null;
        }
    }
}

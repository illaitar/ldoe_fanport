using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Assets.Core.Any;
using Assets.Core.Game.Battle;
using Assets.Core.Game.GlobalMap;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Users;
using LdoeCustom.Hooks;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Ldoe.Tests.Harness
{
    public sealed class LogScope : IDisposable
    {
        public readonly List<string> Exceptions = new List<string>();
        public readonly List<string> Errors = new List<string>();
        private bool _disposed;

        public LogScope()
        {
            Application.logMessageReceived += OnLog;
        }

        private void OnLog(string condition, string stackTrace, LogType type)
        {
            if (stackTrace != null && stackTrace.Contains("UnityEditor.Search.SearchDatabase"))
            {
                return;
            }

            if (type == LogType.Exception)
            {
                string firstFrame = string.Empty;
                if (!string.IsNullOrEmpty(stackTrace))
                {
                    int nl = stackTrace.IndexOf('\n');
                    firstFrame = nl >= 0 ? stackTrace.Substring(0, nl) : stackTrace;
                }
                Exceptions.Add($"{condition} | {firstFrame}");
            }
            else if (type == LogType.Error)
            {
                Errors.Add(condition);
            }
        }

        public void AssertClean(string context)
        {
            if (Exceptions.Count > 0 || Errors.Count > 0)
            {
                Assert.Fail(
                    $"[{context}] Captured {Exceptions.Count} exception(s) and {Errors.Count} error(s):\n" +
                    string.Join("\n", Exceptions) + "\n" + string.Join("\n", Errors));
            }
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            Application.logMessageReceived -= OnLog;
        }
    }

    public static class LdoeTestSession
    {
        private static string _tempSaveDir;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _tempSaveDir = null;
        }

        public static GameManager GM => GameManager.Instance;
        public static string TempSaveDir => _tempSaveDir;

        public static string CurrentSceneId => GM?.GameSceneManager?.CurrentScene?.View?.Id;

        public static BattleController CurrentBattle =>
            UnityEngine.Object.FindFirstObjectByType<BattleController>();

        public static GlobalMapController CurrentGlobalMap =>
            UnityEngine.Object.FindFirstObjectByType<GlobalMapController>();

        public static IEnumerator EnsureBooted(string initialLocationId = "Base_01", int initialLevel = 0, float timeoutSec = 90f)
        {
            if (GM != null && GM.LoadCompleted)
            {
                yield return WaitForSceneIdle(timeoutSec);
                yield break;
            }

            Environment.SetEnvironmentVariable("LDOE_FILE_LOG", "1");
            _tempSaveDir = Path.Combine(ReportArtifacts.RunDir, "sandbox_save");
            Directory.CreateDirectory(_tempSaveDir);

            string presetName = Environment.GetEnvironmentVariable("LDOE_SAVE_PRESET");
            if (!string.IsNullOrWhiteSpace(presetName))
            {
                CopySavePresetIfPresent(presetName.Trim(), _tempSaveDir);
            }

            DevBootConfig.Configure(
                saveDirOverride: _tempSaveDir,
                startLocationId: initialLocationId,
                startLevel: initialLevel,
                skipCustomization: true,
                freshLocation: false);

            RuntimeFileLogger.Init();

            AsyncOperation op = SceneManager.LoadSceneAsync("Assets/Scenes/Start.unity", LoadSceneMode.Single);
            while (op != null && !op.isDone)
            {
                yield return null;
            }

            float deadline = Time.realtimeSinceStartup + timeoutSec;
            while (Time.realtimeSinceStartup < deadline)
            {
                if (GM != null && GM.LoadCompleted && !GM.GameSceneManager.IsLoading && !string.IsNullOrEmpty(CurrentSceneId))
                {
                    yield return null;
                    yield return null;
                    yield break;
                }
                yield return null;
            }

            Assert.Fail($"[LdoeTestSession] Timed out booting Start.unity after {timeoutSec:F0}s (gm={GM != null}, loadCompleted={GM?.LoadCompleted}, scene={CurrentSceneId})");
        }

        public static IEnumerator WaitForSceneIdle(float timeoutSec = 25f)
        {
            float deadline = Time.realtimeSinceStartup + timeoutSec;
            while (Time.realtimeSinceStartup < deadline)
            {
                if (GM != null && GM.GameSceneManager != null && !GM.GameSceneManager.IsLoading && !string.IsNullOrEmpty(CurrentSceneId))
                {
                    yield return null;
                    yield break;
                }
                yield return null;
            }
            Assert.Fail($"[LdoeTestSession] Timed out waiting for scene idle (scene='{CurrentSceneId}', loading={GM?.GameSceneManager?.IsLoading})");
        }

        public static IEnumerator EnterGlobalMap(float timeoutSec = 25f)
        {
            Assert.IsNotNull(GM, "GameManager not booted");
            if (CurrentSceneId == "global_map" && !GM.GameSceneManager.IsLoading)
            {
                yield return new WaitForSecondsRealtime(0.3f);
                yield break;
            }

            CloseDialogs();
            GM.GameSceneManager.SwitchLevel("global_map");
            yield return WaitForScene("global_map", timeoutSec);
            yield return new WaitForSecondsRealtime(0.4f);
        }

        public static string ResolveLocationId(string locationId)
        {
            if (string.IsNullOrWhiteSpace(locationId) || GM == null)
            {
                return locationId;
            }
            var locs = GM.References.GlobalMaps["0"].Locations;
            if (locs.ContainsKey(locationId))
            {
                return locationId;
            }
            if (string.Equals(locationId, "Base_01", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(locationId, "home", StringComparison.OrdinalIgnoreCase))
            {
                return GM.Player.GlobalMapMovement.HomeLocationId;
            }
            return locationId;
        }

        public static IEnumerator WaitUntil(Func<bool> predicate, float timeoutSec, string description)
        {
            float deadline = Time.realtimeSinceStartup + timeoutSec;
            while (Time.realtimeSinceStartup < deadline)
            {
                if (predicate())
                {
                    yield break;
                }
                yield return null;
            }
            Assert.Fail($"[LdoeTestSession] Timed out after {timeoutSec:F1}s waiting for: {description}");
        }

        public static IEnumerator ResetForTest()
        {
            if (GM == null || !GM.LoadCompleted)
            {
                yield break;
            }

            CloseDialogs();
            BattleController bc = CurrentBattle;
            if (bc != null && bc.BuilderController != null && bc.BuilderController.BuilderMode)
            {
                bc.BuilderController.ChangeBuilderMode(false);
                yield return null;
            }

            var ch = GM.Player?.Character;
            if (ch != null)
            {
                if (ch.IsDead)
                {
                    GM.Player.ReviveCharacter();
                }
                ch.Stats?["health"]?.SetAmount(100.0);
                ch.Stats?["hunger"]?.SetAmount(100.0);
                ch.Stats?["thirst"]?.SetAmount(100.0);
            }

            yield return WaitForSaveIdle();
        }

        public static IEnumerator WaitForSaveIdle(float timeoutSec = 5f)
        {
            float deadline = Time.realtimeSinceStartup + timeoutSec;
            while (GM?.CryptoManager != null && GM.CryptoManager.SaveInProgress && Time.realtimeSinceStartup < deadline)
            {
                yield return null;
            }
        }

        public static IEnumerator EnterLocation(string locationId, int level = 0, bool fresh = true, float timeoutSec = 30f)
        {
            Assert.IsNotNull(GM, "GameManager not booted");
            if (string.Equals(locationId, "global_map", StringComparison.OrdinalIgnoreCase))
            {
                yield return EnterGlobalMap(timeoutSec);
                yield break;
            }

            string resolvedId = ResolveLocationId(locationId);
            GlobalMapDescription gmDesc = GM.References.GlobalMaps["0"];
            Assert.IsTrue(
                gmDesc.Locations.TryGetValue(resolvedId, out GlobalMapLocationDescription locDesc),
                $"[LdoeTestSession] Unknown locationId '{locationId}' (resolved='{resolvedId}') in GlobalMapDescription.Locations");

            int clampedLevel = Mathf.Clamp(level, 0, Math.Max(0, locDesc.Levels.Count - 1));
            CloseDialogs();
            yield return WaitForSaveIdle();

            if (GM.Player.GlobalMapMovement.IsInsideLocation)
            {
                GM.LocationsManager.LeaveLocation(GM.Player.GlobalMapMovement.LastInsideLocation);
            }

            if (fresh)
            {
                GM.LocationsManager.GlobalMap.ReloadLocation(GM.Player, locDesc.Id, clampedLevel, null, true);
            }

            GM.Player.GlobalMapMovement.SetLocation(locDesc, clampedLevel, string.Empty);
            LocationModel locModel = GM.LocationsManager.GetLocation(locDesc.Id, clampedLevel);
            string targetSceneId = GM.References.LocationsView[locModel.Description.Id].Scene;

            GM.GameSceneManager.SwitchLevel(targetSceneId);
            yield return WaitForScene(targetSceneId, timeoutSec);
            yield return null;
            yield return null;
        }

        public static IEnumerator WaitForScene(string expectedSceneId, float timeoutSec = 25f)
        {
            float deadline = Time.realtimeSinceStartup + timeoutSec;
            while (Time.realtimeSinceStartup < deadline)
            {
                if (GM != null && GM.GameSceneManager != null && !GM.GameSceneManager.IsLoading && CurrentSceneId == expectedSceneId)
                {
                    yield return null;
                    yield break;
                }
                yield return null;
            }
            Assert.Fail($"[LdoeTestSession] Timed out waiting for scene '{expectedSceneId}' (current='{CurrentSceneId}', loading={GM?.GameSceneManager?.IsLoading})");
        }

        public static void OpenDialog(string dialogId, IDictionary<string, object> args = null)
        {
            GM.ModelView.DialogsModel.ShowDialogAsync(new DialogParams(dialogId, args), false);
        }

        public static void OpenOverlayDialog(string dialogId, IDictionary<string, object> args = null)
        {
            GM.ModelView.DialogsModel.ShowOverlayDialog(new DialogParams(dialogId, args));
        }

        public static void CloseDialogs()
        {
            if (GM?.ModelView?.DialogsModel == null) return;
            GM.ModelView.DialogsModel.HideDialog();
            GM.ModelView.DialogsModel.HideAllOverlayDialogs(true);
        }

        private static void CopySavePresetIfPresent(string presetName, string destDir)
        {
            string presetDir = Path.Combine(Application.dataPath, "LdoeDev", "Presets", presetName);
            if (!Directory.Exists(presetDir))
            {
                Debug.LogWarning($"[LdoeTestSession] Save preset '{presetName}' not found at {presetDir}; using fresh save.");
                return;
            }

            foreach (string file in Directory.GetFiles(presetDir))
            {
                if (file.EndsWith(".meta", StringComparison.OrdinalIgnoreCase)) continue;
                File.Copy(file, Path.Combine(destDir, Path.GetFileName(file)), overwrite: true);
            }
            Debug.Log($"[LdoeTestSession] Loaded save preset '{presetName}' -> {destDir}");
        }
    }
}

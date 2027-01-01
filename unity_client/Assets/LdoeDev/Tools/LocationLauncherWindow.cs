using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Assets.Core.Manager;
using Ldoe.Runtime.DebugTools;
using LdoeCustom.Hooks;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.TestTools.TestRunner.Api;
using UnityEngine;

namespace Ldoe.Dev.Tools
{
    public sealed class LocationLauncherWindow : EditorWindow
    {
        private const string PrefLocKey = "LdoeLauncher_Location";
        private const string PrefLvlKey = "LdoeLauncher_Level";
        private const string PrefPresetKey = "LdoeLauncher_Preset";
        private const string PrefSkipCustKey = "LdoeLauncher_SkipCust";
        private const string PrefFreshKey = "LdoeLauncher_Fresh";
        private const string PrefFileLogKey = "LdoeLauncher_FileLog";
        private const string SessionPendingKey = "LdoeLauncher_PendingActive";

        private static readonly string[] FallbackLocations =
        {
            "home",
            "global_map",
            "Trees_01_1",
            "Stones_01_5",
            "Farm_01",
            "Motel",
            "Shelter_01_8",
            "Tower_town",
            "Port",
        };

        private string _locationId;
        private int _level;
        private int _presetIndex;
        private bool _skipCustomization = true;
        private bool _freshLocation = true;
        private bool _enableFileLogger = true;
        private string _newPresetName = "my_repro";
        private string[] _locationChoices = FallbackLocations;

        [MenuItem("LDOE/Location Launcher")]
        public static void Open()
        {
            LocationLauncherWindow win = GetWindow<LocationLauncherWindow>("LDOE Location Launcher");
            win.minSize = new Vector2(380f, 360f);
            win.Show();
        }

        [InitializeOnLoadMethod]
        private static void RegisterPlayModeHook()
        {
            EditorApplication.playModeStateChanged -= OnPlayModeChanged;
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
        }

        private static void OnPlayModeChanged(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.ExitingPlayMode && SessionState.GetBool(SessionPendingKey, false))
            {
                SessionState.SetBool(SessionPendingKey, false);
                DevBootConfig.Clear();
            }
        }

        private void OnEnable()
        {
            _locationId = EditorPrefs.GetString(PrefLocKey, "Farm_01");
            _level = EditorPrefs.GetInt(PrefLvlKey, 0);
            _skipCustomization = EditorPrefs.GetBool(PrefSkipCustKey, true);
            _freshLocation = EditorPrefs.GetBool(PrefFreshKey, true);
            _enableFileLogger = EditorPrefs.GetBool(PrefFileLogKey, true);
            LoadLocationsFromCatalog();
        }

        private void LoadLocationsFromCatalog()
        {
            string catalogPath = Path.Combine(Application.dataPath, "LdoeDev", "Catalog", "catalog.json");
            if (!File.Exists(catalogPath))
            {
                _locationChoices = FallbackLocations;
                return;
            }
            try
            {
                string text = File.ReadAllText(catalogPath);
                int locsIdx = text.IndexOf("\"locations\"", StringComparison.Ordinal);
                int itemsIdx = text.IndexOf("\"items\"", StringComparison.Ordinal);
                if (locsIdx < 0) return;
                string section = itemsIdx > locsIdx ? text.Substring(locsIdx, itemsIdx - locsIdx) : text.Substring(locsIdx);
                List<string> parsed = new List<string> { "home", "global_map" };
                foreach (Match m in Regex.Matches(section, "\"id\":\"([^\"]+)\""))
                {
                    parsed.Add(m.Groups[1].Value);
                }
                if (parsed.Count > 2)
                {
                    _locationChoices = parsed.Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
                }
            }
            catch
            {
                _locationChoices = FallbackLocations;
            }
        }

        private void SavePrefs()
        {
            EditorPrefs.SetString(PrefLocKey, _locationId);
            EditorPrefs.SetInt(PrefLvlKey, _level);
            EditorPrefs.SetBool(PrefSkipCustKey, _skipCustomization);
            EditorPrefs.SetBool(PrefFreshKey, _freshLocation);
            EditorPrefs.SetBool(PrefFileLogKey, _enableFileLogger);
        }

        private void OnGUI()
        {
            GUILayout.Label("Direct Location Launch & Debug", EditorStyles.boldLabel);
            EditorGUILayout.Space(4f);

            if (Application.isPlaying && GameManager.Instance != null && GameManager.Instance.LoadCompleted)
            {
                var locs = GameManager.Instance.References?.GlobalMaps?["0"]?.Locations;
                if (locs != null && _locationChoices.Length <= FallbackLocations.Length)
                {
                    List<string> all = new List<string> { "home", "global_map" };
                    all.AddRange(locs.Keys.OrderBy(k => k, StringComparer.OrdinalIgnoreCase));
                    _locationChoices = all.Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
                }
            }

            int idx = Array.FindIndex(_locationChoices, l => string.Equals(l, _locationId, StringComparison.OrdinalIgnoreCase));
            int newIdx = EditorGUILayout.Popup("Quick Location", Math.Max(0, idx), _locationChoices);
            if (newIdx != idx && newIdx >= 0 && newIdx < _locationChoices.Length)
            {
                _locationId = _locationChoices[newIdx];
            }

            _locationId = EditorGUILayout.TextField("Location ID", _locationId);
            _level = EditorGUILayout.IntSlider("Level / Floor", _level, 0, 4);

            EditorGUILayout.Space(6f);
            string[] presets = SavePresetManager.ListPresets();
            List<string> presetOptions = new List<string> { "<Fresh Sandbox Save>", "<Live Developer Save>" };
            presetOptions.AddRange(presets);
            string savedPreset = EditorPrefs.GetString(PrefPresetKey, presetOptions[0]);
            _presetIndex = Math.Max(0, presetOptions.IndexOf(savedPreset));
            _presetIndex = EditorGUILayout.Popup("Save Source", _presetIndex, presetOptions.ToArray());
            EditorPrefs.SetString(PrefPresetKey, presetOptions[_presetIndex]);

            _skipCustomization = EditorGUILayout.Toggle("Skip Customization", _skipCustomization);
            _freshLocation = EditorGUILayout.Toggle("Fresh Location (Reload)", _freshLocation);
            _enableFileLogger = EditorGUILayout.Toggle("Enable RuntimeFileLogger", _enableFileLogger);

            SavePrefs();
            EditorGUILayout.Space(10f);

            using (new EditorGUI.DisabledScope(Application.isPlaying))
            {
                if (GUILayout.Button("Play Directly Here", GUILayout.Height(32f)))
                {
                    LaunchPlayModeDirectly(presetOptions[_presetIndex]);
                }

                if (GUILayout.Button("Run PlayMode Smoke Test Here", GUILayout.Height(26f)))
                {
                    RunLocationSmokeTest(presetOptions[_presetIndex]);
                }
            }

            using (new EditorGUI.DisabledScope(!Application.isPlaying || GameManager.Instance == null || !GameManager.Instance.LoadCompleted))
            {
                if (GUILayout.Button("Teleport Now (Live PlayMode)", GUILayout.Height(28f)))
                {
                    LdoeDebugOverlay.TeleportTo(GameManager.Instance, _locationId, _level, _freshLocation);
                }
            }

            EditorGUILayout.Space(12f);
            GUILayout.Label("Save Presets", EditorStyles.boldLabel);
            EditorGUILayout.BeginHorizontal();
            _newPresetName = EditorGUILayout.TextField("Preset Name", _newPresetName);
            if (GUILayout.Button("Snapshot Current Save", GUILayout.Width(160f)))
            {
                SavePresetManager.SnapshotCurrentSaveAsPreset(_newPresetName);
            }
            EditorGUILayout.EndHorizontal();

            if (GUILayout.Button("Generate Default Presets (fresh_lv1, home_builder, armed_explorer)"))
            {
                RunPresetGenerator();
            }
        }

        private void LaunchPlayModeDirectly(string saveOption)
        {
            string saveDir = null;
            if (saveOption == "<Fresh Sandbox Save>")
            {
                saveDir = SavePresetManager.PrepareSandboxDir(null);
            }
            else if (saveOption != "<Live Developer Save>")
            {
                saveDir = SavePresetManager.PrepareSandboxDir(saveOption);
            }

            Environment.SetEnvironmentVariable("LDOE_FILE_LOG", _enableFileLogger ? "1" : "0");
            DevBootConfig.Configure(
                saveDirOverride: saveDir,
                startLocationId: _locationId,
                startLevel: _level,
                skipCustomization: _skipCustomization,
                freshLocation: _freshLocation);
            SessionState.SetBool(SessionPendingKey, true);

            EditorSceneManager.OpenScene("Assets/Scenes/Start.unity", OpenSceneMode.Single);
            EditorApplication.isPlaying = true;
        }

        private void RunLocationSmokeTest(string saveOption)
        {
            Environment.SetEnvironmentVariable("LDOE_TARGET_LOCATION", _locationId);
            Environment.SetEnvironmentVariable("LDOE_TARGET_LEVEL", _level.ToString());
            Environment.SetEnvironmentVariable("LDOE_SAVE_PRESET",
                saveOption.StartsWith("<") ? string.Empty : saveOption);

            TestRunnerApi api = CreateInstance<TestRunnerApi>();
            api.Execute(new ExecutionSettings(new Filter
            {
                testMode = TestMode.PlayMode,
                testNames = new[] { "Ldoe.Tests.Locations.LocationSmokeTests.TargetLocation_FromEnv_PassesHealthChecks" }
            }));
        }

        private static void RunPresetGenerator()
        {
            TestRunnerApi api = CreateInstance<TestRunnerApi>();
            api.Execute(new ExecutionSettings(new Filter
            {
                testMode = TestMode.PlayMode,
                testNames = new[] { "Ldoe.Tests.Tools.SavePresetGeneratorTests.GenerateDefaultSavePresets" }
            }));
        }
    }
}

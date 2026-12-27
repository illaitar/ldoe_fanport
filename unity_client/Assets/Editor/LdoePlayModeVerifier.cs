using System;
using System.IO;
using System.Text;
using Assets.Core.Manager;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class LdoePlayModeVerifier
{
    private const string SentinelPath = "/tmp/ldoe_playmode_run.flag";
    private const string ReportPath = "/tmp/ldoe_playmode_report.txt";
    private const string ScreenshotDir = "/tmp/ldoe_playmode_shots";

    private static bool _active;
    private static double _startTime;
    private static double _loadedTime;
    private static int _stage;
    private static readonly StringBuilder _log = new StringBuilder();
    private static int _exceptionCount;
    private static int _errorCount;

    static LdoePlayModeVerifier()
    {
        EditorApplication.update += OnEditorUpdate;
        EditorApplication.playModeStateChanged += OnPlayModeChanged;
    }

    [MenuItem("LDOE/Run Automated PlayMode Boot Check")]
    public static void StartAutomatedBootCheck()
    {
        File.WriteAllText(SentinelPath, DateTime.UtcNow.ToString("O"));
        Directory.CreateDirectory(ScreenshotDir);
        EditorSceneManager.OpenScene("Assets/Scenes/Start.unity", OpenSceneMode.Single);
        EditorApplication.isPlaying = true;
    }

    private static void OnPlayModeChanged(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.EnteredPlayMode && File.Exists(SentinelPath))
        {
            _active = true;
            _startTime = EditorApplication.timeSinceStartup;
            _loadedTime = -1;
            _stage = 0;
            _exceptionCount = 0;
            _errorCount = 0;
            _log.Clear();
            Application.logMessageReceived += OnLog;
            _log.AppendLine("[PlayModeVerifier] Entered PlayMode on Start.unity");
        }
        else if (state == PlayModeStateChange.ExitingPlayMode && _active)
        {
            Application.logMessageReceived -= OnLog;
            _active = false;
            FinishReport();
        }
    }

    private static void OnLog(string condition, string stackTrace, LogType type)
    {
        if (type == LogType.Exception)
        {
            _exceptionCount++;
            _log.AppendLine("[EXCEPTION] " + condition);
            _log.AppendLine(stackTrace);
        }
        else if (type == LogType.Error)
        {
            _errorCount++;
            _log.AppendLine("[ERROR] " + condition);
        }
    }

    private static void OnEditorUpdate()
    {
        if (!_active || !EditorApplication.isPlaying)
        {
            return;
        }

        double elapsed = EditorApplication.timeSinceStartup - _startTime;
        GameManager gm = GameManager.Instance;

        if (_stage == 0 && gm != null && gm.LoadCompleted)
        {
            _stage = 1;
            _loadedTime = elapsed;
            _log.AppendLine($"[STAGE 1] GameManager.LoadCompleted=true at {elapsed:F1}s");
            _log.AppendLine($"  CurrentScene={gm.GameSceneManager?.CurrentScene?.View?.Id ?? "null"}");
            _log.AppendLine($"  Location={gm.LocationsManager?.Current?.Id ?? "null"}");
            _log.AppendLine($"  Player={gm.Player?.Name ?? "null"}, HP={gm.Player?.Character?.Stats?["health"]?.GetAmount()}");
            _log.AppendLine($"  LocationsCount={gm.References?.Locations?.Count}, ItemsCount={gm.References?.Items?.Count}, RecipesCount={gm.References?.Recipes?.Count}");
            _log.AppendLine($"  Energy={gm.SyncGameManager?.Models?.UserModel?.Resources?["energy"]?.Amount}");
        }

        if (_stage == 1 && elapsed - _loadedTime >= 4.0)
        {
            _stage = 2;
            ScreenCapture.CaptureScreenshot(Path.Combine(ScreenshotDir, "01_boot_scene.png"));
            _log.AppendLine($"[STAGE 2] Captured 01_boot_scene.png at {elapsed:F1}s");
        }

        if ((_stage >= 2 && elapsed - _loadedTime >= 7.0) || elapsed >= 45.0)
        {
            if (_stage == 0)
            {
                _log.AppendLine($"[TIMEOUT] LoadCompleted=false after {elapsed:F1}s, CurrentLoadStepId={gm?.CurrentLoadStepId ?? "no_gm"}");
            }
            EditorApplication.isPlaying = false;
        }
    }

    private static void FinishReport()
    {
        _log.AppendLine($"[SUMMARY] exceptions={_exceptionCount}, errors={_errorCount}");
        File.WriteAllText(ReportPath, _log.ToString());
        if (File.Exists(SentinelPath))
        {
            File.Delete(SentinelPath);
        }
        Debug.Log("[PlayModeVerifier] Wrote report to " + ReportPath);
        if (Application.isBatchMode)
        {
            EditorApplication.Exit(_exceptionCount > 0 ? 1 : 0);
        }
    }
}

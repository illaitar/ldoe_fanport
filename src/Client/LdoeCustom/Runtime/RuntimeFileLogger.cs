using System;
using System.IO;
using System.Text;
using System.Threading;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Assets.Core.Any
{
    public static class RuntimeFileLogger
    {
        private const int MaxFileBytes = 4 * 1024 * 1024;
        private const int MaxRepeatsBeforeSuppress = 5;
        private const int MaxRecentSevere = 50;
        private static readonly object _lock = new object();
        private static readonly System.Collections.Generic.Queue<string> _recentSevere = new System.Collections.Generic.Queue<string>(MaxRecentSevere);
        private static StreamWriter _writer;
        private static string _logPath;
        private static bool _initialized;
        private static bool _capped;
        private static long _writtenBytes;
        private static int _frameCount;
        private static int _errorCount;
        private static int _exceptionCount;
        private static string _lastKey;
        private static int _repeatCount;
        private static float _lastFlushTime;
        private static RuntimeFileLoggerHook _hook;

        public static string LogFilePath => _logPath;
        public static int ErrorCount => Volatile.Read(ref _errorCount);
        public static int ExceptionCount => Volatile.Read(ref _exceptionCount);

        public static string[] GetRecentSevereLogs()
        {
            lock (_lock)
            {
                return _recentSevere.ToArray();
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void AutoInit()
        {
            if (Application.isEditor && !string.Equals(Environment.GetEnvironmentVariable("LDOE_FILE_LOG"), "1", StringComparison.Ordinal))
            {
                return;
            }
            Init();
        }

        public static void Init()
        {
            lock (_lock)
            {
                if (_initialized)
                {
                    return;
                }
                _initialized = true;

                try
                {
                    string dir = Path.Combine(Application.persistentDataPath, "Logs");
                    Directory.CreateDirectory(dir);
                    string latest = Path.Combine(dir, "ldoe_latest.log");
                    string prev1 = Path.Combine(dir, "ldoe_prev_1.log");
                    string prev2 = Path.Combine(dir, "ldoe_prev_2.log");

                    TryDelete(prev2);
                    TryMove(prev1, prev2);
                    TryMove(latest, prev1);

                    _logPath = latest;
                    FileStream fs = new FileStream(_logPath, FileMode.Create, FileAccess.Write, FileShare.ReadWrite, 16384);
                    _writer = new StreamWriter(fs, new UTF8Encoding(false)) { AutoFlush = false };
                    _writtenBytes = 0;
                    _capped = false;
                    _errorCount = 0;
                    _exceptionCount = 0;
                    _lastKey = null;
                    _repeatCount = 0;
                    _lastFlushTime = 0f;

                    WriteHeaderLocked();
                }
                catch
                {
                    _writer = null;
                    return;
                }
            }

            Application.logMessageReceivedThreaded -= OnLogMessage;
            Application.logMessageReceivedThreaded += OnLogMessage;
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
            SceneManager.sceneUnloaded -= OnSceneUnloaded;
            SceneManager.sceneUnloaded += OnSceneUnloaded;
            Application.lowMemory -= OnLowMemory;
            Application.lowMemory += OnLowMemory;
            Application.focusChanged -= OnFocusChanged;
            Application.focusChanged += OnFocusChanged;
            Application.quitting -= OnQuitting;
            Application.quitting += OnQuitting;

            EnsureHook();
        }

        public static void WriteEvent(string tag, string message)
        {
            if (!_initialized)
            {
                return;
            }
            lock (_lock)
            {
                if (_writer == null || _capped)
                {
                    return;
                }
                FlushRepeatLocked();
                WriteLineLocked(FormatTimestamp() + " [F" + Volatile.Read(ref _frameCount) + "] [" + tag + "] " + message);
                _writer.Flush();
            }
        }

        public static void Flush()
        {
            lock (_lock)
            {
                if (_writer == null)
                {
                    return;
                }
                try
                {
                    FlushRepeatLocked();
                    _writer.Flush();
                }
                catch
                {
                }
            }
        }

        private static void EnsureHook()
        {
            if (_hook != null)
            {
                return;
            }
            GameObject go = new GameObject("_RuntimeFileLogger");
            UnityEngine.Object.DontDestroyOnLoad(go);
            go.hideFlags = HideFlags.HideAndDontSave;
            _hook = go.AddComponent<RuntimeFileLoggerHook>();
        }

        private static void WriteHeaderLocked()
        {
            DateTime utc = DateTime.UtcNow;
            DateTime msk = utc.AddHours(3);
            WriteLineLocked("============================================================");
            WriteLineLocked($"LDOE Runtime Log | Start: {msk:yyyy-MM-dd HH:mm:ss} MSK ({utc:yyyy-MM-dd HH:mm:ss} UTC)");
            WriteLineLocked($"App: {Application.productName} v{Application.version} | Unity {Application.unityVersion} | Platform: {Application.platform}");
            WriteLineLocked($"Device: {SystemInfo.deviceModel} | OS: {SystemInfo.operatingSystem}");
            WriteLineLocked($"GPU: {SystemInfo.graphicsDeviceName} ({SystemInfo.graphicsDeviceType}) | RAM: {SystemInfo.systemMemorySize} MB");
            WriteLineLocked($"Display: {Screen.width}x{Screen.height} | Quality: {QualitySettings.GetQualityLevel()} | TargetFPS: {Application.targetFrameRate}");
            WriteLineLocked($"LogPath: {_logPath}");
            WriteLineLocked("============================================================");
            _writer.Flush();
        }

        private static void OnLogMessage(string condition, string stackTrace, LogType type)
        {
            lock (_lock)
            {
                if (_writer == null || _capped)
                {
                    return;
                }

                bool isSevere = type == LogType.Exception || type == LogType.Error || type == LogType.Assert;
                if (type == LogType.Exception)
                {
                    _exceptionCount++;
                }
                else if (type == LogType.Error || type == LogType.Assert)
                {
                    _errorCount++;
                }

                string cleanCond = condition ?? string.Empty;
                string key = ((int)type).ToString() + ":" + cleanCond;

                if (string.Equals(key, _lastKey, StringComparison.Ordinal))
                {
                    _repeatCount++;
                    if (_repeatCount > MaxRepeatsBeforeSuppress)
                    {
                        return;
                    }
                }
                else
                {
                    FlushRepeatLocked();
                    _lastKey = key;
                    _repeatCount = 1;
                }

                string tag = GetTag(type);
                int frame = Volatile.Read(ref _frameCount);
                string formatted = FormatTimestamp() + " [F" + frame + "] [" + tag + "] " + cleanCond;
                WriteLineLocked(formatted);

                if (isSevere)
                {
                    if (_recentSevere.Count >= MaxRecentSevere)
                    {
                        _recentSevere.Dequeue();
                    }
                    _recentSevere.Enqueue(formatted);
                }

                if (isSevere && !string.IsNullOrEmpty(stackTrace))
                {
                    string[] lines = stackTrace.Split('\n');
                    for (int i = 0; i < lines.Length; i++)
                    {
                        string l = lines[i].TrimEnd('\r');
                        if (l.Length > 0)
                        {
                            WriteLineLocked("    " + l);
                        }
                    }
                }

                if (isSevere)
                {
                    _writer.Flush();
                }
            }
        }

        private static void FlushRepeatLocked()
        {
            if (_repeatCount > MaxRepeatsBeforeSuppress)
            {
                int suppressed = _repeatCount - MaxRepeatsBeforeSuppress;
                WriteLineLocked(FormatTimestamp() + " [DEDUP] suppressed " + suppressed + " identical repeats");
            }
            _repeatCount = 0;
        }

        private static void WriteLineLocked(string line)
        {
            if (_writer == null || _capped)
            {
                return;
            }
            try
            {
                _writer.WriteLine(line);
                _writtenBytes += line.Length + 2;
                if (_writtenBytes >= MaxFileBytes)
                {
                    _capped = true;
                    _writer.WriteLine(FormatTimestamp() + " [LOGGER] Reached 4 MB cap; stopping writes for this session.");
                    _writer.Flush();
                }
            }
            catch
            {
            }
        }

        private static string FormatTimestamp()
        {
            return DateTime.UtcNow.AddHours(3).ToString("HH:mm:ss.fff");
        }

        private static string GetTag(LogType type)
        {
            switch (type)
            {
                case LogType.Exception: return "EXC";
                case LogType.Error: return "ERR";
                case LogType.Assert: return "ASR";
                case LogType.Warning: return "WRN";
                default: return "INF";
            }
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            WriteEvent("SCENE", $"Loaded '{scene.name}' (mode={mode}, active='{SceneManager.GetActiveScene().name}')");
        }

        private static void OnSceneUnloaded(Scene scene)
        {
            WriteEvent("SCENE", $"Unloaded '{scene.name}'");
        }

        private static void OnLowMemory()
        {
            WriteEvent("MEM", $"LowMemory warning (errors={_errorCount}, exceptions={_exceptionCount})");
        }

        private static void OnFocusChanged(bool hasFocus)
        {
            WriteEvent("APP", $"FocusChanged: {hasFocus}");
        }

        private static void OnQuitting()
        {
            lock (_lock)
            {
                if (_writer == null)
                {
                    return;
                }
                try
                {
                    FlushRepeatLocked();
                    WriteLineLocked(FormatTimestamp() + $" [APP] Quitting (errors={_errorCount}, exceptions={_exceptionCount})");
                    _writer.Flush();
                    _writer.Dispose();
                }
                catch
                {
                }
                _writer = null;
            }
        }

        private static void TryDelete(string path)
        {
            try
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
            catch
            {
            }
        }

        private static void TryMove(string src, string dst)
        {
            try
            {
                if (File.Exists(src))
                {
                    File.Move(src, dst);
                }
            }
            catch
            {
            }
        }

        private sealed class RuntimeFileLoggerHook : MonoBehaviour
        {
            private void Update()
            {
                Volatile.Write(ref _frameCount, Time.frameCount);
                float now = Time.unscaledTime;
                if (now - _lastFlushTime >= 2f)
                {
                    _lastFlushTime = now;
                    Flush();
                }
            }

            private void OnApplicationPause(bool paused)
            {
                WriteEvent("APP", paused ? "Paused (flushing log)" : "Resumed");
                if (paused)
                {
                    Flush();
                }
            }
        }
    }
}

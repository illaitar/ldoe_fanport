using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Compilation;
using UnityEditor.TestTools.TestRunner.Api;
using UnityEngine;

namespace Ldoe.Dev.Tools
{
    [InitializeOnLoad]
    public static class LdoeEditorDaemon
    {
        private const string SessionEnabledKey = "LdoeDaemon_Enabled";
        private const string SessionDirKey = "LdoeDaemon_Dir";
        private const double HeartbeatIntervalSec = 1.0;

        private static readonly string[] ManagedEnvVars =
        {
            "LDOE_ARTIFACTS_DIR",
            "LDOE_TARGET_LOCATION",
            "LDOE_TARGET_LEVEL",
            "LDOE_SAVE_PRESET",
            "LDOE_PERF_TAG",
            "LDOE_SWEEP_SHARD",
            "LDOE_SWEEP_INCLUDE_EVENTS",
            "LDOE_FILE_LOG",
            "LDOE_DEV_BUILD",
            "LDOE_SCRIPTS_ONLY",
            "LDOE_IOS_CLEAN",
            "LDOE_IOS_BUILD_NUMBER",
            "LDOE_IOS_XCODE_OUT",
            "LDOE_VISUAL_MODE",
        };

        private static double _lastHeartbeat;
        private static double _lastPoll;
        private static DaemonTestCallbacks _callbacks;
        private static StreamWriter _testLogWriter;
        private static readonly List<string> _compileErrors = new List<string>();

        static LdoeEditorDaemon()
        {
            string envDir = Environment.GetEnvironmentVariable("LDOE_DAEMON_DIR");
            if (!string.IsNullOrWhiteSpace(envDir))
            {
                SessionState.SetBool(SessionEnabledKey, true);
                SessionState.SetString(SessionDirKey, envDir.Trim());
            }

            if (SessionState.GetBool(SessionEnabledKey, false))
            {
                AttachHooks();
            }
        }

        private static string DaemonDir
        {
            get
            {
                string dir = SessionState.GetString(SessionDirKey, string.Empty);
                if (!string.IsNullOrWhiteSpace(dir)) return dir;
                string repoRoot = Path.GetFullPath(Path.Combine(Application.dataPath, "..", ".."));
                return Path.Combine(repoRoot, "artifacts", "daemon");
            }
        }

        private static string RequestsDir => Path.Combine(DaemonDir, "requests");
        private static string ResponsesDir => Path.Combine(DaemonDir, "responses");
        private static string HeartbeatPath => Path.Combine(DaemonDir, "heartbeat.json");
        private static string ActiveRequestPath => Path.Combine(DaemonDir, "active_request.json");
        private static string CompileErrorsPath => Path.Combine(DaemonDir, "compile_errors.txt");

        public static void StartFromBatchmode()
        {
            string dir = Environment.GetEnvironmentVariable("LDOE_DAEMON_DIR");
            if (string.IsNullOrWhiteSpace(dir))
            {
                dir = DaemonDir;
            }
            SessionState.SetBool(SessionEnabledKey, true);
            SessionState.SetString(SessionDirKey, dir);
            Directory.CreateDirectory(RequestsDir);
            Directory.CreateDirectory(ResponsesDir);
            // Clear any stale in-flight request from a prior terminated Editor session
            TryDelete(ActiveRequestPath);
            AttachHooks();
            WriteHeartbeat("idle");
            Debug.Log($"[LdoeEditorDaemon] Started persistent batchmode daemon (pid={System.Diagnostics.Process.GetCurrentProcess().Id}, dir={dir})");
        }

        [MenuItem("LDOE/Dev/Start Editor Command Daemon")]
        public static void StartFromMenu()
        {
            SessionState.SetBool(SessionEnabledKey, true);
            SessionState.SetString(SessionDirKey, DaemonDir);
            Directory.CreateDirectory(RequestsDir);
            Directory.CreateDirectory(ResponsesDir);
            // Clear any stale in-flight request from a prior terminated Editor session
            TryDelete(ActiveRequestPath);
            AttachHooks();
            WriteHeartbeat("idle");
            Debug.Log($"[LdoeEditorDaemon] Started GUI Editor command daemon in {DaemonDir}");
        }

        [MenuItem("LDOE/Dev/Stop Editor Command Daemon")]
        public static void StopFromMenu()
        {
            SessionState.SetBool(SessionEnabledKey, false);
            DetachHooks();
            TryDelete(HeartbeatPath);
            TryDelete(ActiveRequestPath);
            Debug.Log("[LdoeEditorDaemon] Stopped Editor command daemon.");
        }

        private static void AttachHooks()
        {
            EditorApplication.update -= OnUpdate;
            EditorApplication.update += OnUpdate;
            CompilationPipeline.assemblyCompilationFinished -= OnAssemblyCompilationFinished;
            CompilationPipeline.assemblyCompilationFinished += OnAssemblyCompilationFinished;
            if (_callbacks == null)
            {
                _callbacks = new DaemonTestCallbacks();
                TestRunnerApi.RegisterTestCallback(_callbacks);
            }
            ResumeLogCaptureIfTestActive();
        }

        private static void DetachHooks()
        {
            EditorApplication.update -= OnUpdate;
            CompilationPipeline.assemblyCompilationFinished -= OnAssemblyCompilationFinished;
            CloseTestLogWriter();
        }

        private static void OnAssemblyCompilationFinished(string assemblyPath, CompilerMessage[] messages)
        {
            if (messages == null) return;
            List<string> errs = new List<string>();
            for (int i = 0; i < messages.Length; i++)
            {
                if (messages[i].type == CompilerMessageType.Error)
                {
                    errs.Add(messages[i].message);
                }
            }
            if (errs.Count > 0)
            {
                _compileErrors.AddRange(errs);
                try
                {
                    Directory.CreateDirectory(DaemonDir);
                    File.AppendAllLines(CompileErrorsPath, errs);
                }
                catch { }
            }
        }

        private static void OnUpdate()
        {
            if (!SessionState.GetBool(SessionEnabledKey, false))
            {
                return;
            }

            double now = EditorApplication.timeSinceStartup;
            if (now - _lastHeartbeat >= HeartbeatIntervalSec)
            {
                _lastHeartbeat = now;
                string state = EditorApplication.isCompiling ? "compiling"
                    : (EditorApplication.isPlayingOrWillChangePlaymode ? "testing"
                    : (File.Exists(ActiveRequestPath) ? "busy" : "idle"));
                WriteHeartbeat(state);
            }

            if (now - _lastPoll < 0.025)
            {
                return;
            }
            _lastPoll = now;

            if (EditorApplication.isCompiling || EditorApplication.isPlayingOrWillChangePlaymode)
            {
                return;
            }

            // Complete pending compile request after domain reload or synchronous refresh
            if (File.Exists(ActiveRequestPath))
            {
                ActiveRequest active = ReadActiveRequest();
                if (active != null && active.Action == "compile")
                {
                    FinishCompileRequest(active);
                }
                return;
            }

            if (!Directory.Exists(RequestsDir))
            {
                return;
            }

            string[] files = Directory.GetFiles(RequestsDir, "*.json");
            if (files.Length == 0)
            {
                return;
            }

            Array.Sort(files, StringComparer.Ordinal);
            string reqPath = files[0];
            string raw;
            try
            {
                raw = File.ReadAllText(reqPath);
                File.Delete(reqPath);
            }
            catch
            {
                return;
            }

            HandleRequest(raw);
        }

        private static void HandleRequest(string rawJson)
        {
            string id = ExtractString(rawJson, "id");
            string action = ExtractString(rawJson, "action");
            if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(action))
            {
                return;
            }

            try
            {
                if (action == "ping")
                {
                    WriteResponse(id, ok: true, message: $"Editor alive (unity={Application.unityVersion})");
                    return;
                }

                if (action == "shutdown")
                {
                    WriteResponse(id, ok: true, message: "Shutting down daemon");
                    SessionState.SetBool(SessionEnabledKey, false);
                    DetachHooks();
                    TryDelete(HeartbeatPath);
                    TryDelete(ActiveRequestPath);
                    if (Application.isBatchMode)
                    {
                        EditorApplication.Exit(0);
                    }
                    return;
                }

                if (action == "compile")
                {
                    TryDelete(CompileErrorsPath);
                    _compileErrors.Clear();
                    ActiveRequest active = new ActiveRequest
                    {
                        Id = id,
                        Action = "compile",
                        StartUnix = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() / 1000.0,
                    };
                    WriteActiveRequest(active);
                    AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
                    if (!EditorApplication.isCompiling)
                    {
                        FinishCompileRequest(active);
                    }
                    return;
                }

                if (action == "run_tests")
                {
                    string filterStr = ExtractString(rawJson, "filter");
                    string xmlOut = ExtractString(rawJson, "xmlOut");
                    string logOut = ExtractString(rawJson, "logOut");
                    Dictionary<string, string> envMap = ExtractFlatStringDict(rawJson, "env");

                    // Reset managed env vars so previous runs never leak into this run
                    foreach (string k in ManagedEnvVars)
                    {
                        Environment.SetEnvironmentVariable(k, null);
                    }
                    foreach (KeyValuePair<string, string> kv in envMap)
                    {
                        Environment.SetEnvironmentVariable(kv.Key, kv.Value);
                    }

                    ActiveRequest active = new ActiveRequest
                    {
                        Id = id,
                        Action = "run_tests",
                        XmlOut = xmlOut,
                        LogOut = logOut,
                        StartUnix = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() / 1000.0,
                    };
                    WriteActiveRequest(active);
                    StartTestLogWriter(logOut);

                    AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
                    if (EditorUtility.scriptCompilationFailed)
                    {
                        CloseTestLogWriter();
                        TryDelete(ActiveRequestPath);
                        WriteResponse(id, ok: false, error: "Scripts have compiler errors; cannot run tests");
                        return;
                    }

                    // Prevent SaveModifiedSceneTask modal prompt in batchmode after previous tests/edits
                    UnityEditor.SceneManagement.EditorSceneManager.NewScene(
                        UnityEditor.SceneManagement.NewSceneSetup.EmptyScene,
                        UnityEditor.SceneManagement.NewSceneMode.Single);

                    Filter filter = BuildFilter(filterStr);
                    TestRunnerApi api = ScriptableObject.CreateInstance<TestRunnerApi>();
                    api.Execute(new ExecutionSettings(filter));
                    return;
                }

                if (action == "execute")
                {
                    string methodFull = ExtractString(rawJson, "method");
                    Dictionary<string, string> envMap = ExtractFlatStringDict(rawJson, "env");
                    foreach (string k in ManagedEnvVars)
                    {
                        Environment.SetEnvironmentVariable(k, null);
                    }
                    foreach (KeyValuePair<string, string> kv in envMap)
                    {
                        Environment.SetEnvironmentVariable(kv.Key, kv.Value);
                    }

                    double t0 = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() / 1000.0;
                    AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
                    if (EditorUtility.scriptCompilationFailed)
                    {
                        WriteResponse(id, ok: false, error: "Scripts have compiler errors; cannot execute " + methodFull);
                        return;
                    }

                    int lastDot = methodFull.LastIndexOf('.');
                    if (lastDot <= 0)
                    {
                        WriteResponse(id, ok: false, error: "Invalid method format: " + methodFull);
                        return;
                    }
                    string typeName = methodFull.Substring(0, lastDot);
                    string methodName = methodFull.Substring(lastDot + 1);
                    Type targetType = AppDomain.CurrentDomain.GetAssemblies()
                        .Select(a => a.GetType(typeName, false))
                        .FirstOrDefault(t => t != null);
                    var mi = targetType?.GetMethod(methodName, System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
                    if (mi == null)
                    {
                        WriteResponse(id, ok: false, error: "Method not found: " + methodFull);
                        return;
                    }

                    WriteHeartbeat("building");
                    mi.Invoke(null, null);
                    double dur = (DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() / 1000.0) - t0;
                    WriteHeartbeat("idle");
                    WriteResponse(id, ok: true, durationSec: dur, message: "Executed " + methodFull);
                    return;
                }

                WriteResponse(id, ok: false, error: $"Unknown daemon action '{action}'");
            }
            catch (Exception ex)
            {
                CloseTestLogWriter();
                TryDelete(ActiveRequestPath);
                WriteResponse(id, ok: false, error: ex.ToString());
            }
        }

        private static Filter BuildFilter(string filterStr)
        {
            Filter f = new Filter { testMode = TestMode.PlayMode };
            if (string.IsNullOrWhiteSpace(filterStr))
            {
                return f;
            }

            string[] parts = filterStr.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim())
                .Where(s => s.Length > 0)
                .ToArray();

            List<string> exactNames = new List<string>();
            List<string> groupRegexes = new List<string>();
            foreach (string part in parts)
            {
                // Full method name (e.g. Ldoe.Tests.Tools.CatalogExporterTests.ExportGameCatalog) works for [Explicit] tests via testNames
                int dotCount = part.Count(c => c == '.');
                if (dotCount >= 4 || part.Contains("("))
                {
                    exactNames.Add(part);
                }
                else
                {
                    groupRegexes.Add(Regex.Escape(part));
                }
            }

            if (exactNames.Count > 0 && groupRegexes.Count == 0)
            {
                f.testNames = exactNames.ToArray();
            }
            else if (groupRegexes.Count > 0 && exactNames.Count == 0)
            {
                f.groupNames = groupRegexes.ToArray();
            }
            else
            {
                // Mixed list (e.g. check --fast combines one exact method + one fixture class)
                List<string> allRegex = new List<string>(groupRegexes);
                allRegex.AddRange(exactNames.Select(Regex.Escape));
                f.groupNames = allRegex.ToArray();
            }
            return f;
        }

        private static void FinishCompileRequest(ActiveRequest active)
        {
            TryDelete(ActiveRequestPath);
            double dur = (DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() / 1000.0) - active.StartUnix;
            bool failed = EditorUtility.scriptCompilationFailed;
            List<string> errs = new List<string>(_compileErrors);
            if (File.Exists(CompileErrorsPath))
            {
                errs.AddRange(File.ReadAllLines(CompileErrorsPath));
            }
            errs = errs.Distinct().ToList();
            TryDelete(CompileErrorsPath);
            _compileErrors.Clear();
            WriteResponse(active.Id, ok: !failed, durationSec: dur, errors: errs);
        }

        private static void OnTestRunFinished(ITestResultAdaptor result)
        {
            CloseTestLogWriter();
            ActiveRequest active = ReadActiveRequest();
            if (active == null || active.Action != "run_tests")
            {
                return;
            }
            TryDelete(ActiveRequestPath);

            try
            {
                if (!string.IsNullOrEmpty(active.XmlOut))
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(active.XmlOut));
                    TestRunnerApi.SaveResultToFile(result, active.XmlOut);
                }
                bool ok = result.FailCount == 0 && result.PassCount > 0;
                double dur = (DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() / 1000.0) - active.StartUnix;
                WriteResponse(
                    active.Id,
                    ok: ok,
                    durationSec: dur,
                    message: $"passed={result.PassCount} failed={result.FailCount} skipped={result.SkipCount}");
            }
            catch (Exception ex)
            {
                WriteResponse(active.Id, ok: false, error: ex.ToString());
            }
        }

        private static void ResumeLogCaptureIfTestActive()
        {
            ActiveRequest active = ReadActiveRequest();
            if (active != null && active.Action == "run_tests" && !string.IsNullOrEmpty(active.LogOut))
            {
                StartTestLogWriter(active.LogOut);
            }
        }

        private static void StartTestLogWriter(string logOut)
        {
            CloseTestLogWriter();
            if (string.IsNullOrEmpty(logOut)) return;
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(logOut));
                _testLogWriter = new StreamWriter(new FileStream(logOut, FileMode.Append, FileAccess.Write, FileShare.ReadWrite), new UTF8Encoding(false))
                {
                    AutoFlush = true
                };
                Application.logMessageReceivedThreaded -= OnCapturedLog;
                Application.logMessageReceivedThreaded += OnCapturedLog;
            }
            catch { }
        }

        private static void CloseTestLogWriter()
        {
            Application.logMessageReceivedThreaded -= OnCapturedLog;
            if (_testLogWriter != null)
            {
                try { _testLogWriter.Dispose(); } catch { }
                _testLogWriter = null;
            }
        }

        private static void OnCapturedLog(string condition, string stackTrace, LogType type)
        {
            StreamWriter w = _testLogWriter;
            if (w == null) return;
            try
            {
                lock (w)
                {
                    w.WriteLine($"[{type}] {condition}");
                    if ((type == LogType.Exception || type == LogType.Error) && !string.IsNullOrEmpty(stackTrace))
                    {
                        w.WriteLine(stackTrace);
                    }
                }
            }
            catch { }
        }

        private static void WriteHeartbeat(string state)
        {
            try
            {
                Directory.CreateDirectory(DaemonDir);
                double unix = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() / 1000.0;
                int pid = System.Diagnostics.Process.GetCurrentProcess().Id;
                string json =
                    $"{{\"pid\":{pid},\"unixTime\":{unix.ToString("F3", System.Globalization.CultureInfo.InvariantCulture)}," +
                    $"\"batchmode\":{(Application.isBatchMode ? "true" : "false")},\"state\":\"{state}\"}}";
                string tmp = HeartbeatPath + ".tmp";
                File.WriteAllText(tmp, json);
                if (File.Exists(HeartbeatPath)) File.Replace(tmp, HeartbeatPath, null);
                else File.Move(tmp, HeartbeatPath);
            }
            catch { }
        }

        private static void WriteResponse(
            string id,
            bool ok,
            string message = null,
            string error = null,
            double durationSec = 0,
            List<string> errors = null)
        {
            Directory.CreateDirectory(ResponsesDir);
            StringBuilder sb = new StringBuilder();
            sb.Append("{\"id\":\"").Append(Esc(id)).Append("\",\"ok\":").Append(ok ? "true" : "false");
            sb.Append(",\"durationSec\":").Append(durationSec.ToString("F2", System.Globalization.CultureInfo.InvariantCulture));
            if (!string.IsNullOrEmpty(message)) sb.Append(",\"message\":\"").Append(Esc(message)).Append("\"");
            if (!string.IsNullOrEmpty(error)) sb.Append(",\"error\":\"").Append(Esc(error)).Append("\"");
            if (errors != null && errors.Count > 0)
            {
                sb.Append(",\"errors\":[");
                for (int i = 0; i < errors.Count; i++)
                {
                    if (i > 0) sb.Append(",");
                    sb.Append("\"").Append(Esc(errors[i])).Append("\"");
                }
                sb.Append("]");
            }
            sb.Append("}");
            string tmp = Path.Combine(ResponsesDir, id + ".tmp");
            string dst = Path.Combine(ResponsesDir, id + ".json");
            File.WriteAllText(tmp, sb.ToString());
            if (File.Exists(dst)) File.Replace(tmp, dst, null);
            else File.Move(tmp, dst);
        }

        private sealed class ActiveRequest
        {
            public string Id;
            public string Action;
            public string XmlOut;
            public string LogOut;
            public double StartUnix;
        }

        private static void WriteActiveRequest(ActiveRequest req)
        {
            Directory.CreateDirectory(DaemonDir);
            string json =
                $"{{\"id\":\"{Esc(req.Id)}\",\"action\":\"{Esc(req.Action)}\"," +
                $"\"xmlOut\":\"{Esc(req.XmlOut)}\",\"logOut\":\"{Esc(req.LogOut)}\"," +
                $"\"startUnix\":{req.StartUnix.ToString("F3", System.Globalization.CultureInfo.InvariantCulture)}}}";
            File.WriteAllText(ActiveRequestPath, json);
        }

        private static ActiveRequest ReadActiveRequest()
        {
            if (!File.Exists(ActiveRequestPath)) return null;
            try
            {
                string raw = File.ReadAllText(ActiveRequestPath);
                Match mStart = Regex.Match(raw, "\"startUnix\"\\s*:\\s*([0-9.]+)");
                double start = mStart.Success ? double.Parse(mStart.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture) : 0;
                return new ActiveRequest
                {
                    Id = ExtractString(raw, "id"),
                    Action = ExtractString(raw, "action"),
                    XmlOut = ExtractString(raw, "xmlOut"),
                    LogOut = ExtractString(raw, "logOut"),
                    StartUnix = start,
                };
            }
            catch
            {
                return null;
            }
        }

        private static string ExtractString(string json, string key)
        {
            Match m = Regex.Match(json, $"\"{Regex.Escape(key)}\"\\s*:\\s*\"((?:\\\\.|[^\"\\\\])*)\"");
            return m.Success ? Regex.Unescape(m.Groups[1].Value) : string.Empty;
        }

        private static Dictionary<string, string> ExtractFlatStringDict(string json, string key)
        {
            Dictionary<string, string> dict = new Dictionary<string, string>(StringComparer.Ordinal);
            Match mObj = Regex.Match(json, $"\"{Regex.Escape(key)}\"\\s*:\\s*\\{{([^}}]*)\\}}");
            if (!mObj.Success) return dict;
            foreach (Match kv in Regex.Matches(mObj.Groups[1].Value, "\"((?:\\\\.|[^\"\\\\])*)\"\\s*:\\s*\"((?:\\\\.|[^\"\\\\])*)\""))
            {
                dict[Regex.Unescape(kv.Groups[1].Value)] = Regex.Unescape(kv.Groups[2].Value);
            }
            return dict;
        }

        private static string Esc(string s)
        {
            if (string.IsNullOrEmpty(s)) return string.Empty;
            return s.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n").Replace("\r", "\\r");
        }

        private static void TryDelete(string path)
        {
            try { if (File.Exists(path)) File.Delete(path); } catch { }
        }

        private sealed class DaemonTestCallbacks : ICallbacks
        {
            public void RunStarted(ITestAdaptor testsToRun) { }
            public void TestStarted(ITestAdaptor test) { }
            public void TestFinished(ITestResultAdaptor result) { }
            public void RunFinished(ITestResultAdaptor result) => OnTestRunFinished(result);
        }
    }
}

#if LDOE_DEV || DEVELOPMENT_BUILD || UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using System.Threading;
using Assets.Core.Any;
using Assets.Core.Game.Battle;
using Assets.Core.Game.GlobalMap;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Users;
using Core.Models.Builder;
using Ldoe.Runtime.Rendering;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using Debug = UnityEngine.Debug;

namespace Ldoe.Runtime.DebugTools
{
    /// <summary>
    /// Persistent local TCP NDJSON control bridge for ultra-fast debugging,
    /// location inspection, and parallel standalone sweeps without Unity Editor overhead.
    /// Activates ONLY when LDOE_LIVE_PORT env var or -ldoe-live-port CLI arg is provided.
    /// </summary>
    public sealed class LdoeLiveBridge : MonoBehaviour
    {
        private sealed class PendingRequest
        {
            public string RawLine;
            public TcpClient Client;
            public StreamWriter Writer;
        }

        private static LdoeLiveBridge _instance;

        private TcpListener _listener;
        private Thread _acceptThread;
        private volatile bool _stopping;
        private int _boundPort;
        private bool _busy;

        private readonly ConcurrentQueue<PendingRequest> _queue = new ConcurrentQueue<PendingRequest>();
        private readonly object _logLock = new object();
        private readonly List<string> _exceptions = new List<string>();
        private readonly List<string> _errors = new List<string>();
        private float _fpsEma = 60f;
        private float _bootStartRealtime;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _instance = null;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AutoStartIfConfigured()
        {
            if (_instance != null) return;
            if (!TryGetConfiguredPort(out int port)) return;

            GameObject go = new GameObject("_LdoeLiveBridge");
            DontDestroyOnLoad(go);
            _instance = go.AddComponent<LdoeLiveBridge>();
            _instance.StartServer(port);
        }

        private static bool TryGetConfiguredPort(out int port)
        {
            port = -1;
            string env = Environment.GetEnvironmentVariable("LDOE_LIVE_PORT");
            if (!string.IsNullOrWhiteSpace(env) && int.TryParse(env.Trim(), out int envPort) && envPort >= 0)
            {
                port = envPort;
                return true;
            }

            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
            {
                if (string.Equals(args[i], "-ldoe-live-port", StringComparison.OrdinalIgnoreCase) &&
                    int.TryParse(args[i + 1], out int argPort) && argPort >= 0)
                {
                    port = argPort;
                    return true;
                }
            }
            return false;
        }

        private void StartServer(int port)
        {
            _bootStartRealtime = Time.realtimeSinceStartup;
            Application.runInBackground = true;
            Debug.developerConsoleVisible = false;
            Debug.developerConsoleEnabled = false;
            Application.logMessageReceivedThreaded += OnLogMessage;

            try
            {
                _listener = new TcpListener(IPAddress.Loopback, port);
                _listener.Start();
                _boundPort = ((IPEndPoint)_listener.LocalEndpoint).Port;

                _acceptThread = new Thread(AcceptLoop)
                {
                    IsBackground = true,
                    Name = "LdoeLiveBridge-Accept"
                };
                _acceptThread.Start();

                WriteReadyFile();
                Debug.Log($"[LdoeLiveBridge] Listening on 127.0.0.1:{_boundPort} (pid={Process.GetCurrentProcess().Id})");
            }
            catch (Exception ex)
            {
                Debug.LogError("[LdoeLiveBridge] Failed to start TCP server: " + ex);
            }
        }

        private void WriteReadyFile()
        {
            string readyFile = Environment.GetEnvironmentVariable("LDOE_LIVE_READY_FILE");
            if (string.IsNullOrWhiteSpace(readyFile)) return;
            try
            {
                string dir = Path.GetDirectoryName(readyFile);
                if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
                string tmp = readyFile + ".tmp";
                File.WriteAllText(tmp,
                    $"{{\"ok\":true,\"pid\":{Process.GetCurrentProcess().Id},\"port\":{_boundPort},\"unity\":\"{Escape(Application.unityVersion)}\"}}");
                if (File.Exists(readyFile)) File.Delete(readyFile);
                File.Move(tmp, readyFile);
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[LdoeLiveBridge] Could not write ready file: " + ex.Message);
            }
        }

        private void OnDestroy()
        {
            _stopping = true;
            Application.logMessageReceivedThreaded -= OnLogMessage;
            try { _listener?.Stop(); } catch { }
            if (_instance == this) _instance = null;
        }

        private void OnLogMessage(string condition, string stackTrace, LogType type)
        {
            if (stackTrace != null && stackTrace.Contains("UnityEditor.Search.SearchDatabase")) return;
            if (type != LogType.Exception && type != LogType.Error) return;

            string firstFrame = string.Empty;
            if (!string.IsNullOrEmpty(stackTrace))
            {
                int nl = stackTrace.IndexOf('\n');
                firstFrame = (nl >= 0 ? stackTrace.Substring(0, nl) : stackTrace).Trim();
            }
            string entry = string.IsNullOrEmpty(firstFrame) ? condition : $"{condition} | {firstFrame}";

            lock (_logLock)
            {
                if (type == LogType.Exception)
                {
                    if (_exceptions.Count < 200) _exceptions.Add(entry);
                }
                else
                {
                    if (_errors.Count < 200) _errors.Add(entry);
                }
            }
        }

        private void AcceptLoop()
        {
            while (!_stopping)
            {
                try
                {
                    TcpClient client = _listener.AcceptTcpClient();
                    client.NoDelay = true;
                    ThreadPool.QueueUserWorkItem(_ => HandleClient(client));
                }
                catch
                {
                    if (_stopping) break;
                    Thread.Sleep(25);
                }
            }
        }

        private void HandleClient(TcpClient client)
        {
            try
            {
                NetworkStream stream = client.GetStream();
                stream.ReadTimeout = 10000;
                StreamReader reader = new StreamReader(stream, Encoding.UTF8, false, 4096, leaveOpen: true);
                StreamWriter writer = new StreamWriter(stream, new UTF8Encoding(false), 4096, leaveOpen: true) { AutoFlush = true };

                string line = reader.ReadLine();
                if (string.IsNullOrWhiteSpace(line))
                {
                    client.Close();
                    return;
                }

                _queue.Enqueue(new PendingRequest
                {
                    RawLine = line,
                    Client = client,
                    Writer = writer
                });
            }
            catch
            {
                try { client.Close(); } catch { }
            }
        }

        private void Update()
        {
            float dt = Time.unscaledDeltaTime;
            if (dt > 0.0001f && dt < 1f)
            {
                _fpsEma = Mathf.Lerp(_fpsEma, 1f / dt, 0.1f);
            }

            if (_busy) return;
            if (_queue.TryDequeue(out PendingRequest req))
            {
                StartCoroutine(ProcessRequestCoroutine(req));
            }
        }

        private void LateUpdate()
        {
            if (Debug.developerConsoleVisible)
            {
                Debug.developerConsoleVisible = false;
            }
        }

        private IEnumerator ProcessRequestCoroutine(PendingRequest req)
        {
            _busy = true;
            string responseJson = "{\"ok\":false,\"error\":\"internal\"}";
            bool shouldQuit = false;
            string cmd = ExtractString(req.RawLine, "cmd") ?? string.Empty;

            if (cmd == "wait_boot")
            {
                float timeout = ExtractFloat(req.RawLine, "timeout", 60f);
                bool ok = false;
                float deadline = Time.realtimeSinceStartup + timeout;
                while (Time.realtimeSinceStartup < deadline)
                {
                    GameManager gm = GameManager.Instance;
                    if (gm != null && gm.LoadCompleted && gm.GameSceneManager != null &&
                        !gm.GameSceneManager.IsLoading && !string.IsNullOrEmpty(GetCurrentSceneId(gm)))
                    {
                        ok = true;
                        break;
                    }
                    yield return null;
                }
                if (ok)
                {
                    yield return null;
                    double bootMs = (Time.realtimeSinceStartup - _bootStartRealtime) * 1000.0;
                    responseJson = $"{{\"ok\":true,\"bootMs\":{Fmt(bootMs)},\"scene\":\"{Escape(GetCurrentSceneId(GameManager.Instance))}\",\"location\":\"{Escape(GetCurrentLocationId(GameManager.Instance))}\"}}";
                }
                else
                {
                    responseJson = $"{{\"ok\":false,\"error\":\"Timed out waiting for boot after {Fmt(timeout)}s\"}}";
                }
            }
            else if (cmd == "reset")
            {
                yield return ResetPlayerStateCoroutine();
                responseJson = SafeCall(BuildStateJson);
            }
            else if (cmd == "enter")
            {
                string loc = ExtractString(req.RawLine, "location") ?? "home";
                int lvl = ExtractInt(req.RawLine, "level", 0);
                bool fresh = ExtractBool(req.RawLine, "fresh", true);
                float settle = ExtractFloat(req.RawLine, "settle", 0.35f);
                bool checkSave = ExtractBool(req.RawLine, "checkSave", false);
                string shotPath = ExtractString(req.RawLine, "shot") ?? string.Empty;
                string resultHolder = null;
                yield return EnterAndCheckCoroutine(loc, lvl, fresh, settle, checkSave, shotPath, r => resultHolder = r);
                responseJson = resultHolder ?? "{\"ok\":false,\"error\":\"enter failed\"}";
            }
            else if (cmd == "sweep")
            {
                List<string> targets = ExtractStringArray(req.RawLine, "locations");
                float settle = ExtractFloat(req.RawLine, "settle", 0.25f);
                bool checkSave = ExtractBool(req.RawLine, "checkSave", false);
                string shotDir = ExtractString(req.RawLine, "shotDir") ?? string.Empty;
                StringBuilder sb = new StringBuilder();
                sb.Append("{\"ok\":true,\"results\":[");
                for (int i = 0; i < targets.Count; i++)
                {
                    string spec = targets[i];
                    string locId = spec;
                    int lvl = 0;
                    int colon = spec.LastIndexOf(':');
                    if (colon > 0 && int.TryParse(spec.Substring(colon + 1), out int parsedLvl))
                    {
                        locId = spec.Substring(0, colon);
                        lvl = parsedLvl;
                    }
                    string shotPath = string.IsNullOrEmpty(shotDir) ? string.Empty : Path.Combine(shotDir, $"loc_{locId}_L{lvl}.png");
                    string itemJson = null;
                    yield return EnterAndCheckCoroutine(locId, lvl, true, settle, checkSave, shotPath, r => itemJson = r);
                    if (i > 0) sb.Append(',');
                    sb.Append(itemJson ?? "{\"ok\":false,\"error\":\"null result\"}");
                }
                sb.Append("]}");
                responseJson = sb.ToString();
            }
            else if (cmd == "shot")
            {
                string path = ExtractString(req.RawLine, "path") ?? string.Empty;
                string err = null;
                yield return CaptureScreenshotCoroutine(path, e => err = e);
                responseJson = string.IsNullOrEmpty(err)
                    ? $"{{\"ok\":true,\"path\":\"{Escape(path)}\"}}"
                    : $"{{\"ok\":false,\"error\":\"{Escape(err)}\"}}";
            }
            else
            {
                responseJson = SafeCall(() => HandleSyncCommand(cmd, req.RawLine, ref shouldQuit));
            }

            try
            {
                req.Writer.WriteLine(responseJson);
                req.Writer.Flush();
            }
            catch { }
            finally
            {
                try { req.Client.Close(); } catch { }
                _busy = false;
            }

            if (shouldQuit)
            {
                yield return null;
                Application.Quit(0);
            }
        }

        private static string SafeCall(Func<string> fn)
        {
            try
            {
                return fn();
            }
            catch (Exception ex)
            {
                return $"{{\"ok\":false,\"error\":\"{Escape(ex.GetType().Name + ": " + ex.Message)}\"}}";
            }
        }

        private string HandleSyncCommand(string cmd, string rawLine, ref bool shouldQuit)
        {
            switch (cmd)
            {
                case "ping":
                    return BuildPingJson();

                case "state":
                    return BuildStateJson();

                case "tp":
                {
                    float x = ExtractFloat(rawLine, "x", 0f);
                    float y = ExtractFloat(rawLine, "y", 0f);
                    float z = ExtractFloat(rawLine, "z", 0f);
                    GameManager gm = GameManager.Instance;
                    if (gm?.Player?.Character == null)
                    {
                        return "{\"ok\":false,\"error\":\"Player character not ready\"}";
                    }
                    gm.Player.Character.SetPosition(new Vector3(x, y, z));
                    return $"{{\"ok\":true,\"pos\":[{Fmt(x)},{Fmt(y)},{Fmt(z)}]}}";
                }

                case "give":
                    return GiveItemJson(ExtractString(rawLine, "item") ?? string.Empty, ExtractInt(rawLine, "count", 1));

                case "dialog":
                    return HandleDialogJson(
                        ExtractString(rawLine, "id") ?? string.Empty,
                        ExtractBool(rawLine, "overlay", false),
                        ExtractBool(rawLine, "closeAll", false));

                case "scene_tree":
                    return BuildSceneTreeJson(
                        ExtractString(rawLine, "filter") ?? string.Empty,
                        ExtractInt(rawLine, "maxDepth", 4),
                        ExtractInt(rawLine, "limit", 150));

                case "ui_tree":
                    return BuildUiTreeJson(ExtractInt(rawLine, "limit", 120));

                case "inspect":
                    return InspectObjectJson(ExtractString(rawLine, "target") ?? string.Empty, ExtractInt(rawLine, "limit", 60));

                case "errors":
                    return BuildErrorsJson(ExtractBool(rawLine, "clear", false));

                case "visual":
                {
                    string mode = ExtractString(rawLine, "mode") ?? "toggle";
                    if (string.Equals(mode, "classic", StringComparison.OrdinalIgnoreCase))
                        LdoeVisualProfile.SetPreset(LdoeVisualPreset.Classic, savePref: false);
                    else if (string.Equals(mode, "enhanced", StringComparison.OrdinalIgnoreCase))
                        LdoeVisualProfile.SetPreset(LdoeVisualPreset.Enhanced, savePref: false);
                    else
                        LdoeVisualProfile.Toggle();
                    return $"{{\"ok\":true,\"visualMode\":\"{LdoeVisualProfile.CurrentPreset}\"}}";
                }

                case "quit":
                    shouldQuit = true;
                    return "{\"ok\":true,\"message\":\"quitting\"}";

                default:
                    return $"{{\"ok\":false,\"error\":\"Unknown cmd '{Escape(cmd)}'\"}}";
            }
        }

        private string BuildPingJson()
        {
            GameManager gm = GameManager.Instance;
            bool booted = gm != null && gm.LoadCompleted;
            return $"{{\"ok\":true,\"pid\":{Process.GetCurrentProcess().Id},\"port\":{_boundPort}," +
                   $"\"booted\":{(booted ? "true" : "false")},\"scene\":\"{Escape(GetCurrentSceneId(gm))}\"," +
                   $"\"location\":\"{Escape(GetCurrentLocationId(gm))}\",\"fps\":{Fmt(_fpsEma)}}}";
        }

        private string BuildStateJson()
        {
            GameManager gm = GameManager.Instance;
            if (gm == null || !gm.LoadCompleted)
            {
                return "{\"ok\":false,\"error\":\"GameManager not booted\"}";
            }
            CharacterModel ch = gm.Player?.Character;
            LocationModel loc = gm.LocationsManager?.Current;
            Vector3 p = ch != null ? ch.Position : Vector3.zero;
            double hp = ch?.Stats?["health"]?.GetAmount() ?? 0;
            double hunger = ch?.Stats?["hunger"]?.GetAmount() ?? 0;
            double thirst = ch?.Stats?["thirst"]?.GetAmount() ?? 0;
            double energy = 0;
            try
            {
                var e = gm.Player?.Context?.SyncModels?.UserModel?.Resources?.Get<Framework.Legacy.Resource.Renewable.RenewableResource>("energy");
                if (e != null) energy = e.Amount;
            }
            catch { }
            double levelNum = 0;
            try
            {
                if (gm.Player?.Resources != null && gm.Player.Resources.ContainsKey("level"))
                {
                    levelNum = gm.Player.Resources["level"]?.GetAmount() ?? 0;
                }
            }
            catch { }
            BattleController bc = FindFirstObjectByType<BattleController>();
            bool builderMode = bc != null && bc.BuilderController != null && bc.BuilderController.BuilderMode;

            int excCount, errCount;
            lock (_logLock)
            {
                excCount = _exceptions.Count;
                errCount = _errors.Count;
            }

            return $"{{\"ok\":true,\"scene\":\"{Escape(GetCurrentSceneId(gm))}\"," +
                   $"\"location\":\"{Escape(GetCurrentLocationId(gm))}\"," +
                   $"\"levelId\":\"{Escape(loc?.Description?.Id ?? string.Empty)}\"," +
                   $"\"pos\":[{Fmt(p.x)},{Fmt(p.y)},{Fmt(p.z)}]," +
                   $"\"hp\":{Fmt(hp)},\"hunger\":{Fmt(hunger)},\"thirst\":{Fmt(thirst)}," +
                   $"\"energy\":{Fmt(energy)},\"playerLevel\":{Fmt(levelNum)}," +
                   $"\"isDead\":{(ch != null && ch.IsDead ? "true" : "false")}," +
                   $"\"builderMode\":{(builderMode ? "true" : "false")}," +
                   $"\"characters\":{(loc?.Characters?.Count ?? 0)}," +
                   $"\"grassInstances\":{Ldoe.Runtime.Rendering.LdoeGpuGrassField.ActiveInstanceCount}," +
                   $"\"heicPack\":{Ldoe.Runtime.Rendering.LdoeMetalTexStreamer.PackTextureCount}," +
                   $"\"heicDecoded\":{Ldoe.Runtime.Rendering.LdoeMetalTexStreamer.DecodedTextureCount}," +
                   $"\"heicSwapped\":{Ldoe.Runtime.Rendering.LdoeMetalTexStreamer.SwappedSlots}," +
                   $"\"heicGpuMs\":{Fmt(Ldoe.Runtime.Rendering.LdoeMetalTexStreamer.TotalGpuMs)}," +
                   $"\"fps\":{Fmt(_fpsEma)},\"exceptions\":{excCount},\"errors\":{errCount}}}";
        }

        private IEnumerator ResetPlayerStateCoroutine()
        {
            GameManager gm = GameManager.Instance;
            if (gm == null || !gm.LoadCompleted) yield break;

            try
            {
                gm.ModelView?.DialogsModel?.HideAllOverlayDialogs();
                gm.ModelView?.DialogsModel?.HideDialog();
            }
            catch { }

            BattleController bc = FindFirstObjectByType<BattleController>();
            if (bc != null && bc.BuilderController != null && bc.BuilderController.BuilderMode)
            {
                bc.BuilderController.ChangeBuilderMode(false);
                yield return null;
            }

            CharacterModel ch = gm.Player?.Character;
            if (ch != null)
            {
                if (ch.IsDead) gm.Player.ReviveCharacter();
                ch.Stats?["health"]?.SetAmount(100.0);
                ch.Stats?["hunger"]?.SetAmount(100.0);
                ch.Stats?["thirst"]?.SetAmount(100.0);
            }

            yield return WaitForSaveIdleCoroutine();
        }

        private IEnumerator WaitForSaveIdleCoroutine(float timeoutSec = 5f)
        {
            float deadline = Time.realtimeSinceStartup + timeoutSec;
            while (GameManager.Instance?.CryptoManager != null &&
                   GameManager.Instance.CryptoManager.SaveInProgress &&
                   Time.realtimeSinceStartup < deadline)
            {
                yield return null;
            }
        }

        private IEnumerator EnterAndCheckCoroutine(
            string locationId,
            int level,
            bool fresh,
            float settleSeconds,
            bool checkSave,
            string shotPath,
            Action<string> onDone)
        {
            GameManager gm = GameManager.Instance;
            if (gm == null || !gm.LoadCompleted)
            {
                onDone("{\"ok\":false,\"error\":\"GameManager not booted\"}");
                yield break;
            }

            int excBefore, errBefore;
            lock (_logLock)
            {
                excBefore = _exceptions.Count;
                errBefore = _errors.Count;
            }

            Stopwatch sw = Stopwatch.StartNew();
            string errMsg = null;
            int clampedLevel = level;
            string expectedLevelId = string.Empty;
            string resolvedId = ResolveLocationId(gm, locationId);

            if (string.Equals(locationId, "global_map", StringComparison.OrdinalIgnoreCase))
            {
                yield return ResetPlayerStateCoroutine();
                gm.GameSceneManager.SwitchLevel("global_map");
                yield return WaitForSceneCoroutine(gm, "global_map", 25f, e => errMsg = e);
            }
            else
            {
                GlobalMapDescription gmDesc = gm.References.GlobalMaps["0"];
                if (!gmDesc.Locations.TryGetValue(resolvedId, out GlobalMapLocationDescription locDesc))
                {
                    onDone($"{{\"ok\":false,\"location\":\"{Escape(locationId)}\",\"error\":\"Unknown locationId '{Escape(locationId)}'\"}}");
                    yield break;
                }

                clampedLevel = Mathf.Clamp(level, 0, Math.Max(0, locDesc.Levels.Count - 1));
                expectedLevelId = locDesc.LevelIds[clampedLevel];

                yield return ResetPlayerStateCoroutine();

                string targetSceneId = null;
                try
                {
                    if (gm.Player.GlobalMapMovement.IsInsideLocation)
                    {
                        gm.LocationsManager.LeaveLocation(gm.Player.GlobalMapMovement.LastInsideLocation);
                    }
                    if (fresh)
                    {
                        gm.LocationsManager.GlobalMap.ReloadLocation(gm.Player, locDesc.Id, clampedLevel, null, true);
                    }
                    gm.Player.GlobalMapMovement.SetLocation(locDesc, clampedLevel, string.Empty);
                    LocationModel targetLoc = gm.LocationsManager.GetLocation(locDesc.Id, clampedLevel);
                    targetSceneId = gm.References.LocationsView[targetLoc.Description.Id].Scene;
                    gm.GameSceneManager.SwitchLevel(targetSceneId);
                }
                catch (Exception ex)
                {
                    Debug.LogException(ex);
                    string firstLine = ex.StackTrace != null ? ex.StackTrace.Split('\n')[0].Trim() : string.Empty;
                    errMsg = $"{ex.GetType().Name}: {ex.Message} | {firstLine}";
                }
                if (string.IsNullOrEmpty(errMsg) && !string.IsNullOrEmpty(targetSceneId))
                {
                    yield return WaitForSceneCoroutine(gm, targetSceneId, 25f, e => errMsg = e);
                }
            }

            double loadMs = sw.Elapsed.TotalMilliseconds;
            if (settleSeconds > 0f && string.IsNullOrEmpty(errMsg))
            {
                yield return new WaitForSecondsRealtime(settleSeconds);
            }

            LocationModel loc = gm.LocationsManager?.Current;
            CharacterModel playerChar = gm.Player?.Character;
            Vector3 pPos = playerChar != null ? playerChar.Position : Vector3.zero;
            bool nanPos = float.IsNaN(pPos.x) || float.IsNaN(pPos.y) || float.IsNaN(pPos.z);
            bool onNavMesh = !nanPos && NavMesh.SamplePosition(pPos, out _, 8f, NavMesh.AllAreas);

            int brokenShaders = 0;
            int nullMaterials = 0;
            Renderer[] renderers = FindObjectsByType<Renderer>(FindObjectsSortMode.None);
            for (int i = 0; i < renderers.Length; i++)
            {
                Renderer r = renderers[i];
                if (r == null || !r.enabled || !r.gameObject.activeInHierarchy) continue;
                Material[] mats = r.sharedMaterials;
                for (int m = 0; m < mats.Length; m++)
                {
                    if (mats[m] == null) nullMaterials++;
                    else if (mats[m].shader == null || mats[m].shader.name == "Hidden/InternalErrorShader") brokenShaders++;
                }
            }

            double saveMs = -1;
            bool saveOk = true;
            if (checkSave && string.IsNullOrEmpty(errMsg))
            {
                yield return WaitForSaveIdleCoroutine();
                Stopwatch saveSw = Stopwatch.StartNew();
                try
                {
                    CryptoManager.SetForcedSave();
                    gm.CryptoManager.FlushSaveSync();
                    saveMs = saveSw.Elapsed.TotalMilliseconds;
                    IDictionary<string, object> parsed = gm.CryptoManager.GetData(gm.References);
                    saveOk = parsed != null && parsed.Count > 0;
                }
                catch (Exception ex)
                {
                    saveOk = false;
                    errMsg = $"Save failed: {ex.GetType().Name}: {ex.Message}";
                }
            }

            if (!string.IsNullOrEmpty(shotPath) && string.IsNullOrEmpty(errMsg))
            {
                yield return CaptureScreenshotCoroutine(shotPath, _ => { });
            }

            List<string> newExc = new List<string>();
            List<string> newErr = new List<string>();
            lock (_logLock)
            {
                for (int i = excBefore; i < _exceptions.Count; i++) newExc.Add(_exceptions[i]);
                for (int i = errBefore; i < _errors.Count; i++) newErr.Add(_errors[i]);
            }

            bool passed = string.IsNullOrEmpty(errMsg) &&
                          !nanPos &&
                          (playerChar == null || !playerChar.IsDead) &&
                          brokenShaders == 0 &&
                          saveOk &&
                          newExc.Count == 0 &&
                          newErr.Count == 0;

            StringBuilder sb = new StringBuilder();
            sb.Append("{\"ok\":").Append(passed ? "true" : "false");
            sb.Append(",\"location\":\"").Append(Escape(locationId)).Append('"');
            sb.Append(",\"resolved\":\"").Append(Escape(resolvedId)).Append('"');
            sb.Append(",\"level\":").Append(clampedLevel);
            sb.Append(",\"levelId\":\"").Append(Escape(loc?.Description?.Id ?? expectedLevelId)).Append('"');
            sb.Append(",\"scene\":\"").Append(Escape(GetCurrentSceneId(gm))).Append('"');
            sb.Append(",\"loadMs\":").Append(Fmt(loadMs));
            sb.Append(",\"saveMs\":").Append(Fmt(saveMs));
            sb.Append(",\"onNavMesh\":").Append(onNavMesh ? "true" : "false");
            sb.Append(",\"characters\":").Append(loc?.Characters?.Count ?? 0);
            sb.Append(",\"renderers\":").Append(renderers.Length);
            sb.Append(",\"brokenShaders\":").Append(brokenShaders);
            sb.Append(",\"nullMaterials\":").Append(nullMaterials);
            sb.Append(",\"exceptions\":").Append(newExc.Count);
            sb.Append(",\"errors\":").Append(newErr.Count);
            if (!string.IsNullOrEmpty(errMsg))
            {
                sb.Append(",\"error\":\"").Append(Escape(errMsg)).Append('"');
            }
            if (newExc.Count > 0)
            {
                sb.Append(",\"exceptionList\":").Append(JsonStringArray(newExc, 6));
            }
            if (newErr.Count > 0)
            {
                sb.Append(",\"errorList\":").Append(JsonStringArray(newErr, 6));
            }
            if (!string.IsNullOrEmpty(shotPath))
            {
                sb.Append(",\"shot\":\"").Append(Escape(shotPath)).Append('"');
            }
            sb.Append('}');
            onDone(sb.ToString());
        }

        private IEnumerator WaitForSceneCoroutine(GameManager gm, string expectedSceneId, float timeoutSec, Action<string> onError)
        {
            float deadline = Time.realtimeSinceStartup + timeoutSec;
            while (Time.realtimeSinceStartup < deadline)
            {
                if (gm != null && gm.GameSceneManager != null && !gm.GameSceneManager.IsLoading &&
                    GetCurrentSceneId(gm) == expectedSceneId)
                {
                    yield return null;
                    yield break;
                }
                yield return null;
            }
            onError($"Timed out waiting for scene '{expectedSceneId}' (current='{GetCurrentSceneId(gm)}')");
        }

        private string GiveItemJson(string itemId, int count)
        {
            GameManager gm = GameManager.Instance;
            if (gm == null || !gm.LoadCompleted) return "{\"ok\":false,\"error\":\"Not booted\"}";
            if (!gm.References.InventoryStacks.ContainsKey(itemId))
            {
                return $"{{\"ok\":false,\"error\":\"Unknown itemId '{Escape(itemId)}'\"}}";
            }
            int remaining = Math.Max(1, count);
            int added = 0;
            while (remaining > 0)
            {
                int chunk = Math.Min(remaining, 20);
                IInventoryStack stack = gm.References.BuildInventoryStack(
                    itemId,
                    new Dictionary<string, object> { ["id"] = itemId, ["amount"] = chunk });
                if (stack != null)
                {
                    gm.Player.Character.Inventories.Add(stack);
                    added += chunk;
                }
                remaining -= chunk;
            }
            return $"{{\"ok\":true,\"item\":\"{Escape(itemId)}\",\"added\":{added}}}";
        }

        private string HandleDialogJson(string dialogId, bool overlay, bool closeAll)
        {
            GameManager gm = GameManager.Instance;
            if (gm == null || !gm.LoadCompleted) return "{\"ok\":false,\"error\":\"Not booted\"}";
            if (closeAll || string.IsNullOrEmpty(dialogId))
            {
                gm.ModelView.DialogsModel.HideAllOverlayDialogs();
                gm.ModelView.DialogsModel.HideDialog();
                return "{\"ok\":true,\"action\":\"closed\"}";
            }
            if (overlay)
            {
                gm.ModelView.DialogsModel.ShowOverlayDialog(new DialogParams(dialogId, null));
            }
            else
            {
                gm.ModelView.DialogsModel.ShowDialogAsync(new DialogParams(dialogId, null), false);
            }
            return $"{{\"ok\":true,\"dialog\":\"{Escape(dialogId)}\",\"overlay\":{(overlay ? "true" : "false")}}}";
        }

        private IEnumerator CaptureScreenshotCoroutine(string path, Action<string> onError)
        {
            if (string.IsNullOrEmpty(path))
            {
                onError("Missing path");
                yield break;
            }
            yield return new WaitForEndOfFrame();
            try
            {
                string dir = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
                Texture2D tex = ScreenCapture.CaptureScreenshotAsTexture();
                if (tex != null)
                {
                    byte[] png = tex.EncodeToPNG();
                    Destroy(tex);
                    File.WriteAllBytes(path, png);
                    onError(null);
                    yield break;
                }
                onError("CaptureScreenshotAsTexture returned null");
            }
            catch (Exception ex)
            {
                onError(ex.Message);
            }
        }

        private string BuildSceneTreeJson(string filter, int maxDepth, int limit)
        {
            List<string> lines = new List<string>();
            List<string> sceneNames = new List<string>();
            int count = SceneManager.sceneCount;
            for (int s = 0; s < count; s++)
            {
                Scene sc = SceneManager.GetSceneAt(s);
                if (!sc.isLoaded) continue;
                sceneNames.Add(sc.name);
                GameObject[] roots = sc.GetRootGameObjects();
                for (int i = 0; i < roots.Length && lines.Count < limit; i++)
                {
                    CollectTree(roots[i].transform, sc.name, 0, maxDepth, filter, limit, lines);
                }
            }
            return $"{{\"ok\":true,\"scenes\":{JsonStringArray(sceneNames, 16)},\"count\":{lines.Count},\"nodes\":{JsonStringArray(lines, limit)}}}";
        }

        private static void CollectTree(Transform t, string prefix, int depth, int maxDepth, string filter, int limit, List<string> outLines)
        {
            if (outLines.Count >= limit || t == null) return;
            string path = string.IsNullOrEmpty(prefix) ? t.name : prefix + "/" + t.name;
            bool match = string.IsNullOrEmpty(filter) || path.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0;
            if (match)
            {
                Component[] comps = t.GetComponents<Component>();
                StringBuilder cNames = new StringBuilder();
                for (int i = 0; i < comps.Length; i++)
                {
                    if (comps[i] == null || comps[i] is Transform) continue;
                    if (cNames.Length > 0) cNames.Append(',');
                    cNames.Append(comps[i].GetType().Name);
                }
                string activeTag = t.gameObject.activeInHierarchy ? "+" : "-";
                outLines.Add($"{activeTag} {path} [{cNames}]");
            }
            if (depth >= maxDepth) return;
            for (int i = 0; i < t.childCount && outLines.Count < limit; i++)
            {
                CollectTree(t.GetChild(i), path, depth + 1, maxDepth, filter, limit, outLines);
            }
        }

        private string BuildUiTreeJson(int limit)
        {
            List<string> entries = new List<string>();
            Canvas[] canvases = FindObjectsByType<Canvas>(FindObjectsSortMode.None);
            for (int i = 0; i < canvases.Length && entries.Count < limit; i++)
            {
                Canvas c = canvases[i];
                if (c == null || !c.gameObject.activeInHierarchy) continue;
                TMP_Text[] texts = c.GetComponentsInChildren<TMP_Text>(false);
                StringBuilder sample = new StringBuilder();
                int shown = 0;
                for (int t = 0; t < texts.Length && shown < 5; t++)
                {
                    if (texts[t] == null) continue;
                    string txt = texts[t].text;
                    if (string.IsNullOrWhiteSpace(txt)) continue;
                    txt = txt.Replace("\n", " ").Trim();
                    if (txt.Length > 36) txt = txt.Substring(0, 36) + "...";
                    if (sample.Length > 0) sample.Append(" | ");
                    sample.Append(txt);
                    shown++;
                }
                entries.Add($"Canvas:{GetPath(c.transform)} (order={c.sortingOrder}, texts={texts.Length}) [{sample}]");
            }
            return $"{{\"ok\":true,\"count\":{entries.Count},\"ui\":{JsonStringArray(entries, limit)}}}";
        }

        private string InspectObjectJson(string target, int limit)
        {
            if (string.IsNullOrWhiteSpace(target)) return "{\"ok\":false,\"error\":\"Empty target\"}";
            UnityEngine.Object found = GameObject.Find(target);
            if (found == null)
            {
                MonoBehaviour[] all = FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None);
                for (int i = 0; i < all.Length; i++)
                {
                    if (all[i] == null) continue;
                    Type tp = all[i].GetType();
                    if (string.Equals(tp.Name, target, StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(tp.FullName, target, StringComparison.OrdinalIgnoreCase))
                    {
                        found = all[i];
                        break;
                    }
                }
            }
            if (found == null) return $"{{\"ok\":false,\"error\":\"Not found: {Escape(target)}\"}}";

            List<string> fields = new List<string>();
            if (found is GameObject go)
            {
                fields.Add($"activeSelf={go.activeSelf}, activeInHierarchy={go.activeInHierarchy}, pos={go.transform.position}");
                Component[] comps = go.GetComponents<Component>();
                for (int i = 0; i < comps.Length && fields.Count < limit; i++)
                {
                    if (comps[i] != null) fields.Add($"component[{i}]={comps[i].GetType().FullName}");
                }
            }
            else
            {
                Type tp = found.GetType();
                FieldInfo[] fis = tp.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                for (int i = 0; i < fis.Length && fields.Count < limit; i++)
                {
                    try
                    {
                        object val = fis[i].GetValue(found);
                        string s = val == null ? "null" : val.ToString();
                        if (s.Length > 100) s = s.Substring(0, 100) + "...";
                        fields.Add($"{fis[i].Name} ({fis[i].FieldType.Name}) = {s}");
                    }
                    catch { }
                }
            }
            return $"{{\"ok\":true,\"type\":\"{Escape(found.GetType().FullName)}\",\"fields\":{JsonStringArray(fields, limit)}}}";
        }

        private string BuildErrorsJson(bool clear)
        {
            List<string> excCopy;
            List<string> errCopy;
            lock (_logLock)
            {
                excCopy = new List<string>(_exceptions);
                errCopy = new List<string>(_errors);
                if (clear)
                {
                    _exceptions.Clear();
                    _errors.Clear();
                }
            }
            return $"{{\"ok\":true,\"exceptions\":{excCopy.Count},\"errors\":{errCopy.Count}," +
                   $"\"exceptionList\":{JsonStringArray(excCopy, 50)},\"errorList\":{JsonStringArray(errCopy, 50)}}}";
        }

        private static string GetCurrentSceneId(GameManager gm) =>
            gm?.GameSceneManager?.CurrentScene?.View?.Id ?? string.Empty;

        private static string GetCurrentLocationId(GameManager gm) =>
            gm?.LocationsManager?.Current?.Description?.Id ?? string.Empty;

        private static string ResolveLocationId(GameManager gm, string locationId)
        {
            if (string.IsNullOrWhiteSpace(locationId) || gm == null) return locationId;
            var locs = gm.References.GlobalMaps["0"].Locations;
            if (locs.ContainsKey(locationId)) return locationId;
            if (string.Equals(locationId, "Base_01", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(locationId, "home", StringComparison.OrdinalIgnoreCase))
            {
                return gm.Player.GlobalMapMovement.HomeLocationId;
            }
            return locationId;
        }

        private static string GetPath(Transform t)
        {
            List<string> parts = new List<string>();
            while (t != null)
            {
                parts.Add(t.name);
                t = t.parent;
            }
            parts.Reverse();
            return string.Join("/", parts);
        }

        private static string Fmt(double v) => v.ToString("0.##", CultureInfo.InvariantCulture);

        private static string Escape(string s)
        {
            if (string.IsNullOrEmpty(s)) return string.Empty;
            return s.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\r", "").Replace("\n", "\\n");
        }

        private static string JsonStringArray(List<string> list, int limit)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append('[');
            int n = Math.Min(list.Count, limit);
            for (int i = 0; i < n; i++)
            {
                if (i > 0) sb.Append(',');
                sb.Append('"').Append(Escape(list[i])).Append('"');
            }
            sb.Append(']');
            return sb.ToString();
        }

        private static string ExtractString(string json, string key)
        {
            string pattern = "\"" + key + "\"";
            int idx = json.IndexOf(pattern, StringComparison.Ordinal);
            if (idx < 0) return null;
            int colon = json.IndexOf(':', idx + pattern.Length);
            if (colon < 0) return null;
            int i = colon + 1;
            while (i < json.Length && char.IsWhiteSpace(json[i])) i++;
            if (i >= json.Length || json[i] != '"') return null;
            i++;
            StringBuilder sb = new StringBuilder();
            while (i < json.Length)
            {
                char c = json[i++];
                if (c == '\\' && i < json.Length)
                {
                    char n = json[i++];
                    if (n == 'n') sb.Append('\n');
                    else if (n == 't') sb.Append('\t');
                    else sb.Append(n);
                }
                else if (c == '"') break;
                else sb.Append(c);
            }
            return sb.ToString();
        }

        private static int ExtractInt(string json, string key, int def)
        {
            string raw = ExtractScalar(json, key);
            return int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out int v) ? v : def;
        }

        private static float ExtractFloat(string json, string key, float def)
        {
            string raw = ExtractScalar(json, key);
            return float.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out float v) ? v : def;
        }

        private static bool ExtractBool(string json, string key, bool def)
        {
            string raw = ExtractScalar(json, key);
            if (string.Equals(raw, "true", StringComparison.OrdinalIgnoreCase)) return true;
            if (string.Equals(raw, "false", StringComparison.OrdinalIgnoreCase)) return false;
            return def;
        }

        private static string ExtractScalar(string json, string key)
        {
            string pattern = "\"" + key + "\"";
            int idx = json.IndexOf(pattern, StringComparison.Ordinal);
            if (idx < 0) return null;
            int colon = json.IndexOf(':', idx + pattern.Length);
            if (colon < 0) return null;
            int i = colon + 1;
            while (i < json.Length && char.IsWhiteSpace(json[i])) i++;
            int start = i;
            while (i < json.Length && json[i] != ',' && json[i] != '}' && !char.IsWhiteSpace(json[i])) i++;
            return i > start ? json.Substring(start, i - start).Trim('"') : null;
        }

        private static List<string> ExtractStringArray(string json, string key)
        {
            List<string> res = new List<string>();
            string pattern = "\"" + key + "\"";
            int idx = json.IndexOf(pattern, StringComparison.Ordinal);
            if (idx < 0) return res;
            int open = json.IndexOf('[', idx + pattern.Length);
            if (open < 0) return res;
            int i = open + 1;
            while (i < json.Length)
            {
                while (i < json.Length && (char.IsWhiteSpace(json[i]) || json[i] == ',')) i++;
                if (i >= json.Length || json[i] == ']') break;
                if (json[i] == '"')
                {
                    i++;
                    StringBuilder sb = new StringBuilder();
                    while (i < json.Length)
                    {
                        char c = json[i++];
                        if (c == '\\' && i < json.Length) sb.Append(json[i++]);
                        else if (c == '"') break;
                        else sb.Append(c);
                    }
                    res.Add(sb.ToString());
                }
                else
                {
                    break;
                }
            }
            return res;
        }
    }
}
#endif

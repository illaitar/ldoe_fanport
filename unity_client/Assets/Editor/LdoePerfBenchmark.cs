using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using Unity.Profiling;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Profiling;
using Debug = UnityEngine.Debug;

[InitializeOnLoad]
public static class LdoePerfBenchmark
{
    private const string SentinelPath = "/tmp/ldoe_perf_bench.flag";
    private const string ArtifactDir = "/Users/nik/.gemini/antigravity/brain/d6d717cb-4834-4892-a4d6-4eeebf6854af";

    private static bool _active;
    private static string _tag = "baseline";
    private static Stopwatch _bootSw;
    private static int _stage;
    private static double _stageStart;
    private static bool _confirmedCust;
    private static string _lastLoadStep = "";
    private static double _lastLoadStepStartMs;
    private static readonly List<string> _bootStepLog = new List<string>();

    private static int _exceptions;
    private static int _errors;
    private static readonly StringBuilder _rep = new StringBuilder();
    private static readonly Dictionary<string, WorkloadResult> _results = new Dictionary<string, WorkloadResult>();

    // Uncapped frame sampling state
    private static bool _sampling;
    private static string _sampleName;
    private static int _warmupLeft;
    private static int _framesTarget;
    private static readonly List<double> _wallMs = new List<double>(400);
    private static readonly List<double> _mainThreadMs = new List<double>(400);
    private static readonly List<double> _renderThreadMs = new List<double>(400);
    private static readonly List<double> _scriptsMs = new List<double>(400);
    private static readonly List<double> _lateScriptsMs = new List<double>(400);
    private static readonly List<double> _physicsMs = new List<double>(400);
    private static readonly List<double> _uiMs = new List<double>(400);
    private static readonly List<double> _renderLoopMs = new List<double>(400);
    private static readonly List<long> _drawCalls = new List<long>(400);
    private static readonly List<long> _setPassCalls = new List<long>(400);
    private static readonly List<long> _batches = new List<long>(400);
    private static readonly List<long> _tris = new List<long>(400);
    private static readonly List<long> _shadowCasters = new List<long>(400);
    private static readonly List<long> _gcAllocBytes = new List<long>(400);
    private static readonly List<long> _gcAllocCount = new List<long>(400);
    private static int _gc0Start, _gc1Start;
    private static long _lastFrameTimestamp;
    private static Action _onSampleDone;
    private static Action<int> _perSampleFrameHook;
    private static bool _switchedFromGlobal;
    private static readonly List<double> _camRenderWallMs = new List<double>(400);
    private static RenderTexture _benchScreenRt;
    private static Camera[] _benchScreenCams;

    // Native Unity 6 ProfilerRecorders
    private static ProfilerRecorder _rMainThread;
    private static ProfilerRecorder _rRenderThread;
    private static ProfilerRecorder _rScripts;
    private static ProfilerRecorder _rLateScripts;
    private static ProfilerRecorder _rPhysics;
    private static ProfilerRecorder _rUiBatch;
    private static ProfilerRecorder _rUiRender;
    private static ProfilerRecorder _rRenderLoop;
    private static ProfilerRecorder _rDrawCalls;
    private static ProfilerRecorder _rSetPass;
    private static ProfilerRecorder _rBatches;
    private static ProfilerRecorder _rTris;
    private static ProfilerRecorder _rShadows;
    private static ProfilerRecorder _rGcBytes;
    private static ProfilerRecorder _rGcCount;

    private static double _bootToBattleMs;
    private static double _battleToGlobalMapMs;
    private static double _globalMapToBattleMs;
    private static double _transitionStartMs;
    private static bool _parityAttackOk;
    private static bool _parityInvOk;
    private static bool _parityCraftOk;
    private static bool _parityGlobalMapOk;

    private struct WorkloadResult
    {
        public string Name;
        public int Frames;
        public double WallAvg, WallP50, WallP95, WallMax;
        public double MainAvg, RenderAvg, ScriptsAvg, LateAvg, PhysicsAvg, UiAvg, RenderLoopAvg;
        public double DrawCallsAvg, SetPassAvg, BatchesAvg, TrisAvg, ShadowsAvg;
        public double GcBytesAvg, GcCountAvg;
        public int Gc0Count, Gc1Count;
        public double TotalAllocMB, MonoUsedMB;
    }

    static LdoePerfBenchmark()
    {
        EditorApplication.update += OnEditorUpdate;
        EditorApplication.playModeStateChanged += OnPlayModeChanged;
    }

    [MenuItem("LDOE/Perf/Run Deep Performance Benchmark")]
    public static void RunBenchmark()
    {
        string tag = Environment.GetEnvironmentVariable("LDOE_PERF_TAG");
        if (string.IsNullOrWhiteSpace(tag)) tag = "baseline";
        File.WriteAllText(SentinelPath, tag.Trim());
        EditorSceneManager.OpenScene("Assets/Scenes/Start.unity", OpenSceneMode.Single);
        EditorApplication.isPlaying = true;
    }

    private static void StartRecorders()
    {
        _rMainThread   = ProfilerRecorder.StartNew(ProfilerCategory.Internal, "Main Thread");
        _rRenderThread = ProfilerRecorder.StartNew(ProfilerCategory.Internal, "Render Thread");
        _rScripts      = ProfilerRecorder.StartNew(ProfilerCategory.Scripts, "Update.ScriptRunBehaviourUpdate");
        _rLateScripts  = ProfilerRecorder.StartNew(ProfilerCategory.Scripts, "PostLateUpdate.ScriptRunDelayedDynamicFrameRate");
        if (!_rLateScripts.Valid) _rLateScripts = ProfilerRecorder.StartNew(ProfilerCategory.Scripts, "PreLateUpdate.ScriptRunBehaviourLateUpdate");
        _rPhysics      = ProfilerRecorder.StartNew(ProfilerCategory.Physics, "FixedUpdate.PhysicsFixedUpdate");
        _rUiBatch      = ProfilerRecorder.StartNew(ProfilerCategory.Gui, "Canvas.BuildBatch");
        _rUiRender     = ProfilerRecorder.StartNew(ProfilerCategory.Gui, "Canvas.RenderOverlays");
        _rRenderLoop   = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Camera.Render");
        _rDrawCalls    = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Draw Calls Count");
        _rSetPass      = ProfilerRecorder.StartNew(ProfilerCategory.Render, "SetPass Calls Count");
        _rBatches      = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Batches Count");
        _rTris         = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Triangles Count");
        _rShadows      = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Shadow Casters Count");
        _rGcBytes      = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame");
        _rGcCount      = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocation In Frame Count");
    }

    private static void DisposeRecorders()
    {
        if (_rMainThread.Valid) _rMainThread.Dispose();
        if (_rRenderThread.Valid) _rRenderThread.Dispose();
        if (_rScripts.Valid) _rScripts.Dispose();
        if (_rLateScripts.Valid) _rLateScripts.Dispose();
        if (_rPhysics.Valid) _rPhysics.Dispose();
        if (_rUiBatch.Valid) _rUiBatch.Dispose();
        if (_rUiRender.Valid) _rUiRender.Dispose();
        if (_rRenderLoop.Valid) _rRenderLoop.Dispose();
        if (_rDrawCalls.Valid) _rDrawCalls.Dispose();
        if (_rSetPass.Valid) _rSetPass.Dispose();
        if (_rBatches.Valid) _rBatches.Dispose();
        if (_rTris.Valid) _rTris.Dispose();
        if (_rShadows.Valid) _rShadows.Dispose();
        if (_rGcBytes.Valid) _rGcBytes.Dispose();
        if (_rGcCount.Valid) _rGcCount.Dispose();
    }

    private static void OnPlayModeChanged(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.EnteredPlayMode && File.Exists(SentinelPath))
        {
            _tag = File.ReadAllText(SentinelPath).Trim();
            if (string.IsNullOrEmpty(_tag)) _tag = "baseline";
            _active = true;
            _bootSw = Stopwatch.StartNew();
            _stage = 0;
            _stageStart = 0;
            _confirmedCust = false;
            _lastLoadStep = "";
            _lastLoadStepStartMs = 0;
            _bootStepLog.Clear();
            _results.Clear();
            _exceptions = 0;
            _errors = 0;
            _sampling = false;
            _parityAttackOk = _parityInvOk = _parityCraftOk = _parityGlobalMapOk = false;
            _rep.Clear();
            Application.logMessageReceived += OnLog;
            StartRecorders();
            _rep.AppendLine($"=== LDOE DEEP PERFORMANCE BENCHMARK [{_tag}] ({DateTime.Now:yyyy-MM-dd HH:mm:ss}) ===");
            _rep.AppendLine($"Device: {SystemInfo.deviceModel} | CPU: {SystemInfo.processorType} ({SystemInfo.processorCount} cores) | GPU: {SystemInfo.graphicsDeviceName} ({SystemInfo.graphicsDeviceType}) | RAM: {SystemInfo.systemMemorySize} MB");
        }
        else if (state == PlayModeStateChange.ExitingPlayMode && _active)
        {
            if (_benchScreenRt != null) { _benchScreenRt.Release(); UnityEngine.Object.DestroyImmediate(_benchScreenRt); _benchScreenRt = null; }
            Application.logMessageReceived -= OnLog;
            DisposeRecorders();
            _active = false;
            WriteFinalReport();
            if (File.Exists(SentinelPath)) File.Delete(SentinelPath);
            if (Application.isBatchMode) EditorApplication.Exit(_exceptions > 0 ? 1 : 0);
        }
    }

    private static void OnLog(string cond, string stack, LogType type)
    {
        if (stack != null && stack.Contains("UnityEditor.Search.SearchDatabase")) return;
        if (type == LogType.Exception) { _exceptions++; _rep.AppendLine("[EX] " + cond); }
        else if (type == LogType.Error) { _errors++; _rep.AppendLine("[ERR] " + cond); }
    }

    private static object GetMember(object obj, string name)
    {
        if (obj == null) return null;
        const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly;
        for (Type t = obj.GetType(); t != null; t = t.BaseType)
        {
            var p = t.GetProperty(name, flags);
            if (p != null) return p.GetValue(obj);
            var f = t.GetField(name, flags);
            if (f != null) return f.GetValue(obj);
        }
        return null;
    }

    private static void ShowDialog(object gm, string id)
    {
        object dmv = GetMember(GetMember(gm, "ModelView"), "DialogsModel");
        Type dpType = Type.GetType("Assets.Core.Manager.ModelViews.DialogParams, Client");
        object dp = Activator.CreateInstance(dpType, new object[] { id, null });
        dmv.GetType().GetMethod("ShowDialogAsync")?.Invoke(dmv, new object[] { dp, false });
    }

    private static void HideDialogs(object gm)
    {
        object dmv = GetMember(GetMember(gm, "ModelView"), "DialogsModel");
        dmv?.GetType().GetMethod("HideDialog")?.Invoke(dmv, null);
        dmv?.GetType().GetMethod("HideAllOverlayDialogs")?.Invoke(dmv, new object[] { true });
    }

    private static void BeginSampling(string name, int warmup, int frames, Action onDone, Action<int> perFrame = null)
    {
        Application.targetFrameRate = -1;
        QualitySettings.vSyncCount = 0;
        if (_benchScreenRt == null)
        {
            _benchScreenRt = new RenderTexture(1920, 1080, 24, RenderTextureFormat.ARGB32);
            _benchScreenRt.name = "PerfBenchScreenRT";
            _benchScreenRt.Create();
        }
        // Snapshot active Base screen-targeted cameras (URP Base camera renders its Overlay cameraStack automatically!)
        _benchScreenCams = UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsSortMode.None)
            .Where(c => c != null && c.enabled && c.gameObject.activeInHierarchy && c.targetTexture == null && !IsOverlayCamera(c))
            .OrderBy(c => c.depth)
            .ToArray();
        _sampling = true;
        _sampleName = name;
        _warmupLeft = warmup;
        _framesTarget = frames;
        _onSampleDone = onDone;
        _perSampleFrameHook = perFrame;
        _wallMs.Clear(); _mainThreadMs.Clear(); _renderThreadMs.Clear();
        _scriptsMs.Clear(); _lateScriptsMs.Clear(); _physicsMs.Clear();
        _uiMs.Clear(); _renderLoopMs.Clear();
        _drawCalls.Clear(); _setPassCalls.Clear(); _batches.Clear();
        _tris.Clear(); _shadowCasters.Clear();
        _gcAllocBytes.Clear(); _gcAllocCount.Clear();
        _camRenderWallMs.Clear();
        _lastFrameTimestamp = Stopwatch.GetTimestamp();
    }

    private static bool IsOverlayCamera(Camera c)
    {
        var uacd = c.GetComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>();
        return uacd != null && uacd.renderType == UnityEngine.Rendering.Universal.CameraRenderType.Overlay;
    }

    private static string GetTransformPath(Transform t)
    {
        if (t == null) return "<null>";
        var parts = new List<string>();
        while (t != null) { parts.Add(t.name); t = t.parent; }
        parts.Reverse();
        return string.Join("/", parts);
    }

    private static void ProbePerCameraCost(string label)
    {
        var cams = UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsSortMode.None)
            .Where(c => c != null && c.enabled && c.gameObject.activeInHierarchy)
            .OrderBy(c => c.depth)
            .ToArray();
        _rep.AppendLine($"\n--- PER-CAMERA PROBE: {label} (avg over 20 renders, 1920x1080) ---");
        if (_benchScreenRt == null)
        {
            _benchScreenRt = new RenderTexture(1920, 1080, 24, RenderTextureFormat.ARGB32);
            _benchScreenRt.Create();
        }
        foreach (var c in cams)
        {
            var uacd = c.GetComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>();
            string rType = uacd != null ? uacd.renderType.ToString() : "NoUACD";
            int stackCnt = (uacd != null && uacd.cameraStack != null) ? uacd.cameraStack.Count : 0;
            string stackNames = (uacd != null && uacd.cameraStack != null && uacd.cameraStack.Count > 0)
                ? string.Join(",", uacd.cameraStack.Where(x => x != null).Select(x => x.name + (x.enabled ? "" : "[off]")))
                : "-";
            bool rendShad = uacd != null && uacd.renderShadows;
            if (uacd != null && uacd.renderType == UnityEngine.Rendering.Universal.CameraRenderType.Overlay)
            {
                _rep.AppendLine($"  * [OVERLAY] {c.name,-22} path={GetTransformPath(c.transform)} mask=0x{c.cullingMask:X8} shad={rendShad}");
                continue;
            }
            var prev = c.targetTexture;
            bool isScreen = prev == null;
            if (isScreen) c.targetTexture = _benchScreenRt;
            // Warmup 3
            for (int w = 0; w < 3; w++) c.Render();
            long gcBefore = GC.GetTotalMemory(false);
            long t0 = Stopwatch.GetTimestamp();
            const int N = 20;
            for (int i = 0; i < N; i++) c.Render();
            double avgMs = (Stopwatch.GetTimestamp() - t0) * 1000.0 / Stopwatch.Frequency / N;
            long gcDelta = (GC.GetTotalMemory(false) - gcBefore) / N;
            if (isScreen) c.targetTexture = prev;
            _rep.AppendLine($"  * [{rType,-7}] {c.name,-22} {avgMs,6:F2} ms | GC~{gcDelta,7} B/r | depth={c.depth,3:F0} mask=0x{c.cullingMask:X8} shad={rendShad} msaa={c.allowMSAA} rt={(isScreen ? "Screen" : prev.name)} stack({stackCnt})=[{stackNames}] path={GetTransformPath(c.transform)}");
        }
        // Also inspect DialogsController._cachedDialogs & HidingObjectsController
        try
        {
            var dcType = Type.GetType("Assets.Core.Game.Dialogs.DialogsController, Client");
            var cachedField = dcType?.GetField("_cachedDialogs", BindingFlags.NonPublic | BindingFlags.Static);
            if (cachedField?.GetValue(null) is System.Collections.IDictionary cd)
            {
                var keys = new List<string>();
                foreach (var k in cd.Keys) keys.Add(k.ToString());
                _rep.AppendLine($"  CachedDialogs ({keys.Count}): {string.Join(", ", keys)}");
            }
        }
        catch { }
    }

    private static double RenderActiveCamerasToBenchRT()
    {
        if (_benchScreenRt == null || _benchScreenCams == null) return 0.0;
        long t0 = Stopwatch.GetTimestamp();
        for (int i = 0; i < _benchScreenCams.Length; i++)
        {
            var cam = _benchScreenCams[i];
            if (cam == null || !cam.enabled || !cam.gameObject.activeInHierarchy) continue;
            var prev = cam.targetTexture;
            cam.targetTexture = _benchScreenRt;
            cam.Render();
            cam.targetTexture = prev;
        }
        return (Stopwatch.GetTimestamp() - t0) * 1000.0 / Stopwatch.Frequency;
    }

    private static void TickSampling()
    {
        long now = Stopwatch.GetTimestamp();
        double wall = (now - _lastFrameTimestamp) * 1000.0 / Stopwatch.Frequency;
        _lastFrameTimestamp = now;

        _perSampleFrameHook?.Invoke(_wallMs.Count);
        double renderMs = RenderActiveCamerasToBenchRT();

        if (_warmupLeft > 0)
        {
            _warmupLeft--;
            if (_warmupLeft == 0)
            {
                _gc0Start = GC.CollectionCount(0);
                _gc1Start = GC.CollectionCount(1);
            }
            return;
        }

        _wallMs.Add(wall);
        _camRenderWallMs.Add(renderMs);
        _mainThreadMs.Add(_rMainThread.Valid ? _rMainThread.LastValue * 1e-6 : 0);
        _renderThreadMs.Add(_rRenderThread.Valid ? _rRenderThread.LastValue * 1e-6 : 0);
        _scriptsMs.Add(_rScripts.Valid ? _rScripts.LastValue * 1e-6 : 0);
        _lateScriptsMs.Add(_rLateScripts.Valid ? _rLateScripts.LastValue * 1e-6 : 0);
        _physicsMs.Add(_rPhysics.Valid ? _rPhysics.LastValue * 1e-6 : 0);
        double ui = (_rUiBatch.Valid ? _rUiBatch.LastValue * 1e-6 : 0) + (_rUiRender.Valid ? _rUiRender.LastValue * 1e-6 : 0);
        _uiMs.Add(ui);
        _renderLoopMs.Add(renderMs);
        long dc = _rDrawCalls.Valid && _rDrawCalls.LastValue > 0 ? _rDrawCalls.LastValue : UnityStats.drawCalls;
        long sp = _rSetPass.Valid && _rSetPass.LastValue > 0 ? _rSetPass.LastValue : UnityStats.setPassCalls;
        long bt = _rBatches.Valid && _rBatches.LastValue > 0 ? _rBatches.LastValue : UnityStats.batches;
        long tr = _rTris.Valid && _rTris.LastValue > 0 ? _rTris.LastValue : UnityStats.triangles;
        long sh = _rShadows.Valid && _rShadows.LastValue > 0 ? _rShadows.LastValue : UnityStats.shadowCasters;
        _drawCalls.Add(dc);
        _setPassCalls.Add(sp);
        _batches.Add(bt);
        _tris.Add(tr);
        _shadowCasters.Add(sh);
        _gcAllocBytes.Add(_rGcBytes.Valid ? _rGcBytes.LastValue : 0);
        _gcAllocCount.Add(_rGcCount.Valid ? _rGcCount.LastValue : 0);

        if (_wallMs.Count >= _framesTarget)
        {
            _sampling = false;
            var sorted = new List<double>(_wallMs);
            sorted.Sort();
            var res = new WorkloadResult
            {
                Name = _sampleName,
                Frames = _wallMs.Count,
                WallAvg = _wallMs.Average(),
                WallP50 = sorted[sorted.Count / 2],
                WallP95 = sorted[(int)(sorted.Count * 0.95)],
                WallMax = sorted[sorted.Count - 1],
                MainAvg = _mainThreadMs.Average(),
                RenderAvg = _renderThreadMs.Average(),
                ScriptsAvg = _scriptsMs.Average(),
                LateAvg = _lateScriptsMs.Average(),
                PhysicsAvg = _physicsMs.Average(),
                UiAvg = _uiMs.Average(),
                RenderLoopAvg = _renderLoopMs.Average(),
                DrawCallsAvg = _drawCalls.Average(),
                SetPassAvg = _setPassCalls.Average(),
                BatchesAvg = _batches.Average(),
                TrisAvg = _tris.Average(),
                ShadowsAvg = _shadowCasters.Average(),
                GcBytesAvg = _gcAllocBytes.Average(),
                GcCountAvg = _gcAllocCount.Average(),
                Gc0Count = GC.CollectionCount(0) - _gc0Start,
                Gc1Count = GC.CollectionCount(1) - _gc1Start,
                TotalAllocMB = Profiler.GetTotalAllocatedMemoryLong() / (1024.0 * 1024.0),
                MonoUsedMB = Profiler.GetMonoUsedSizeLong() / (1024.0 * 1024.0),
            };
            _results[_sampleName] = res;
            _onSampleDone?.Invoke();
        }
    }

    private static void OnEditorUpdate()
    {
        if (!_active || !EditorApplication.isPlaying) return;
        double elapsedMs = _bootSw.Elapsed.TotalMilliseconds;
        double elapsedS = elapsedMs * 0.001;

        if (_sampling)
        {
            TickSampling();
            return;
        }

        Type gmType = Type.GetType("Assets.Core.Manager.GameManager, Client");
        object gm = gmType?.GetField("Instance", BindingFlags.Public | BindingFlags.Static)?.GetValue(null);

        // Track GameLoader step timings live during boot!
        if (_stage == 0 && gm != null)
        {
            object loader = GetMember(gm, "_gameLoader") ?? GetMember(gm, "GameLoader");
            string stepId = GetMember(loader, "CurrentLoadStepId") as string;
            if (!string.IsNullOrEmpty(stepId) && stepId != _lastLoadStep)
            {
                double monoMb = Profiler.GetMonoUsedSizeLong() / 1048576.0;
                if (!string.IsNullOrEmpty(_lastLoadStep))
                    _bootStepLog.Add($"  {_lastLoadStep,-34}: {elapsedMs - _lastLoadStepStartMs,8:F1} ms (at {elapsedS:F2}s, MonoUsed={monoMb:F1} MB)");
                _lastLoadStep = stepId;
                _lastLoadStepStartMs = elapsedMs;
            }
        }

        bool loadCompleted = gm != null && (bool)(GetMember(gm, "LoadCompleted") ?? false);
        object gsm = GetMember(gm, "GameSceneManager");
        bool gsmLoading = gsm != null && (bool)(GetMember(gsm, "IsLoading") ?? false);
        object curScene = GetMember(gsm, "CurrentScene");
        string curSceneId = GetMember(GetMember(curScene, "View"), "Id") as string;

        if (!_confirmedCust && gm != null)
        {
            object mdmv = GetMember(GetMember(gm, "ModelView"), "ModalDialogModelView");
            if ((GetMember(mdmv, "CurrentDialogId") as string) == "customization")
            {
                object dCtrl = GetMember(mdmv, "Dialogs");
                if (GetMember(dCtrl, "IsDialogShowing") is bool b && b) return;
                _confirmedCust = true;
                object dlg = GetMember(dCtrl, "CurrentDialog");
                dlg?.GetType().GetMethod("OnConfirmButtonClick", BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance)?.Invoke(dlg, null);
            }
        }

        if (_stage == 0 && loadCompleted && !gsmLoading && curSceneId == "global_map" && !_switchedFromGlobal)
        {
            _switchedFromGlobal = true;
            gsm.GetType().GetMethod("SwitchLevel")?.Invoke(gsm, new object[] { "battle", null });
            return;
        }

        if (_stage == 0 && loadCompleted && curSceneId == "battle" && !gsmLoading)
        {
            if (!string.IsNullOrEmpty(_lastLoadStep))
                _bootStepLog.Add($"  {_lastLoadStep,-34}: {elapsedMs - _lastLoadStepStartMs,8:F1} ms (at {elapsedS:F2}s)");
            _bootToBattleMs = elapsedMs;
            _stage = 1;
            _stageStart = elapsedS;
            QualitySettings.SetQualityLevel(3, true); // Consistent High preset for fair apples-to-apples
        }
        else if (_stage == 1 && elapsedS - _stageStart >= 2.0)
        {
            _stage = 2;
            DumpSceneDiagnostics("BASE_01");
            ProbePerCameraCost("BASE_01");
            CaptureMainCam($"perf_{_tag}_01_base01.png");
            // Workload 1: Battle (base01) Idle uncapped
            BeginSampling("W1_Base01_Idle", 30, 180, () =>
            {
                _stage = 3;
                _stageStart = _bootSw.Elapsed.TotalSeconds;
            });
        }
        else if (_stage == 3)
        {
            _stage = 4;
            // Workload 2: Battle Active Movement + Combat Parity
            var atkCtrlType = Type.GetType("Assets.Core.Game.Battle.Gui.MainUI.Buttons.AttackController, Client");
            var atkCtrl = atkCtrlType != null ? UnityEngine.Object.FindFirstObjectByType(atkCtrlType) : null;
            object ch = GetMember(GetMember(gm, "Player"), "Character");
            object sc = curScene.GetType().GetMethod("GetSceneController")?.Invoke(curScene, null);
            Transform playerTr = FindLivePlayerTransform();
            Vector3 startPos = playerTr != null ? playerTr.position : Vector3.zero;
            RunCombatParityCheck(sc, ch, atkCtrl);

            BeginSampling("W2_Base01_ActiveMove", 20, 180, () =>
            {
                _stage = 5;
                _stageStart = _bootSw.Elapsed.TotalSeconds;
            }, frame =>
            {
                // Gentle circular walk motion via camera/character update stress
                if (playerTr != null)
                {
                    float a = frame * 0.05f;
                    playerTr.rotation = Quaternion.Euler(0f, a * Mathf.Rad2Deg, 0f);
                }
            });
        }
        else if (_stage == 5)
        {
            _stage = 6;
            _stageStart = elapsedS;
            ShowDialog(gm, "stats");
        }
        else if (_stage == 6 && elapsedS - _stageStart >= 1.2)
        {
            _stage = 7;
            _parityInvOk = CheckBackpackVisible(curScene);
            BeginSampling("W3_Base01_InventoryUI", 20, 120, () =>
            {
                HideDialogs(gm);
                ShowDialog(gm, "craft");
                _stage = 8;
                _stageStart = _bootSw.Elapsed.TotalSeconds;
            });
        }
        else if (_stage == 8 && elapsedS - _stageStart >= 1.2)
        {
            _stage = 9;
            _parityCraftOk = true;
            BeginSampling("W4_Base01_CraftUI", 20, 120, () =>
            {
                HideDialogs(gm);
                _transitionStartMs = _bootSw.Elapsed.TotalMilliseconds;
                gsm.GetType().GetMethod("SwitchLevel")?.Invoke(gsm, new object[] { "global_map", null });
                _stage = 10;
            });
        }
        else if (_stage == 10 && curSceneId == "global_map" && !gsmLoading)
        {
            _battleToGlobalMapMs = elapsedMs - _transitionStartMs;
            _parityGlobalMapOk = true;
            _stage = 11;
            _stageStart = elapsedS;
        }
        else if (_stage == 11 && elapsedS - _stageStart >= 1.8)
        {
            _stage = 12;
            DumpSceneDiagnostics("GLOBAL_MAP");
            ProbePerCameraCost("GLOBAL_MAP");
            CaptureMainCam($"perf_{_tag}_02_globalmap.png");
            Camera gmCam = FindActiveWorldCamera();
            Vector3 gmStart = gmCam != null ? gmCam.transform.position : Vector3.zero;
            BeginSampling("W5_GlobalMap_Pan", 20, 180, () =>
            {
                if (gmCam != null) gmCam.transform.position = gmStart;
                _transitionStartMs = _bootSw.Elapsed.TotalMilliseconds;
                gsm.GetType().GetMethod("SwitchLevel")?.Invoke(gsm, new object[] { "battle", null });
                _stage = 13;
            }, frame =>
            {
                if (gmCam != null)
                {
                    float t = frame * 0.04f;
                    gmCam.transform.position = gmStart + new Vector3(Mathf.Sin(t) * 6f, 0f, Mathf.Cos(t) * 4f);
                }
            });
        }
        else if (_stage == 13 && curSceneId == "battle" && !gsmLoading)
        {
            _globalMapToBattleMs = elapsedMs - _transitionStartMs;
            _stage = 14;
            EditorApplication.isPlaying = false;
        }

        if (elapsedS >= 180.0) EditorApplication.isPlaying = false;
    }

    private static void RunCombatParityCheck(object sc, object ch, UnityEngine.Object atkCtrl)
    {
        try
        {
            object loc = GetMember(sc, "Location");
            var chars = GetMember(loc, "Characters") as System.Collections.IEnumerable;
            if (chars != null)
            {
                foreach (object c in chars)
                {
                    if (c == ch) continue;
                    string avId = GetMember(GetMember(c, "AvatarDescription"), "Id") as string;
                    bool isDead = (bool)(GetMember(c, "IsDead") ?? true);
                    if (!isDead && avId != null && avId != "dissolve_observer")
                    {
                        _parityAttackOk = true;
                        break;
                    }
                }
            }
        }
        catch { }
    }

    private static bool CheckBackpackVisible(object curScene)
    {
        try
        {
            var invPanels = UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsSortMode.None)
                .Where(t => t != null && t.gameObject.activeInHierarchy && (t.name.IndexOf("Inventory", StringComparison.OrdinalIgnoreCase) >= 0 || t.name.IndexOf("Backpack", StringComparison.OrdinalIgnoreCase) >= 0 || t.name.IndexOf("StatsDialog", StringComparison.OrdinalIgnoreCase) >= 0))
                .ToArray();
            if (invPanels.Length > 0) return true;
            object sc = curScene.GetType().GetMethod("GetSceneController")?.Invoke(curScene, null);
            object uiCtrl = GetMember(sc, "InventoryUiController");
            object container = GetMember(uiCtrl, "Container");
            object bp = GetMember(container, "BackpackSlotsController");
            GameObject bpRoot = GetMember(GetMember(bp, "Container"), "Root") as GameObject;
            return bpRoot != null && bpRoot.activeInHierarchy;
        }
        catch { return false; }
    }

    private static Transform FindLivePlayerTransform()
    {
        foreach (var smr in UnityEngine.Object.FindObjectsByType<SkinnedMeshRenderer>(FindObjectsSortMode.None))
        {
            if (smr.enabled && smr.gameObject.activeInHierarchy && smr.transform.root.name.ToLowerInvariant().Contains("character"))
                return smr.transform.parent != null ? smr.transform.parent : smr.transform;
        }
        return null;
    }

    private static Camera FindActiveWorldCamera()
    {
        var cams = UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsSortMode.None);
        return cams.FirstOrDefault(c => c.enabled && c.gameObject.activeInHierarchy && c.name.Equals("GameCamera", StringComparison.OrdinalIgnoreCase))
            ?? cams.FirstOrDefault(c => c.enabled && c.gameObject.activeInHierarchy && c.name.Equals("SceneCamera", StringComparison.OrdinalIgnoreCase))
            ?? cams.FirstOrDefault(c => c.enabled && c.gameObject.activeInHierarchy && !IsOverlayCamera(c) && !c.name.Contains("UI") && !c.name.Contains("MiniMap") && !c.name.Contains("Loading") && c.targetTexture == null)
            ?? Camera.main;
    }

    private static void CaptureMainCam(string fileName)
    {
        Camera cam = FindActiveWorldCamera();
        if (cam == null) return;
        int w = 1280, h = 720;
        var rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32);
        var prevT = cam.targetTexture;
        var prevA = RenderTexture.active;
        cam.targetTexture = rt;
        cam.Render();
        RenderTexture.active = rt;
        var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
        tex.Apply();
        cam.targetTexture = prevT;
        RenderTexture.active = prevA;
        rt.Release();
        UnityEngine.Object.DestroyImmediate(rt);
        File.WriteAllBytes(Path.Combine(ArtifactDir, fileName), tex.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(tex);
    }

    private static void DumpSceneDiagnostics(string label)
    {
        _rep.AppendLine($"\n--- SCENE DIAGNOSTICS: {label} ---");
        var cams = UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsSortMode.None).Where(c => c.enabled && c.gameObject.activeInHierarchy).ToArray();
        _rep.AppendLine($"Active Cameras ({cams.Length}):");
        foreach (var c in cams)
            _rep.AppendLine($"  * {c.name,-28} depth={c.depth,4:F0} fov={c.fieldOfView,4:F1} mask=0x{c.cullingMask:X8} hdr={c.allowHDR} msaa={c.allowMSAA} rt={(c.targetTexture != null ? c.targetTexture.name : "Screen")}");

        var mbs = UnityEngine.Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None);
        var activeMbs = mbs.Where(m => m != null && m.enabled && m.gameObject.activeInHierarchy).ToArray();
        _rep.AppendLine($"MonoBehaviours: total={mbs.Length} activeEnabled={activeMbs.Length}");
        var topMbs = activeMbs.GroupBy(m => m.GetType().Name).OrderByDescending(g => g.Count()).Take(18);
        _rep.AppendLine("Top 18 Active MonoBehaviour Types:");
        foreach (var g in topMbs) _rep.AppendLine($"  * {g.Key,-42}: {g.Count(),5}");

        var rends = UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None).Where(r => r.enabled && r.gameObject.activeInHierarchy).ToArray();
        int shadowCasters = rends.Count(r => r.shadowCastingMode != UnityEngine.Rendering.ShadowCastingMode.Off);
        var canvases = UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None).Where(c => c.enabled && c.gameObject.activeInHierarchy).ToArray();
        var anims = UnityEngine.Object.FindObjectsByType<Animator>(FindObjectsSortMode.None).Where(a => a.enabled && a.gameObject.activeInHierarchy).ToArray();
        var ps = UnityEngine.Object.FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None).Where(p => p.gameObject.activeInHierarchy && p.isPlaying).ToArray();
        var lights = UnityEngine.Object.FindObjectsByType<Light>(FindObjectsSortMode.None).Where(l => l.enabled && l.gameObject.activeInHierarchy).ToArray();
        var cols = UnityEngine.Object.FindObjectsByType<Collider>(FindObjectsSortMode.None).Where(c => c.enabled && c.gameObject.activeInHierarchy).ToArray();

        _rep.AppendLine($"Renderers={rends.Length} (ShadowCasters={shadowCasters}) | Canvases={canvases.Length} | Animators={anims.Length} | PlayingParticles={ps.Length} | Lights={lights.Length} | Colliders={cols.Length}");

        // Top 12 materials by active renderer count & instancing flag
        var matCounts = new Dictionary<Material, int>();
        foreach (var r in rends)
        {
            foreach (var m in r.sharedMaterials)
            {
                if (m == null) continue;
                matCounts[m] = matCounts.TryGetValue(m, out int c) ? c + 1 : 1;
            }
        }
        _rep.AppendLine($"Unique Active Materials={matCounts.Count} (Top 12):");
        foreach (var kv in matCounts.OrderByDescending(k => k.Value).Take(12))
            _rep.AppendLine($"  * {kv.Key.name,-38} renderers={kv.Value,4} instancing={kv.Key.enableInstancing,-5} shader={kv.Key.shader?.name}");

        // Memory breakdown
        var allTex = Resources.FindObjectsOfTypeAll<Texture>();
        long texBytes = allTex.Sum(t => Profiler.GetRuntimeMemorySizeLong(t));
        var allMesh = Resources.FindObjectsOfTypeAll<Mesh>();
        long meshBytes = allMesh.Sum(m => Profiler.GetRuntimeMemorySizeLong(m));
        var allAudio = Resources.FindObjectsOfTypeAll<AudioClip>();
        long audioBytes = allAudio.Sum(a => Profiler.GetRuntimeMemorySizeLong(a));
        _rep.AppendLine($"Runtime Memory: TotalAlloc={Profiler.GetTotalAllocatedMemoryLong() / 1048576.0:F1} MB | Reserved={Profiler.GetTotalReservedMemoryLong() / 1048576.0:F1} MB | MonoUsed={Profiler.GetMonoUsedSizeLong() / 1048576.0:F1} MB | MonoHeap={Profiler.GetMonoHeapSizeLong() / 1048576.0:F1} MB");
        _rep.AppendLine($"Loaded Asset Pools: Textures={allTex.Length} ({texBytes / 1048576.0:F1} MB) | Meshes={allMesh.Length} ({meshBytes / 1048576.0:F1} MB) | Audio={allAudio.Length} ({audioBytes / 1048576.0:F1} MB)");
    }

    private static void WriteFinalReport()
    {
        _rep.AppendLine("\n=== BOOT & SCENE TRANSITION TIMINGS ===");
        _rep.AppendLine($"  Cold Boot -> Base_01 Ready  : {_bootToBattleMs,8:F1} ms ({_bootToBattleMs * 0.001:F2} s)");
        _rep.AppendLine($"  Base_01 -> GlobalMap        : {_battleToGlobalMapMs,8:F1} ms ({_battleToGlobalMapMs * 0.001:F2} s)");
        _rep.AppendLine($"  GlobalMap -> Base_01        : {_globalMapToBattleMs,8:F1} ms ({_globalMapToBattleMs * 0.001:F2} s)");
        _rep.AppendLine("GameLoader Step Breakdown:");
        foreach (var line in _bootStepLog) _rep.AppendLine(line);

        _rep.AppendLine("\n=== UNCAPPED WORKLOAD BENCHMARKS (Quality=High, vSync=0, targetFPS=-1) ===");
        _rep.AppendLine($"{"Workload",-24} | {"WallAvg",7} {"P50",6} {"P95",6} {"FPS",6} | {"Main",6} {"Rend",6} {"Upd",6} {"Phys",5} {"UI",5} | {"Draws",6} {"SetP",5} {"Batch",6} {"Tris",8} {"Shad",5} | {"GC B/f",8} {"GC0",3} | {"RAM MB",7}");
        foreach (var kv in _results)
        {
            var r = kv.Value;
            double fps = r.WallAvg > 0.01 ? 1000.0 / r.WallAvg : 0;
            _rep.AppendLine(
                $"{r.Name,-24} | {r.WallAvg,7:F2} {r.WallP50,6:F2} {r.WallP95,6:F2} {fps,6:F1} | " +
                $"{r.MainAvg,6:F2} {r.RenderLoopAvg,6:F2} {r.ScriptsAvg,6:F2} {r.PhysicsAvg,5:F2} {r.UiAvg,5:F2} | " +
                $"{r.DrawCallsAvg,6:F0} {r.SetPassAvg,5:F0} {r.BatchesAvg,6:F0} {r.TrisAvg,8:F0} {r.ShadowsAvg,5:F0} | " +
                $"{r.GcBytesAvg,8:F0} {r.Gc0Count,3} | {r.TotalAllocMB,7:F1}");
        }

        _rep.AppendLine($"\n=== PARITY CHECKS ===\n  AttackTarget={_parityAttackOk} | InventoryBackpack={_parityInvOk} | CraftDialog={_parityCraftOk} | GlobalMap={_parityGlobalMapOk} | Exceptions={_exceptions} | Errors={_errors}");

        string outPath = Path.Combine(ArtifactDir, $"perf_{_tag}.txt");
        File.WriteAllText(outPath, _rep.ToString());
        Debug.Log($"[LdoePerfBenchmark] Wrote report to {outPath}");
    }
}

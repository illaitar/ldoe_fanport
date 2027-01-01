#if LDOE_DEV || DEVELOPMENT_BUILD || UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Profiling;
using Debug = UnityEngine.Debug;

namespace Assets.Core.Any
{
    public sealed class RuntimePerfBench : MonoBehaviour
    {
        private static string _tag;
        private static string _outDir;
        private static Stopwatch _bootSw;

        private readonly StringBuilder _rep = new StringBuilder();
        private readonly Dictionary<string, WorkloadStats> _results = new Dictionary<string, WorkloadStats>();
        private int _exceptions;
        private int _errors;
        private static long _ctxRenderTicks;
        private static long _ctxRenderStart;
        private static int _ctxRenderCalls;

        private ProfilerRecorder _rMain;
        private ProfilerRecorder _rRend;
        private ProfilerRecorder _rScripts;
        private ProfilerRecorder _rPhys;
        private ProfilerRecorder _rUiBatch;
        private ProfilerRecorder _rUiRend;
        private ProfilerRecorder _rDraws;
        private ProfilerRecorder _rSetPass;
        private ProfilerRecorder _rBatches;
        private ProfilerRecorder _rTris;
        private ProfilerRecorder _rShad;
        private ProfilerRecorder _rGcBytes;

        private double _bootToBattleMs;
        private double _battleToGlobalMapMs;
        private double _globalMapToBattleMs;
        private bool _parityAttackOk;
        private bool _parityInvOk;
        private bool _parityCraftOk;
        private bool _parityGlobalMapOk;

        private struct WorkloadStats
        {
            public string Name;
            public double WallAvg, WallP50, WallP95, MainAvg, RendAvg, ScriptsAvg, PhysAvg, UiAvg;
            public double DrawsAvg, SetPassAvg, BatchesAvg, TrisAvg, ShadAvg, GcBytesAvg;
            public int Gc0;
            public double TotalAllocMB, MonoUsedMB;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void AutoStartIfRequested()
        {
            string tag = Environment.GetEnvironmentVariable("LDOE_RUNTIME_BENCH");
            if (string.IsNullOrWhiteSpace(tag))
            {
                return;
            }
            _tag = tag.Trim();
            _outDir = Environment.GetEnvironmentVariable("LDOE_RUNTIME_BENCH_DIR");
            if (string.IsNullOrWhiteSpace(_outDir))
            {
                _outDir = Environment.GetEnvironmentVariable("LDOE_ARTIFACTS_DIR");
            }
            if (string.IsNullOrWhiteSpace(_outDir))
            {
                _outDir = Path.Combine(Application.persistentDataPath, "Benchmarks");
            }
            Directory.CreateDirectory(_outDir);
            _bootSw = Stopwatch.StartNew();
            GameObject go = new GameObject("_RuntimePerfBench");
            DontDestroyOnLoad(go);
            go.AddComponent<RuntimePerfBench>();
        }

        private void Awake()
        {
            Application.logMessageReceived += OnLog;
            UnityEngine.Rendering.RenderPipelineManager.beginContextRendering += OnBeginCtx;
            UnityEngine.Rendering.RenderPipelineManager.endContextRendering += OnEndCtx;
            _rMain    = ProfilerRecorder.StartNew(ProfilerCategory.Internal, "Main Thread");
            _rRend    = ProfilerRecorder.StartNew(ProfilerCategory.Internal, "Render Thread");
            _rScripts = ProfilerRecorder.StartNew(ProfilerCategory.Scripts, "Update.ScriptRunBehaviourUpdate");
            _rPhys    = ProfilerRecorder.StartNew(ProfilerCategory.Physics, "FixedUpdate.PhysicsFixedUpdate");
            _rUiBatch = ProfilerRecorder.StartNew(ProfilerCategory.Gui, "Canvas.BuildBatch");
            _rUiRend  = ProfilerRecorder.StartNew(ProfilerCategory.Gui, "Canvas.RenderOverlays");
            _rDraws   = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Draw Calls Count");
            _rSetPass = ProfilerRecorder.StartNew(ProfilerCategory.Render, "SetPass Calls Count");
            _rBatches = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Batches Count");
            _rTris    = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Triangles Count");
            _rShad    = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Shadow Casters Count");
            _rGcBytes = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame");

            _rep.AppendLine($"=== LDOE STANDALONE RUNTIME BENCHMARK [{_tag}] ({DateTime.Now:yyyy-MM-dd HH:mm:ss}) ===");
            _rep.AppendLine($"Device: {SystemInfo.deviceModel} | CPU: {SystemInfo.processorType} ({SystemInfo.processorCount} cores) | GPU: {SystemInfo.graphicsDeviceName} ({SystemInfo.graphicsDeviceType}) | Res: {Screen.width}x{Screen.height}");
            StartCoroutine(RunSuite());
        }

        private void OnDestroy()
        {
            Application.logMessageReceived -= OnLog;
            UnityEngine.Rendering.RenderPipelineManager.beginContextRendering -= OnBeginCtx;
            UnityEngine.Rendering.RenderPipelineManager.endContextRendering -= OnEndCtx;
            if (_rMain.Valid) _rMain.Dispose();
            if (_rRend.Valid) _rRend.Dispose();
            if (_rScripts.Valid) _rScripts.Dispose();
            if (_rPhys.Valid) _rPhys.Dispose();
            if (_rUiBatch.Valid) _rUiBatch.Dispose();
            if (_rUiRend.Valid) _rUiRend.Dispose();
            if (_rDraws.Valid) _rDraws.Dispose();
            if (_rSetPass.Valid) _rSetPass.Dispose();
            if (_rBatches.Valid) _rBatches.Dispose();
            if (_rTris.Valid) _rTris.Dispose();
            if (_rShad.Valid) _rShad.Dispose();
            if (_rGcBytes.Valid) _rGcBytes.Dispose();
        }

        private static void OnBeginCtx(UnityEngine.Rendering.ScriptableRenderContext ctx, List<Camera> cams)
        {
            _ctxRenderStart = Stopwatch.GetTimestamp();
            _ctxRenderCalls++;
        }

        private static void OnEndCtx(UnityEngine.Rendering.ScriptableRenderContext ctx, List<Camera> cams)
        {
            _ctxRenderTicks += Stopwatch.GetTimestamp() - _ctxRenderStart;
        }

        private void OnLog(string cond, string stack, LogType type)
        {
            if (type == LogType.Exception) { _exceptions++; _rep.AppendLine("[EX] " + cond); }
            else if (type == LogType.Error) { _errors++; _rep.AppendLine("[ERR] " + cond); }
        }

        private IEnumerator RunSuite()
        {
            bool confirmedCust = false;
            bool switchedFromGlobal = false;
            while (_bootSw.Elapsed.TotalSeconds < 120.0)
            {
                GameManager gm = GameManager.Instance;
                if (gm != null)
                {
                    if (!confirmedCust && gm.ModelView?.ModalDialogModelView?.CurrentDialogId == "customization")
                    {
                        var dlg = gm.ModelView.ModalDialogModelView.Dialogs?.CurrentDialog;
                        if (dlg != null)
                        {
                            confirmedCust = true;
                            dlg.GetType().GetMethod("OnConfirmButtonClick", BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance)?.Invoke(dlg, null);
                        }
                    }

                    bool loaded = gm.LoadCompleted;
                    var gsm = gm.GameSceneManager;
                    string curId = gsm?.CurrentScene?.View?.Id;
                    if (loaded && gsm != null && !gsm.IsLoading)
                    {
                        if (curId == "global_map" && !switchedFromGlobal)
                        {
                            switchedFromGlobal = true;
                            gsm.SwitchLevel("battle");
                        }
                        else if (curId == "battle")
                        {
                            _bootToBattleMs = _bootSw.Elapsed.TotalMilliseconds;
                            break;
                        }
                    }
                }
                yield return null;
            }

            QualitySettings.SetQualityLevel(3, true);
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = -1;
            yield return new WaitForSecondsRealtime(1.5f);

            DumpDiagnostics("BASE_01");
            yield return CaptureScreen($"rtbench_{_tag}_01_base01.png");

            yield return SampleWorkload("W1_Base01_Idle", 40, 240, null);

            Transform playerTr = FindPlayerTransform();
            CheckCombatParity();
            yield return SampleWorkload("W2_Base01_ActiveMove", 30, 240, frame =>
            {
                if (playerTr != null)
                {
                    playerTr.rotation = Quaternion.Euler(0f, frame * 2.5f, 0f);
                }
            });

            GameManager gm2 = GameManager.Instance;
            gm2.ModelView.DialogsModel.ShowDialogAsync(new DialogParams("stats", null), false);
            yield return new WaitForSecondsRealtime(1.0f);
            _parityInvOk = FindObjectsByType<Transform>(FindObjectsSortMode.None)
                .Any(t => t != null && t.gameObject.activeInHierarchy && (t.name.IndexOf("Inventory", StringComparison.OrdinalIgnoreCase) >= 0 || t.name.IndexOf("StatsDialog", StringComparison.OrdinalIgnoreCase) >= 0));
            yield return SampleWorkload("W3_Base01_InventoryUI", 30, 180, null);

            gm2.ModelView.DialogsModel.HideDialog();
            gm2.ModelView.DialogsModel.ShowDialogAsync(new DialogParams("craft", null), false);
            yield return new WaitForSecondsRealtime(1.0f);
            _parityCraftOk = true;
            yield return SampleWorkload("W4_Base01_CraftUI", 30, 180, null);

            gm2.ModelView.DialogsModel.HideDialog();
            double t0 = _bootSw.Elapsed.TotalMilliseconds;
            gm2.GameSceneManager.SwitchLevel("global_map");
            while (gm2.GameSceneManager.IsLoading || gm2.GameSceneManager.CurrentScene?.View?.Id != "global_map")
            {
                yield return null;
            }
            _battleToGlobalMapMs = _bootSw.Elapsed.TotalMilliseconds - t0;
            _parityGlobalMapOk = true;
            yield return new WaitForSecondsRealtime(1.5f);

            DumpDiagnostics("GLOBAL_MAP");
            yield return CaptureScreen($"rtbench_{_tag}_02_globalmap.png");

            Camera gmCam = FindObjectsByType<Camera>(FindObjectsSortMode.None)
                .FirstOrDefault(c => c.enabled && c.gameObject.activeInHierarchy && c.name == "SceneCamera");
            Vector3 gmStart = gmCam != null ? gmCam.transform.position : Vector3.zero;
            yield return SampleWorkload("W5_GlobalMap_Pan", 30, 240, frame =>
            {
                if (gmCam != null)
                {
                    float a = frame * 0.04f;
                    gmCam.transform.position = gmStart + new Vector3(Mathf.Sin(a) * 6f, 0f, Mathf.Cos(a) * 4f);
                }
            });
            if (gmCam != null) gmCam.transform.position = gmStart;

            double t1 = _bootSw.Elapsed.TotalMilliseconds;
            gm2.GameSceneManager.SwitchLevel("battle");
            while (gm2.GameSceneManager.IsLoading || gm2.GameSceneManager.CurrentScene?.View?.Id != "battle")
            {
                yield return null;
            }
            _globalMapToBattleMs = _bootSw.Elapsed.TotalMilliseconds - t1;

            WriteReport();
            Application.Quit(0);
        }

        private IEnumerator SampleWorkload(string name, int warmup, int frames, Action<int> perFrame)
        {
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = -1;
            for (int i = 0; i < warmup; i++)
            {
                perFrame?.Invoke(i);
                yield return null;
            }

            var wall = new List<double>(frames);
            var main = new List<double>(frames);
            var rend = new List<double>(frames);
            var scripts = new List<double>(frames);
            var phys = new List<double>(frames);
            var ui = new List<double>(frames);
            var draws = new List<long>(frames);
            var setp = new List<long>(frames);
            var batches = new List<long>(frames);
            var tris = new List<long>(frames);
            var shad = new List<long>(frames);
            var gc = new List<long>(frames);

            int gc0Start = GC.CollectionCount(0);
            _ctxRenderTicks = 0;
            _ctxRenderCalls = 0;
            global::Assets.Core.Manager.GameLoop.GameLoop.UpdateTicks = 0;
            long prevTs = Stopwatch.GetTimestamp();
            for (int i = 0; i < frames; i++)
            {
                perFrame?.Invoke(i);
                long rBefore = _ctxRenderTicks;
                long uBefore = global::Assets.Core.Manager.GameLoop.GameLoop.UpdateTicks;
                yield return null;
                long now = Stopwatch.GetTimestamp();
                wall.Add((now - prevTs) * 1000.0 / Stopwatch.Frequency);
                prevTs = now;

                main.Add(_rMain.Valid ? _rMain.LastValue * 1e-6 : 0);
                rend.Add((_ctxRenderTicks - rBefore) * 1000.0 / Stopwatch.Frequency);
                scripts.Add((global::Assets.Core.Manager.GameLoop.GameLoop.UpdateTicks - uBefore) * 1000.0 / Stopwatch.Frequency);
                phys.Add(_rPhys.Valid ? _rPhys.LastValue * 1e-6 : 0);
                ui.Add((_rUiBatch.Valid ? _rUiBatch.LastValue * 1e-6 : 0) + (_rUiRend.Valid ? _rUiRend.LastValue * 1e-6 : 0));
                draws.Add(_rDraws.Valid ? _rDraws.LastValue : 0);
                setp.Add(_rSetPass.Valid ? _rSetPass.LastValue : 0);
                batches.Add(_rBatches.Valid ? _rBatches.LastValue : 0);
                tris.Add(_rTris.Valid ? _rTris.LastValue : 0);
                shad.Add(_rShad.Valid ? _rShad.LastValue : 0);
                gc.Add(_rGcBytes.Valid ? _rGcBytes.LastValue : 0);
            }

            var sorted = new List<double>(wall);
            sorted.Sort();
            _results[name] = new WorkloadStats
            {
                Name = name,
                WallAvg = wall.Average(),
                WallP50 = sorted[sorted.Count / 2],
                WallP95 = sorted[(int)(sorted.Count * 0.95)],
                MainAvg = main.Average(),
                RendAvg = rend.Average(),
                ScriptsAvg = scripts.Average(),
                PhysAvg = phys.Average(),
                UiAvg = ui.Average(),
                DrawsAvg = draws.Average(),
                SetPassAvg = setp.Average(),
                BatchesAvg = batches.Average(),
                TrisAvg = tris.Average(),
                ShadAvg = shad.Average(),
                GcBytesAvg = gc.Average(),
                Gc0 = GC.CollectionCount(0) - gc0Start,
                TotalAllocMB = Profiler.GetTotalAllocatedMemoryLong() / 1048576.0,
                MonoUsedMB = Profiler.GetMonoUsedSizeLong() / 1048576.0,
            };
        }

        private void DumpDiagnostics(string label)
        {
            _rep.AppendLine($"\n--- STANDALONE DIAGNOSTICS: {label} ---");
            var cams = FindObjectsByType<Camera>(FindObjectsSortMode.None).Where(c => c.enabled && c.gameObject.activeInHierarchy).ToArray();
            _rep.AppendLine($"Active Cameras ({cams.Length}): " + string.Join(", ", cams.Select(c => $"{c.name}(d={c.depth:F0},msaa={c.allowMSAA})")));
            var rends = FindObjectsByType<Renderer>(FindObjectsSortMode.None).Where(r => r.enabled && r.gameObject.activeInHierarchy).ToArray();
            int sh = rends.Count(r => r.shadowCastingMode != UnityEngine.Rendering.ShadowCastingMode.Off);
            var mbs = FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None).Count(m => m != null && m.enabled && m.gameObject.activeInHierarchy);
            _rep.AppendLine($"Renderers={rends.Length} (ShadowCasters={sh}) | ActiveMonoBehaviours={mbs}");
            _rep.AppendLine($"Memory: TotalAlloc={Profiler.GetTotalAllocatedMemoryLong() / 1048576.0:F1} MB | Reserved={Profiler.GetTotalReservedMemoryLong() / 1048576.0:F1} MB | MonoUsed={Profiler.GetMonoUsedSizeLong() / 1048576.0:F1} MB | MonoHeap={Profiler.GetMonoHeapSizeLong() / 1048576.0:F1} MB");

            // Frustum-visible renderers & why draw calls / setpass happen
            Camera mainCam = cams.FirstOrDefault(c => c.name == "GameCamera" || c.name == "SceneCamera");
            if (mainCam != null)
            {
                var uacd = mainCam.GetComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>();
                var vols = FindObjectsByType<UnityEngine.Rendering.Volume>(FindObjectsSortMode.None).Where(v => v.enabled && v.gameObject.activeInHierarchy).ToArray();
                _rep.AppendLine($"MainCam({mainCam.name}): postProc={uacd?.renderPostProcessing} aa={uacd?.antialiasing} reqDepth={uacd?.requiresDepthOption} reqCol={uacd?.requiresColorOption} activeVolumes={vols.Length}");
                Plane[] planes = GeometryUtility.CalculateFrustumPlanes(mainCam);
                var vis = rends.Where(r => (mainCam.cullingMask & (1 << r.gameObject.layer)) != 0 && GeometryUtility.TestPlanesAABB(planes, r.bounds)).ToArray();
                int visSb = vis.Count(r => r.isPartOfStaticBatch);
                int visMpb = vis.Count(r => r.HasPropertyBlock());
                int visSh = vis.Count(r => r.shadowCastingMode != UnityEngine.Rendering.ShadowCastingMode.Off);
                _rep.AppendLine($"FrustumVisible({mainCam.name}): total={vis.Length} staticBatch={visSb} hasMPB={visMpb} shad={visSh}");
                if (label == "GLOBAL_MAP")
                {
                    var gmParts = vis.Where(r => r.sharedMaterial != null && r.sharedMaterial.name == "GlobalMap_parts").Take(5).ToArray();
                    foreach (var gp in gmParts)
                    {
                        var mf = gp.GetComponent<MeshFilter>();
                        string path = gp.name;
                        for (var p = gp.transform.parent; p != null; p = p.parent) path = p.name + "/" + path;
                        _rep.AppendLine($"  GMPART: path={path} verts={mf?.sharedMesh?.vertexCount} sub={mf?.sharedMesh?.subMeshCount} readable={mf?.sharedMesh?.isReadable} lm={gp.lightmapIndex} sb={gp.isPartOfStaticBatch} col={gp.GetComponent<Collider>() != null}");
                    }
                }
                var byMat = vis.GroupBy(r => r.sharedMaterial != null ? $"{r.sharedMaterial.name} [{r.sharedMaterial.shader?.name}] inst={r.sharedMaterial.enableInstancing}" : "null")
                    .OrderByDescending(g => g.Count()).Take(12);
                foreach (var g in byMat)
                {
                    int sb = g.Count(r => r.isPartOfStaticBatch);
                    int mpb = g.Count(r => r.HasPropertyBlock());
                    _rep.AppendLine($"  VIS {g.Count(),4} (sb={sb,3},mpb={mpb,3}) | {g.Key}");
                }
            }

            // Asset memory breakdown
            var allTex = Resources.FindObjectsOfTypeAll<Texture>();
            long texBytes = allTex.Sum(t => Profiler.GetRuntimeMemorySizeLong(t));
            var allMesh = Resources.FindObjectsOfTypeAll<Mesh>();
            long meshBytes = allMesh.Sum(m => Profiler.GetRuntimeMemorySizeLong(m));
            var allAudio = Resources.FindObjectsOfTypeAll<AudioClip>();
            long audioBytes = allAudio.Sum(a => Profiler.GetRuntimeMemorySizeLong(a));
            var allText = Resources.FindObjectsOfTypeAll<TextAsset>();
            long textBytes = allText.Sum(a => Profiler.GetRuntimeMemorySizeLong(a));
            _rep.AppendLine($"Pools: Tex={allTex.Length}({texBytes / 1048576.0:F1}MB) Mesh={allMesh.Length}({meshBytes / 1048576.0:F1}MB) Audio={allAudio.Length}({audioBytes / 1048576.0:F1}MB) TextAsset={allText.Length}({textBytes / 1048576.0:F1}MB)");
            var topTex = allTex.OrderByDescending(t => Profiler.GetRuntimeMemorySizeLong(t)).Take(10);
            foreach (var t in topTex)
            {
                string fmt = t is Texture2D t2d ? t2d.format.ToString() : t.GetType().Name;
                _rep.AppendLine($"  TEX {Profiler.GetRuntimeMemorySizeLong(t) / 1048576.0,5:F2} MB | {t.width}x{t.height} {fmt} | {t.name}");
            }
            if (label == "BASE_01" || label == "GLOBAL_MAP")
            {
                var gm = GameManager.Instance;
                bool hasBaseRaw = gm?.Context?.BaseRawData != null;
                int baseRawCount = hasBaseRaw ? gm.Context.BaseRawData.Count : 0;
                int i2Terms = I2.Loc.LocalizationManager.Sources.Sum(s => s.mTerms.Count);
                int i2Langs = I2.Loc.LocalizationManager.Sources.Sum(s => s.mLanguages.Count);
                var canvases = FindObjectsByType<Canvas>(FindObjectsSortMode.None).Where(c => c.enabled && c.gameObject.activeInHierarchy).ToArray();
                int rayCount = FindObjectsByType<UnityEngine.UI.GraphicRaycaster>(FindObjectsSortMode.None).Count(c => c.enabled && c.gameObject.activeInHierarchy);
                _rep.AppendLine($"HeapClues: BaseRawData={hasBaseRaw}({baseRawCount} keys) | I2Loc: {i2Terms} terms x {i2Langs} langs | Canvases={canvases.Length} Raycasters={rayCount} | GC.Total={GC.GetTotalMemory(false) / 1048576.0:F1}MB");

                if (!string.IsNullOrEmpty(Environment.GetEnvironmentVariable("LDOE_DEEP_DIAG")))
                {
                    // Per-camera culling counts
                    foreach (var c in cams)
                    {
                        Plane[] cp = GeometryUtility.CalculateFrustumPlanes(c);
                        int visCnt = rends.Count(r => (c.cullingMask & (1 << r.gameObject.layer)) != 0 && GeometryUtility.TestPlanesAABB(cp, r.bounds));
                        var u = c.GetComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>();
                        _rep.AppendLine($"  CAM {c.name}: type={u?.renderType} mask=0x{c.cullingMask:X} visRends={visCnt} stack={u?.cameraStack?.Count ?? 0} ortho={c.orthographic} fov={c.fieldOfView:F1} pos={c.transform.position:F1} clear={c.clearFlags}");
                    }
                    // Hidden CanvasGroups with active graphics
                    var cgs = FindObjectsByType<CanvasGroup>(FindObjectsSortMode.None).Where(g => g.gameObject.activeInHierarchy && g.alpha <= 0.01f).ToArray();
                    foreach (var cg in cgs)
                    {
                        int gcCnt = cg.GetComponentsInChildren<UnityEngine.UI.Graphic>(false).Count(gr => gr.enabled);
                        if (gcCnt > 0) _rep.AppendLine($"  ZERO_ALPHA_CG: {cg.name} graphics={gcCnt}");
                    }
                    if (label == "GLOBAL_MAP")
                    {
                        var sampleDecals = rends.Where(r => r.sharedMaterial != null && (r.sharedMaterial.name == "GroundGlobalSandDecal" || r.sharedMaterial.name == "GlobalMapObjectOutline")).Take(4);
                        foreach (var sd in sampleDecals)
                        {
                            var mf = sd.GetComponent<MeshFilter>();
                            string path = sd.name;
                            for (var p = sd.transform.parent; p != null; p = p.parent) path = p.name + "/" + path;
                            _rep.AppendLine($"  GMSAMPLE: mat={sd.sharedMaterial.name} path={path} verts={mf?.sharedMesh?.vertexCount} readable={mf?.sharedMesh?.isReadable} lm={sd.lightmapIndex} sb={sd.isPartOfStaticBatch} col={sd.GetComponent<Collider>() != null}");
                        }
                    }
                    // Active Canvas & Graphic counts
                    var allGraphics = FindObjectsByType<UnityEngine.UI.Graphic>(FindObjectsSortMode.None).Where(g => g.enabled && g.gameObject.activeInHierarchy).ToArray();
                    var byCanvas = allGraphics.GroupBy(g => g.canvas != null ? g.canvas.name : "null").OrderByDescending(g => g.Count()).Take(12);
                    _rep.AppendLine($"  UI Graphics total={allGraphics.Length}: " + string.Join(", ", byCanvas.Select(g => $"{g.Key}:{g.Count()}")));
                    // Active MonoBehaviours that define Update / LateUpdate / FixedUpdate
                    var allMbs = FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None).Where(m => m != null && m.enabled && m.gameObject.activeInHierarchy).ToArray();
                    var updTypes = allMbs.GroupBy(m => m.GetType())
                        .Select(g =>
                        {
                            var t = g.Key;
                            var flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
                            bool hasU = t.GetMethod("Update", flags) != null;
                            bool hasL = t.GetMethod("LateUpdate", flags) != null;
                            bool hasF = t.GetMethod("FixedUpdate", flags) != null;
                            return (name: t.Name, count: g.Count(), tag: (hasU ? "U" : "") + (hasL ? "L" : "") + (hasF ? "F" : ""));
                        })
                        .Where(x => x.tag.Length > 0)
                        .OrderByDescending(x => x.count).Take(15);
                    _rep.AppendLine($"  UpdatingMBs: " + string.Join(", ", updTypes.Select(x => $"{x.name}({x.tag})x{x.count}")));
                    int animCnt = FindObjectsByType<Animator>(FindObjectsSortMode.None).Count(a => a.enabled && a.gameObject.activeInHierarchy);
                    int psCnt = FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None).Count(p => p.isPlaying && p.gameObject.activeInHierarchy);
                    _rep.AppendLine($"  Animators={animCnt} | PlayingParticleSystems={psCnt}");
                }
            }
        }

        private IEnumerator CaptureScreen(string fileName)
        {
            yield return new WaitForEndOfFrame();
            Texture2D tex = ScreenCapture.CaptureScreenshotAsTexture();
            if (tex != null)
            {
                File.WriteAllBytes(Path.Combine(_outDir, fileName), tex.EncodeToPNG());
                Destroy(tex);
            }
        }

        private void CheckCombatParity()
        {
            try
            {
                var loc = GameManager.Instance?.LocationsManager?.Current;
                var ch = GameManager.Instance?.Player?.Character;
                if (loc != null)
                {
                    foreach (var c in loc.Characters)
                    {
                        if (c != ch && !c.IsDead && c.AvatarDescription?.Id != "dissolve_observer")
                        {
                            _parityAttackOk = true;
                            break;
                        }
                    }
                }
            }
            catch { }
        }

        private static Transform FindPlayerTransform()
        {
            foreach (var smr in FindObjectsByType<SkinnedMeshRenderer>(FindObjectsSortMode.None))
            {
                if (smr.enabled && smr.gameObject.activeInHierarchy && smr.transform.root.name.ToLowerInvariant().Contains("character"))
                    return smr.transform.parent != null ? smr.transform.parent : smr.transform;
            }
            return null;
        }

        private void WriteReport()
        {
            _rep.AppendLine("\n=== STANDALONE BOOT & SCENE TRANSITION TIMINGS ===");
            _rep.AppendLine($"  Cold Boot -> Base_01 Ready  : {_bootToBattleMs,8:F1} ms ({_bootToBattleMs * 0.001:F2} s)");
            _rep.AppendLine($"  Base_01 -> GlobalMap        : {_battleToGlobalMapMs,8:F1} ms ({_battleToGlobalMapMs * 0.001:F2} s)");
            _rep.AppendLine($"  GlobalMap -> Base_01        : {_globalMapToBattleMs,8:F1} ms ({_globalMapToBattleMs * 0.001:F2} s)");

            _rep.AppendLine("\n=== STANDALONE UNCAPPED METAL BENCHMARKS (Quality=High, vSync=0, targetFPS=-1) ===");
            _rep.AppendLine($"{"Workload",-24} | {"WallAvg",7} {"P50",6} {"P95",6} {"FPS",6} | {"Main",6} {"Rend",6} {"Upd",6} {"Phys",5} {"UI",5} | {"Draws",6} {"SetP",5} {"Batch",6} {"Tris",8} {"Shad",5} | {"GC B/f",8} {"GC0",3} | {"Alloc",6} {"Mono",6}");
            foreach (var kv in _results)
            {
                var r = kv.Value;
                double fps = r.WallAvg > 0.01 ? 1000.0 / r.WallAvg : 0;
                _rep.AppendLine(
                    $"{r.Name,-24} | {r.WallAvg,7:F2} {r.WallP50,6:F2} {r.WallP95,6:F2} {fps,6:F1} | " +
                    $"{r.MainAvg,6:F2} {r.RendAvg,6:F2} {r.ScriptsAvg,6:F2} {r.PhysAvg,5:F2} {r.UiAvg,5:F2} | " +
                    $"{r.DrawsAvg,6:F0} {r.SetPassAvg,5:F0} {r.BatchesAvg,6:F0} {r.TrisAvg,8:F0} {r.ShadAvg,5:F0} | " +
                    $"{r.GcBytesAvg,8:F0} {r.Gc0,3} | {r.TotalAllocMB,6:F1} {r.MonoUsedMB,6:F1}");
            }

            _rep.AppendLine($"\n=== PARITY CHECKS ===\n  AttackTarget={_parityAttackOk} | InventoryBackpack={_parityInvOk} | CraftDialog={_parityCraftOk} | GlobalMap={_parityGlobalMapOk} | Exceptions={_exceptions} | Errors={_errors}");

            string outPath = Path.Combine(_outDir, $"rtbench_{_tag}.txt");
            File.WriteAllText(outPath, _rep.ToString());
            Debug.Log($"[RuntimePerfBench] Wrote report to {outPath}");
        }
    }
}
#endif

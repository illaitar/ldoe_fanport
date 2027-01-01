using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using Assets.Core.Manager;
using Ldoe.Tests.Harness;
using NUnit.Framework;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.TestTools;
using Debug = UnityEngine.Debug;

namespace Ldoe.Tests.Perf
{
    public class PerfBenchmarkTests
    {
        private struct WorkloadResult
        {
            public string Name;
            public double WallAvg, WallP50, WallP95, MainAvg, RenderLoopAvg, ScriptsAvg, PhysicsAvg, UiAvg;
            public double DrawCallsAvg, SetPassAvg, BatchesAvg, TrisAvg, ShadowsAvg, GcBytesAvg;
            public int Gc0Count;
            public double TotalAllocMB, MonoUsedMB;
        }

        [UnityTest]
        public IEnumerator RunDeepPerformanceBenchmark()
        {
            string tag = Environment.GetEnvironmentVariable("LDOE_PERF_TAG");
            if (string.IsNullOrWhiteSpace(tag)) tag = "local";

            Stopwatch suiteSw = Stopwatch.StartNew();
            yield return LdoeTestSession.EnsureBooted("Base_01", 0);
            double bootMs = suiteSw.Elapsed.TotalMilliseconds;

            QualitySettings.SetQualityLevel(3, true);
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = -1;

            StringBuilder rep = new StringBuilder();
            rep.AppendLine($"=== LDOE PLAYMODE PERFORMANCE BENCHMARK [{tag}] ({DateTime.Now:yyyy-MM-dd HH:mm:ss}) ===");
            rep.AppendLine($"Device: {SystemInfo.deviceModel} | CPU: {SystemInfo.processorType} ({SystemInfo.processorCount} cores) | GPU: {SystemInfo.graphicsDeviceName} ({SystemInfo.graphicsDeviceType}) | RAM: {SystemInfo.systemMemorySize} MB");

            Dictionary<string, WorkloadResult> results = new Dictionary<string, WorkloadResult>();
            using (LogScope logs = new LogScope())
            {
                yield return LdoeTestSession.EnterLocation("Base_01", 0, fresh: false);
                yield return new WaitForSecondsRealtime(1.0f);
                ReportArtifacts.CaptureCameraPng($"perf_{tag}_01_base01.png");

                yield return SampleWorkload("W1_Base01_Idle", 20, 120, results, null);

                Transform playerTr = FindLivePlayerTransform();
                yield return SampleWorkload("W2_Base01_ActiveMove", 15, 120, results, frame =>
                {
                    if (playerTr != null)
                    {
                        playerTr.rotation = Quaternion.Euler(0f, frame * 2.5f, 0f);
                    }
                });

                LdoeTestSession.OpenDialog("stats");
                yield return new WaitForSecondsRealtime(0.8f);
                yield return SampleWorkload("W3_Base01_InventoryUI", 15, 90, results, null);

                LdoeTestSession.CloseDialogs();
                LdoeTestSession.OpenDialog("craft");
                yield return new WaitForSecondsRealtime(0.8f);
                yield return SampleWorkload("W4_Base01_CraftUI", 15, 90, results, null);
                LdoeTestSession.CloseDialogs();

                double t0 = suiteSw.Elapsed.TotalMilliseconds;
                yield return LdoeTestSession.EnterGlobalMap();
                double battleToGlobalMs = suiteSw.Elapsed.TotalMilliseconds - t0;
                yield return new WaitForSecondsRealtime(1.0f);
                ReportArtifacts.CaptureCameraPng($"perf_{tag}_02_globalmap.png");

                Camera gmCam = ReportArtifacts.FindActiveWorldCamera();
                Vector3 gmStart = gmCam != null ? gmCam.transform.position : Vector3.zero;
                yield return SampleWorkload("W5_GlobalMap_Pan", 15, 120, results, frame =>
                {
                    if (gmCam != null)
                    {
                        float a = frame * 0.04f;
                        gmCam.transform.position = gmStart + new Vector3(Mathf.Sin(a) * 6f, 0f, Mathf.Cos(a) * 4f);
                    }
                });
                if (gmCam != null) gmCam.transform.position = gmStart;

                double t1 = suiteSw.Elapsed.TotalMilliseconds;
                yield return LdoeTestSession.EnterLocation("Base_01", 0, fresh: false);
                double globalToBattleMs = suiteSw.Elapsed.TotalMilliseconds - t1;

                rep.AppendLine("\n=== BOOT & SCENE TRANSITION TIMINGS ===");
                rep.AppendLine($"  Boot -> Base_01             : {bootMs,8:F1} ms ({bootMs * 0.001:F2} s)");
                rep.AppendLine($"  Base_01 -> GlobalMap        : {battleToGlobalMs,8:F1} ms ({battleToGlobalMs * 0.001:F2} s)");
                rep.AppendLine($"  GlobalMap -> Base_01        : {globalToBattleMs,8:F1} ms ({globalToBattleMs * 0.001:F2} s)");

                rep.AppendLine("\n=== WORKLOAD BENCHMARKS (Quality=High, vSync=0) ===");
                rep.AppendLine($"{"Workload",-24} | {"WallAvg",7} {"P50",6} {"P95",6} {"FPS",6} | {"Main",6} {"Rend",6} {"Upd",6} {"Phys",5} {"UI",5} | {"Draws",6} {"SetP",5} {"Batch",6} {"Tris",8} {"Shad",5} | {"GC B/f",8} {"GC0",3} | {"RAM MB",7}");
                foreach (WorkloadResult r in results.Values)
                {
                    double fps = r.WallAvg > 0.01 ? 1000.0 / r.WallAvg : 0;
                    rep.AppendLine(
                        $"{r.Name,-24} | {r.WallAvg,7:F2} {r.WallP50,6:F2} {r.WallP95,6:F2} {fps,6:F1} | " +
                        $"{r.MainAvg,6:F2} {r.RenderLoopAvg,6:F2} {r.ScriptsAvg,6:F2} {r.PhysicsAvg,5:F2} {r.UiAvg,5:F2} | " +
                        $"{r.DrawCallsAvg,6:F0} {r.SetPassAvg,5:F0} {r.BatchesAvg,6:F0} {r.TrisAvg,8:F0} {r.ShadowsAvg,5:F0} | " +
                        $"{r.GcBytesAvg,8:F0} {r.Gc0Count,3} | {r.TotalAllocMB,7:F1}");
                }

                string reportPath = ReportArtifacts.WriteText($"perf_{tag}.txt", rep.ToString());
                Debug.Log($"[PerfBenchmarkTests] Wrote report to {reportPath}");
                logs.AssertClean("PerfBenchmark");
            }
        }

        private static IEnumerator SampleWorkload(
            string name,
            int warmup,
            int frames,
            Dictionary<string, WorkloadResult> results,
            Action<int> perFrame)
        {
            using ProfilerRecorder rMain = ProfilerRecorder.StartNew(ProfilerCategory.Internal, "Main Thread");
            using ProfilerRecorder rScripts = ProfilerRecorder.StartNew(ProfilerCategory.Scripts, "Update.ScriptRunBehaviourUpdate");
            using ProfilerRecorder rPhysics = ProfilerRecorder.StartNew(ProfilerCategory.Physics, "FixedUpdate.PhysicsFixedUpdate");
            using ProfilerRecorder rUiBatch = ProfilerRecorder.StartNew(ProfilerCategory.Gui, "Canvas.BuildBatch");
            using ProfilerRecorder rUiRend = ProfilerRecorder.StartNew(ProfilerCategory.Gui, "Canvas.RenderOverlays");
            using ProfilerRecorder rDraws = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Draw Calls Count");
            using ProfilerRecorder rSetPass = ProfilerRecorder.StartNew(ProfilerCategory.Render, "SetPass Calls Count");
            using ProfilerRecorder rBatches = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Batches Count");
            using ProfilerRecorder rTris = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Triangles Count");
            using ProfilerRecorder rShadows = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Shadow Casters Count");
            using ProfilerRecorder rGcBytes = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame");

            RenderTexture benchRt = new RenderTexture(1920, 1080, 24, RenderTextureFormat.ARGB32);
            benchRt.Create();
            Camera[] cams = UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsSortMode.None)
                .Where(c => c != null && c.enabled && c.gameObject.activeInHierarchy && c.targetTexture == null && !ReportArtifacts.IsOverlayCamera(c))
                .OrderBy(c => c.depth)
                .ToArray();

            try
            {
                for (int i = 0; i < warmup; i++)
                {
                    perFrame?.Invoke(i);
                    RenderCams(cams, benchRt);
                    yield return null;
                }

                List<double> wall = new List<double>(frames);
                List<double> main = new List<double>(frames);
                List<double> rend = new List<double>(frames);
                List<double> scripts = new List<double>(frames);
                List<double> phys = new List<double>(frames);
                List<double> ui = new List<double>(frames);
                List<long> draws = new List<long>(frames);
                List<long> setp = new List<long>(frames);
                List<long> batches = new List<long>(frames);
                List<long> tris = new List<long>(frames);
                List<long> shad = new List<long>(frames);
                List<long> gc = new List<long>(frames);

                int gc0Start = GC.CollectionCount(0);
                long prevTs = Stopwatch.GetTimestamp();

                for (int i = 0; i < frames; i++)
                {
                    perFrame?.Invoke(i);
                    double renderMs = RenderCams(cams, benchRt);
                    yield return null;
                    long now = Stopwatch.GetTimestamp();
                    wall.Add((now - prevTs) * 1000.0 / Stopwatch.Frequency);
                    prevTs = now;

                    main.Add(rMain.Valid ? rMain.LastValue * 1e-6 : 0);
                    rend.Add(renderMs);
                    scripts.Add(rScripts.Valid ? rScripts.LastValue * 1e-6 : 0);
                    phys.Add(rPhysics.Valid ? rPhysics.LastValue * 1e-6 : 0);
                    ui.Add((rUiBatch.Valid ? rUiBatch.LastValue * 1e-6 : 0) + (rUiRend.Valid ? rUiRend.LastValue * 1e-6 : 0));
                    draws.Add(rDraws.Valid ? rDraws.LastValue : 0);
                    setp.Add(rSetPass.Valid ? rSetPass.LastValue : 0);
                    batches.Add(rBatches.Valid ? rBatches.LastValue : 0);
                    tris.Add(rTris.Valid ? rTris.LastValue : 0);
                    shad.Add(rShadows.Valid ? rShadows.LastValue : 0);
                    gc.Add(rGcBytes.Valid ? rGcBytes.LastValue : 0);
                }

                List<double> sorted = new List<double>(wall);
                sorted.Sort();
                results[name] = new WorkloadResult
                {
                    Name = name,
                    WallAvg = wall.Average(),
                    WallP50 = sorted[sorted.Count / 2],
                    WallP95 = sorted[(int)(sorted.Count * 0.95)],
                    MainAvg = main.Average(),
                    RenderLoopAvg = rend.Average(),
                    ScriptsAvg = scripts.Average(),
                    PhysicsAvg = phys.Average(),
                    UiAvg = ui.Average(),
                    DrawCallsAvg = draws.Average(),
                    SetPassAvg = setp.Average(),
                    BatchesAvg = batches.Average(),
                    TrisAvg = tris.Average(),
                    ShadowsAvg = shad.Average(),
                    GcBytesAvg = gc.Average(),
                    Gc0Count = GC.CollectionCount(0) - gc0Start,
                    TotalAllocMB = Profiler.GetTotalAllocatedMemoryLong() / 1048576.0,
                    MonoUsedMB = Profiler.GetMonoUsedSizeLong() / 1048576.0,
                };
            }
            finally
            {
                benchRt.Release();
                UnityEngine.Object.DestroyImmediate(benchRt);
            }
        }

        private static double RenderCams(Camera[] cams, RenderTexture rt)
        {
            long t0 = Stopwatch.GetTimestamp();
            for (int i = 0; i < cams.Length; i++)
            {
                Camera cam = cams[i];
                if (cam == null || !cam.enabled || !cam.gameObject.activeInHierarchy) continue;
                RenderTexture prev = cam.targetTexture;
                cam.targetTexture = rt;
                cam.Render();
                cam.targetTexture = prev;
            }
            return (Stopwatch.GetTimestamp() - t0) * 1000.0 / Stopwatch.Frequency;
        }

        private static Transform FindLivePlayerTransform()
        {
            foreach (SkinnedMeshRenderer smr in UnityEngine.Object.FindObjectsByType<SkinnedMeshRenderer>(FindObjectsSortMode.None))
            {
                if (smr.enabled && smr.gameObject.activeInHierarchy && smr.transform.root.name.ToLowerInvariant().Contains("character"))
                {
                    return smr.transform.parent != null ? smr.transform.parent : smr.transform;
                }
            }
            return null;
        }
    }
}

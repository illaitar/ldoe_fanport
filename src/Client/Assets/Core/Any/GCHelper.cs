// PORTED_CLASS: Assets.Core.Any.GCHelper
using System;
using System.Collections;
using System.Diagnostics;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Any
{
    public static class GCHelper
    {
        private const long _slowResourceUnloadStepThresholdMs = 100L;
        private static readonly WaitForEndOfFrame _endOfFrameWaiter = new WaitForEndOfFrame();

        // PORTED_RVA: 0x531bf50
        public static IEnumerator Collect()
        {
            for (int i = 0; i < 1; i++)
            {
                yield return Application.isBatchMode ? null : _endOfFrameWaiter;
                MeasureResourceUnloadStep("GC.Collect", () => GC.Collect());
                if (SystemInfo.systemMemorySize < 2000)
                {
                    MeasureResourceUnloadStep("GC.Collect.LowMemory.1", () => GC.Collect());
                    MeasureResourceUnloadStep("GC.Collect.LowMemory.2", () => GC.Collect());
                    MeasureResourceUnloadStep("GC.Collect.LowMemory.3", () => GC.Collect());
                    yield return Application.isBatchMode ? null : _endOfFrameWaiter;
                    MeasureResourceUnloadStep("GC.Collect.Forced.LowMemory.1", () => GC.Collect(2, GCCollectionMode.Forced));
                    MeasureResourceUnloadStep("GC.Collect.Forced.LowMemory.2", () => GC.Collect(2, GCCollectionMode.Forced));
                    yield return Application.isBatchMode ? null : _endOfFrameWaiter;
                }
            }
        }

        // PORTED_RVA: 0x531bfd0
        public static IEnumerator UnloadUnusedAssets(string reason = null, bool collect = true, bool waitForEndOfFrame = true)
        {
            if (waitForEndOfFrame)
            {
                yield return Application.isBatchMode ? null : _endOfFrameWaiter;
            }

            string stepName = string.IsNullOrEmpty(reason) ? "Resources.UnloadUnusedAssets" : "Resources.UnloadUnusedAssets." + reason;
            yield return MeasureResourceUnloadStep(stepName, Resources.UnloadUnusedAssets());
            if (collect)
            {
                yield return Collect();
            }
        }

        // PORTED_RVA: 0x531c084
        public static IEnumerator CollectGeneration(int generation, string reason = null, bool waitForEndOfFrame = true, bool waitAfterCollect = false)
        {
            if (waitForEndOfFrame)
            {
                yield return Application.isBatchMode ? null : _endOfFrameWaiter;
            }

            CollectGenerationImmediate(generation, reason);
            if (waitAfterCollect)
            {
                yield return Application.isBatchMode ? null : _endOfFrameWaiter;
            }
        }

        // PORTED_RVA: 0x531c148
        public static void CollectGenerationImmediate(int generation, string reason = null)
        {
            string stepName = string.IsNullOrEmpty(reason)
                ? string.Format("GC.Collect.{0}", generation)
                : string.Format("GC.Collect.{0}.{1}", generation, reason);
            MeasureResourceUnloadStep(stepName, () => GC.Collect(generation));
        }

        // PORTED_RVA: 0x531c37c
        public static void CollectFullImmediate(string reason = null)
        {
            string stepName = string.IsNullOrEmpty(reason) ? "GC.Collect" : "GC.Collect." + reason;
            MeasureResourceUnloadStep(stepName, () => GC.Collect());
        }

        // PORTED_RVA: 0x531c4d4
        private static IEnumerator MeasureResourceUnloadStep(string stepName, object yieldInstruction)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            yield return yieldInstruction;
            TrackSlowResourceUnloadStep(stepName, stopwatch);
        }

        // PORTED_RVA: 0x531c2d0
        private static void MeasureResourceUnloadStep(string stepName, Action action)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            action();
            TrackSlowResourceUnloadStep(stepName, stopwatch);
        }

        // PORTED_RVA: 0x531c584
        private static void TrackSlowResourceUnloadStep(string stepName, Stopwatch stopwatch)
        {
            stopwatch.Stop();
            if (stopwatch.ElapsedMilliseconds >= _slowResourceUnloadStepThresholdMs)
            {
                int elapsedMs = stopwatch.ElapsedMilliseconds > int.MaxValue ? int.MaxValue : (int)stopwatch.ElapsedMilliseconds;
                GameManager.Instance?.AnalyticsManager?.CustomTrack(true, false, "resource_unload", "step", stepName, elapsedMs, "");
            }
        }
    }
}

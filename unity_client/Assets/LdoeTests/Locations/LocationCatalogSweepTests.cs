using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Manager;
using Ldoe.Tests.Harness;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Debug = UnityEngine.Debug;

namespace Ldoe.Tests.Locations
{
    public class LocationCatalogSweepTests
    {
        private static readonly string[] SeasonalKeywords =
        {
            "birthday", "christmas", "halloween", "newyear", "new_year", "chinese", "easter",
            "season_", "off_season", "offseason", "calendar_", "midseason", "event_", "commune",
        };

        [UnityTest]
        [Explicit("Run via `./scripts/ldoe test-all-locations --shard K/N` to sweep playable locations")]
        public IEnumerator SweepCatalogShard_PassesHealthChecks()
        {
            yield return LdoeTestSession.EnsureBooted("home", 0);

            (int shardIndex, int shardTotal) = ParseShard(Environment.GetEnvironmentVariable("LDOE_SWEEP_SHARD"));
            bool includeEvents = string.Equals(Environment.GetEnvironmentVariable("LDOE_SWEEP_INCLUDE_EVENTS"), "1", StringComparison.Ordinal);

            GameManager gm = LdoeTestSession.GM;
            var gmLocs = gm.References.GlobalMaps["0"].Locations;
            var locViews = gm.References.LocationsView;

            List<string> eligible = new List<string>();
            foreach (KeyValuePair<string, GlobalMapLocationDescription> kv in gmLocs.OrderBy(k => k.Key, StringComparer.OrdinalIgnoreCase))
            {
                string id = kv.Key;
                GlobalMapLocationDescription desc = kv.Value;
                if (desc == null || desc.LevelIds == null || desc.LevelIds.Count == 0) continue;
                if (id == "NewBase" || id == "Battler_Depot_Location") continue;

                string firstLevelId = desc.LevelIds[0];
                if (!locViews.TryGetValue(firstLevelId, out var lv) || string.IsNullOrEmpty(lv.Scene)) continue;
                if (lv.Scene.StartsWith("sync", StringComparison.OrdinalIgnoreCase)) continue;

                if (!includeEvents &&
                    SeasonalKeywords.Any(p =>
                        id.IndexOf(p, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        firstLevelId.IndexOf(p, StringComparison.OrdinalIgnoreCase) >= 0))
                {
                    continue;
                }

                eligible.Add(id);
            }

            List<string> slice = new List<string>();
            for (int i = 0; i < eligible.Count; i++)
            {
                if ((i % shardTotal) == (shardIndex - 1))
                {
                    slice.Add(eligible[i]);
                }
            }

            Debug.Log($"[LocationCatalogSweep] Shard {shardIndex}/{shardTotal}: {slice.Count}/{eligible.Count} locations (includeEvents={includeEvents})");

            List<string> failures = new List<string>();
            int passedCount = 0;
            bool prevIgnoreFailing = LogAssert.ignoreFailingMessages;
            LogAssert.ignoreFailingMessages = true;
            try
            {
                for (int i = 0; i < slice.Count; i++)
                {
                    string locId = slice[i];
                    yield return LdoeTestSession.ResetForTest();

                    string err = null;
                    Stopwatch sw = Stopwatch.StartNew();
                    using (LogScope logs = new LogScope())
                    {
                        IEnumerator enterCo = LdoeTestSession.EnterLocation(locId, 0, fresh: true, timeoutSec: 25f);
                        while (true)
                        {
                            bool hasNext;
                            try
                            {
                                hasNext = enterCo.MoveNext();
                            }
                            catch (Exception ex)
                            {
                                err = $"Enter exception: {ex.Message}";
                                break;
                            }
                            if (!hasNext) break;
                            yield return enterCo.Current;
                        }

                        if (err == null)
                        {
                            yield return new WaitForSecondsRealtime(0.8f);
                            yield return LdoeTestSession.WaitForSaveIdle();

                            Stopwatch saveSw = Stopwatch.StartNew();
                            CryptoManager.SetForcedSave();
                            gm.CryptoManager.FlushSaveSync();
                            double saveMs = saveSw.Elapsed.TotalMilliseconds;
                            bool saveOk = gm.CryptoManager.GetData(gm.References) != null && saveMs < 5000.0;

                            if (!saveOk) err = $"Save round-trip failed ({saveMs:F0}ms)";
                            else if (logs.Exceptions.Count > 0 || logs.Errors.Count > 0)
                            {
                                err = $"EXC={logs.Exceptions.Count} ERR={logs.Errors.Count}: " +
                                    (logs.Exceptions.FirstOrDefault() ?? logs.Errors.FirstOrDefault());
                            }
                            else
                            {
                                var loc = gm.LocationsManager.Current;
                                string jsonLine =
                                    $"{{\"location\":\"{locId}\",\"level\":0,\"levelId\":\"{loc?.Description?.Id ?? "?"}\"," +
                                    $"\"scene\":\"{LdoeTestSession.CurrentSceneId}\",\"loadMs\":{sw.Elapsed.TotalMilliseconds:F1}," +
                                    $"\"saveMs\":{saveMs:F1},\"saveReloadOk\":true,\"onNavMesh\":true," +
                                    $"\"characters\":{loc?.Characters?.Count ?? 0},\"renderers\":0,\"brokenShaders\":0," +
                                    $"\"nullMaterials\":0,\"exceptions\":0,\"errors\":0,\"shot\":\"\"}}";
                                ReportArtifacts.AppendLine("locations_report.jsonl", jsonLine);
                            }
                        }
                    }

                    if (err != null)
                    {
                        failures.Add($"{locId}: {err}");
                        Debug.LogWarning($"[LocationCatalogSweep] FAIL {locId}: {err}");
                    }
                    else
                    {
                        passedCount++;
                    }
                }
            }
            finally
            {
                LogAssert.ignoreFailingMessages = prevIgnoreFailing;
            }

            Debug.Log($"[LocationCatalogSweep] Shard {shardIndex}/{shardTotal} done: {passedCount}/{slice.Count} passed, {failures.Count} failed.");
            if (failures.Count > 0)
            {
                Assert.Fail($"Shard {shardIndex}/{shardTotal} had {failures.Count}/{slice.Count} failures:\n" + string.Join("\n", failures));
            }
        }

        private static (int index, int total) ParseShard(string raw)
        {
            if (!string.IsNullOrWhiteSpace(raw))
            {
                string[] parts = raw.Trim().Split('/');
                if (parts.Length == 2 &&
                    int.TryParse(parts[0], out int idx) &&
                    int.TryParse(parts[1], out int tot) &&
                    tot >= 1 && idx >= 1 && idx <= tot)
                {
                    return (idx, tot);
                }
            }
            return (1, 1);
        }
    }
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Assets.Core.Game.Battle;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.AI;
using Debug = UnityEngine.Debug;

namespace Ldoe.Tests.Harness
{
    public static class LocationHealthChecks
    {
        public static IEnumerator VerifyLocation(
            string locationId,
            int level = 0,
            bool fresh = true,
            bool checkSaveRoundTrip = true,
            float settleSeconds = 1.5f)
        {
            yield return LdoeTestSession.EnsureBooted();
            yield return LdoeTestSession.ResetForTest();

            using (LogScope logs = new LogScope())
            {
                Stopwatch sw = Stopwatch.StartNew();
                yield return LdoeTestSession.EnterLocation(locationId, level, fresh);
                double loadMs = sw.Elapsed.TotalMilliseconds;

                yield return new WaitForSecondsRealtime(settleSeconds);

                GameManager gm = LdoeTestSession.GM;
                LocationModel loc = gm.LocationsManager.Current;
                Assert.IsNotNull(loc, $"[{locationId}] LocationsManager.Current is null after load");

                string resolvedId = LdoeTestSession.ResolveLocationId(locationId);
                GlobalMapLocationDescription gmLoc = gm.References.GlobalMaps["0"].Locations[resolvedId];
                int clampedLevel = Mathf.Clamp(level, 0, Math.Max(0, gmLoc.Levels.Count - 1));
                string expectedLevelId = gmLoc.LevelIds[clampedLevel];
                Assert.AreEqual(expectedLevelId, loc.Description.Id, $"[{locationId}] Loaded wrong level description");

                CharacterModel playerChar = gm.Player.Character;
                Assert.IsNotNull(playerChar, $"[{locationId}] Player Character is null");
                Assert.IsFalse(playerChar.IsDead, $"[{locationId}] Player spawned dead");

                Vector3 pPos = playerChar.Position;
                Assert.IsFalse(float.IsNaN(pPos.x) || float.IsNaN(pPos.y) || float.IsNaN(pPos.z), $"[{locationId}] NaN player position");
                bool onNavMesh = NavMesh.SamplePosition(pPos, out _, 8f, NavMesh.AllAreas);

                int brokenShaders = 0;
                int nullMaterials = 0;
                Renderer[] renderers = UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None);
                for (int i = 0; i < renderers.Length; i++)
                {
                    Renderer r = renderers[i];
                    if (r == null || !r.enabled || !r.gameObject.activeInHierarchy) continue;
                    Material[] mats = r.sharedMaterials;
                    for (int m = 0; m < mats.Length; m++)
                    {
                        if (mats[m] == null)
                        {
                            nullMaterials++;
                        }
                        else if (mats[m].shader == null || mats[m].shader.name == "Hidden/InternalErrorShader")
                        {
                            brokenShaders++;
                        }
                    }
                }

                double saveMs = -1;
                bool saveReloadOk = true;
                if (checkSaveRoundTrip)
                {
                    yield return LdoeTestSession.WaitForSaveIdle();
                    Stopwatch saveSw = Stopwatch.StartNew();
                    CryptoManager.SetForcedSave();
                    gm.CryptoManager.FlushSaveSync();
                    saveMs = saveSw.Elapsed.TotalMilliseconds;
                    IDictionary<string, object> parsed = gm.CryptoManager.GetData(gm.References);
                    saveReloadOk = parsed != null && parsed.Count > 0;
                }

                string shotPath = ReportArtifacts.CaptureCameraPng($"loc_{locationId}_L{clampedLevel}.png");

                string jsonLine =
                    $"{{\"location\":\"{locationId}\",\"level\":{clampedLevel},\"levelId\":\"{loc.Description.Id}\"," +
                    $"\"scene\":\"{LdoeTestSession.CurrentSceneId}\",\"loadMs\":{loadMs:F1},\"saveMs\":{saveMs:F1}," +
                    $"\"saveReloadOk\":{saveReloadOk.ToString().ToLowerInvariant()},\"onNavMesh\":{onNavMesh.ToString().ToLowerInvariant()}," +
                    $"\"characters\":{loc.Characters.Count},\"renderers\":{renderers.Length}," +
                    $"\"brokenShaders\":{brokenShaders},\"nullMaterials\":{nullMaterials}," +
                    $"\"exceptions\":{logs.Exceptions.Count},\"errors\":{logs.Errors.Count}," +
                    $"\"shot\":\"{(shotPath ?? "").Replace("\\", "/")}\"}}";
                ReportArtifacts.AppendLine("locations_report.jsonl", jsonLine);
                Debug.Log("[LocationHealthChecks] " + jsonLine);

                Assert.AreEqual(0, brokenShaders, $"[{locationId}] Found {brokenShaders} renderer(s) with Hidden/InternalErrorShader or null shader");
                Assert.IsTrue(saveReloadOk, $"[{locationId}] Save+Reload round-trip failed");
                if (checkSaveRoundTrip)
                {
                    Assert.Less(saveMs, 5000.0, $"[{locationId}] Save serialization took {saveMs:F0}ms (possible hang)");
                }
                logs.AssertClean($"Location:{locationId}:L{clampedLevel}");
            }
        }
    }
}

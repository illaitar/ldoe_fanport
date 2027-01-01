using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Game.GlobalMap;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Manager;
using Ldoe.Tests.Harness;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Ldoe.Tests.Regressions
{
    public class BunkerCoopEntryTests
    {
        [UnityTest]
        public IEnumerator BunkerAlfa_CoopServerLocationAdapter_EntersCleanlyOffline()
        {
            yield return LdoeTestSession.EnsureBooted("home", 0);
            yield return LdoeTestSession.ResetForTest();

            using (LogScope logs = new LogScope())
            {
                yield return LdoeTestSession.EnterGlobalMap();

                GameManager gm = LdoeTestSession.GM;
                var movement = gm.Player.GlobalMapMovement;
                var locations = movement.GlobalMapDescription.Locations;

                GlobalMapLocationDescription bunkerDesc = null;
                string targetId = null;
                List<string> coopIds = new List<string>();
                foreach (KeyValuePair<string, GlobalMapLocationDescription> kv in locations)
                {
                    object adapter = ReflectionInspect.Get(kv.Value, "ServerLocationAdapter");
                    if (adapter != null && adapter.GetType().Name.Contains("Coop"))
                    {
                        coopIds.Add(kv.Key);
                        bool isAlfa = kv.Key == "Shelter_01_8" ||
                            (kv.Key.IndexOf("bunker", StringComparison.OrdinalIgnoreCase) >= 0 &&
                             kv.Key.IndexOf("bravo", StringComparison.OrdinalIgnoreCase) < 0);
                        if (bunkerDesc == null || isAlfa)
                        {
                            bunkerDesc = kv.Value;
                            targetId = kv.Key;
                        }
                    }
                }

                Assert.IsNotNull(bunkerDesc, "No CoopServerLocationAdapter location found in GlobalMapDescription");
                movement.SetLocation(bunkerDesc, 0, string.Empty);

                GlobalMapController gmc = LdoeTestSession.CurrentGlobalMap;
                Assert.IsNotNull(gmc, "GlobalMapController not found");
                object pmv = ReflectionInspect.Get(gmc, "_playerModelView");
                ReflectionInspect.Call(gmc, "OnEnterLocation");

                bool enteringFlagAfter = pmv != null && (bool)(ReflectionInspect.Get(pmv, "IsEnteringLocation") ?? true);
                Assert.IsFalse(enteringFlagAfter, $"IsEnteringLocation stuck true after OnEnterLocation for '{targetId}'");

                float deadline = Time.realtimeSinceStartup + 20f;
                while (Time.realtimeSinceStartup < deadline)
                {
                    if (!gm.GameSceneManager.IsLoading && LdoeTestSession.CurrentSceneId != "global_map")
                    {
                        break;
                    }
                    yield return null;
                }

                Assert.AreNotEqual("global_map", LdoeTestSession.CurrentSceneId, $"Still stuck on global_map entering '{targetId}'");
                Assert.IsNotNull(gm.LocationsManager.Current, $"LocationsManager.Current null after entering '{targetId}'");
                ReportArtifacts.CaptureCameraPng($"bunker_coop_{targetId}.png");
                logs.AssertClean($"BunkerCoopEntry:{targetId}");
            }
        }
    }
}

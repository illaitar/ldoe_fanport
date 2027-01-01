using System.Collections;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons.StoreButton;
using Assets.Core.Game.Dialogs.OverlayDialogs.DailyLogin.DialogButton;
using Assets.Core.Game.Dialogs.TrophyRoad;
using Assets.Core.Manager;
using Assets.Core.Models.Builder;
using Ldoe.Tests.Harness;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Ldoe.Tests.Regressions
{
    public class ClassicLegacyModeTests
    {
        [UnityTest]
        public IEnumerator ClassicLegacyOverrides_MonetizationHidden_WildHomeBase_AndOpenGlobalMap()
        {
            yield return LdoeTestSession.EnsureBooted("home", 0);
            yield return LdoeTestSession.ResetForTest();

            using (LogScope logs = new LogScope())
            {
                yield return LdoeTestSession.EnterLocation("Base_01", 0, fresh: true);

                GameManager gm = LdoeTestSession.GM;
                var refs = gm.References;

                // 1) F2P / Settlement / Trophy Road buttons must not be active
                var trBtn = Object.FindFirstObjectByType<TrophyRoadButton>();
                var dlBtn = Object.FindFirstObjectByType<DailyLoginButtonController>();
                var stBtn = Object.FindFirstObjectByType<StoreButtonController>();
                var sbBtn = Object.FindFirstObjectByType<SwitchBaseButtonController>();

                Assert.IsFalse(trBtn != null && trBtn.gameObject.activeInHierarchy, "TrophyRoad button should be hidden");
                Assert.IsFalse(dlBtn != null && dlBtn.gameObject.activeInHierarchy, "DailyLogin button should be hidden");
                Assert.IsFalse(stBtn != null && stBtn.gameObject.activeInHierarchy, "Store button should be hidden");
                Assert.IsFalse(sbBtn != null && sbBtn.gameObject.activeInHierarchy, "SwitchBase (Settlement) button should be hidden");

                // 2) Wild home base starts without pre-built starter house/walls/furniture
                IBuilderModel bModel = gm.LocationsManager.Current.BuilderModel;
                Assert.AreEqual(0, bModel.Foundations.Count, "Fresh wild home base should start with 0 foundations");
                Assert.AreEqual(0, bModel.Walls.Count, "Fresh wild home base should start with 0 walls");
                Assert.AreEqual(0, bModel.Furnitures.Count, "Fresh wild home base should start with 0 prebuilt furniture");

                // 3) Key Tier 1 GlobalMap locations unlocked at Level 1
                var gmLocs = refs.GlobalMaps["0"].Locations;
                string[] mustBeOpen = { "Trees_01_1", "Stones_01_5", "Farm_01", "Motel", "Shelter_01_8" };
                foreach (string locId in mustBeOpen)
                {
                    Assert.IsTrue(gmLocs.ContainsKey(locId), $"Missing GlobalMap location '{locId}'");
                    var reqs = gmLocs[locId].Requirements;
                    if (reqs != null)
                    {
                        foreach (var kv in reqs)
                        {
                            Assert.IsTrue(kv.Value.Check(gm.Player, null), $"Location '{locId}' blocked by requirement '{kv.Key}' at Lv.1");
                        }
                    }
                }

                // 4) Workbench timers compressed to a couple seconds (2-4s) with scaled fuel
                var sawmill = refs.Workbenches["workbench_sawmill"];
                double plankSec = sawmill.Recipes["resource_plank_1"].Generate(gm.Player);
                Assert.LessOrEqual(plankSec, 4.0, $"Sawmill plank timer not compressed to 2-4s (got {plankSec}s)");
                Assert.GreaterOrEqual(plankSec, 1.0, $"Sawmill plank timer invalid (got {plankSec}s)");

                var smeltery = refs.Workbenches["workbench_smeltery"];
                foreach (var kv in smeltery.Recipes)
                {
                    double sec = kv.Value.Generate(gm.Player);
                    Assert.LessOrEqual(sec, 4.0, $"Smeltery recipe '{kv.Key}' too slow ({sec}s)");
                    Assert.GreaterOrEqual(sec, 1.0, $"Smeltery recipe '{kv.Key}' invalid ({sec}s)");
                }
                if (smeltery is Assets.Core.Models.Builder.Workbench.FuelWorkbenchDescription fuelSmeltery)
                {
                    foreach (var fkv in fuelSmeltery.Fuel)
                    {
                        Assert.GreaterOrEqual(fkv.Value, 2, $"Smeltery fuel '{fkv.Key}' too small ({fkv.Value}s)");
                        Assert.LessOrEqual(fkv.Value, 60, $"Smeltery fuel '{fkv.Key}' not scaled ({fkv.Value}s)");
                    }
                    string firstRec = "";
                    double firstRecSec = 0;
                    foreach (var kv in smeltery.Recipes) { firstRec = kv.Key; firstRecSec = kv.Value.Generate(gm.Player); break; }
                    Debug.Log($"[ClassicLegacyTest] sawmill plankSec={plankSec}s, smeltery {firstRec}={firstRecSec}s, fuel_wood={(fuelSmeltery.Fuel.TryGetValue("wood_1", out int fw) ? fw : -1)}s");
                }

                // 5) GlobalMap Run speed boosted (~4x faster) with healthy energy prices
                var gmDesc = refs.GlobalMaps["0"];
                double minSpd = gmDesc.MinSpeed.Generate(gm.Player);
                float maxSpd = gmDesc.MaxSpeed;
                double secPerE = gmDesc.SecondsPerEnergy.Generate(gm.Player);
                Assert.Greater(maxSpd, (float)minSpd * 10f, $"GlobalMap MaxSpeed ({maxSpd}) should be much faster than MinSpeed ({minSpd})");
                foreach (string dstId in new[] { "Trees_01_1", "Motel", "Shelter_01_8", "Farm_01" })
                {
                    var dst = gmLocs[dstId];
                    float dist = gm.Player.GlobalMapMovement.GetStartDistance(dst);
                    float runSec = dist / maxSpd;
                    int ePrice = gm.Player.GlobalMapMovement.GetBoostPrice(dst);
                    Debug.Log($"[ClassicLegacyTest] GlobalMap Run home->{dstId}: dist={dist:F2}, maxSpeed={maxSpd:F3}, runTime={runSec:F1}s, energy={ePrice}, secPerE={secPerE:F2}");
                    Assert.Less(runSec, 35f, $"Run to {dstId} still too slow ({runSec:F1}s)");
                }

                logs.AssertClean("ClassicLegacyMode");
            }
        }
    }
}

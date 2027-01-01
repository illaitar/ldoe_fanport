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

                // 4) Workbench timers sped up 4x (plank craft should be <= 120s instead of 240s)
                var sawmill = refs.Workbenches["workbench_sawmill"];
                double plankSec = sawmill.Recipes["resource_plank_1"].Generate(gm.Player);
                Assert.LessOrEqual(plankSec, 120.0, $"Sawmill plank timer not sped up (got {plankSec}s)");

                logs.AssertClean("ClassicLegacyMode");
            }
        }
    }
}

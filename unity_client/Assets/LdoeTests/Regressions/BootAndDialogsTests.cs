using System.Collections;
using System.Linq;
using Ldoe.Tests.Harness;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Ldoe.Tests.Regressions
{
    public class BootAndDialogsTests
    {
        [UnityTest]
        public IEnumerator Boot_Dialogs_GlobalMap_RoundTrip_ZeroErrors()
        {
            yield return LdoeTestSession.EnsureBooted("home", 0);
            yield return LdoeTestSession.ResetForTest();

            using (LogScope logs = new LogScope())
            {
                yield return LdoeTestSession.EnterLocation("Base_01", 0, fresh: false);
                ReportArtifacts.CaptureCameraPng("boot_01_base01.png");

                LdoeTestSession.OpenDialog("stats");
                yield return new WaitForSecondsRealtime(1.0f);
                bool hasInv = Object.FindObjectsByType<Transform>(FindObjectsSortMode.None)
                    .Any(t => t != null && t.gameObject.activeInHierarchy &&
                        (t.name.Contains("Inventory") || t.name.Contains("StatsDialog") || t.name.Contains("Backpack")));
                Assert.IsTrue(hasInv, "Inventory / StatsDialog did not become visible");
                LdoeTestSession.CloseDialogs();

                LdoeTestSession.OpenDialog("craft");
                yield return new WaitForSecondsRealtime(1.0f);
                LdoeTestSession.CloseDialogs();

                LdoeTestSession.OpenDialog("acts_and_bunkers_dialog");
                yield return new WaitForSecondsRealtime(0.8f);
                LdoeTestSession.CloseDialogs();

                yield return LdoeTestSession.EnterGlobalMap();
                Assert.AreEqual("global_map", LdoeTestSession.CurrentSceneId);
                ReportArtifacts.CaptureCameraPng("boot_02_globalmap.png");

                yield return LdoeTestSession.EnterLocation("Base_01", 0, fresh: false);
                Assert.AreEqual("battle", LdoeTestSession.CurrentSceneId);
                ReportArtifacts.CaptureCameraPng("boot_03_base01_returned.png");

                logs.AssertClean("BootAndDialogsRoundTrip");
            }
        }
    }
}

using System.Collections;
using System.IO;
using System.Linq;
using Assets.Core.Game.Dialogs;
using Ldoe.Tests.Harness;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.TestTools;
using UnityEngine.UI;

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

        [UnityTest]
        public IEnumerator SettingsDialog_OpensCleanly_HasNativeToggles_AndCloses()
        {
            yield return LdoeTestSession.EnsureBooted("home", 0);
            yield return LdoeTestSession.ResetForTest();

            using (LogScope logs = new LogScope())
            {
                yield return LdoeTestSession.EnterLocation("Base_01", 0, fresh: false);
                ReportArtifacts.ForceMiddayForScreenshot(13.5f);

                LdoeTestSession.OpenDialog("settings");
                yield return new WaitForSecondsRealtime(1.0f);

                SettingsDialogContainer container = Object.FindFirstObjectByType<SettingsDialogContainer>(FindObjectsInactive.Include);
                Assert.IsNotNull(container, "SettingsDialogContainer not found");
                Assert.IsTrue(container.Root != null && container.Root.activeInHierarchy, "SettingsDialog Root is not active");

                // Critical regression check: Content panel (SocialButtonsState) MUST remain active!
                Assert.IsTrue(container.SocialButtonsState != null && container.SocialButtonsState.gameObject.activeInHierarchy,
                    "SettingsDialog Content panel was accidentally disabled!");
                Assert.IsTrue(container.CancelButton != null && container.CancelButton.gameObject.activeInHierarchy,
                    "SettingsDialog Close button is not visible");
                Assert.IsTrue(container.QualityToggle != null && container.QualityToggle.gameObject.activeInHierarchy,
                    "SettingsDialog QualityToggle is not visible");

                // Verify native right-column toggles were injected (no separate popup drawer)
                Transform mainPanel = container.QualityToggle.transform.parent.parent;
                Transform rightCol = mainPanel.Find("LdoeNativeGraphicsColumn");
                Assert.IsNotNull(rightCol, "LdoeNativeGraphicsColumn not injected into MainSettingsPanel");
                Assert.IsTrue(rightCol.gameObject.activeInHierarchy, "LdoeNativeGraphicsColumn not active");
                Assert.IsNotNull(rightCol.Find("LdoeGrassDensityPanel"), "3D Grass native toggle missing");
                Transform postRow = rightCol.Find("Row_PostFx");
                Transform procRow = rightCol.Find("Row_ProcAnim");
                Transform combatRow = rightCol.Find("Row_CombatPhys");
                Assert.IsNotNull(postRow, "PostFx native toggle missing");
                Assert.IsNotNull(procRow, "ProcAnim native toggle missing");
                Assert.IsNotNull(combatRow, "CombatPhys native toggle missing");

                // Verify every native pill keeps center pivot (0.5, 0.5) so knob never overflows outside the border
                foreach (Transform row in new[] { postRow, procRow, combatRow })
                {
                    RectTransform pillRt = row.Find("ToggleFps")?.GetComponent<RectTransform>();
                    Assert.IsNotNull(pillRt, $"ToggleFps missing inside {row.name}");
                    Assert.AreEqual(0.5f, pillRt.pivot.x, 0.01f, $"{row.name} ToggleFps pivot.x must be 0.5");
                    RectTransform knobRt = pillRt.Find("Toggle")?.GetComponent<RectTransform>();
                    Assert.IsNotNull(knobRt, $"Toggle knob missing inside {row.name}");
                    Assert.LessOrEqual(Mathf.Abs(knobRt.anchoredPosition.x), 40f, $"{row.name} knob overflowed pill bounds");
                }

                // Dead online/Kefir buttons must stay hidden
                Assert.IsFalse(container.DiscordButton != null && container.DiscordButton.gameObject.activeSelf, "DiscordButton should be hidden");
                Assert.IsFalse(container.KefirIdButton != null && container.KefirIdButton.gameObject.activeSelf, "KefirIdButton should be hidden");
                Assert.IsFalse(container.SupportButtonContainer != null && container.SupportButtonContainer.gameObject.activeSelf, "SupportButton should be hidden");

                // Capture crisp 1280x720 screenshot of the Settings UI canvas (temporarily Base camera in URP)
                CaptureUiCanvasPng("settings_dialog_open.png", container.Root);

                // Interactive smoke check: toggle Row_PostFx OFF and back ON, verifying state + knob movement
                Button postBtn = postRow.Find("ToggleFps").GetComponent<Button>();
                RectTransform postKnob = postRow.Find("ToggleFps/Toggle").GetComponent<RectTransform>();
                float beforeX = postKnob.anchoredPosition.x;
                postBtn.onClick.Invoke();
                yield return null;
                float afterX = postKnob.anchoredPosition.x;
                Assert.AreNotEqual(beforeX, afterX, "Clicking Row_PostFx did not move toggle knob");
                postBtn.onClick.Invoke();
                yield return null;
                Assert.AreEqual(beforeX, postKnob.anchoredPosition.x, 0.5f, "Second click on Row_PostFx did not restore knob");

                // Close cleanly via CancelButton
                container.CancelButton.onClick.Invoke();
                yield return new WaitForSecondsRealtime(0.4f);
                bool stillOpen = container != null && container.Root != null && container.Root.activeInHierarchy;
                Assert.IsFalse(stillOpen, "SettingsDialog did not close via CancelButton");

                logs.AssertClean("SettingsDialogNativeToggles");
            }
        }

        private static void CaptureUiCanvasPng(string fileName, GameObject uiRoot, int width = 1280, int height = 720)
        {
            Canvas canvas = uiRoot.GetComponentInParent<Canvas>();
            CanvasGroup cg = uiRoot.GetComponent<CanvasGroup>();
            Debug.Log($"[SettingsShot] root={uiRoot.name} layer={uiRoot.layer} ({LayerMask.LayerToName(uiRoot.layer)}) cgAlpha={(cg != null ? cg.alpha.ToString("F2") : "none")} canvas={(canvas != null ? $"{canvas.name} mode={canvas.renderMode} cam={(canvas.worldCamera != null ? canvas.worldCamera.name : "null")} order={canvas.sortingOrder}" : "null")}");

            Camera uiCam = canvas != null ? canvas.worldCamera : null;
            if (uiCam == null)
            {
                uiCam = Object.FindObjectsByType<Camera>(FindObjectsSortMode.None)
                    .FirstOrDefault(c => c != null && c.enabled && ((c.cullingMask & (1 << uiRoot.layer)) != 0))
                    ?? Object.FindObjectsByType<Camera>(FindObjectsSortMode.None)
                    .FirstOrDefault(c => c != null && c.enabled && (c.name.Contains("UI") || c.name.Contains("Ui")));
            }
            Assert.IsNotNull(uiCam, "UI Camera not found for Settings screenshot");

            UniversalAdditionalCameraData uacd = uiCam.GetUniversalAdditionalCameraData();
            CameraRenderType prevType = uacd != null ? uacd.renderType : CameraRenderType.Base;
            RenderTexture prevTarget = uiCam.targetTexture;
            CameraClearFlags prevClear = uiCam.clearFlags;
            Color prevBg = uiCam.backgroundColor;
            int prevMask = uiCam.cullingMask;
            RenderMode prevCanvasMode = canvas != null ? canvas.renderMode : RenderMode.ScreenSpaceCamera;
            Camera prevCanvasCam = canvas != null ? canvas.worldCamera : null;
            RenderTexture prevActive = RenderTexture.active;

            RenderTexture rt = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32);
            try
            {
                if (uacd != null) uacd.renderType = CameraRenderType.Base;
                uiCam.clearFlags = CameraClearFlags.SolidColor;
                uiCam.backgroundColor = new Color(0.10f, 0.12f, 0.14f, 1f);
                uiCam.cullingMask |= (1 << uiRoot.layer);
                if (canvas != null && canvas.renderMode == RenderMode.ScreenSpaceOverlay)
                {
                    canvas.renderMode = RenderMode.ScreenSpaceCamera;
                    canvas.worldCamera = uiCam;
                }
                uiCam.targetTexture = rt;
                Canvas.ForceUpdateCanvases();
                uiCam.Render();

                RenderTexture.active = rt;
                Texture2D tex = new Texture2D(width, height, TextureFormat.RGB24, false);
                tex.ReadPixels(new Rect(0, 0, width, height), 0, 0);
                tex.Apply();
                string full = Path.Combine(ReportArtifacts.RunDir, "shots", fileName);
                Directory.CreateDirectory(Path.GetDirectoryName(full));
                File.WriteAllBytes(full, tex.EncodeToPNG());
                Object.DestroyImmediate(tex);
            }
            finally
            {
                if (canvas != null)
                {
                    canvas.renderMode = prevCanvasMode;
                    canvas.worldCamera = prevCanvasCam;
                }
                uiCam.cullingMask = prevMask;
                uiCam.targetTexture = prevTarget;
                uiCam.clearFlags = prevClear;
                uiCam.backgroundColor = prevBg;
                if (uacd != null) uacd.renderType = prevType;
                RenderTexture.active = prevActive;
                rt.Release();
                Object.DestroyImmediate(rt);
            }
        }
    }
}

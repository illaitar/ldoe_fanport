using System.Collections;
using System.IO;
using Assets.Core.Any;
using Ldoe.Tests.Harness;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Ldoe.Tests.Regressions
{
    public class GlobalMapFogTests
    {
        private static readonly float[] SampleDelays = { 0.25f, 0.20f, 0.25f, 0.25f, 0.25f };

        [UnityTest]
        public IEnumerator GlobalMap_FogOfWar_TexturesStayPersistentWithoutFlicker_AndFileLoggerWrites()
        {
            yield return LdoeTestSession.EnsureBooted("home", 0);
            yield return LdoeTestSession.ResetForTest();

            using (LogScope logs = new LogScope())
            {
                yield return LdoeTestSession.EnterGlobalMap();

                GameObject swamp = GameObject.Find("FogOfWarDarkZoneSwamp");
                GameObject camSys = GameObject.Find("SceneCameraSystem");
                if (swamp != null && camSys != null)
                {
                    MonoBehaviour drag = camSys.GetComponent("CameraDrag") as MonoBehaviour;
                    if (drag != null) drag.enabled = false;
                    Renderer r = swamp.GetComponent<Renderer>();
                    Vector3 target = r != null ? r.bounds.center : swamp.transform.position;
                    camSys.transform.position = new Vector3(target.x + 12f, camSys.transform.position.y, target.z);
                }

                Camera cam = GameObject.Find("SceneCamera")?.GetComponent<Camera>();
                Assert.IsNotNull(cam, "SceneCamera not found on GlobalMap");

                RenderToTemp(cam);
                Texture firstMask = null;
                Texture firstUndistort = null;
                bool persistent = true;
                int minBlue = int.MaxValue;
                int minRed = int.MaxValue;

                for (int i = 0; i < SampleDelays.Length; i++)
                {
                    yield return new WaitForSecondsRealtime(SampleDelays[i]);
                    RenderToTemp(cam);

                    Texture mask = Shader.GetGlobalTexture("_GlobalMapMask");
                    Texture undistort = Shader.GetGlobalTexture("_GlobalMapMaskUndistort");
                    firstMask ??= mask;
                    firstUndistort ??= undistort;
                    if (mask != firstMask || undistort != firstUndistort)
                    {
                        persistent = false;
                    }

                    int bluePx = CountChannelPixels(undistort as RenderTexture, 2);
                    int redPx = CountChannelPixels(mask as RenderTexture, 0);
                    if (bluePx < minBlue) minBlue = bluePx;
                    if (redPx < minRed) minRed = redPx;
                }

                ReportArtifacts.CaptureCameraPng("globalmap_fog_swamp.png", cam);

                RuntimeFileLogger.Flush();
                string logPath = RuntimeFileLogger.LogFilePath;
                Assert.IsFalse(string.IsNullOrEmpty(logPath), "RuntimeFileLogger.LogFilePath is empty");
                Assert.IsTrue(File.Exists(logPath) && new FileInfo(logPath).Length > 200, "RuntimeFileLogger file missing or too small");

                Assert.IsTrue(persistent, "FogOfWar RenderTextures were recreated between samples (flicker regression)");
                Assert.Greater(minBlue, 50, $"FogOfWar undistorted blue channel pixels too low ({minBlue})");
                Assert.Greater(minRed, 50, $"FogOfWar mask red channel pixels too low ({minRed})");
                logs.AssertClean("GlobalMapFog");
            }
        }

        private static void RenderToTemp(Camera cam)
        {
            RenderTexture rt = new RenderTexture(1280, 720, 24);
            RenderTexture prev = cam.targetTexture;
            cam.targetTexture = rt;
            cam.Render();
            cam.targetTexture = prev;
            rt.Release();
            Object.DestroyImmediate(rt);
        }

        private static int CountChannelPixels(RenderTexture rt, int channel)
        {
            if (rt == null || !rt.IsCreated()) return -1;
            RenderTexture prev = RenderTexture.active;
            RenderTexture.active = rt;
            Texture2D tex = new Texture2D(rt.width, rt.height, TextureFormat.RGBA32, false);
            tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
            tex.Apply();
            RenderTexture.active = prev;
            Color32[] pixels = tex.GetPixels32();
            Object.DestroyImmediate(tex);
            int count = 0;
            for (int i = 0; i < pixels.Length; i++)
            {
                byte v = channel == 0 ? pixels[i].r : (channel == 1 ? pixels[i].g : pixels[i].b);
                if (v > 20) count++;
            }
            return count;
        }
    }
}

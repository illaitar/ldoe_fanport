using System;
using System.IO;
using System.Linq;
using System.Reflection;
using Assets.Core.Game.Battle.Location.SunLight;
using Assets.Core.Manager;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Ldoe.Tests.Harness
{
    public static class ReportArtifacts
    {
        private static string _runDir;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _runDir = null;
        }

        public static string RunDir
        {
            get
            {
                if (string.IsNullOrEmpty(_runDir))
                {
                    string envDir = Environment.GetEnvironmentVariable("LDOE_ARTIFACTS_DIR");
                    if (!string.IsNullOrWhiteSpace(envDir))
                    {
                        _runDir = envDir.Trim();
                    }
                    else
                    {
                        string repoRoot = Path.GetFullPath(Path.Combine(Application.dataPath, "..", ".."));
                        string stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                        _runDir = Path.Combine(repoRoot, "artifacts", "runs", stamp + "_editor");
                    }
                    Directory.CreateDirectory(_runDir);
                }
                return _runDir;
            }
        }

        public static string WriteText(string relativeName, string content)
        {
            string full = Path.Combine(RunDir, relativeName);
            Directory.CreateDirectory(Path.GetDirectoryName(full));
            File.WriteAllText(full, content);
            return full;
        }

        public static void AppendLine(string relativeName, string line)
        {
            string full = Path.Combine(RunDir, relativeName);
            Directory.CreateDirectory(Path.GetDirectoryName(full));
            File.AppendAllText(full, line + Environment.NewLine);
        }

        public static Camera FindActiveWorldCamera()
        {
            Camera[] cams = UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsSortMode.None);
            return cams.FirstOrDefault(c => c.enabled && c.gameObject.activeInHierarchy && c.name.Equals("GameCamera", StringComparison.OrdinalIgnoreCase))
                ?? cams.FirstOrDefault(c => c.enabled && c.gameObject.activeInHierarchy && c.name.Equals("SceneCamera", StringComparison.OrdinalIgnoreCase))
                ?? cams.FirstOrDefault(c => c.enabled && c.gameObject.activeInHierarchy && !IsOverlayCamera(c) && !c.name.Contains("UI") && !c.name.Contains("MiniMap") && !c.name.Contains("Loading") && c.targetTexture == null)
                ?? Camera.main;
        }

        public static bool IsOverlayCamera(Camera cam)
        {
            if (cam == null) return false;
            return cam.TryGetComponent<UniversalAdditionalCameraData>(out UniversalAdditionalCameraData uacd)
                && uacd.renderType == CameraRenderType.Overlay;
        }

        public static void ForceMiddayForScreenshot(float hour = 13.5f)
        {
            GameManager gm = GameManager.Instance;
            if (gm == null || gm.DayNightTimeManager == null) return;

            gm.DayNightTimeManager.SetDeviceTime(false, hour);
            gm.DayNightTimeManager.EnableTimer(false);

            SunLightSystem[] suns = UnityEngine.Object.FindObjectsByType<SunLightSystem>(FindObjectsSortMode.None);
            MethodInfo updateColor = typeof(SunLightSystem).GetMethod("UpdateLightColor", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
            MethodInfo updateRender = typeof(SunLightSystem).GetMethod("UpdateSunLightRendering", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
            foreach (SunLightSystem sun in suns)
            {
                if (sun == null || !sun.isActiveAndEnabled) continue;
                try
                {
                    updateColor?.Invoke(sun, new object[] { hour });
                    updateRender?.Invoke(sun, null);
                }
                catch
                {
                }
            }
        }

        public static string CaptureCameraPng(string fileName, Camera cam = null, int width = 1280, int height = 720)
        {
            cam ??= FindActiveWorldCamera();
            if (cam == null)
            {
                return null;
            }

            ForceMiddayForScreenshot(13.5f);

            RenderTexture rt = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32);
            RenderTexture prevT = cam.targetTexture;
            RenderTexture prevA = RenderTexture.active;
            try
            {
                cam.targetTexture = rt;
                cam.Render();
                RenderTexture.active = rt;
                Texture2D tex = new Texture2D(width, height, TextureFormat.RGB24, false);
                tex.ReadPixels(new Rect(0, 0, width, height), 0, 0);
                tex.Apply();
                byte[] png = tex.EncodeToPNG();
                UnityEngine.Object.DestroyImmediate(tex);

                string full = Path.Combine(RunDir, "shots", fileName);
                Directory.CreateDirectory(Path.GetDirectoryName(full));
                File.WriteAllBytes(full, png);
                return full;
            }
            finally
            {
                cam.targetTexture = prevT;
                RenderTexture.active = prevA;
                rt.Release();
                UnityEngine.Object.DestroyImmediate(rt);
            }
        }
    }
}

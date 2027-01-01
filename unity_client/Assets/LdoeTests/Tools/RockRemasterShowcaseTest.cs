using System;
using System.Collections;
using System.IO;
using Ldoe.Tests.Harness;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Ldoe.Tests.Tools
{
    public class RockRemasterShowcaseTest
    {
        [UnityTest]
        public IEnumerator VerifyShippedRockAndGrassInHome()
        {
            string outDir = Environment.GetEnvironmentVariable("LDOE_ROCK_SHOWCASE_DIR");
            if (string.IsNullOrWhiteSpace(outDir))
            {
                outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "artifacts", "rock_showcase"));
            }
            Directory.CreateDirectory(outDir);

            yield return LdoeTestSession.EnsureBooted("home", 0);
            for (int i = 0; i < 30; i++) yield return null;

            Camera mainCam = Camera.main;
            if (mainCam == null)
            {
                foreach (Camera c in Camera.allCameras)
                {
                    if (c == null || !c.isActiveAndEnabled || c.targetTexture != null) continue;
                    if (!c.orthographic && c.cullingMask != (1 << 5))
                    {
                        if (mainCam == null || c.depth < mainCam.depth) mainCam = c;
                    }
                }
            }
            Assert.IsNotNull(mainCam, "Battle camera not found");

            // Shot A: wide live home view (daytime grass + character + terrain)
            RenderTexture rtWide = new RenderTexture(1280, 720, 24, RenderTextureFormat.ARGB32);
            mainCam.targetTexture = rtWide;
            CaptureCameraToPng(mainCam, rtWide, Path.Combine(outDir, "verify_home_grass_wide.png"));

            // Shot A2: simulate dark night lighting to verify grass darkens 1:1 with terrain (zero night glow!)
            Color prevSky = RenderSettings.ambientSkyColor;
            Color prevEq = RenderSettings.ambientEquatorColor;
            Color prevGnd = RenderSettings.ambientGroundColor;
            Color prevSun = Shader.GetGlobalColor("_SunLightColor");
            RenderSettings.ambientSkyColor = new Color(0.11f, 0.14f, 0.24f, 1f);
            RenderSettings.ambientEquatorColor = new Color(0.08f, 0.10f, 0.18f, 1f);
            RenderSettings.ambientGroundColor = new Color(0.05f, 0.06f, 0.10f, 1f);
            Shader.SetGlobalColor("_SunLightColor", new Color(0.14f, 0.18f, 0.30f, 1f));
            yield return null;
            CaptureCameraToPng(mainCam, rtWide, Path.Combine(outDir, "verify_home_grass_night.png"));
            RenderSettings.ambientSkyColor = prevSky;
            RenderSettings.ambientEquatorColor = prevEq;
            RenderSettings.ambientGroundColor = prevGnd;
            Shader.SetGlobalColor("_SunLightColor", prevSun);

            mainCam.targetTexture = null;
            rtWide.Release();
            UnityEngine.Object.Destroy(rtWide);

            // Shot B: close-up of shipped rock0.mat (using real imported Unity NormalMap + AO + warm lighting)
            MeshRenderer target = null;
            Renderer[] all = UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            foreach (Renderer r in all)
            {
                if (!(r is MeshRenderer mr)) continue;
                Material m = mr.sharedMaterial;
                if (m == null) continue;
                if ((m.name ?? "").StartsWith("rock0", StringComparison.OrdinalIgnoreCase) && mr.bounds.size.magnitude > 0.6f)
                {
                    target = mr;
                    break;
                }
            }
            Assert.IsNotNull(target, "Could not find shipped rock0 in home");

            Bounds b = target.bounds;
            GameObject camGo = new GameObject("[RockVerifyCam]");
            Camera shotCam = camGo.AddComponent<Camera>();
            shotCam.CopyFrom(mainCam);
            shotCam.fieldOfView = 30f;
            float dist = Mathf.Max(b.size.magnitude * 2.1f, 3.2f);
            camGo.transform.position = b.center - mainCam.transform.forward * dist;
            camGo.transform.LookAt(b.center);

            RenderTexture rtRock = new RenderTexture(768, 768, 24, RenderTextureFormat.ARGB32);
            shotCam.targetTexture = rtRock;
            CaptureCameraToPng(shotCam, rtRock, Path.Combine(outDir, "verify_rock0_shipped.png"));
            shotCam.targetTexture = null;
            rtRock.Release();
            UnityEngine.Object.Destroy(rtRock);
            UnityEngine.Object.Destroy(camGo);

            // Shot C: GlobalMap live verification (check clouds, fog of war, terrain)
            yield return LdoeTestSession.EnterGlobalMap();
            for (int i = 0; i < 45; i++) yield return null;

            Camera gmCam = null;
            QualitySetterGlobalMap qsg = UnityEngine.Object.FindFirstObjectByType<QualitySetterGlobalMap>();
            if (qsg != null && qsg.ViewCamera != null) gmCam = qsg.ViewCamera;
            if (gmCam == null)
            {
                foreach (Camera c in Camera.allCameras)
                {
                    if (c == null || !c.isActiveAndEnabled || c.targetTexture != null) continue;
                    if (!c.orthographic && c.cullingMask != (1 << 5))
                    {
                        if (gmCam == null || c.depth < gmCam.depth) gmCam = c;
                    }
                }
            }
            Assert.IsNotNull(gmCam, "GlobalMap camera not found");

            MapFogOfWar fog = UnityEngine.Object.FindFirstObjectByType<MapFogOfWar>();
            Texture cloudTex = Shader.GetGlobalTexture("_CloudShadowTex");
            Texture maskTex = Shader.GetGlobalTexture("_GlobalMapMask");
            Debug.Log($"[GlobalMapVerify] cam={gmCam.name} FOG={Shader.IsKeywordEnabled("FOG")} FOGMASKDISABLED={Shader.IsKeywordEnabled("FOGMASKDISABLED")} " +
                      $"cloudTex={(cloudTex != null ? $"{cloudTex.name} {cloudTex.width}x{cloudTex.height}" : "NULL")} " +
                      $"maskTex={(maskTex != null ? $"{maskTex.name} {maskTex.width}x{maskTex.height}" : "NULL")} " +
                      $"qsg={(qsg != null ? $"CloudsActive={(qsg.Clouds != null && qsg.Clouds.activeInHierarchy)} FogColor={qsg.FogColor} FogDist={qsg.FogDistance}" : "NULL")} " +
                      $"fogComp={(fog != null ? $"enabled={fog.enabled} layers={fog.FogOfWarLayers.value}" : "NULL")}");

            // Also capture GlobalMap screen via ScreenCapture / camera render
            RenderTexture rtGm = new RenderTexture(1280, 720, 24, RenderTextureFormat.ARGB32);
            gmCam.targetTexture = rtGm;
            CaptureCameraToPng(gmCam, rtGm, Path.Combine(outDir, "verify_globalmap.png"));
            gmCam.targetTexture = null;
            rtGm.Release();
            UnityEngine.Object.Destroy(rtGm);
        }

        [UnityTest]
        public IEnumerator PreviewTreeRemasterInHome()
        {
            string previewDir = Environment.GetEnvironmentVariable("LDOE_TREE_PREVIEW_DIR");
            if (string.IsNullOrWhiteSpace(previewDir))
            {
                previewDir = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "artifacts", "tree_preview"));
            }
            Directory.CreateDirectory(previewDir);

            yield return LdoeTestSession.EnsureBooted("home", 0);
            for (int i = 0; i < 30; i++) yield return null;

            Camera mainCam = Camera.main;
            if (mainCam == null)
            {
                foreach (Camera c in Camera.allCameras)
                {
                    if (c == null || !c.isActiveAndEnabled || c.targetTexture != null) continue;
                    if (!c.orthographic && c.cullingMask != (1 << 5))
                    {
                        if (mainCam == null || c.depth < mainCam.depth) mainCam = c;
                    }
                }
            }
            Assert.IsNotNull(mainCam, "Battle camera not found");

            // Find all tree renderers & materials
            var tree0Mats = new System.Collections.Generic.List<Material>();
            var tree6Mats = new System.Collections.Generic.List<Material>();
            var seenMatIds = new System.Collections.Generic.HashSet<int>();
            var foundNames = new System.Collections.Generic.HashSet<string>();
            MeshRenderer bestPine = null;
            MeshRenderer bestDecid = null;

            Renderer[] all = UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            foreach (Renderer r in all)
            {
                if (!(r is MeshRenderer mr)) continue;
                Material[] mats = mr.sharedMaterials;
                if (mats == null) continue;
                for (int mi = 0; mi < mats.Length; mi++)
                {
                    Material m = mats[mi];
                    if (m == null) continue;
                    string mn = m.name ?? "";
                    if (mn.IndexOf("tree", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        foundNames.Add(mn);
                    }
                    if (mn.StartsWith("tree0", StringComparison.OrdinalIgnoreCase))
                    {
                        if (seenMatIds.Add(m.GetInstanceID())) tree0Mats.Add(m);
                        if (mr.bounds.size.y > 2.5f && (bestPine == null || mr.bounds.size.y > bestPine.bounds.size.y))
                        {
                            bestPine = mr;
                        }
                    }
                    else if (mn.StartsWith("tree6", StringComparison.OrdinalIgnoreCase))
                    {
                        if (seenMatIds.Add(m.GetInstanceID())) tree6Mats.Add(m);
                        if (mr.bounds.size.y > 2.0f && (bestDecid == null || mr.bounds.size.y > bestDecid.bounds.size.y))
                        {
                            bestDecid = mr;
                        }
                    }
                }
            }

            Debug.Log($"[TreePreview] Found tree materials in home: {string.Join(", ", foundNames)} | pine={(bestPine != null ? bestPine.name : "null")} | decid={(bestDecid != null ? bestDecid.name : "null")}");
            Assert.IsNotNull(bestPine, "No tree0 pine found in home");

            // Camera 1: close-up hero angle on pine tree (matching isometric battle tilt)
            Bounds pb = bestPine.bounds;
            GameObject pineCamGo = new GameObject("[TreePineCam]");
            Camera pineCam = pineCamGo.AddComponent<Camera>();
            pineCam.CopyFrom(mainCam);
            pineCam.fieldOfView = 32f;
            float pDist = Mathf.Max(pb.size.magnitude * 1.35f, 6.5f);
            pineCamGo.transform.position = pb.center - mainCam.transform.forward * pDist;
            pineCamGo.transform.LookAt(pb.center + Vector3.up * 0.25f);

            // Camera 2: gameplay-distance cluster view centered near bestPine
            GameObject wideCamGo = new GameObject("[TreeWideCam]");
            Camera wideCam = wideCamGo.AddComponent<Camera>();
            wideCam.CopyFrom(mainCam);
            wideCamGo.transform.position = pb.center - mainCam.transform.forward * 14.5f;
            wideCamGo.transform.LookAt(pb.center);

            // Camera 3 (optional): deciduous tree6 if present in home
            GameObject decidCamGo = null;
            Camera decidCam = null;
            if (bestDecid != null)
            {
                Bounds db = bestDecid.bounds;
                decidCamGo = new GameObject("[TreeDecidCam]");
                decidCam = decidCamGo.AddComponent<Camera>();
                decidCam.CopyFrom(mainCam);
                decidCam.fieldOfView = 32f;
                float dDist = Mathf.Max(db.size.magnitude * 1.35f, 6.0f);
                decidCamGo.transform.position = db.center - mainCam.transform.forward * dDist;
                decidCamGo.transform.LookAt(db.center + Vector3.up * 0.2f);
            }

            RenderTexture rtSq = new RenderTexture(768, 768, 24, RenderTextureFormat.ARGB32);
            RenderTexture rtWide = new RenderTexture(1280, 720, 24, RenderTextureFormat.ARGB32);

            // Capture BEFORE
            pineCam.targetTexture = rtSq;
            CaptureCameraToPng(pineCam, rtSq, Path.Combine(previewDir, "tree_pine_before.png"));
            wideCam.targetTexture = rtWide;
            CaptureCameraToPng(wideCam, rtWide, Path.Combine(previewDir, "tree_wide_before.png"));
            if (decidCam != null)
            {
                decidCam.targetTexture = rtSq;
                CaptureCameraToPng(decidCam, rtSq, Path.Combine(previewDir, "tree_decid_before.png"));
            }

            // Load preview textures and temporarily apply to runtime materials (restoring originals after!)
            Texture2D t0Rgb = LoadPreviewTex(Path.Combine(previewDir, "tree0_preview_rgb.png"), isLinear: false);
            Texture2D t0Al = LoadPreviewTex(Path.Combine(previewDir, "tree0_preview_alpha.png"), isLinear: true);
            Texture2D t6Rgb = LoadPreviewTex(Path.Combine(previewDir, "tree6_preview_rgb.png"), isLinear: false);
            Texture2D t6Al = LoadPreviewTex(Path.Combine(previewDir, "tree6_preview_alpha.png"), isLinear: true);

            var origBindings = new System.Collections.Generic.List<(Material m, Texture mainTex, Texture alphaTex)>();
            foreach (Material m in tree0Mats)
            {
                origBindings.Add((m, m.GetTexture("_MainTex"), m.GetTexture("_AlphaR")));
                if (t0Rgb != null) m.SetTexture("_MainTex", t0Rgb);
                if (t0Al != null) m.SetTexture("_AlphaR", t0Al);
            }
            foreach (Material m in tree6Mats)
            {
                origBindings.Add((m, m.GetTexture("_MainTex"), m.GetTexture("_AlphaR")));
                if (t6Rgb != null) m.SetTexture("_MainTex", t6Rgb);
                if (t6Al != null) m.SetTexture("_AlphaR", t6Al);
            }

            yield return null;
            yield return null;

            // Capture AFTER
            CaptureCameraToPng(pineCam, rtSq, Path.Combine(previewDir, "tree_pine_after.png"));
            CaptureCameraToPng(wideCam, rtWide, Path.Combine(previewDir, "tree_wide_after.png"));
            if (decidCam != null)
            {
                CaptureCameraToPng(decidCam, rtSq, Path.Combine(previewDir, "tree_decid_after.png"));
            }

            // Restore original materials cleanly
            foreach (var bnd in origBindings)
            {
                if (bnd.m != null)
                {
                    bnd.m.SetTexture("_MainTex", bnd.mainTex);
                    bnd.m.SetTexture("_AlphaR", bnd.alphaTex);
                }
            }

            pineCam.targetTexture = null;
            wideCam.targetTexture = null;
            if (decidCam != null) decidCam.targetTexture = null;
            rtSq.Release();
            rtWide.Release();
            UnityEngine.Object.Destroy(rtSq);
            UnityEngine.Object.Destroy(rtWide);
            UnityEngine.Object.Destroy(pineCamGo);
            UnityEngine.Object.Destroy(wideCamGo);
            if (decidCamGo != null) UnityEngine.Object.Destroy(decidCamGo);
            if (t0Rgb != null) UnityEngine.Object.Destroy(t0Rgb);
            if (t0Al != null) UnityEngine.Object.Destroy(t0Al);
            if (t6Rgb != null) UnityEngine.Object.Destroy(t6Rgb);
            if (t6Al != null) UnityEngine.Object.Destroy(t6Al);
        }

        private static Texture2D LoadPreviewTex(string path, bool isLinear)
        {
            if (!File.Exists(path)) return null;
            byte[] bytes = File.ReadAllBytes(path);
            Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, mipChain: true, linear: isLinear);
            tex.LoadImage(bytes, markNonReadable: false);
            tex.filterMode = FilterMode.Trilinear;
            tex.anisoLevel = 8;
            tex.Apply(updateMipmaps: true, makeNoLongerReadable: false);
            return tex;
        }

        private static void CaptureCameraToPng(Camera cam, RenderTexture rt, string path)
        {
            RenderTexture prev = RenderTexture.active;
            cam.Render();
            RenderTexture.active = rt;
            Texture2D tex = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
            tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            RenderTexture.active = prev;
            UnityEngine.Object.Destroy(tex);
        }
    }
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Assets.Core.Game.Battle.Location;
using Assets.Core.Manager;
using Ldoe.Tests.Harness;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Ldoe.Tests.Tools
{
    [TestFixture]
    public class ZombieRemasterShowcaseTest
    {
        private static readonly string[] TargetZombieTextures =
        {
            "zombie_common_0",
            "zombie_common_1",
            "zombie_common_2",
            "zombie_fat",
            "zombie_tank",
        };

        [UnityTest]
        public IEnumerator PreviewZombiesBeforeAfter()
        {
            yield return LdoeTestSession.EnsureBooted("Trees_01_2", 0);
            yield return LdoeTestSession.EnterLocation("Trees_01_2", 0, fresh: true);
            for (int i = 0; i < 20; i++) yield return null;

            ReportArtifacts.ForceMiddayForScreenshot(13.5f);
            yield return null;

            string repoRoot = Path.GetFullPath(Path.Combine(Application.dataPath, "..", ".."));
            string origDir = Path.Combine(repoRoot, "superseded", "original_char_textures");
            string shotsDir = Path.Combine(ReportArtifacts.RunDir, "shots");
            Directory.CreateDirectory(shotsDir);

            // Find one SkinnedMeshRenderer per target zombie texture
            var found = new Dictionary<string, SkinnedMeshRenderer>(StringComparer.OrdinalIgnoreCase);
            SkinnedMeshRenderer[] allSmrs = UnityEngine.Object.FindObjectsByType<SkinnedMeshRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (SkinnedMeshRenderer smr in allSmrs)
            {
                if (smr == null) continue;
                Material mat = smr.sharedMaterial;
                if (mat == null || !mat.HasProperty("_MainTex")) continue;
                Texture tex = mat.GetTexture("_MainTex");
                if (tex == null) continue;
                foreach (string target in TargetZombieTextures)
                {
                    if (string.Equals(tex.name, target, StringComparison.OrdinalIgnoreCase) && !found.ContainsKey(target))
                    {
                        found[target] = smr;
                    }
                }
            }

            Debug.Log($"[ZombieShowcase] Found {found.Count} zombie types: {string.Join(", ", found.Keys)}");
            Assert.Greater(found.Count, 0, "Expected at least 1 zombie SkinnedMeshRenderer in Trees_01_2");

            Camera mainCam = ReportArtifacts.FindActiveWorldCamera();
            Assert.IsNotNull(mainCam, "Main camera not found");

            Vector3 basePos = Vector3.zero;
            if (GameManager.Instance?.Player?.Character != null)
            {
                var p = GameManager.Instance.Player.Character.Position;
                basePos = new Vector3(p.x, 0f, p.y);
            }

            float prevScale = Time.timeScale;
            Time.timeScale = 0f;

            var camGo = new GameObject("ZombieShowcaseCam");
            Camera cam = camGo.AddComponent<Camera>();
            cam.CopyFrom(mainCam);
            cam.orthographic = false;
            cam.fieldOfView = 28f;
            cam.nearClipPlane = 0.2f;
            cam.farClipPlane = 80f;

            var rt = new RenderTexture(768, 768, 24, RenderTextureFormat.ARGB32);
            cam.targetTexture = rt;

            var tempTextures = new List<Texture2D>();
            var hiddenOtherSmrs = new List<SkinnedMeshRenderer>();
            foreach (SkinnedMeshRenderer other in allSmrs)
            {
                if (other != null && other.enabled)
                {
                    hiddenOtherSmrs.Add(other);
                    other.enabled = false;
                }
            }

            try
            {
                foreach (var kv in found)
                {
                    string texName = kv.Key;
                    SkinnedMeshRenderer smr = kv.Value;
                    Transform root = smr.rootBone != null ? smr.rootBone.root : smr.transform.root;

                    Vector3 savedPos = root.position;
                    Quaternion savedRot = root.rotation;
                    bool savedActive = root.gameObject.activeSelf;
                    bool savedOffscreen = smr.updateWhenOffscreen;

                    // Stage zombie cleanly right at player's sunlit clearing (zero tree occlusion, zero overlap!)
                    Vector3 stagePos = basePos + new Vector3(1.5f, 0f, 1.5f);
                    root.gameObject.SetActive(true);
                    root.position = stagePos;
                    root.rotation = Quaternion.Euler(0f, 45f, 0f);
                    smr.updateWhenOffscreen = true;
                    smr.enabled = true;

                    // Evaluate idle pose for 1 frame cleanly
                    Animator anim = root.GetComponentInChildren<Animator>();
                    if (anim != null) anim.Update(0.05f);
                    yield return null;

                    Bounds b = smr.bounds;
                    Vector3 center = b.center;
                    float height = Mathf.Clamp(b.size.y, 1.6f, 2.8f);
                    Vector3 fwd = root.forward;
                    fwd.y = 0f;
                    if (fwd.sqrMagnitude < 0.01f) fwd = Vector3.forward;
                    fwd.Normalize();
                    Vector3 right = Vector3.Cross(Vector3.up, fwd).normalized;
                    Vector3 camDir = (fwd * 0.88f + right * 0.30f + Vector3.up * 0.38f).normalized;
                    cam.transform.position = center + camDir * (height * 2.15f);
                    cam.transform.LookAt(center + Vector3.up * (height * 0.06f));

                    ReportArtifacts.ForceMiddayForScreenshot(13.5f);

                    // 1. Capture AFTER (current stylized HD texture)
                    CaptureToPng(cam, rt, Path.Combine(shotsDir, $"zombie_{texName}_after.png"));

                    // 2. Swap to original backup texture & capture BEFORE on exact same pose & lighting
                    string origPath = Path.Combine(origDir, texName + ".png");
                    if (File.Exists(origPath))
                    {
                        Material instMat = smr.material;
                        Texture remasteredTex = instMat.GetTexture("_MainTex");
                        Texture2D bakTex = LoadPng(origPath);
                        tempTextures.Add(bakTex);
                        instMat.SetTexture("_MainTex", bakTex);
                        CaptureToPng(cam, rt, Path.Combine(shotsDir, $"zombie_{texName}_before.png"));
                        instMat.SetTexture("_MainTex", remasteredTex);
                    }

                    smr.enabled = false;
                    root.position = savedPos;
                    root.rotation = savedRot;
                    root.gameObject.SetActive(savedActive);
                    smr.updateWhenOffscreen = savedOffscreen;
                }
            }
            finally
            {
                foreach (SkinnedMeshRenderer other in hiddenOtherSmrs)
                    if (other != null) other.enabled = true;
                Time.timeScale = prevScale;
                cam.targetTexture = null;
                rt.Release();
                UnityEngine.Object.Destroy(rt);
                UnityEngine.Object.Destroy(camGo);
                foreach (Texture2D t in tempTextures)
                    if (t != null) UnityEngine.Object.Destroy(t);
            }
        }

        private static Texture2D LoadPng(string path)
        {
            byte[] bytes = File.ReadAllBytes(path);
            var tex = new Texture2D(2, 2, TextureFormat.RGBA32, mipChain: true, linear: false);
            tex.LoadImage(bytes, markNonReadable: false);
            tex.filterMode = FilterMode.Trilinear;
            tex.anisoLevel = 8;
            tex.Apply(updateMipmaps: true, makeNoLongerReadable: false);
            return tex;
        }

        private static void CaptureToPng(Camera cam, RenderTexture rt, string path)
        {
            RenderTexture prev = RenderTexture.active;
            cam.Render();
            RenderTexture.active = rt;
            var tex = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
            tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            RenderTexture.active = prev;
            UnityEngine.Object.Destroy(tex);
        }
    }
}

#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Unity.Collections;
using UnityEngine;

namespace DigitalOpus.MB.Core
{
    public class MB_Utility
    {
        public struct MeshAnalysisResult
        {
            public Rect uvRect;
            public bool hasOutOfBoundsUVs;
            public bool hasOverlappingSubmeshVerts;
            public bool hasUVs;
            public float submeshArea;
        }

        public static bool DO_INTEGRITY_CHECKS;

        // PORTED_RVA: 0x8d1a2f0
        public static Texture2D createTextureCopy(Texture2D source)
        {
            Texture2D newTex = new Texture2D(source.width, source.height, TextureFormat.ARGB32, true);
            newTex.SetPixels(source.GetPixels());
            return newTex;
        }

        // PORTED_RVA: 0x8d1a3b4
        public static Material[] GetGOMaterials(GameObject go)
        {
            if (go == null)
            {
                return new Material[0];
            }
            Material[] sharedMaterials = null;
            Mesh mesh = null;
            MeshRenderer mr = go.GetComponent<MeshRenderer>();
            if (mr != null)
            {
                sharedMaterials = mr.sharedMaterials;
                MeshFilter mf = go.GetComponent<MeshFilter>();
                if (mf == null)
                {
                    throw new Exception("Object " + go + " has a MeshRenderer but no MeshFilter.");
                }
                mesh = mf.sharedMesh;
            }
            SkinnedMeshRenderer smr = go.GetComponent<SkinnedMeshRenderer>();
            if (smr != null)
            {
                sharedMaterials = smr.sharedMaterials;
                mesh = smr.sharedMesh;
            }
            if (sharedMaterials == null)
            {
                Debug.LogError("Object " + go.name + " does not have a MeshRenderer or a SkinnedMeshRenderer component");
                return new Material[0];
            }
            if (mesh == null)
            {
                Debug.LogError("Object " + go.name + " has a MeshRenderer or SkinnedMeshRenderer but no mesh.");
                return new Material[0];
            }
            if (mesh.subMeshCount < sharedMaterials.Length)
            {
                Debug.LogWarning("Object " + go + " has only " + mesh.subMeshCount + " submeshes and has " + sharedMaterials.Length + " materials. Extra materials do nothing.");
                Material[] trimmed = new Material[mesh.subMeshCount];
                Array.Copy(sharedMaterials, trimmed, trimmed.Length);
                sharedMaterials = trimmed;
            }
            return sharedMaterials;
        }

        // PORTED_RVA: 0x8d17908
        public static Mesh GetMesh(GameObject go)
        {
            if (go == null)
            {
                return null;
            }
            MeshFilter mf = go.GetComponent<MeshFilter>();
            if (mf != null)
            {
                return mf.sharedMesh;
            }
            SkinnedMeshRenderer smr = go.GetComponent<SkinnedMeshRenderer>();
            if (smr != null)
            {
                return smr.sharedMesh;
            }
            return null;
        }

        // PORTED_RVA: 0x8d1a910
        public static void SetMesh(GameObject go, Mesh m)
        {
            if (go == null)
            {
                return;
            }
            MeshFilter mf = go.GetComponent<MeshFilter>();
            if (mf != null)
            {
                mf.sharedMesh = m;
                return;
            }
            SkinnedMeshRenderer smr = go.GetComponent<SkinnedMeshRenderer>();
            if (smr != null)
            {
                smr.sharedMesh = m;
            }
        }

        // PORTED_RVA: 0x8d1aa60
        public static Renderer GetRenderer(GameObject go)
        {
            if (go == null)
            {
                return null;
            }
            MeshRenderer mr = go.GetComponent<MeshRenderer>();
            if (mr != null)
            {
                return mr;
            }
            SkinnedMeshRenderer smr = go.GetComponent<SkinnedMeshRenderer>();
            if (smr != null)
            {
                return smr;
            }
            return null;
        }

        // PORTED_RVA: 0x8d1ab70
        public static void DisableRendererInSource(GameObject go)
        {
            if (go == null)
            {
                return;
            }
            MeshRenderer mr = go.GetComponent<MeshRenderer>();
            if (mr != null)
            {
                mr.enabled = false;
                return;
            }
            SkinnedMeshRenderer smr = go.GetComponent<SkinnedMeshRenderer>();
            if (smr != null)
            {
                smr.enabled = false;
            }
        }

        // PORTED_RVA: 0x8d1ac94
        public static bool hasOutOfBoundsUVs(Mesh m, ref MeshAnalysisResult putResultHere, int submeshIndex = -1, int uvChannel = 0)
        {
            if (m == null)
            {
                putResultHere.hasOutOfBoundsUVs = false;
                return false;
            }
            Vector2[] uvs;
            if (uvChannel == 0)
            {
                uvs = m.uv;
            }
            else if (uvChannel == 1)
            {
                uvs = m.uv2;
            }
            else if (uvChannel == 2)
            {
                uvs = m.uv3;
            }
            else
            {
                uvs = m.uv4;
            }
            return hasOutOfBoundsUVs(uvs, m, ref putResultHere, submeshIndex);
        }

        // PORTED_RVA: 0x8d1ada0
        public static bool hasOutOfBoundsUVs(Vector2[] uvs, Mesh m, ref MeshAnalysisResult putResultHere, int submeshIndex = -1)
        {
            putResultHere.hasUVs = true;
            if (uvs.Length == 0)
            {
                putResultHere.hasUVs = false;
                putResultHere.hasOutOfBoundsUVs = false;
                putResultHere.uvRect = default;
                return false;
            }
            if (submeshIndex >= m.subMeshCount)
            {
                putResultHere.hasOutOfBoundsUVs = false;
                putResultHere.uvRect = default;
                return false;
            }
            float minX;
            float minY;
            float maxX;
            float maxY;
            if (submeshIndex >= 0)
            {
                int[] tris = m.GetTriangles(submeshIndex);
                if (tris.Length == 0)
                {
                    putResultHere.hasOutOfBoundsUVs = false;
                    putResultHere.uvRect = default;
                    return false;
                }
                minX = maxX = uvs[tris[0]].x;
                minY = maxY = uvs[tris[0]].y;
                for (int i = 0; i < tris.Length; i++)
                {
                    int idx = tris[i];
                    if (uvs[idx].x < minX) minX = uvs[idx].x;
                    if (uvs[idx].x > maxX) maxX = uvs[idx].x;
                    if (uvs[idx].y < minY) minY = uvs[idx].y;
                    if (uvs[idx].y > maxY) maxY = uvs[idx].y;
                }
            }
            else
            {
                minX = maxX = uvs[0].x;
                minY = maxY = uvs[0].y;
                for (int i = 0; i < uvs.Length; i++)
                {
                    if (uvs[i].x < minX) minX = uvs[i].x;
                    if (uvs[i].x > maxX) maxX = uvs[i].x;
                    if (uvs[i].y < minY) minY = uvs[i].y;
                    if (uvs[i].y > maxY) maxY = uvs[i].y;
                }
            }
            Rect uvRect = default;
            uvRect.x = minX;
            uvRect.y = minY;
            uvRect.width = maxX - minX;
            uvRect.height = maxY - minY;
            bool oob = maxX > 1f || minX < 0f || maxY > 1f || minY < 0f;
            putResultHere.uvRect = uvRect;
            putResultHere.hasOutOfBoundsUVs = oob;
            return oob;
        }

        // PORTED_RVA: 0x8d1af74
        public static bool hasOutOfBoundsUVs(NativeArray<Vector2> uvs, Mesh m, ref MeshAnalysisResult putResultHere, int submeshIndex = -1)
        {
            putResultHere.hasUVs = true;
            if (uvs.Length == 0)
            {
                putResultHere.hasUVs = false;
                putResultHere.hasOutOfBoundsUVs = false;
                putResultHere.uvRect = default;
                return false;
            }
            if (submeshIndex >= m.subMeshCount)
            {
                putResultHere.hasOutOfBoundsUVs = false;
                putResultHere.uvRect = default;
                return false;
            }
            float minX;
            float minY;
            float maxX;
            float maxY;
            if (submeshIndex >= 0)
            {
                int[] tris = m.GetTriangles(submeshIndex);
                if (tris.Length == 0)
                {
                    putResultHere.hasOutOfBoundsUVs = false;
                    putResultHere.uvRect = default;
                    return false;
                }
                minX = maxX = uvs[tris[0]].x;
                minY = maxY = uvs[tris[0]].y;
                for (int i = 0; i < tris.Length; i++)
                {
                    int idx = tris[i];
                    if (uvs[idx].x < minX) minX = uvs[idx].x;
                    if (uvs[idx].x > maxX) maxX = uvs[idx].x;
                    if (uvs[idx].y < minY) minY = uvs[idx].y;
                    if (uvs[idx].y > maxY) maxY = uvs[idx].y;
                }
            }
            else
            {
                minX = maxX = uvs[0].x;
                minY = maxY = uvs[0].y;
                for (int i = 0; i < uvs.Length; i++)
                {
                    if (uvs[i].x < minX) minX = uvs[i].x;
                    if (uvs[i].x > maxX) maxX = uvs[i].x;
                    if (uvs[i].y < minY) minY = uvs[i].y;
                    if (uvs[i].y > maxY) maxY = uvs[i].y;
                }
            }
            Rect uvRect = default;
            uvRect.x = minX;
            uvRect.y = minY;
            uvRect.width = maxX - minX;
            uvRect.height = maxY - minY;
            bool oob = maxX > 1f || minX < 0f || maxY > 1f || minY < 0f;
            putResultHere.uvRect = uvRect;
            putResultHere.hasOutOfBoundsUVs = oob;
            return oob;
        }

        // PORTED_RVA: 0x8d1b134
        public static void setSolidColor(Texture2D t, Color c)
        {
            Color[] cs = t.GetPixels();
            for (int i = 0; i < cs.Length; i++)
            {
                cs[i] = c;
            }
            t.SetPixels(cs);
            t.Apply();
        }

        // PORTED_RVA: 0x8d1b1d0
        public static Texture2D resampleTexture(Texture2D source, int newWidth, int newHeight)
        {
            TextureFormat f = source.format;
            if (f == TextureFormat.ARGB32 || f == TextureFormat.RGBA32 || f == TextureFormat.BGRA32 || f == TextureFormat.RGB24 || f == TextureFormat.Alpha8 || f == TextureFormat.DXT1)
            {
                Texture2D newTex = new Texture2D(newWidth, newHeight, TextureFormat.ARGB32, true);
                float w = newWidth;
                float h = newHeight;
                for (int i = 0; i < newWidth; i++)
                {
                    for (int j = 0; j < newHeight; j++)
                    {
                        float u = (float)i / w;
                        float v = (float)j / h;
                        newTex.SetPixel(i, j, source.GetPixelBilinear(u, v));
                    }
                }
                newTex.Apply();
                return newTex;
            }
            Debug.LogError("Can only resize textures in formats ARGB32, RGBA32, BGRA32, RGB24, Alpha8 or DXT. texture:" + source + " was in format: " + source.format);
            return null;
        }

        // PORTED_RVA: 0x8d1b3ec
        public static bool AreAllSharedMaterialsDistinct(Material[] sharedMaterials)
        {
            for (int i = 0; i < sharedMaterials.Length; i++)
            {
                for (int j = i + 1; j < sharedMaterials.Length; j++)
                {
                    if (sharedMaterials[i] == sharedMaterials[j])
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        // PORTED_RVA: 0x8d1b500
        public static void doSubmeshesShareVertsOrTris(Mesh m, ref MeshAnalysisResult mar)
        {
            int[][] tris = new int[m.subMeshCount][];
            for (int i = 0; i < m.subMeshCount; i++)
            {
                tris[i] = m.GetTriangles(i);
            }
            int[] vertSubmesh = new int[m.vertexCount];
            for (int i = 0; i < vertSubmesh.Length; i++)
            {
                vertSubmesh[i] = -1;
            }
            bool sharesVerts = false;
            for (int i = 0; i < m.subMeshCount; i++)
            {
                int[] sm = tris[i];
                for (int j = 0; j < sm.Length; j++)
                {
                    int v = sm[j];
                    if (vertSubmesh[v] != -1 && vertSubmesh[v] != i)
                    {
                        sharesVerts = true;
                        break;
                    }
                    vertSubmesh[v] = i;
                }
            }
            mar.hasOverlappingSubmeshVerts = sharesVerts;
        }

        // PORTED_RVA: 0x8d1b730
        public static bool GetBounds(GameObject go, out Bounds b)
        {
            if (go == null)
            {
                Debug.LogError("go paramater was null");
                b = new Bounds(Vector3.zero, Vector3.zero);
                return false;
            }
            Renderer r = GetRenderer(go);
            if (r == null)
            {
                Debug.LogError("GetBounds must be called on an object with a Renderer");
                b = new Bounds(Vector3.zero, Vector3.zero);
                return false;
            }
            if (r is MeshRenderer || r is SkinnedMeshRenderer)
            {
                b = r.bounds;
                return true;
            }
            Debug.LogError("GetBounds must be called on an object with a MeshRender or a SkinnedMeshRenderer.");
            b = new Bounds(Vector3.zero, Vector3.zero);
            return false;
        }

        // PORTED_RVA: 0x8d15be8
        public static void Destroy(UnityEngine.Object o)
        {
            if (Application.isPlaying)
            {
                UnityEngine.Object.Destroy(o);
            }
            else
            {
                UnityEngine.Object.DestroyImmediate(o, false);
            }
        }

        // PORTED_RVA: 0x8d1b974
        public static string ConvertAssetsRelativePathToFullSystemPath(string pth)
        {
            string full = Application.dataPath.Replace("Assets", "");
            return full + pth;
        }

        // PORTED_RVA: 0x8d1ba14
        public static bool IsSceneInstance(GameObject go)
        {
            return go.scene.name != null;
        }

        // PORTED_RVA: 0x8d1ba4c
        public MB_Utility()
        {
        }
    }
}

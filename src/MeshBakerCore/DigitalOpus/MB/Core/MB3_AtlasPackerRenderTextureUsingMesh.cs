#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

namespace DigitalOpus.MB.Core
{
    public class MB3_AtlasPackerRenderTextureUsingMesh
    {
        public class MeshRectInfo
        {
            public int vertIdx;
            public int triIdx;

            // PORTED_RVA: 0x8d344c0
            public MeshRectInfo()
            {
            }
        }

        public class MeshAtlas
        {
            // PORTED_RVA: 0x8d33228
            internal static void BuildAtlas(AtlasPackingResult packedAtlasRects, List<MB_TexSet> distinctMaterialTextures, int propIdx, int atlasSizeX, int atlasSizeY, Mesh m, List<Material> generatedMats, ShaderTextureProperty property, MB3_TextureCombinerPipeline.TexturePipelineData data, MB3_TextureCombiner combiner, MB2_EditorMethodsInterface textureEditorMethods, MB2_LogLevel LOG_LEVEL)
            {
                generatedMats.Clear();
                List<Vector3> verts = new List<Vector3>();
                List<Vector2> uvs = new List<Vector2>();
                List<int>[] submeshTris = new List<int>[distinctMaterialTextures.Count];
                for (int i = 0; i < submeshTris.Length; i++)
                {
                    submeshTris[i] = new List<int>();
                }
                MeshBakerMaterialTexture.readyToBuildAtlases = true;
                GC.Collect();
                MB3_TextureCombinerPackerRoot.CreateTemporaryTexturesForAtlas(data.distinctMaterialTextures, combiner, propIdx, data);
                for (int i = 0; i < distinctMaterialTextures.Count; i++)
                {
                    MB_TexSet ts = distinctMaterialTextures[i];
                    MeshBakerMaterialTexture matTex = ts.ts[propIdx];
                    if (LOG_LEVEL >= MB2_LogLevel.trace)
                    {
                        UnityEngine.Debug.Log(string.Format("Adding texture {0} to atlas {1} for texSet {2} srcMat {3}", matTex.GetTexName(), property.name, i, ts.matsAndGOs.mats[0].GetMaterialName()));
                    }
                    Rect r = packedAtlasRects.rects[i];
                    Texture2D tx = matTex.GetTexture2D();
                    int x = Mathf.RoundToInt(r.x * atlasSizeX);
                    int y = Mathf.RoundToInt(r.y * atlasSizeY);
                    int w = Mathf.RoundToInt(r.width * atlasSizeX);
                    int h = Mathf.RoundToInt(r.height * atlasSizeY);
                    Rect atlasRectRaw = new Rect(x, y, w, h);
                    if (w == 0 || h == 0)
                    {
                        UnityEngine.Debug.LogError("Image in atlas has no height or width " + atlasRectRaw);
                    }
                    DRect samplingRect = ts.ts[propIdx].GetEncapsulatingSamplingRect();
                    AtlasPadding pad = packedAtlasRects.padding[i];
                    AddNineSlicedRect(atlasRectRaw, pad.leftRight, pad.topBottom, samplingRect.GetRect(), verts, uvs, submeshTris[i], tx.width, tx.height, tx.name);
                    Material mt = new Material(Shader.Find("MeshBaker/Unlit/UnlitWithAlpha"));
                    bool isSavingNormal = property.isNormalMap && data._saveAtlasesAsAssets;
                    MBVersion.DetectPipeline();
                    ConfigureMaterial_DefaultPipeline(mt, tx, isSavingNormal, LOG_LEVEL);
                    generatedMats.Add(mt);
                }
                m.Clear();
                m.vertices = verts.ToArray();
                m.uv = uvs.ToArray();
                m.subMeshCount = submeshTris.Length;
                for (int i = 0; i < m.subMeshCount; i++)
                {
                    m.SetIndices(submeshTris[i].ToArray(), MeshTopology.Triangles, i);
                }
                MeshBakerMaterialTexture.readyToBuildAtlases = false;
            }

            // PORTED_RVA: 0x8d34894
            private static void ConfigureMaterial_DefaultPipeline(Material mt, Texture2D t, bool isSavingAsANormalMapAssetThatWillBeImported, MB2_LogLevel LOG_LEVEL)
            {
                mt.shader = Shader.Find("MeshBaker/Unlit/UnlitWithAlpha");
                mt.SetTexture("_MainTex", t);
                if (isSavingAsANormalMapAssetThatWillBeImported)
                {
                    if (LOG_LEVEL >= MB2_LogLevel.trace)
                    {
                        UnityEngine.Debug.Log("Unswizling normal map channels NM");
                    }
                    mt.SetFloat("_SwizzleNormalMapChannelsNM", 1f);
                    mt.EnableKeyword("_SWIZZLE_NORMAL_CHANNELS_NM");
                }
                else
                {
                    mt.SetFloat("_SwizzleNormalMapChannelsNM", 0f);
                    mt.DisableKeyword("_SWIZZLE_NORMAL_CHANNELS_NM");
                }
            }

            // PORTED_RVA: 0x8d34a18
            public static MeshRectInfo AddQuad(Rect wldRect, Rect uvRect, List<Vector3> verts, List<Vector2> uvs, List<int> tris)
            {
                MeshRectInfo info = new MeshRectInfo();
                int vIdx = verts.Count;
                info.vertIdx = vIdx;
                info.triIdx = tris.Count;

                verts.Add(new Vector3(wldRect.x, wldRect.y, 0f));
                verts.Add(new Vector3(wldRect.x + wldRect.width, wldRect.y, 0f));
                verts.Add(new Vector3(wldRect.x, wldRect.y + wldRect.height, 0f));
                verts.Add(new Vector3(wldRect.x + wldRect.width, wldRect.y + wldRect.height, 0f));

                uvs.Add(new Vector2(uvRect.x, uvRect.y));
                uvs.Add(new Vector2(uvRect.x + uvRect.width, uvRect.y));
                uvs.Add(new Vector2(uvRect.x, uvRect.y + uvRect.height));
                uvs.Add(new Vector2(uvRect.x + uvRect.width, uvRect.y + uvRect.height));

                tris.Add(vIdx);
                tris.Add(vIdx + 2);
                tris.Add(vIdx + 1);
                tris.Add(vIdx + 2);
                tris.Add(vIdx + 3);
                tris.Add(vIdx + 1);
                return info;
            }

            // PORTED_RVA: 0x8d344c8
            public static void AddNineSlicedRect(Rect atlasRectRaw, float paddingX, float paddingY, Rect srcUVRectt, List<Vector3> verts, List<Vector2> uvs, List<int> tris, float srcTexWidth, float srcTexHeight, string texName)
            {
                float halfTexelY = 0.5f / srcTexHeight;
                AddQuad(atlasRectRaw, srcUVRectt, verts, uvs, tris);
                if (paddingY > 0f)
                {
                    Rect topWld = new Rect(atlasRectRaw.x, atlasRectRaw.y + atlasRectRaw.height, atlasRectRaw.width, paddingY);
                    Rect topUV = new Rect(srcUVRectt.x, srcUVRectt.y + srcUVRectt.height - halfTexelY, srcUVRectt.width, 0f);
                    AddQuad(topWld, topUV, verts, uvs, tris);

                    Rect botWld = new Rect(atlasRectRaw.x, atlasRectRaw.y - paddingY, atlasRectRaw.width, paddingY);
                    Rect botUV = new Rect(srcUVRectt.x, srcUVRectt.y + halfTexelY, srcUVRectt.width, 0f);
                    AddQuad(botWld, botUV, verts, uvs, tris);
                }
                if (paddingX > 0f)
                {
                    float halfTexelX = 0.5f / srcTexWidth;
                    float leftUVx = srcUVRectt.x + halfTexelX;
                    float leftWldX = atlasRectRaw.x - paddingX;
                    Rect leftWld = new Rect(leftWldX, atlasRectRaw.y, paddingX, atlasRectRaw.height);
                    Rect leftUV = new Rect(leftUVx, srcUVRectt.y, 0f, srcUVRectt.height);
                    AddQuad(leftWld, leftUV, verts, uvs, tris);

                    float rightUVx = srcUVRectt.x + srcUVRectt.width - halfTexelX;
                    float rightWldX = atlasRectRaw.x + atlasRectRaw.width;
                    Rect rightWld = new Rect(rightWldX, atlasRectRaw.y, paddingX, atlasRectRaw.height);
                    Rect rightUV = new Rect(rightUVx, srcUVRectt.y, 0f, srcUVRectt.height);
                    AddQuad(rightWld, rightUV, verts, uvs, tris);

                    if (paddingY > 0f)
                    {
                        float botUVy = srcUVRectt.y + halfTexelY;
                        float botWldY = atlasRectRaw.y - paddingY;
                        AddQuad(new Rect(leftWldX, botWldY, paddingX, paddingY), new Rect(leftUVx, botUVy, 0f, 0f), verts, uvs, tris);

                        float topUVy = srcUVRectt.y + srcUVRectt.height - halfTexelY;
                        float topWldY = atlasRectRaw.y + atlasRectRaw.height;
                        AddQuad(new Rect(leftWldX, topWldY, paddingX, paddingY), new Rect(leftUVx, topUVy, 0f, 0f), verts, uvs, tris);
                        AddQuad(new Rect(rightWldX, topWldY, paddingX, paddingY), new Rect(rightUVx, topUVy, 0f, 0f), verts, uvs, tris);
                        AddQuad(new Rect(rightWldX, botWldY, paddingX, paddingY), new Rect(rightUVx, botUVy, 0f, 0f), verts, uvs, tris);
                    }
                }
            }

            // PORTED_RVA: 0x8d350a4
            public MeshAtlas()
            {
            }
        }

        public int camMaskLayer;
        public int width;
        public int height;
        public int padding;
        public MB2_LogLevel LOG_LEVEL = MB2_LogLevel.info;
        private bool _initialized;
        private bool _camSetup;

        // PORTED_RVA: 0x8d31ef0
        public void Initialize(int camMaskLayer, int width, int height, int padding, MB2_LogLevel LOG_LEVEL = MB2_LogLevel.info)
        {
            this.camMaskLayer = camMaskLayer;
            this.width = width;
            this.height = height;
            this.padding = padding;
            this.LOG_LEVEL = LOG_LEVEL;
            _initialized = true;
        }

        // PORTED_RVA: 0x8d31f08
        internal void SetupCameraGameObject(GameObject camGameObject)
        {
            LayerMask mask = 1 << camMaskLayer;
            Camera cam = camGameObject.AddComponent<Camera>();
            cam.enabled = false;
            cam.orthographic = true;
            cam.orthographicSize = height * 0.5f;
            cam.aspect = (float)width / (float)height;
            cam.rect = new Rect(0f, 0f, 1f, 1f);
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.cullingMask = mask;
            Transform t = cam.GetComponent<Transform>();
            t.localPosition = new Vector3(width * 0.5f, height * 0.5f, 0f);
            t.localRotation = Quaternion.Euler(0f, 0f, 0f);
            MBVersion.DoSpecialRenderPipeline_TexturePackerFastSetup(camGameObject);
            _camSetup = true;
        }

        // PORTED_RVA: 0x8d33e44
        internal Texture2D DoRenderAtlas(GameObject go, int width, int height, bool isNormalMap, ShaderTextureProperty propertyName)
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();
            RenderTextureReadWrite rw = isNormalMap ? RenderTextureReadWrite.Linear : RenderTextureReadWrite.sRGB;
            RenderTexture dest = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32, rw);
            dest.filterMode = FilterMode.Point;
            Camera cam = go.GetComponent<Camera>();
            cam.targetTexture = dest;
            if (LOG_LEVEL >= MB2_LogLevel.debug)
            {
                UnityEngine.Debug.Log(string.Format("Begin Camera.Render destTex w={0} h={1} camPos={2} camSize={3} camAspect={4}", width, height, go.transform.localPosition, cam.orthographicSize, cam.aspect.ToString("f5")));
            }
            cam.Render();
            Stopwatch sw2 = new Stopwatch();
            sw2.Start();
            Texture2D tex = new Texture2D(dest.width, dest.height, TextureFormat.ARGB32, true, false);
            bool yFlipped = MB_TextureCombinerRenderTexture.YisFlipped(LOG_LEVEL);
            MB_TextureCombinerRenderTexture.ConvertRenderTextureToTexture2D(dest, yFlipped, isNormalMap, LOG_LEVEL, tex);
            if (LOG_LEVEL >= MB2_LogLevel.trace)
            {
                UnityEngine.Debug.Log("Finished rendering atlas " + propertyName.name + "  db_time_DoRenderAtlas:" + (sw.ElapsedMilliseconds * 0.001f) + "  db_ConvertRenderTextureToTexture2D:" + (sw2.ElapsedMilliseconds * 0.001f));
            }
            MB_Utility.Destroy(dest);
            return tex;
        }

        // PORTED_RVA: 0x8d33218
        public MB3_AtlasPackerRenderTextureUsingMesh()
        {
        }
    }
}

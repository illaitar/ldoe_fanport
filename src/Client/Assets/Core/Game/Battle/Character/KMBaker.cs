// PORTED_CLASS: Assets.Core.Game.Battle.Character.KMBaker
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Kefir.Unity.AtlasPacker.Runtime;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

namespace Assets.Core.Game.Battle.Character
{
    public static class KMBaker
    {
        public static bool UseDebug;
        public static TextureFormat SelectedTextureFormat = TextureFormat.RGB24;
        private static readonly List<BoneWeight> BoneWeights = new List<BoneWeight>(10000);
        private static readonly List<Vector2> UVs = new List<Vector2>(10000);
        private static Material _blitMaskMaterial;
        private static readonly int EmitTex = Shader.PropertyToID("_EmitTex");
        private static readonly int ColorMaskTex = Shader.PropertyToID("_CharacterMask");
        private static readonly int SwapMaskTex = Shader.PropertyToID("_MaskTextureB");
        private static readonly int EmitValue = Shader.PropertyToID("_EmitValue");
        private static readonly List<Texture2D> TextureLists = new List<Texture2D>();
        private static readonly List<Texture2D> EmissionList = new List<Texture2D>();
        private static readonly List<Texture2D> SwapTextureMaskList = new List<Texture2D>();
        private static readonly List<Texture2D> MaskList = new List<Texture2D>();
        private static Rect[] _rects = new Rect[16];
        private const float DefaultTileSize = 12.5f;

        // PORTED_RVA: 0x4bc31b0
        // PORTED_RVA: 0x4bc32a4
        public static event EventHandler<(Texture2D, Texture2D, Texture2D, Texture2D)> OnApplyTextureAtlasesEvent;

        // PORTED_RVA: 0x4bc3398
        private static Mesh GetSourceMesh(CharacterGenerationBodypartResourcesAsset asset, bool useAdditive)
        {
            Mesh mesh = useAdditive && asset.MeshAdditive != null ? asset.MeshAdditive : asset.MeshSingle;
            if (mesh == null)
            {
                string meshType = useAdditive ? "additive or single" : "single";
                throw new ArgumentException($"Missing {meshType} mesh for body part '{asset.name}'.", "asset");
            }

            return mesh;
        }

        // PORTED_RVA: 0x4bc357c
        public static (Mesh, GameObject, List<TextureCombineData>) CombineSkinnedMeshes(List<(CharacterGenerationBodypartResourcesAsset, BodyPartMeshModifyData, TextureCombineData, bool)> objects)
        {
            (MeshFilter meshFilter, SkinnedMeshRenderer skinnedMeshRenderer, GameObject go) = CreateSkinnedMeshObjects();
            return CombineSkinnedMeshes(objects, go, meshFilter, skinnedMeshRenderer);
        }

        // PORTED_RVA: 0x4bb7f5c
        public static (Mesh, GameObject, List<TextureCombineData>) CombineSkinnedMeshes(List<(CharacterGenerationBodypartResourcesAsset, BodyPartMeshModifyData, TextureCombineData, bool)> objects, GameObject go, MeshFilter meshFilter, SkinnedMeshRenderer skinnedMeshRenderer)
        {
            if (UseDebug)
            {
                KMBakerDebugUtility.Reset();
            }

            List<TextureCombineData> textures = new List<TextureCombineData>();
            (Mesh combinedMesh, Renderer _, GameObject resultGo) = PrepareSkinnedMesh(objects, textures, go, meshFilter, skinnedMeshRenderer);
            combinedMesh.boneWeights = UpdateBoneWeights(objects, combinedMesh.vertexCount);
            Mesh firstMesh = GetSourceMesh(objects[0].Item1, objects[0].Item4);
            combinedMesh.bindposes = firstMesh.bindposes;
            combinedMesh.RecalculateBounds();
            if (skinnedMeshRenderer != null)
            {
                skinnedMeshRenderer.sharedMesh = null;
                skinnedMeshRenderer.sharedMesh = combinedMesh;
            }

            return (combinedMesh, resultGo, textures);
        }

        // PORTED_RVA: 0x4bb819c
        public static (Texture2D, Texture2D, Texture2D, Texture2D) CombineTextures(List<(CharacterGenerationBodypartResourcesAsset, BodyPartMeshModifyData, TextureCombineData, bool)> objects, List<TextureCombineData> textures, Mesh combinedMesh, int textureSize)
        {
            (Texture2D main, Texture2D emission, Texture2D mask, Texture2D detail) = GenerateTextureAtlas(objects, textures, combinedMesh, textureSize);
            return (main, emission, mask, detail);
        }

        // PORTED_RVA: 0x4bc3cc4
        private static (Texture2D, Texture2D, Texture2D, Texture2D) GenerateTextureAtlas(List<(CharacterGenerationBodypartResourcesAsset, BodyPartMeshModifyData, TextureCombineData, bool)> objects, List<TextureCombineData> textures, Mesh combinedMesh, int textureSize)
        {
            (Rect[] rects, Texture2D main, Texture2D emission, Texture2D mask, Texture2D detail) = PrepareTextureAtlas(textures, textureSize);
            AdjustUVForCombinedMesh(objects, combinedMesh, rects, new Vector2Int(main.width, main.height));
            return (main, emission, mask, detail);
        }

        // PORTED_RVA: 0x4bc4834
        private static (MeshFilter, MeshRenderer, GameObject) CreateMeshObjects()
        {
            GameObject go = new GameObject("CombinedMesh");
            MeshFilter meshFilter = go.AddComponent<MeshFilter>();
            MeshRenderer meshRenderer = go.AddComponent<MeshRenderer>();
            return (meshFilter, meshRenderer, go);
        }

        // PORTED_RVA: 0x4bc3608
        private static (MeshFilter, SkinnedMeshRenderer, GameObject) CreateSkinnedMeshObjects()
        {
            GameObject go = new GameObject("CombinedMesh");
            MeshFilter meshFilter = go.AddComponent<MeshFilter>();
            SkinnedMeshRenderer skinnedMeshRenderer = go.AddComponent<SkinnedMeshRenderer>();
            return (meshFilter, skinnedMeshRenderer, go);
        }

        // PORTED_RVA: 0x4bc4924
        private static (Mesh, Renderer, GameObject) PrepareMesh(List<(CharacterGenerationBodypartResourcesAsset, BodyPartMeshModifyData, TextureCombineData, bool)> objects, List<TextureCombineData> textures, GameObject go, MeshFilter meshFilter, Renderer renderer)
        {
            if (UseDebug)
            {
                KMBakerDebugUtility.StartRecord();
            }

            (Mesh combinedMesh, GameObject resultGo) = PrepareMesh(objects, textures, go, meshFilter);
            if (UseDebug)
            {
                KMBakerDebugUtility.StopRecord("Mesh Generate Time");
            }

            return (combinedMesh, renderer, resultGo);
        }

        // PORTED_RVA: 0x4bc3794
        private static (Mesh, Renderer, GameObject) PrepareSkinnedMesh(List<(CharacterGenerationBodypartResourcesAsset, BodyPartMeshModifyData, TextureCombineData, bool)> objects, List<TextureCombineData> textures, GameObject go, MeshFilter meshFilter, Renderer renderer)
        {
            if (UseDebug)
            {
                KMBakerDebugUtility.StartRecord();
            }

            (Mesh combinedMesh, GameObject resultGo) = PrepareMesh(objects, textures, go, meshFilter);
            if (UseDebug)
            {
                KMBakerDebugUtility.StopRecord("Mesh Generate Time");
            }

            return (combinedMesh, renderer, resultGo);
        }

        // PORTED_RVA: 0x4bc4a8c
        private static (Mesh, GameObject) PrepareMesh(List<(CharacterGenerationBodypartResourcesAsset, BodyPartMeshModifyData, TextureCombineData, bool)> objects, List<TextureCombineData> textures, GameObject go, MeshFilter meshFilter)
        {
            int totalVertices = 0;
            int totalIndices = 0;
            bool hasNormals = false;
            bool hasTangents = false;
            bool hasColors = false;
            List<Vector4>[] combinedUvs = new List<Vector4>[8];
            bool[] hasUvChannels = new bool[8];

            foreach ((CharacterGenerationBodypartResourcesAsset asset, BodyPartMeshModifyData _, TextureCombineData _, bool useAdditive) in objects)
            {
                Mesh sourceMesh = GetSourceMesh(asset, useAdditive);
                totalVertices += sourceMesh.vertexCount;
                for (int s = 0; s < sourceMesh.subMeshCount; s++)
                {
                    totalIndices += (int)sourceMesh.GetIndexCount(s);
                }

                hasNormals |= sourceMesh.HasVertexAttribute(VertexAttribute.Normal);
                hasTangents |= sourceMesh.HasVertexAttribute(VertexAttribute.Tangent);
                hasColors |= sourceMesh.HasVertexAttribute(VertexAttribute.Color);
                for (int ch = 0; ch < combinedUvs.Length; ch++)
                {
                    hasUvChannels[ch] |= sourceMesh.HasVertexAttribute((VertexAttribute)(ch + 4));
                }
            }

            List<Vector3> combinedVertices = new List<Vector3>(totalVertices);
            List<Vector3> combinedNormals = hasNormals ? new List<Vector3>(totalVertices) : null;
            List<Vector4> combinedTangents = hasTangents ? new List<Vector4>(totalVertices) : null;
            List<Color> combinedColors = hasColors ? new List<Color>(totalVertices) : null;
            for (int ch = 0; ch < combinedUvs.Length; ch++)
            {
                if (hasUvChannels[ch])
                {
                    combinedUvs[ch] = new List<Vector4>(totalVertices);
                }
            }

            List<Vector3> tempVertices = new List<Vector3>();
            List<Vector3> tempNormals = new List<Vector3>();
            List<Vector4> tempTangents = new List<Vector4>();
            List<Color> tempColors = new List<Color>();
            List<Vector4> tempUvs = new List<Vector4>();
            List<int> tempTriangles = new List<int>();
            List<int> combinedTriangles = new List<int>(totalIndices);

            for (int i = 0; i < objects.Count; i++)
            {
                (CharacterGenerationBodypartResourcesAsset asset, BodyPartMeshModifyData modifyData, TextureCombineData texData, bool useAdditive) = objects[i];
                Mesh sourceMesh = GetSourceMesh(asset, useAdditive);

                float combinedScale = modifyData.Scale * asset.Scale;
                Vector3 combinedPivot = modifyData.Pivot + asset.ScalePivot;
                Vector3 translation = -combinedPivot * (combinedScale - 1f);
                Matrix4x4 trs = Matrix4x4.TRS(translation, Quaternion.identity, Vector3.one * combinedScale);
                Matrix4x4 normalMatrix = trs.inverse.transpose;

                int vertexOffset = combinedVertices.Count;
                sourceMesh.GetVertices(tempVertices);
                if (hasNormals)
                {
                    sourceMesh.GetNormals(tempNormals);
                }

                if (hasTangents)
                {
                    sourceMesh.GetTangents(tempTangents);
                }

                if (hasColors)
                {
                    sourceMesh.GetColors(tempColors);
                }

                for (int v = 0; v < tempVertices.Count; v++)
                {
                    combinedVertices.Add(trs.MultiplyPoint3x4(tempVertices[v]));

                    if (hasNormals)
                    {
                        Vector3 normal = v < tempNormals.Count ? normalMatrix.MultiplyVector(tempNormals[v]).normalized : Vector3.zero;
                        combinedNormals.Add(normal);
                    }

                    if (hasTangents)
                    {
                        Vector4 tangent = v < tempTangents.Count ? tempTangents[v] : Vector4.zero;
                        Vector3 tangentDir = trs.MultiplyVector(new Vector3(tangent.x, tangent.y, tangent.z)).normalized;
                        combinedTangents.Add(new Vector4(tangentDir.x, tangentDir.y, tangentDir.z, tangent.w));
                    }

                    if (hasColors)
                    {
                        combinedColors.Add(v < tempColors.Count ? tempColors[v] : Color.white);
                    }
                }

                for (int ch = 0; ch < combinedUvs.Length; ch++)
                {
                    if (!hasUvChannels[ch])
                    {
                        continue;
                    }

                    tempUvs.Clear();
                    sourceMesh.GetUVs(ch, tempUvs);
                    int meshVertCount = sourceMesh.vertexCount;
                    for (int v = 0; v < meshVertCount; v++)
                    {
                        combinedUvs[ch].Add(v < tempUvs.Count ? tempUvs[v] : Vector4.zero);
                    }
                }

                for (int s = 0; s < sourceMesh.subMeshCount; s++)
                {
                    sourceMesh.GetTriangles(tempTriangles, s);
                    foreach (int triIndex in tempTriangles)
                    {
                        combinedTriangles.Add(triIndex + vertexOffset);
                    }
                }

                textures.Add(texData);
            }

            Mesh combinedMesh = new Mesh();
            combinedMesh.name = "KMBaker_CombinedMesh";
            combinedMesh.indexFormat = combinedVertices.Count > 65535 ? IndexFormat.UInt32 : IndexFormat.UInt16;
            combinedMesh.SetVertices(combinedVertices);
            if (hasNormals)
            {
                combinedMesh.SetNormals(combinedNormals);
            }

            if (hasTangents)
            {
                combinedMesh.SetTangents(combinedTangents);
            }

            if (hasColors)
            {
                combinedMesh.SetColors(combinedColors);
            }

            for (int ch = 0; ch < combinedUvs.Length; ch++)
            {
                if (hasUvChannels[ch])
                {
                    combinedMesh.SetUVs(ch, combinedUvs[ch]);
                }
            }

            combinedMesh.SetTriangles(combinedTriangles, 0);
            if (meshFilter != null)
            {
                meshFilter.mesh = combinedMesh;
            }

            return (combinedMesh, go);
        }

        // PORTED_RVA: 0x4bc38a8
        private static BoneWeight[] UpdateBoneWeights(List<(CharacterGenerationBodypartResourcesAsset, BodyPartMeshModifyData, TextureCombineData, bool)> objects, int vertexCount)
        {
            BoneWeight[] combinedWeights = new BoneWeight[vertexCount];
            int offset = 0;
            for (int i = 0; i < objects.Count; i++)
            {
                Mesh sourceMesh = GetSourceMesh(objects[i].Item1, objects[i].Item4);
                BoneWeights.Clear();
                sourceMesh.GetBoneWeights(BoneWeights);
                if (BoneWeights.Count != sourceMesh.vertexCount || offset + BoneWeights.Count > combinedWeights.Length)
                {
                    throw new ArgumentException(
                        string.Format(
                            "Invalid bone weights for mesh '{0}': vertices={1}, weights={2}, offset={3}, combinedVertices={4}.",
                            sourceMesh.name,
                            sourceMesh.vertexCount,
                            BoneWeights.Count,
                            offset,
                            vertexCount),
                        "objects");
                }

                BoneWeights.CopyTo(combinedWeights, offset);
                BoneWeights.Clear();
                offset += sourceMesh.vertexCount;
            }

            return combinedWeights;
        }

        // PORTED_RVA: 0x4bc3de8
        private static (Rect[], Texture2D, Texture2D, Texture2D, Texture2D) PrepareTextureAtlas(List<TextureCombineData> textures, int textureSize)
        {
            if (UseDebug)
            {
                KMBakerDebugUtility.StartRecord();
            }

            for (int i = 0; i < textures.Count; i++)
            {
                TextureCombineData data = textures[i];
                TextureLists.Add(data.Main);
                MaskList.Add(data.Mask);
                EmissionList.Add(data.EmissionTexture);
                if (data.Detail != null)
                {
                    SwapTextureMaskList.Add(data.Detail);
                }
            }

            Vector2Int layoutSize = AtlasPacker.CalculateLayout(TextureLists, ref _rects);
            int maxDim = Math.Max(layoutSize.x, layoutSize.y);
            float scale = maxDim > textureSize ? (float)textureSize / maxDim : 1f;
            Span<Rect> uvsSpan = _rects.AsSpan(0, TextureLists.Count);
            GraphicsFormat compatibleFormat = SystemInfo.GetCompatibleFormat(
                GraphicsFormatUtility.GetGraphicsFormat(SelectedTextureFormat, true),
                FormatUsage.Render);
            Vector2Int targetSize = new Vector2Int((int)(layoutSize.x * scale), (int)(layoutSize.y * scale));

            Texture2D mainAtlas = AtlasPacker.BakeTextures(TextureLists, uvsSpan, targetSize, compatibleFormat, AtlasPacker.Compress.None);
            Texture2D emissionAtlas = AtlasPacker.BakeTextures(EmissionList, uvsSpan, targetSize, compatibleFormat, AtlasPacker.Compress.None);
            Texture2D maskAtlas = AtlasPacker.BakeTextures(MaskList, uvsSpan, targetSize, compatibleFormat, AtlasPacker.Compress.None);
            Texture2D detailAtlas = SwapTextureMaskList.Count > 0 ? KMBakerUtility.CopyTexture(SwapTextureMaskList[0]) : null;

            MaskList.Clear();
            EmissionList.Clear();
            TextureLists.Clear();
            SwapTextureMaskList.Clear();

            if (UseDebug)
            {
                KMBakerDebugUtility.StopRecord("Texture Atlas Generate Time");
            }

            return (_rects, mainAtlas, emissionAtlas, maskAtlas, detailAtlas);
        }

        // PORTED_RVA: 0x4bc4570
        private static void AdjustUVForCombinedMesh(List<(CharacterGenerationBodypartResourcesAsset, BodyPartMeshModifyData, TextureCombineData, bool)> objects, Mesh combinedMesh, Rect[] uvs, Vector2Int atlasSize)
        {
            if (UseDebug)
            {
                KMBakerDebugUtility.StartRecord();
            }

            Vector2[] combinedUVs = new Vector2[combinedMesh.vertexCount];
            if (objects.Count < 2)
            {
                SingleUVCalculation(combinedUVs, 0, objects[0].Item1, uvs[0], objects[0].Item4);
            }
            else
            {
                int offset = 0;
                for (int i = 0; i < objects.Count; i++)
                {
                    (CharacterGenerationBodypartResourcesAsset asset, BodyPartMeshModifyData _, TextureCombineData _, bool useAdditive) = objects[i];
                    if (asset.UseManualCalculation)
                    {
                        offset += ManualUVCalculation(combinedUVs, offset, asset, uvs[i], atlasSize, useAdditive);
                    }
                    else
                    {
                        offset += AutoUVCalculation(combinedUVs, offset, asset, uvs[i], useAdditive);
                    }
                }
            }

            combinedMesh.uv = combinedUVs;
            if (UseDebug)
            {
                KMBakerDebugUtility.StopRecord("UV Fit Time");
            }
        }

        // PORTED_RVA: 0x4bc6644
        private static int SingleUVCalculation(Vector2[] combinedUVs, int offset, CharacterGenerationBodypartResourcesAsset data, Rect uvsData, bool useAdditive = false)
        {
            Mesh sourceMesh = GetSourceMesh(data, useAdditive);
            sourceMesh.GetUVs(0, UVs);
            int count = UVs.Count;
            Vector2 pos = uvsData.position + data.SinglePositionOffset;
            Vector2 scale = data.SingleScaleOffset;
            for (int i = 0; i < count; i++)
            {
                Vector2 uv = UVs[i];
                combinedUVs[offset + i] = new Vector2(pos.x + uv.x * scale.x, pos.y + uv.y * scale.y);
            }

            UVs.Clear();
            return sourceMesh.vertexCount;
        }

        // PORTED_RVA: 0x4bc60a0
        private static int ManualUVCalculation(Vector2[] combinedUVs, int offset, CharacterGenerationBodypartResourcesAsset data, Rect uvsData, Vector2Int atlasSize, bool useAdditive = false)
        {
            Mesh sourceMesh = GetSourceMesh(data, useAdditive);
            sourceMesh.GetUVs(0, UVs);

            float aspect = (float)atlasSize.x / atlasSize.y;
            float aspectSignX = data.DependsForAspectsX ? (atlasSize.x > atlasSize.y ? -1f : 1f) : 1f;
            float aspectOffsetY = data.DependsForAspectsY ? (atlasSize.y > atlasSize.x ? -1f : 0f) : 0f;

            float sizeX = 0f;
            if (data.UVSize.x > 0f)
            {
                float squareFactor = atlasSize.x == atlasSize.y && data.Texture.width > data.UVSize.x ? 2f : 1f;
                float aspectDiv = atlasSize.x >= atlasSize.y ? aspect : 1f;
                sizeX = data.Texture.width / (data.UVSize.x * squareFactor) / aspectDiv;
            }

            float sizeY = 0f;
            if (data.UVSize.y > 0f)
            {
                float squareFactor = atlasSize.x == atlasSize.y && data.Texture.height > data.UVSize.y ? 2f : 1f;
                float aspectSub = atlasSize.y > atlasSize.x ? aspect : 0f;
                sizeY = data.Texture.height / (data.UVSize.y * squareFactor) - aspectSub;
            }

            Vector2 posOffset = useAdditive && data.UseAddaptiveOffsets ? data.UVManualAddaptivePositionOffset : data.UVManualPositionOffset;
            Vector2 manualScale = data.UVManualScale;
            int count = UVs.Count;
            float baseX = uvsData.x + sizeX * aspectSignX * posOffset.x;
            float baseY = uvsData.y + sizeY * (aspectOffsetY + posOffset.y);
            float scaleX = sizeX * manualScale.x;
            float scaleY = sizeY * manualScale.y;

            for (int i = 0; i < count; i++)
            {
                Vector2 uv = UVs[i];
                combinedUVs[offset + i] = new Vector2(baseX + scaleX * uv.x, baseY + scaleY * uv.y);
            }

            UVs.Clear();
            return sourceMesh.vertexCount;
        }

        // PORTED_RVA: 0x4bc6444
        private static int AutoUVCalculation(Vector2[] combinedUVs, int offset, CharacterGenerationBodypartResourcesAsset data, Rect uvsData, bool useAdditive = false)
        {
            Mesh sourceMesh = GetSourceMesh(data, useAdditive);
            sourceMesh.GetUVs(0, UVs);
            Vector2 scale = Vector2.Scale(uvsData.size, data.UVAutoScaleOffset + Vector2.one);
            Vector2 basePos = uvsData.position + Vector2.Scale(data.UVAutoPoistionOffset, scale);
            int count = UVs.Count;
            for (int i = 0; i < count; i++)
            {
                Vector2 uv = UVs[i];
                combinedUVs[offset + i] = new Vector2(basePos.x + scale.x * uv.x, basePos.y + scale.y * uv.y);
            }

            UVs.Clear();
            return sourceMesh.vertexCount;
        }

        // PORTED_RVA: 0x4bb825c
        public static Vector2 GetFirstDetailTextureScale(List<(CharacterGenerationBodypartResourcesAsset, BodyPartMeshModifyData, TextureCombineData, bool)> objects)
        {
            foreach ((CharacterGenerationBodypartResourcesAsset asset, BodyPartMeshModifyData _, TextureCombineData _, bool _) in objects)
            {
                if (asset == null || asset.TextureDetail == null)
                {
                    continue;
                }

                if (asset.TextureDetailScale != Vector2.zero)
                {
                    return asset.TextureDetailScale;
                }
            }

            return Vector2.zero;
        }

        // PORTED_RVA: 0x4bc6828
        private static void ApplyDataToTarget(Texture2D textureAtlas, Texture2D emissionTextureAtlas, Texture2D maskTextureAtlas, Texture2D detailTextureAtlas, Renderer renderer)
        {
            if (UseDebug)
            {
                KMBakerDebugUtility.StartRecord();
            }

            textureAtlas.hideFlags = HideFlags.HideAndDontSave | HideFlags.NotEditable;
            ApplyTexturesToTargetMaterial(renderer.sharedMaterial, textureAtlas, emissionTextureAtlas, maskTextureAtlas, detailTextureAtlas, true, default);

            if (UseDebug)
            {
                KMBakerDebugUtility.StopRecord("Apply to Mesh data Time");
            }
        }

        // PORTED_RVA: 0x4bb8b50
        public static void ApplyTexturesToTargetMaterial(Material material, Texture2D textureAtlas, Texture2D emissionTextureAtlas, Texture2D maskTextureAtlas, Texture2D detailTextureAtlas, bool fireEventOnCreate = true, Vector2 swapMaskTextureScale = default)
        {
            material.mainTexture = textureAtlas;
            material.EnableKeyword("CHARACTERCOLORMASK");

            if (material.HasTexture(EmitTex))
            {
                material.SetTexture(EmitTex, emissionTextureAtlas);
            }

            if (material.HasTexture(ColorMaskTex))
            {
                material.SetTexture(ColorMaskTex, maskTextureAtlas);
            }

            if (material.HasTexture(SwapMaskTex))
            {
                int maxDim = textureAtlas.width > textureAtlas.height ? textureAtlas.width : textureAtlas.height;
                Vector2 tileScale = new Vector2((float)textureAtlas.width / maxDim, (float)textureAtlas.height / maxDim) * DefaultTileSize;
                if (tileScale.y > tileScale.x)
                {
                    tileScale *= 2f;
                    material.SetTextureOffset(SwapMaskTex, new Vector2(0.5f, 0f));
                }
                else if (tileScale.y < tileScale.x)
                {
                    tileScale *= 2f;
                    material.SetTextureOffset(SwapMaskTex, new Vector2(0f, 0.5f));
                }
                else
                {
                    material.SetTextureOffset(SwapMaskTex, Vector2.zero);
                }

                Vector2 finalScale = new Vector2(
                    swapMaskTextureScale.x == 0f ? tileScale.x : swapMaskTextureScale.x * 2f,
                    swapMaskTextureScale.y == 0f ? tileScale.y : swapMaskTextureScale.y * 2f);
                material.SetTextureScale(SwapMaskTex, finalScale);
                material.SetTexture(SwapMaskTex, detailTextureAtlas);
            }

            if (material.HasFloat(EmitValue))
            {
                material.SetFloat(EmitValue, emissionTextureAtlas != null ? 1f : 0f);
            }

            if (fireEventOnCreate)
            {
                OnApplyTextureAtlasesEvent?.Invoke(null, (textureAtlas, emissionTextureAtlas, maskTextureAtlas, detailTextureAtlas));
            }
        }

        // PORTED_RVA: 0x4bc694c
        private static void ResetStatics()
        {
            UseDebug = false;
            SelectedTextureFormat = TextureFormat.RGB24;
            OnApplyTextureAtlasesEvent = null;
            TextureLists.Clear();
            EmissionList.Clear();
            SwapTextureMaskList.Clear();
            MaskList.Clear();
        }
    }
}

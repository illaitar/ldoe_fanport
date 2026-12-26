// PORTED_CLASS: Assets.Core.Game.Battle.Character.CharacterGenerationController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Any.Addressable;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Game.Battle.Character
{
    public class CharacterGenerationController : MonoBehaviour
    {
        private sealed class GeneratedBodyAllocation
        {
            public readonly CharacterGenerationData View;
            public readonly List<UnityEngine.Object> Assets = new List<UnityEngine.Object>();
            public readonly List<GameObject> Objects = new List<GameObject>();
            public readonly List<Action> AssetUnloadActions = new List<Action>();

            // PORTED_RVA: 0x4bb5928
            public GeneratedBodyAllocation(CharacterGenerationData view)
            {
                View = view;
            }
        }

        private readonly Dictionary<CharacterGenerationBodypart, CharacterGenerationBodypartResourcesAsset[]> _bodyPartAssetsCache = new Dictionary<CharacterGenerationBodypart, CharacterGenerationBodypartResourcesAsset[]>();
        private BundleLoader _loader;
        private GameManager _manager;
        private CharacterGenerationContainerSO _generationContainer;
        private readonly Dictionary<SkinnedMeshRenderer, GeneratedBodyAllocation> _generatedBodies = new Dictionary<SkinnedMeshRenderer, GeneratedBodyAllocation>();
        private static readonly int MaskColorR = Shader.PropertyToID("_MaskColorR");
        private static readonly int MaskColorG = Shader.PropertyToID("_MaskColorG");
        private static readonly int CharacterMask = Shader.PropertyToID("_CharacterMask");
        private static readonly int MaskTextureB = Shader.PropertyToID("_MaskTextureB");
        private static readonly int EmitTex = Shader.PropertyToID("_EmitTex");
        private static readonly int EmitValue = Shader.PropertyToID("_EmitValue");
        private bool _init;
        private static readonly List<Vector2> TempUVs = new List<Vector2>(1000);

        // PORTED_RVA: 0x4bb37dc
        public CharacterGenerationContainerSO GenerationContainer => _generationContainer;

        // PORTED_RVA: 0x4bb37e4
        public void Init(GameManager manager, bool isSync)
        {
            if (_init)
            {
                return;
            }

            _manager = manager;
            _loader = _manager.LoadManager.GetLoader(LoaderType.CharacterParts);
            _generationContainer = _loader.Get<CharacterGenerationContainerSO>("SurvivorGeneratorContainer");
            _bodyPartAssetsCache.Clear();
            _init = true;
        }

        // PORTED_RVA: 0x4bb38e0
        private static void UnloadImportedAsset(UnityEngine.Object asset)
        {
            if (asset == null)
            {
                return;
            }

            Resources.UnloadAsset(asset);
        }

        // PORTED_RVA: 0x4bb3958
        private static void UnloadBodyPartImportedAssets(CharacterGenerationBodypartResourcesAsset asset)
        {
            if (asset == null)
            {
                return;
            }

            UnloadImportedAsset(asset.MeshSingle);
            UnloadImportedAsset(asset.MeshAdditive);
            UnloadImportedAsset(asset.Texture);
            UnloadImportedAsset(asset.TextureMask);
            UnloadImportedAsset(asset.TextureDetail);
            UnloadImportedAsset(asset.TextureEmission);
            UnloadImportedAsset(asset);
        }

        // PORTED_RVA: 0x4bb3a2c
        private (CharacterGenerationBodypartResourcesAsset, Action) LoadAsset(int gender, CharacterGenerationBodypart bodyPart, bool useSharedCache = true)
        {
            BundleLoader loader = _manager.LoadManager.GetLoader(LoaderType.CharacterParts);
            string key = bodyPart.Assets[gender].RuntimeKey.ToString();
            if (!useSharedCache)
            {
                CharacterGenerationBodypartResourcesAsset directAsset = loader.Get<CharacterGenerationBodypartResourcesAsset>(key);
                return (directAsset, () => loader.ReleaseAsset(key, false));
            }

            if (!_bodyPartAssetsCache.ContainsKey(bodyPart) || _bodyPartAssetsCache[bodyPart].Length != bodyPart.Assets.Count)
            {
                _bodyPartAssetsCache[bodyPart] = new CharacterGenerationBodypartResourcesAsset[bodyPart.Assets.Count];
            }

            if (_bodyPartAssetsCache[bodyPart][gender] != null)
            {
                return (_bodyPartAssetsCache[bodyPart][gender], () => { });
            }

            _bodyPartAssetsCache[bodyPart][gender] = loader.Get<CharacterGenerationBodypartResourcesAsset>(key);
            return (_bodyPartAssetsCache[bodyPart][gender], () =>
            {
                loader.ReleaseAsset(key, false);
                _bodyPartAssetsCache[bodyPart][gender] = null;
            });
        }

        // PORTED_RVA: 0x4bb3f3c
        private SkinnedMeshRenderer CloneFromTemplate(SkinnedMeshRenderer template, string name)
        {
            GameObject go = new GameObject(name);
            go.layer = template.gameObject.layer;
            Transform transform = go.transform;
            Transform templateTransform = template.transform;
            transform.SetParent(templateTransform.parent, false);
            transform.localPosition = templateTransform.localPosition;
            transform.localRotation = templateTransform.localRotation;
            transform.localScale = templateTransform.localScale;
            go.SetActive(true);

            SkinnedMeshRenderer smr = go.AddComponent<SkinnedMeshRenderer>();
            smr.rootBone = template.rootBone;
            smr.bones = template.bones;
            smr.localBounds = template.localBounds;
            smr.updateWhenOffscreen = template.updateWhenOffscreen;
            smr.quality = template.quality;
            smr.sortingLayerID = template.sortingLayerID;
            smr.sortingOrder = template.sortingOrder;
            smr.renderingLayerMask = template.renderingLayerMask;
            if (template.sharedMaterial != null)
            {
                smr.sharedMaterial = UnityEngine.Object.Instantiate(template.sharedMaterial);
            }

            smr.sharedMesh = null;
            return smr;
        }

        // PORTED_RVA: 0x4bb4268
        private static void TrackAsset(GeneratedBodyAllocation allocation, UnityEngine.Object asset)
        {
            if (asset == null)
            {
                return;
            }

            allocation.Assets.Add(asset);
        }

        // PORTED_RVA: 0x4bb436c
        private static void TrackObject(GeneratedBodyAllocation allocation, GameObject go)
        {
            if (go == null)
            {
                return;
            }

            allocation.Objects.Add(go);
        }

        // PORTED_RVA: 0x4bb4470
        private static void TrackAssetUnloadAction(GeneratedBodyAllocation allocation, Action unloadAction)
        {
            if (unloadAction == null)
            {
                return;
            }

            allocation.AssetUnloadActions.Add(unloadAction);
        }

        // PORTED_RVA: 0x4bb4530
        private static void ClearTrackedObjectReferences(GameObject go)
        {
            if (go == null)
            {
                return;
            }

            Renderer[] renderers = go.GetComponentsInChildren<Renderer>(true);
            for (int i = 0; i < renderers.Length; i++)
            {
                Renderer renderer = renderers[i];
                renderer.sharedMaterials = Array.Empty<Material>();
                if (renderer is SkinnedMeshRenderer smr)
                {
                    smr.sharedMesh = null;
                    smr.rootBone = null;
                    smr.bones = Array.Empty<Transform>();
                }
            }

            MeshFilter[] meshFilters = go.GetComponentsInChildren<MeshFilter>(true);
            for (int i = 0; i < meshFilters.Length; i++)
            {
                meshFilters[i].sharedMesh = null;
            }
        }

        // PORTED_RVA: 0x4bb47d4
        private static void ClearTrackedAssetReferences(UnityEngine.Object asset)
        {
            if (asset is Material material)
            {
                material.mainTexture = null;
                if (material.HasProperty("_CharacterMask"))
                {
                    material.SetTexture("_CharacterMask", null);
                }

                if (material.HasProperty("_MaskTextureB"))
                {
                    material.SetTexture("_MaskTextureB", null);
                }

                if (material.HasProperty("_EmitTex"))
                {
                    material.SetTexture("_EmitTex", null);
                }
            }
        }

        // PORTED_RVA: 0x4bb4910
        private static bool IsGeneratedBodypartObject(GameObject go)
        {
            if (go == null)
            {
                return false;
            }

            return go.name.StartsWith("Part_", StringComparison.Ordinal)
                || go.name.StartsWith("Haircut_", StringComparison.Ordinal)
                || go.name.StartsWith("Beard_", StringComparison.Ordinal);
        }

        // PORTED_RVA: 0x4bb4a34
        public void ReleaseBody(CharacterGenerationData view, bool clearBaked = true)
        {
            if (clearBaked)
            {
                KMBakerCacheUtility.RemoveResult(view);
            }

            if (view.Clothes == null || view.MashesModificationsData == null)
            {
                return;
            }

            List<SkinnedMeshRenderer> toRelease = new List<SkinnedMeshRenderer>();
            foreach (KeyValuePair<SkinnedMeshRenderer, GeneratedBodyAllocation> pair in _generatedBodies)
            {
                if (pair.Value.View.Equals(view))
                {
                    toRelease.Add(pair.Key);
                }
            }

            foreach (SkinnedMeshRenderer renderer in toRelease)
            {
                ReleaseGeneratedBody(renderer);
            }
        }

        // PORTED_RVA: 0x4bb575c
        public void ReleaseBody(CharacterGenerationData view, SkinnedMeshRenderer rendererTemplate, bool clearBaked = true)
        {
            if (clearBaked)
            {
                KMBakerCacheUtility.RemoveResult(view);
            }

            ReleaseGeneratedBody(rendererTemplate);
        }

        // PORTED_RVA: 0x4bb52d8
        private void ReleaseGeneratedBody(SkinnedMeshRenderer rendererTemplate)
        {
            if (rendererTemplate == null)
            {
                return;
            }

            if (!_generatedBodies.Remove(rendererTemplate, out GeneratedBodyAllocation allocation))
            {
                return;
            }

            foreach (UnityEngine.Object asset in allocation.Assets)
            {
                if (asset != null)
                {
                    ClearTrackedAssetReferences(asset);
                    UnityEngine.Object.Destroy(asset);
                }
            }

            foreach (GameObject go in allocation.Objects)
            {
                if (go != null)
                {
                    ClearTrackedObjectReferences(go);
                    UnityEngine.Object.Destroy(go);
                }
            }

            foreach (Action unloadAction in allocation.AssetUnloadActions)
            {
                unloadAction?.Invoke();
            }
        }

        // PORTED_RVA: 0x4bb57f4
        public void GenerateBody(SkinnedMeshRenderer rendererTemplate, CharacterGenerationData view, bool cacheView = true)
        {
            if (rendererTemplate == null)
            {
                return;
            }

            ReleaseGeneratedBody(rendererTemplate);
            GeneratedBodyAllocation allocation = new GeneratedBodyAllocation(view);
            _generatedBodies.Add(rendererTemplate, allocation);
            ApplyBodypartsUncombined(rendererTemplate, view, cacheView, allocation);
        }

        // PORTED_RVA: 0x4bb611c
        public void GenerateBody(List<SkinnedMeshRenderer> renderers, CharacterGenerationData view, bool combineBodyMesh = true, bool combineBodyTexture = true, bool cacheView = true)
        {
            if (!combineBodyMesh)
            {
                GenerateBody(renderers[0], view, cacheView);
                return;
            }

            CombineMesh(renderers, view, combineBodyTexture, cacheView);
        }

        // PORTED_RVA: 0x4bb5a80
        private void ApplyBodypartsUncombined(SkinnedMeshRenderer template, CharacterGenerationData view, bool useSharedCache, GeneratedBodyAllocation allocation)
        {
            FaceOverrideData overrideData = default;
            for (int i = 0; i < view.Clothes.Count; i++)
            {
                int partIndex = view.Clothes[i];
                if (partIndex < 0)
                {
                    continue;
                }

                CharacterGenerationBodypart bodyPart = _generationContainer.BodypartsGroups[i].Bodyparts[partIndex];
                bool useAdditive = i == 0 && view.Haircut >= 0;
                if (bodyPart.UseAdditive)
                {
                    BundleLoader loader = _manager.LoadManager.GetLoader(LoaderType.CharacterParts);
                    string key = bodyPart.AdditiveAssets[view.Gender].RuntimeKey.ToString();
                    CharacterGenerationBodypartResourcesAsset additiveAsset = loader.Get<CharacterGenerationBodypartResourcesAsset>(key);
                    TrackAssetUnloadAction(allocation, () => loader.ReleaseAsset(key, false));
                    SkinnedMeshRenderer additiveSmr = GetOrCreateSMR(template, string.Format("Part_{0}_{1}_Additive", i, partIndex), allocation);
                    ApplySinglePart(additiveSmr, additiveAsset, view, useAdditive, allocation);
                }

                (CharacterGenerationBodypartResourcesAsset asset, Action unloadAction) = LoadAsset(view.Gender, bodyPart, useSharedCache);
                TrackAssetUnloadAction(allocation, unloadAction);
                SkinnedMeshRenderer smr = GetOrCreateSMR(template, string.Format("Part_{0}_{1}", i, partIndex), allocation);
                ApplySinglePart(smr, asset, view, useAdditive, allocation);
                CheckHaircutAndBeard(i, partIndex, ref overrideData);
            }

            if (!overrideData.DisableHaircut && view.Haircut >= 0)
            {
                CharacterGenerationBodypart hairPart = _generationContainer.BodypartsGroups[6].Bodyparts[view.Haircut];
                (CharacterGenerationBodypartResourcesAsset hairAsset, Action hairUnload) = LoadAsset(view.Gender, hairPart, useSharedCache);
                TrackAssetUnloadAction(allocation, hairUnload);
                SkinnedMeshRenderer hairSmr = GetOrCreateSMR(template, string.Format("Haircut_{0}", view.Haircut), allocation);
                ApplySinglePart(hairSmr, hairAsset, view, false, allocation);
            }

            if (!overrideData.DisableBeard && view.Gender == 0 && view.Beard >= 0)
            {
                CharacterGenerationBodypart beardPart = _generationContainer.BodypartsGroups[7].Bodyparts[view.Beard];
                (CharacterGenerationBodypartResourcesAsset beardAsset, Action beardUnload) = LoadAsset(view.Gender, beardPart, useSharedCache);
                TrackAssetUnloadAction(allocation, beardUnload);
                SkinnedMeshRenderer beardSmr = GetOrCreateSMR(template, string.Format("Beard_{0}", view.Beard), allocation);
                ApplySinglePart(beardSmr, beardAsset, view, false, allocation);
            }
        }

        // PORTED_RVA: 0x4bb68a8
        private SkinnedMeshRenderer GetOrCreateSMR(SkinnedMeshRenderer template, string name, GeneratedBodyAllocation allocation)
        {
            if (template == null)
            {
                return null;
            }

            SkinnedMeshRenderer smr = CloneFromTemplate(template, name);
            TrackObject(allocation, smr.gameObject);
            Material[] sharedMaterials = smr.sharedMaterials;
            for (int i = 0; i < sharedMaterials.Length; i++)
            {
                TrackAsset(allocation, sharedMaterials[i]);
            }

            return smr;
        }

        // PORTED_RVA: 0x4bb69ec
        private void ApplySinglePart(SkinnedMeshRenderer smr, CharacterGenerationBodypartResourcesAsset asset, CharacterGenerationData view, bool useAdditive, GeneratedBodyAllocation allocation)
        {
            if (smr == null || asset == null)
            {
                return;
            }

            Mesh mesh = BuildMeshWithFixedUV(asset, view, useAdditive);
            smr.sharedMesh = mesh;
            TrackAsset(allocation, mesh);

            Material material = smr.sharedMaterial;
            if (material == null)
            {
                return;
            }

            if (!material.name.Contains("(Clone)"))
            {
                material = UnityEngine.Object.Instantiate(material);
                smr.sharedMaterial = material;
                TrackAsset(allocation, material);
            }

            Color skinColor = view.SkinColor < 0 ? Color.white : _generationContainer.SkinColors[view.SkinColor];
            Color hairColor = view.HaircutColor < 0 ? Color.white : _generationContainer.HaircutColors[view.HaircutColor];

            if (material.HasProperty(MaskColorR))
            {
                material.SetColor(MaskColorR, skinColor);
            }

            if (material.HasProperty(MaskColorG))
            {
                material.SetColor(MaskColorG, hairColor);
            }

            if (asset.Texture != null)
            {
                material.mainTexture = asset.Texture;
            }

            if (material.HasProperty(CharacterMask))
            {
                material.SetTexture(CharacterMask, asset.TextureMask);
            }

            if (material.HasProperty(MaskTextureB))
            {
                ApplyMaskTextureBSettings(material, asset);
            }

            if (material.HasProperty(EmitTex))
            {
                material.SetTexture(EmitTex, asset.TextureEmission);
            }

            if (material.HasProperty(EmitValue))
            {
                material.SetFloat(EmitValue, asset.TextureEmission != null ? 1f : 0f);
            }
        }

        // PORTED_RVA: 0x4bb7394
        private static void ApplyMaskTextureBSettings(Material material, CharacterGenerationBodypartResourcesAsset asset)
        {
            material.SetTexture(MaskTextureB, asset.TextureDetail);
            if (asset.TextureDetail != null && asset.TextureDetailScale != Vector2.zero)
            {
                material.SetTextureScale(MaskTextureB, asset.TextureDetailScale);
            }
            else
            {
                material.SetTextureScale(MaskTextureB, Vector2.one);
            }

            material.SetTextureOffset(MaskTextureB, Vector2.zero);
        }

        // PORTED_RVA: 0x4bb70e0
        private Mesh BuildMeshWithFixedUV(CharacterGenerationBodypartResourcesAsset asset, CharacterGenerationData currentView, bool additive)
        {
            Mesh sourceMesh = additive && asset.MeshAdditive != null ? asset.MeshAdditive : asset.MeshSingle;
            if (sourceMesh == null)
            {
                return null;
            }

            Mesh mesh = UnityEngine.Object.Instantiate(sourceMesh);
            mesh.name = sourceMesh.name + "_GeneratedClone";
            if (asset.Texture == null)
            {
                return mesh;
            }

            Vector2Int atlasSize = new Vector2Int(asset.Texture.width, asset.Texture.height);
            Rect uvsData = new Rect(0f, 0f, 1f, 1f);
            Vector2[] combinedUVs = new Vector2[mesh.vertexCount];
            bool useAdditive = additive && asset.MeshAdditive != null && sourceMesh == asset.MeshAdditive;
            if (asset.UseManualCalculation)
            {
                ManualUVForSingleMesh(combinedUVs, 0, asset, uvsData, atlasSize, useAdditive, mesh);
            }
            else
            {
                AutoUVForSingleMesh(combinedUVs, 0, asset, uvsData, mesh, useAdditive);
            }

            mesh.uv = combinedUVs;
            return mesh;
        }

        // PORTED_RVA: 0x4bb79b4
        private int AutoUVForSingleMesh(Vector2[] combinedUVs, int offset, CharacterGenerationBodypartResourcesAsset data, Rect uvsData, Mesh mesh, bool useAdditive)
        {
            mesh.GetUVs(0, TempUVs);
            Vector2 scale = Vector2.Scale(uvsData.size, data.UVAutoScaleOffset + Vector2.one);
            Vector2 basePos = uvsData.position + Vector2.Scale(data.UVAutoPoistionOffset, scale);
            int count = TempUVs.Count;
            for (int i = 0; i < count; i++)
            {
                Vector2 uv = TempUVs[i];
                combinedUVs[offset + i] = new Vector2(basePos.x + scale.x * uv.x, basePos.y + scale.y * uv.y);
            }

            TempUVs.Clear();
            return count;
        }

        // PORTED_RVA: 0x4bb7628
        private int ManualUVForSingleMesh(Vector2[] combinedUVs, int offset, CharacterGenerationBodypartResourcesAsset data, Rect uvsData, Vector2Int atlasSize, bool useAdditive, Mesh mesh)
        {
            mesh.GetUVs(0, TempUVs);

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
            int count = TempUVs.Count;
            float baseX = uvsData.x + sizeX * aspectSignX * posOffset.x;
            float baseY = uvsData.y + sizeY * (aspectOffsetY + posOffset.y);
            float scaleX = sizeX * manualScale.x;
            float scaleY = sizeY * manualScale.y;

            for (int i = 0; i < count; i++)
            {
                Vector2 uv = TempUVs[i];
                combinedUVs[offset + i] = new Vector2(baseX + scaleX * uv.x, baseY + scaleY * uv.y);
            }

            TempUVs.Clear();
            return count;
        }

        // PORTED_RVA: 0x4bb6204
        private void CombineMesh(List<SkinnedMeshRenderer> renderers, CharacterGenerationData view, bool applyTextureAtlas, bool cacheView)
        {
            view.NeedToGenerateTexture = applyTextureAtlas;
            if (KMBakerCacheUtility.HasData(view) && cacheView)
            {
                (Mesh, GameObject, Texture2D, Texture2D, Texture2D, Texture2D, Vector2) cached = KMBakerCacheUtility.GetCachedResult(view);
                KMBakerCacheUtility.StoreResult(view, cached);
                ApplyGeneratedData(renderers, view, cached);
                return;
            }

            List<(CharacterGenerationBodypartResourcesAsset, BodyPartMeshModifyData, TextureCombineData, bool)> objectsToCombine = new List<(CharacterGenerationBodypartResourcesAsset, BodyPartMeshModifyData, TextureCombineData, bool)>();
            FaceOverrideData overrideData = default;
            Action unloadAction = () => { };

            for (int i = 0; i < view.Clothes.Count; i++)
            {
                int partIndex = view.Clothes[i];
                if (partIndex < 0)
                {
                    continue;
                }

                bool useAdditive = i == 0 && view.Haircut >= 0;
                AddBodyPartToCombineProcess(i, partIndex, view.Gender, objectsToCombine, view.MashesModificationsData[i], view, ref unloadAction, useAdditive);
                CheckHaircutAndBeard(i, partIndex, ref overrideData);
            }

            if (!overrideData.DisableHaircut && view.Haircut >= 0)
            {
                AddBodyPartToCombineProcess(6, view.Haircut, view.Gender, objectsToCombine, BodyPartMeshModifyData.StandardMeshData, view, ref unloadAction, false);
            }

            if (view.Gender == 0 && !overrideData.DisableBeard && view.Beard >= 0)
            {
                AddBodyPartToCombineProcess(7, view.Beard, 0, objectsToCombine, BodyPartMeshModifyData.StandardMeshData, view, ref unloadAction, false);
            }

            (Mesh combinedMesh, GameObject resultGo, List<TextureCombineData> textures) = KMBaker.CombineSkinnedMeshes(objectsToCombine, renderers[0].gameObject, null, null);
            Texture2D mainAtlas = null;
            Texture2D emissionAtlas = null;
            Texture2D maskAtlas = null;
            Texture2D detailAtlas = null;
            if (view.NeedToGenerateTexture)
            {
                (mainAtlas, emissionAtlas, maskAtlas, detailAtlas) = KMBaker.CombineTextures(objectsToCombine, textures, combinedMesh, view.RenderTextureSize);
            }

            Vector2 detailScale = KMBaker.GetFirstDetailTextureScale(objectsToCombine);
            (Mesh, GameObject, Texture2D, Texture2D, Texture2D, Texture2D, Vector2) generatedData = (combinedMesh, resultGo, mainAtlas, emissionAtlas, maskAtlas, detailAtlas, detailScale);
            if (cacheView)
            {
                KMBakerCacheUtility.StoreResult(view, generatedData);
            }

            ApplyGeneratedData(renderers, view, generatedData);
            unloadAction?.Invoke();
        }

        // PORTED_RVA: 0x4bb8714
        private void ApplyGeneratedData(List<SkinnedMeshRenderer> renderers, CharacterGenerationData view, (Mesh, GameObject, Texture2D, Texture2D, Texture2D, Texture2D, Vector2) data)
        {
            foreach (SkinnedMeshRenderer smr in renderers)
            {
                ApplyGeneratedData(smr, view, data);
            }
        }

        // PORTED_RVA: 0x4bb8958
        public void ApplyGeneratedData(SkinnedMeshRenderer smr, CharacterGenerationData view, (Mesh, GameObject, Texture2D, Texture2D, Texture2D, Texture2D, Vector2) data)
        {
            smr.sharedMesh = null;
            smr.sharedMesh = data.Item1;
            if (!view.NeedToGenerateTexture)
            {
                return;
            }

            Material material = smr.material;
            Color skinColor = view.SkinColor < 0 ? Color.white : _generationContainer.SkinColors[view.SkinColor];
            Color hairColor = view.HaircutColor < 0 ? Color.white : _generationContainer.HaircutColors[view.HaircutColor];
            material.SetColor(MaskColorR, skinColor);
            material.SetColor(MaskColorG, hairColor);
            KMBaker.ApplyTexturesToTargetMaterial(material, data.Item3, data.Item4, data.Item5, data.Item6, true, data.Item7);
        }

        // PORTED_RVA: 0x4bb7c4c
        private void AddBodyPartToCombineProcess(int groupIndex, int partIndex, int gender, List<(CharacterGenerationBodypartResourcesAsset, BodyPartMeshModifyData, TextureCombineData, bool)> objectsToCombine, BodyPartMeshModifyData meshModifyData, CharacterGenerationData view, ref Action unloadAction, bool useAdditive = false)
        {
            CharacterGenerationBodypart bodyPart = _generationContainer.BodypartsGroups[groupIndex].Bodyparts[partIndex];
            if (bodyPart.UseAdditive)
            {
                BundleLoader loader = _manager.LoadManager.GetLoader(LoaderType.CharacterParts);
                string key = bodyPart.AdditiveAssets[gender].RuntimeKey.ToString();
                CharacterGenerationBodypartResourcesAsset additiveAsset = loader.Get<CharacterGenerationBodypartResourcesAsset>(key);
                (CharacterGenerationBodypartResourcesAsset, Action) additiveData = (additiveAsset, () =>
                {
                    loader.ReleaseAsset(bodyPart.AdditiveAssets[gender].RuntimeKey.ToString(), false);
                });
                AddBodyPartAssetToCombineProcess(additiveData, objectsToCombine, view, meshModifyData, ref unloadAction, useAdditive);
            }

            (CharacterGenerationBodypartResourcesAsset, Action) assetData = LoadAsset(gender, bodyPart, true);
            AddBodyPartAssetToCombineProcess(assetData, objectsToCombine, view, meshModifyData, ref unloadAction, useAdditive);
        }

        // PORTED_RVA: 0x4bb8fd8
        private void AddBodyPartAssetToCombineProcess((CharacterGenerationBodypartResourcesAsset, Action) assetData, List<(CharacterGenerationBodypartResourcesAsset, BodyPartMeshModifyData, TextureCombineData, bool)> objectsToCombine, CharacterGenerationData view, BodyPartMeshModifyData meshModifyData, ref Action unloadAction, bool useAdditive = false)
        {
            Color hairColor = view.HaircutColor < 0 ? Color.white : _generationContainer.HaircutColors[view.HaircutColor];
            Color skinColor = view.SkinColor < 0 ? Color.white : _generationContainer.SkinColors[view.SkinColor];
            TextureCombineData texData = new TextureCombineData
            {
                Main = assetData.Item1.Texture == null ? KMBakerUtility.GetEmptyTexture2DWithColor(hairColor) : assetData.Item1.Texture,
                Mask = assetData.Item1.TextureMask,
                Detail = assetData.Item1.TextureDetail,
                EmissionTexture = assetData.Item1.TextureEmission,
                Colors = new TextureMaskColorData[]
                {
                    new TextureMaskColorData { TargetColor = hairColor },
                    new TextureMaskColorData { TargetColor = skinColor }
                }
            };
            objectsToCombine.Add((assetData.Item1, meshModifyData, texData, useAdditive));
            unloadAction = CombineUnloadActions(unloadAction, assetData.Item2);
        }

        // PORTED_RVA: 0x4bb968c
        private void ClearTextureForIos(RenderTexture renderTexture)
        {
            RenderTexture.active = renderTexture;
            GL.Clear(true, true, Color.black);
            RenderTexture.active = null;
        }

        // PORTED_RVA: 0x4bb95bc
        private Action CombineUnloadActions(Action baseAction, Action newAction)
        {
            return () =>
            {
                baseAction?.Invoke();
                newAction?.Invoke();
            };
        }

        // PORTED_RVA: 0x4bb6f44
        private void CheckHaircutAndBeard(int group, int bodypart, ref FaceOverrideData overrideData)
        {
            CharacterGenerationBodypart part = _generationContainer.BodypartsGroups[group].Bodyparts[bodypart];
            if (part.DisableHaircut)
            {
                overrideData.DisableHaircut = true;
            }

            if (part.DisableBeard)
            {
                overrideData.DisableBeard = true;
            }

            if (part.OverrideHaircut)
            {
                overrideData.OverrideHaircutParts = part.OverrideHaircutAssets;
            }
        }

        // PORTED_RVA: 0x4bb96d4
        public void Dispose()
        {
            _loader.ReleaseAsset("bundle_shaders", false);
            _loader.ReleaseAsset("SurvivorGeneratorContainer", false);
            KMBakerCacheUtility.ClearAll();
            foreach (GeneratedBodyAllocation allocation in _generatedBodies.Values)
            {
                foreach (UnityEngine.Object asset in allocation.Assets)
                {
                    if (asset != null)
                    {
                        UnityEngine.Object.Destroy(asset);
                    }
                }

                foreach (GameObject go in allocation.Objects)
                {
                    if (go != null)
                    {
                        UnityEngine.Object.Destroy(go);
                    }
                }

                foreach (Action unloadAction in allocation.AssetUnloadActions)
                {
                    unloadAction?.Invoke();
                }
            }

            _generatedBodies.Clear();
            _bodyPartAssetsCache.Clear();
        }

        // PORTED_RVA: 0x4bb9f2c
        public CharacterGenerationController()
        {
        }
    }
}

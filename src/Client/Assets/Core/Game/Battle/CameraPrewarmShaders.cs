// PORTED_CLASS: Assets.Core.Game.Battle.CameraPrewarmShaders
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Extensions;
using Framework.Legacy.Core.Awaiter;
using Models.Unit;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Assets.Core.Game.Battle
{
    [RequireComponent(typeof(Camera))]
    public class CameraPrewarmShaders : MonoBehaviour
    {
        private enum PrewarmRendererKind
        {
            Mesh = 0,
            SkinnedMesh = 1,
            Particle = 2,
        }

        private const int PrewarmLayer = 2;

        private static readonly string[] KnownGlobalShaderKeywords = new string[]
        {
            "SHADOWS",
            "FOG",
            "HIGH",
            "ULTRA",
            "FOGMASKDISABLED",
            "DISABLEFOGOFWARDISTORT",
        };

        public Vector3 prewarmPos = new Vector3(0f, 0f, -50f);
        public float prewarmFoV = 170f;
        public float prewarmFarPlane = 200f;
        private Camera _mainCamera;
        private readonly Dictionary<PrewarmRendererKind, Dictionary<Shader, HashSet<string>>> _warmedMaterials = new Dictionary<PrewarmRendererKind, Dictionary<Shader, HashSet<string>>>();
        private readonly HashSet<string> _warmedShaderVariants = new HashSet<string>();
        private readonly string[] allowedShaderPrefixes = new string[]
        {
            "LDoE/VertexLit",
            "LDoE/Foliage",
            "LDoE/Terrain",
            "LDoE/Glass",
            "LDoE/Particles",
        };

        // PORTED_RVA: 0x4a0dd4c
        // PORTED_RVA: 0x4a0dda4
        public static CameraPrewarmShaders Current { get; private set; }

        // PORTED_RVA: 0x4a05c74
        // PORTED_RVA: 0x4a312b8
        // PORTED_RVA: 0x4a312e0
        // PORTED_RVA: 0x4a312e4
        // PORTED_RVA: 0x4a313fc
        // PORTED_RVA: 0x4a31404
        // PORTED_RVA: 0x4a3143c
        public IEnumerator StartPrewarm(bool extraLargeLocation)
        {
            if (_mainCamera == null)
            {
                SetCamera();
            }

            if (!extraLargeLocation)
            {
                yield return PreWarmByFOV();
            }

            yield return PreWarmByMaterials(true);
        }

        // PORTED_RVA: 0x4a09c8c
        // PORTED_RVA: 0x4a31aac
        // PORTED_RVA: 0x4a31ad4
        // PORTED_RVA: 0x4a31ad8
        // PORTED_RVA: 0x4a31b7c
        // PORTED_RVA: 0x4a31b84
        // PORTED_RVA: 0x4a31bbc
        public IEnumerator StartPrewarmByPrefabs(IList<GameObject> prefabs)
        {
            yield return StartPrewarmByGameObjectsAsync(prefabs).WaitByRoutine();
        }

        // PORTED_RVA: 0x4a0de04
        // PORTED_RVA: 0x4a31444
        // PORTED_RVA: 0x4a31a54
        public async IAwaiter<Unit> StartPrewarmByGameObjectsAsync(IList<GameObject> gameObjects)
        {
            if (_mainCamera == null)
            {
                SetCamera();
            }

            if (gameObjects == null || gameObjects.Count == 0)
            {
                return Unit.unit;
            }

            List<Renderer> renderers = CollectionPool<List<Renderer>, Renderer>.Get();
            try
            {
                CollectPrefabRenderers(gameObjects, renderers);
                await PreWarmRenderersAsync(renderers, true);
            }
            finally
            {
                CollectionPool<List<Renderer>, Renderer>.Release(renderers);
            }

            return Unit.unit;
        }

        // PORTED_RVA: 0x4a0deec
        // PORTED_RVA: 0x4a306cc
        // PORTED_RVA: 0x4a306f4
        // PORTED_RVA: 0x4a306f8
        // PORTED_RVA: 0x4a30854
        // PORTED_RVA: 0x4a3085c
        // PORTED_RVA: 0x4a30894
        private IEnumerator PreWarmByMaterials(bool isDestroyObjects = true)
        {
            List<Renderer> renderers = CollectionPool<List<Renderer>, Renderer>.Get();
            CollectSceneRenderers(renderers);
            yield return PreWarmRenderers(renderers, isDestroyObjects);
            CollectionPool<List<Renderer>, Renderer>.Release(renderers);
        }

        // PORTED_RVA: 0x4a0df74
        private static void CollectSceneRenderers(List<Renderer> renderers)
        {
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                Scene scene = SceneManager.GetSceneAt(i);
                if (!scene.isLoaded)
                {
                    continue;
                }

                GameObject[] rootGameObjects = scene.GetRootGameObjects();
                for (int j = 0; j < rootGameObjects.Length; j++)
                {
                    renderers.AddRange(rootGameObjects[j].GetComponentsInChildren<Renderer>(true));
                }
            }
        }

        // PORTED_RVA: 0x4a0e0c4
        private static void CollectPrefabRenderers(IList<GameObject> prefabs, List<Renderer> renderers)
        {
            for (int i = 0; i < prefabs.Count; i++)
            {
                GameObject prefab = prefabs[i];
                if (prefab != null)
                {
                    renderers.AddRange(prefab.GetComponentsInChildren<Renderer>(true));
                }
            }
        }

        // PORTED_RVA: 0x4a0e294
        // PORTED_RVA: 0x4a3089c
        // PORTED_RVA: 0x4a308c4
        // PORTED_RVA: 0x4a308c8
        // PORTED_RVA: 0x4a30970
        // PORTED_RVA: 0x4a30978
        // PORTED_RVA: 0x4a309b0
        private IEnumerator PreWarmRenderers(List<Renderer> renderers, bool isDestroyObjects = true)
        {
            yield return PreWarmRenderersAsync(renderers, isDestroyObjects).WaitByRoutine();
        }

        // PORTED_RVA: 0x4a0e330
        // PORTED_RVA: 0x4a309b8
        // PORTED_RVA: 0x4a31260
        private async IAwaiter<Unit> PreWarmRenderersAsync(List<Renderer> renderers, bool isDestroyObjects = true)
        {
            if (renderers.Count == 0)
            {
                return Unit.unit;
            }

            float originalFarClipPlane = _mainCamera.farClipPlane;
            if (_mainCamera.farClipPlane < prewarmFarPlane)
            {
                _mainCamera.farClipPlane = prewarmFarPlane;
            }

            int currentProxyIndex = 0;
            GameObject rootGo = new GameObject("ShaderPrewarmRoot");
            rootGo.layer = PrewarmLayer;
            rootGo.transform.SetParent(_mainCamera.transform);
            rootGo.hideFlags = HideFlags.HideAndDontSave;

            try
            {
                WarmUpShaderVariants(renderers);

                for (int i = 0; i < renderers.Count; i++)
                {
                    Renderer renderer = renderers[i];
                    Material[] sharedMaterials = renderer.sharedMaterials;
                    for (int j = 0; j < sharedMaterials.Length; j++)
                    {
                        Material material = sharedMaterials[j];
                        Shader shader = material != null ? material.shader : null;
                        if (IsAllowedShader(shader) && TryRegisterMaterial(_warmedMaterials, renderer, material))
                        {
                            CreatePrewarmObject(renderer, material, rootGo.transform, ref currentProxyIndex);
                        }
                    }
                }

                RenderPrewarmObjects(rootGo.transform);
                await AsyncExtensions.WaitForFrames(1);
            }
            finally
            {
                _mainCamera.farClipPlane = originalFarClipPlane;
                if (isDestroyObjects)
                {
                    Destroy(rootGo);
                }
            }

            return Unit.unit;
        }

        // PORTED_RVA: 0x4a0e428
        private void WarmUpShaderVariants(List<Renderer> renderers)
        {
            ShaderVariantCollection runtimeShaderVariantsCollection = new ShaderVariantCollection();
            bool hasVariants = false;

            for (int i = 0; i < renderers.Count; i++)
            {
                Renderer renderer = renderers[i];
                if (renderer == null)
                {
                    continue;
                }

                Material[] sharedMaterials = renderer.sharedMaterials;
                for (int j = 0; j < sharedMaterials.Length; j++)
                {
                    Material material = sharedMaterials[j];
                    Shader shader = material != null ? material.shader : null;
                    if (!IsAllowedShader(shader))
                    {
                        continue;
                    }

                    string[] keywords = GetShaderVariantKeywords(material);
                    AddShaderVariant(runtimeShaderVariantsCollection, shader, PassType.Vertex, keywords, ref hasVariants);
                    if (NeedsVertexLmVariant(renderer, shader))
                    {
                        AddShaderVariant(runtimeShaderVariantsCollection, shader, PassType.VertexLM, keywords, ref hasVariants);
                    }
                }
            }

            if (hasVariants)
            {
                runtimeShaderVariantsCollection.WarmUp();
            }

            Destroy(runtimeShaderVariantsCollection);
        }

        // PORTED_RVA: 0x4a0eb2c
        private void AddShaderVariant(ShaderVariantCollection runtimeShaderVariantsCollection, Shader shader, PassType passType, string[] keywords, ref bool hasVariants)
        {
            string key = GetShaderVariantKey(shader, passType, keywords);
            if (_warmedShaderVariants.Add(key))
            {
                try
                {
                    ShaderVariantCollection.ShaderVariant variant = new ShaderVariantCollection.ShaderVariant(shader, passType, keywords);
                    runtimeShaderVariantsCollection.Add(variant);
                    hasVariants = true;
                }
                catch (ArgumentException)
                {
                }
            }
        }

        // PORTED_RVA: 0x4a0ed00
        private static bool NeedsVertexLmVariant(Renderer renderer, Shader shader)
        {
            if (renderer == null || shader == null)
            {
                return false;
            }

            if (renderer.lightmapIndex < 0 && renderer.realtimeLightmapIndex < 0)
            {
                return false;
            }

            return shader.name.StartsWith("LDoE/VertexLit");
        }

        // PORTED_RVA: 0x4a0e7e8
        private static string[] GetShaderVariantKeywords(Material material)
        {
            List<string> list = CollectionPool<List<string>, string>.Get();
            if (material != null && material.shaderKeywords != null)
            {
                list.AddRange(material.shaderKeywords);
            }

            for (int i = 0; i < KnownGlobalShaderKeywords.Length; i++)
            {
                string keyword = KnownGlobalShaderKeywords[i];
                if (Shader.IsKeywordEnabled(keyword) && !list.Contains(keyword))
                {
                    list.Add(keyword);
                }
            }

            list.Sort();
            string[] result = list.ToArray();
            CollectionPool<List<string>, string>.Release(list);
            return result;
        }

        // PORTED_RVA: 0x4a0ee00
        private static string GetShaderVariantKey(Shader shader, PassType passType, string[] keywords)
        {
            string keywordsKey = keywords == null || keywords.Length == 0
                ? "no_keywords"
                : string.Join(";", keywords);
            return string.Format("{0}|{1}|{2}", shader.name, (int)passType, keywordsKey);
        }

        // PORTED_RVA: 0x4a0eeec
        private void CreatePrewarmObject(Renderer renderer, Material material, Transform transform, ref int currentProxyIndex)
        {
            if (renderer is ParticleSystemRenderer particleRenderer)
            {
                CreatePrewarmParticle(particleRenderer, material, transform, ref currentProxyIndex);
                return;
            }

            if (renderer is SkinnedMeshRenderer skinnedMeshRenderer)
            {
                CreatePrewarmSkinnedMesh(skinnedMeshRenderer, material, transform, ref currentProxyIndex);
                return;
            }

            if (renderer is MeshRenderer meshRenderer)
            {
                CreatePrewarmMesh(meshRenderer, material, transform, ref currentProxyIndex);
                return;
            }

            CreatePrewarmPrimitive(material, transform, ref currentProxyIndex);
        }

        // PORTED_RVA: 0x4a0f8a4
        private void CreatePrewarmPrimitive(Material material, Transform transform, ref int currentProxyIndex)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.transform.SetParent(transform);
            go.transform.localPosition = GetPrewarmLocalPosition(currentProxyIndex++);
            go.layer = PrewarmLayer;
            go.GetComponent<MeshRenderer>().sharedMaterial = material;
        }

        // PORTED_RVA: 0x4a0f660
        private void CreatePrewarmMesh(MeshRenderer sourceRenderer, Material material, Transform transform, ref int currentProxyIndex)
        {
            MeshFilter sourceMeshFilter = sourceRenderer.GetComponent<MeshFilter>();
            if (sourceMeshFilter == null || sourceMeshFilter.sharedMesh == null)
            {
                CreatePrewarmPrimitive(material, transform, ref currentProxyIndex);
                return;
            }

            GameObject go = new GameObject();
            go.transform.SetParent(transform);
            go.transform.localPosition = GetPrewarmLocalPosition(currentProxyIndex++);
            go.layer = PrewarmLayer;
            MeshFilter targetMeshFilter = go.AddComponent<MeshFilter>();
            targetMeshFilter.sharedMesh = sourceMeshFilter.sharedMesh;
            MeshRenderer targetRenderer = go.AddComponent<MeshRenderer>();
            targetRenderer.sharedMaterial = material;
            CopyRendererState(sourceRenderer, targetRenderer);
        }

        // PORTED_RVA: 0x4a0f05c
        private void CreatePrewarmParticle(ParticleSystemRenderer sourceRenderer, Material material, Transform transform, ref int currentProxyIndex)
        {
            GameObject go = new GameObject();
            go.transform.SetParent(transform);
            go.transform.localPosition = GetPrewarmLocalPosition(currentProxyIndex++);
            go.layer = PrewarmLayer;

            ParticleSystem particleSystem = go.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = particleSystem.main;
            main.loop = false;
            main.playOnAwake = false;
            main.startLifetime = 5f;
            main.startSpeed = 0f;
            main.startSize = 0.5f;
            main.maxParticles = 1;

            ParticleSystem.EmissionModule emission = particleSystem.emission;
            emission.enabled = false;

            ParticleSystem.ShapeModule shape = particleSystem.shape;
            shape.enabled = false;

            ParticleSystemRenderer targetRenderer = go.GetComponent<ParticleSystemRenderer>();
            targetRenderer.sharedMaterial = material;
            targetRenderer.renderMode = sourceRenderer.renderMode;
            CopyRendererState(sourceRenderer, targetRenderer);
            if (sourceRenderer.renderMode == ParticleSystemRenderMode.Mesh)
            {
                targetRenderer.mesh = sourceRenderer.mesh;
            }

            particleSystem.Emit(1);
        }

        // PORTED_RVA: 0x4a0f334
        private void CreatePrewarmSkinnedMesh(SkinnedMeshRenderer sourceRenderer, Material material, Transform transform, ref int currentProxyIndex)
        {
            GameObject go = new GameObject();
            go.transform.SetParent(transform);
            go.transform.localPosition = GetPrewarmLocalPosition(currentProxyIndex++);
            go.layer = PrewarmLayer;

            SkinnedMeshRenderer targetRenderer = go.AddComponent<SkinnedMeshRenderer>();
            targetRenderer.sharedMaterial = material;
            targetRenderer.sharedMesh = sourceRenderer.sharedMesh;
            targetRenderer.updateWhenOffscreen = true;
            CopyRendererState(sourceRenderer, targetRenderer);

            Transform[] sourceBones = sourceRenderer.bones;
            if (sourceBones == null || sourceBones.Length == 0)
            {
                return;
            }

            Dictionary<Transform, Transform> clonedBones = new Dictionary<Transform, Transform>(sourceBones.Length);
            Transform sourceRootBone = sourceRenderer.rootBone ?? sourceBones[0];
            Transform clonedRootBone = CloneBoneHierarchy(sourceRootBone, go.transform, clonedBones);
            Transform[] targetBones = new Transform[sourceBones.Length];
            for (int i = 0; i < sourceBones.Length; i++)
            {
                targetBones[i] = CloneBoneHierarchy(sourceBones[i], clonedRootBone, clonedBones);
            }

            targetRenderer.rootBone = clonedRootBone;
            targetRenderer.bones = targetBones;
        }

        // PORTED_RVA: 0x4a0fe9c
        private void RenderPrewarmObjects(Transform prewarmRoot)
        {
            if (prewarmRoot == null || prewarmRoot.childCount == 0)
            {
                return;
            }

            GameObject cameraGo = new GameObject("ShaderPrewarmCamera");
            cameraGo.hideFlags = HideFlags.HideAndDontSave;
            cameraGo.layer = PrewarmLayer;
            cameraGo.transform.SetPositionAndRotation(_mainCamera.transform.position, _mainCamera.transform.rotation);

            Camera prewarmCamera = cameraGo.AddComponent<Camera>();
            prewarmCamera.CopyFrom(_mainCamera);
            prewarmCamera.enabled = false;
            prewarmCamera.useOcclusionCulling = false;
            prewarmCamera.allowHDR = false;
            prewarmCamera.allowMSAA = false;
            prewarmCamera.cullingMask = 1 << PrewarmLayer;
            prewarmCamera.farClipPlane = Mathf.Max(prewarmCamera.farClipPlane, prewarmFarPlane);

            RenderTexture renderTexture = null;
            try
            {
                renderTexture = RenderTexture.GetTemporary(256, 256, 16, RenderTextureFormat.Default);
                renderTexture.name = "ShaderPrewarm";
                prewarmCamera.targetTexture = renderTexture;
                prewarmCamera.Render();
            }
            finally
            {
                prewarmCamera.targetTexture = null;
                if (renderTexture != null)
                {
                    RenderTexture.ReleaseTemporary(renderTexture);
                }

                Destroy(cameraGo);
            }
        }

        // PORTED_RVA: 0x4a0f984
        private Vector3 GetPrewarmLocalPosition(int proxyIndex)
        {
            int layer = proxyIndex / 48;
            int indexInLayer = proxyIndex % 48;
            int col = indexInLayer % 8;
            int row = indexInLayer / 8;

            float viewportX = Mathf.Lerp(0.12f, 0.88f, col / 7f);
            float viewportY = Mathf.Lerp(0.88f, 0.12f, row / 5f);
            float z = 20f + layer * 2f;

            float halfHeight;
            float halfWidth;
            if (_mainCamera.orthographic)
            {
                halfHeight = _mainCamera.orthographicSize;
                halfWidth = halfHeight * _mainCamera.aspect;
            }
            else
            {
                halfHeight = z * Mathf.Tan(_mainCamera.fieldOfView * Mathf.Deg2Rad * 0.5f);
                halfWidth = halfHeight * _mainCamera.aspect;
            }

            float x = Mathf.Lerp(-halfWidth, halfWidth, viewportX);
            float y = Mathf.Lerp(-halfHeight, halfHeight, viewportY);
            return new Vector3(x, y, z);
        }

        // PORTED_RVA: 0x4a0fb34
        private static void CopyRendererState(Renderer sourceRenderer, Renderer targetRenderer)
        {
            targetRenderer.shadowCastingMode = sourceRenderer.shadowCastingMode;
            targetRenderer.receiveShadows = sourceRenderer.receiveShadows;
            targetRenderer.lightProbeUsage = sourceRenderer.lightProbeUsage;
            targetRenderer.reflectionProbeUsage = sourceRenderer.reflectionProbeUsage;
            targetRenderer.probeAnchor = sourceRenderer.probeAnchor;
            targetRenderer.lightmapIndex = sourceRenderer.lightmapIndex;
            targetRenderer.lightmapScaleOffset = sourceRenderer.lightmapScaleOffset;
            targetRenderer.realtimeLightmapIndex = sourceRenderer.realtimeLightmapIndex;
            targetRenderer.realtimeLightmapScaleOffset = sourceRenderer.realtimeLightmapScaleOffset;
            targetRenderer.sortingLayerID = sourceRenderer.sortingLayerID;
            targetRenderer.sortingOrder = sourceRenderer.sortingOrder;
            targetRenderer.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion;
            targetRenderer.allowOcclusionWhenDynamic = false;
        }

        // PORTED_RVA: 0x4a0fca0
        private static Transform CloneBoneHierarchy(Transform source, Transform fallbackParent, Dictionary<Transform, Transform> clonedBones)
        {
            if (source == null)
            {
                return fallbackParent;
            }

            if (clonedBones.TryGetValue(source, out Transform existing))
            {
                return existing;
            }

            Transform clonedParent = CloneBoneHierarchy(source.parent, fallbackParent, clonedBones);
            GameObject boneGo = new GameObject(source.name);
            Transform boneTransform = boneGo.transform;
            boneTransform.SetParent(clonedParent, false);
            boneTransform.localPosition = source.localPosition;
            boneTransform.localRotation = source.localRotation;
            boneTransform.localScale = source.localScale;
            clonedBones.Add(source, boneTransform);
            return boneTransform;
        }

        // PORTED_RVA: 0x4a101c8
        private static bool TryRegisterMaterial(Dictionary<PrewarmRendererKind, Dictionary<Shader, HashSet<string>>> uniqueMaterials, Renderer renderer, Material material)
        {
            PrewarmRendererKind kind = GetPrewarmRendererKind(renderer);
            if (!uniqueMaterials.TryGetValue(kind, out Dictionary<Shader, HashSet<string>> byShader))
            {
                byShader = new Dictionary<Shader, HashSet<string>>();
                uniqueMaterials.Add(kind, byShader);
            }

            if (!byShader.TryGetValue(material.shader, out HashSet<string> variants))
            {
                variants = new HashSet<string>();
                byShader.Add(material.shader, variants);
            }

            return variants.Add(GetMaterialVariantKey(renderer, material));
        }

        // PORTED_RVA: 0x4a103f4
        private static PrewarmRendererKind GetPrewarmRendererKind(Renderer renderer)
        {
            if (renderer is ParticleSystemRenderer)
            {
                return PrewarmRendererKind.Particle;
            }

            if (renderer is SkinnedMeshRenderer)
            {
                return PrewarmRendererKind.SkinnedMesh;
            }

            return PrewarmRendererKind.Mesh;
        }

        // PORTED_RVA: 0x4a0e720
        private bool IsAllowedShader(Shader shader)
        {
            if (shader != null && shader.name == "Standard")
            {
                return false;
            }

            return shader != null;
        }

        // PORTED_RVA: 0x4a10494
        private static string GetMaterialVariantKey(Renderer renderer, Material material)
        {
            string keywords = GetMaterialKeywords(material);
            string stateKey = GetRendererStateKey(renderer);
            return stateKey + ":" + keywords;
        }

        // PORTED_RVA: 0x4a106ec
        private static string GetRendererStateKey(Renderer renderer)
        {
            bool hasLightmap = renderer.lightmapIndex >= 0;
            bool hasRealtimeLightmap = renderer.realtimeLightmapIndex >= 0;
            string baseKey = string.Concat(new string[]
            {
                renderer.GetType().Name,
                string.Format("|cast:{0}", (int)renderer.shadowCastingMode),
                string.Format("|recv:{0}", renderer.receiveShadows),
                string.Format("|lp:{0}", (int)renderer.lightProbeUsage),
                string.Format("|rp:{0}", (int)renderer.reflectionProbeUsage),
                string.Format("|lm:{0}", hasLightmap),
                string.Format("|rtlm:{0}", hasRealtimeLightmap),
            });

            if (renderer is ParticleSystemRenderer particleRenderer)
            {
                return string.Format("{0}|mode:{1}", baseKey, (int)particleRenderer.renderMode);
            }

            if (renderer is SkinnedMeshRenderer skinnedMeshRenderer)
            {
                Mesh sharedMesh = skinnedMeshRenderer.sharedMesh;
                int meshId = sharedMesh != null ? sharedMesh.GetInstanceID() : 0;
                return string.Format("{0}|mesh:{1}", baseKey, meshId);
            }

            if (renderer is MeshRenderer)
            {
                MeshFilter meshFilter = renderer.GetComponent<MeshFilter>();
                int? meshId = meshFilter != null && meshFilter.sharedMesh != null
                    ? (int?)meshFilter.sharedMesh.GetInstanceID()
                    : null;
                return string.Format("{0}|mesh:{1}", baseKey, meshId ?? 0);
            }

            return baseKey;
        }

        // PORTED_RVA: 0x4a10524
        private static string GetMaterialKeywords(Material material)
        {
            if (material == null)
            {
                return "null";
            }

            string[] keywords = material.shaderKeywords;
            if (keywords == null || keywords.Length == 0)
            {
                return "no_keywords";
            }

            using (keywords.ToListFromPool(out List<string> list))
            {
                list.Sort();
                return string.Join(";", list);
            }
        }

        // PORTED_RVA: 0x4a10c08
        // PORTED_RVA: 0x4a30508
        // PORTED_RVA: 0x4a30530
        // PORTED_RVA: 0x4a30534
        // PORTED_RVA: 0x4a30684
        // PORTED_RVA: 0x4a3068c
        // PORTED_RVA: 0x4a306c4
        private IEnumerator PreWarmByFOV()
        {
            float originalFoV = _mainCamera.fieldOfView;
            float originalFarClip = _mainCamera.farClipPlane;
            Vector3 originalLocalPos = _mainCamera.transform.localPosition;

            _mainCamera.fieldOfView = prewarmFoV;
            _mainCamera.farClipPlane = prewarmFarPlane;
            _mainCamera.transform.localPosition = prewarmPos;

            yield return null;

            _mainCamera.transform.localPosition = originalLocalPos;
            _mainCamera.fieldOfView = originalFoV;
            _mainCamera.farClipPlane = originalFarClip;
        }

        // PORTED_RVA: 0x4a10c7c
        private void OnValidate()
        {
            SetCamera();
        }

        // PORTED_RVA: 0x4a10cd8
        private void OnEnable()
        {
            Current = this;
        }

        // PORTED_RVA: 0x4a10d68
        private void OnDisable()
        {
            if (Current == this)
            {
                Current = null;
            }
        }

        // PORTED_RVA: 0x4a10c80
        private void SetCamera()
        {
            _mainCamera = GetComponent<Camera>();
        }

        // PORTED_RVA: 0x4a10e8c
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Current = null;
        }

        // PORTED_RVA: 0x4a10f18
        // PORTED_RVA: 0x4a11144
        public CameraPrewarmShaders()
        {
        }
    }
}

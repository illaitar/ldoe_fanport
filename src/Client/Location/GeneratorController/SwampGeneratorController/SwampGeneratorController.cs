// PORTED_CLASS: Location.GeneratorController.SwampGeneratorController.SwampGeneratorController
using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Any.Addressable;
using Assets.Core.Game.Battle.Location.Generation.LocationTerrain;
using Assets.Core.Models.Location;
using Assets.Core.Models.Users;
using Assets.LocationGenerator;
using ConcomitantObjects;
using Framework.Legacy.Core.Awaiter;
using LocationGenerator.Jobs;
using Models.Extensions;
using RoadGenerator;
using RoadGenerator.Bumpers;
using RoadGenerator.Curves;
using RoadGenerator.Curves.CurveModels;
using RoadGenerator.SplineBoundarySystem;
using Unity.AI.Navigation;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.Rendering;

namespace Location.GeneratorController.SwampGeneratorController
{
    public sealed class SwampGeneratorController : GeneratorController
    {
        private static readonly int SourceTex;
        private static readonly int Noise;
        private static readonly int Texture;
        private static readonly int NoiseStrength;
        private static readonly int RGHATexDebug;
        private static readonly int WorldSizeId;
        private static readonly int WorldSizeHalfId;

        private const sbyte WalkableHeightThreshold = 64;
        public const byte HeightBias = 128;
        public const float CeilingColliderThickness = 0.25f;
        public const float HeightToWorldScale = 0.015625f;

        [Header("Root Objects")]
        [SerializeField]
        private Transform _roadsRoot;

        [SerializeField]
        private Transform _bumperRoot;

        [SerializeField]
        private Transform _asphaltRoadsRoot;

        [SerializeField]
        private Transform _groundRoadsRoot;

        [SerializeField]
        private Transform _pathRoadsRoot;

        [SerializeField]
        private Transform _crossroadsRoot;

        [SerializeField]
        private Transform _tempObjectsRoot;

        [SerializeField]
        private Transform _ceilingCollider;

        private readonly Dictionary<string, Material> _roadMaterials = new Dictionary<string, Material>();

        [SerializeField]
        private GameObject _waterPrefab;

        [SerializeField]
        private Material _waterMapMaterial;

        private MeshCollider _groundMeshCollider;
        private readonly List<GameObject> _tempObjectsInstances = new List<GameObject>();
        private GameObjectFollowTarget _waterFollowComponent;
        private bool _waterFollowFrozen;

        [Header("Bumpers Settings")]
        [SerializeField]
        private BumperData _mainBumperData;

        [SerializeField]
        private BumperData _minorBumperData;

        private readonly Dictionary<RoadType, List<IList<Vector3>>> _bumperZones = new Dictionary<RoadType, List<IList<Vector3>>>();
        private readonly Dictionary<RoadType, List<BoundaryCurve>> _bumperCurves = new Dictionary<RoadType, List<BoundaryCurve>>();
        private SplineBoundarySystem _splineBoundarySystem;

        [Header("Height Blur Settings")]
        [SerializeField]
        private float _lowBlurFactor = 0.001f;

        [SerializeField]
        private float _highBlurFactor = 0.6f;

        [SerializeField]
        [Range(0f, 255f)]
        private byte _heightThreshold = 128;

        private readonly List<GameObject> _crossroadsInstances = new List<GameObject>();
        private readonly HashSet<string> _crossroadsPrefabAddresses = new HashSet<string>();
        private readonly List<IAwaiter<GameObject>> _crossroadsCreationAwaiters = new List<IAwaiter<GameObject>>();
        private Mesh _waterMeshOriginalEditor;
        private Quaternion? _waterRotationOriginalEditor;
        private Vector3? _waterScaleOriginalEditor;
        private IReadOnlyList<PointOfInterestPlacement> _poiPlacements;
        private Texture2D _compositedHarMap;

        // PORTED_RVA: 0x559aa18
        static SwampGeneratorController()
        {
            SourceTex = Shader.PropertyToID("_SourceTex");
            Noise = Shader.PropertyToID("_Noise");
            Texture = Shader.PropertyToID("_Texture");
            NoiseStrength = Shader.PropertyToID("_NoiseStrength");
            RGHATexDebug = Shader.PropertyToID("_RGHATexDebug");
            WorldSizeId = Shader.PropertyToID("_WorldSize");
            WorldSizeHalfId = Shader.PropertyToID("_WorldSizeHalf");
        }

        // PORTED_RVA: 0x5592650
        // PORTED_RVA: 0x5592658
        [field: SerializeField]
        public Texture2D HarMap { get; set; }

        // PORTED_RVA: 0x5592668
        // PORTED_RVA: 0x5592670
        [field: SerializeField]
        public Texture2D WaterMap { get; set; }

        // PORTED_RVA: 0x5592680
        public override Vector2Int HeightMapSize
        {
            get => HarMap != null ? new Vector2Int(HarMap.width, HarMap.height) : _locationSize;
        }

        // PORTED_RVA: 0x559272c
        public override bool HasTerrainMeshCollider
        {
            get => true;
        }

        // PORTED_RVA: 0x55963dc
        public override bool BoundaryOnlyPositiveHeights
        {
            get => true;
        }

        // PORTED_RVA: 0x559a7c4
        public SwampGeneratorController()
        {
        }

        // PORTED_RVA: 0x5592734
        public void SetPoiPlacements(IReadOnlyList<PointOfInterestPlacement> poiPlacements)
        {
            _poiPlacements = poiPlacements;
        }

        // PORTED_RVA: 0x5592744
        protected override void BeforeStart()
        {
        }

        // PORTED_RVA: 0x5592748
        protected override void BeforeDestroy()
        {
            foreach (GameObject instance in _crossroadsInstances)
            {
                if (instance != null)
                {
                    SafeDestroy(instance);
                }
            }
            _crossroadsInstances.Clear();
            _crossroadsPrefabAddresses.Clear();

            if (_compositedHarMap != null)
            {
                SafeDestroy(_compositedHarMap);
                _compositedHarMap = null;
            }
        }

        // PORTED_RVA: 0x5592974
        protected override IAwaiter<object> Initialize()
        {
            LocationAssetPack assetPack = _parameters.BundleLoader.GetLoadedOrGet<LocationAssetPack>(_parameters.Description.LocationAssetPackAddressable);

            HarMap = _parameters.SandboxPreviewMode switch
            {
                SandboxTerrainPreviewMode.Composite => ComposeSandboxPreviewTerrain(assetPack),
                SandboxTerrainPreviewMode.Flat => BuildFlatHarMap(assetPack.DataTexture),
                _ => ComposePointsOfInterestTerrain(assetPack)
            };

            WaterMap = BuildWaterMap(HarMap);
            _heightMap = ProcessHeightJob.GetHeights(HarMap);
            CreateBumpersZones();
            CreateRoads();
            CreateFollowingWaterPlane();
            return CreateCrossroads();
        }

        // PORTED_RVA: 0x5593c2c
        private Texture2D ComposePointsOfInterestTerrain(LocationAssetPack assetPack)
        {
            Texture2D baseHar = assetPack.DataTexture;
            if (_poiPlacements == null || _poiPlacements.Count == 0)
            {
                return baseHar;
            }

            using (CollectionPool<List<PoiTerrainCompositor.Patch>, PoiTerrainCompositor.Patch>.Get(out List<PoiTerrainCompositor.Patch> patches))
            {
                foreach (PointOfInterestPlacement placement in _poiPlacements)
                {
                    if (!assetPack.HasDynamicPoiEntry(placement.PoiId))
                    {
                        continue;
                    }

                    Texture2D poiTexture = assetPack.GetPoiDataTexture(placement.PoiId);
                    if (poiTexture == null)
                    {
                        continue;
                    }

                    MajorMinorPointOfInterestDescription poi = _parameters.PoiDescriptions[placement.PoiId];
                    Vector2 anchor = PoiTextureAnchor.Resolve(placement.Position, placement.Rotation, poi.BoundingCircle.Origin);
                    patches.Add(new PoiTerrainCompositor.Patch(placement.PoiId, poiTexture, anchor, placement.Rotation));
                }

                if (patches.Count > 0)
                {
                    _compositedHarMap = PoiTerrainCompositor.Compose(baseHar, _locationSize, patches);
                    return _compositedHarMap;
                }
            }

            return baseHar;
        }

        // PORTED_RVA: 0x5592a84
        private Texture2D BuildFlatHarMap(Texture2D baseHar)
        {
            if (baseHar == null)
            {
                return null;
            }

            Color32[] pixels = baseHar.GetPixels32();
            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i].r = HeightBias;
            }

            _compositedHarMap = new Texture2D(baseHar.width, baseHar.height, TextureFormat.RGBA32, false);
            _compositedHarMap.SetPixels32(pixels);
            _compositedHarMap.Apply(false);
            return _compositedHarMap;
        }

        // PORTED_RVA: 0x5592bf8
        private Texture2D ComposeSandboxPreviewTerrain(LocationAssetPack assetPack)
        {
            if (_poiPlacements == null || _poiPlacements.Count == 0)
            {
                return assetPack.DataTexture;
            }

            (float lowBlur, float highBlur, byte _) = GetHeightBlurSettings();
            byte minHeight = GetMinHeight(_parameters.SettingsDescription);

            using (CollectionPool<List<PlacedPoiHeightZones>, PlacedPoiHeightZones>.Get(out List<PlacedPoiHeightZones> placedZones))
            using (CollectionPool<List<PoiTerrainCompositor.Patch>, PoiTerrainCompositor.Patch>.Get(out List<PoiTerrainCompositor.Patch> patches))
            using (CollectionPool<List<Texture2D>, Texture2D>.Get(out List<Texture2D> bakedTextures))
            using (CollectionPool<List<PoiHarPatchBaker.HeightZoneInput>, PoiHarPatchBaker.HeightZoneInput>.Get(out List<PoiHarPatchBaker.HeightZoneInput> zoneInputs))
            {
                foreach (PointOfInterestPlacement placement in _poiPlacements)
                {
                    MajorMinorPointOfInterestDescription poi = _parameters.PoiDescriptions[placement.PoiId];
                    if (poi.HeightZones.Count == 0)
                    {
                        continue;
                    }

                    if (!assetPack.HasDynamicPoiEntry(placement.PoiId))
                    {
                        placedZones.Add(CreatePlacedPoiHeightZones(poi, placement));
                    }
                    else
                    {
                        zoneInputs.Clear();
                        float maxExtent = 0f;
                        foreach (HeightZoneDescription zone in poi.HeightZones)
                        {
                            zoneInputs.Add(new PoiHarPatchBaker.HeightZoneInput(zone.HeightStep, zone.Order, zone.Points));
                            float extent = PoiRegion.MaxExtent(zone.Points);
                            if (extent > maxExtent)
                            {
                                maxExtent = extent;
                            }
                        }

                        Vector2Int sizeChunks = PoiRegion.ComputeSizeChunks(poi.BoundingCircle.Radius, maxExtent, lowBlur, highBlur, _chunkSize);
                        Texture2D bakedTexture = PoiHarPatchBaker.Bake(zoneInputs, sizeChunks, _chunkSize, this);
                        bakedTextures.Add(bakedTexture);

                        Vector2 anchor = PoiTextureAnchor.Resolve(placement.Position, placement.Rotation, poi.BoundingCircle.Origin);
                        patches.Add(new PoiTerrainCompositor.Patch(placement.PoiId, bakedTexture, anchor, placement.Rotation));
                    }
                }

                Texture2D baseHar = BuildHarMap(minHeight, placedZones);
                Texture2D composited = PoiTerrainCompositor.Compose(baseHar, _locationSize, patches);
                if (composited != baseHar)
                {
                    SafeDestroy(baseHar);
                    baseHar = composited;
                }

                foreach (Texture2D bakedTexture in bakedTextures)
                {
                    SafeDestroy(bakedTexture);
                }

                _compositedHarMap = baseHar;
                return _compositedHarMap;
            }

            // PORTED_RVA: 0x5596000
            static PlacedPoiHeightZones CreatePlacedPoiHeightZones(MajorMinorPointOfInterestDescription description, PointOfInterestPlacement placed)
            {
                Vector2 anchor = PoiTextureAnchor.Resolve(placed.Position, placed.Rotation, description.BoundingCircle.Origin);
                return new PlacedPoiHeightZones(description.HeightZones, anchor, placed.Rotation);
            }
        }

        // PORTED_RVA: 0x5596264
        protected override IEnumerator Finalize(NavMeshSurface surface)
        {
            yield return BuildNavMeshFromHeightMap(surface);
            yield return GenerateBoundaryColliders();
            StretchCeilingCollider();
            CreateBumpers(_bumperRoot, _colliderRoot);
        }

        // PORTED_RVA: 0x5596314
        private void StretchCeilingCollider()
        {
            if (_ceilingCollider == null)
            {
                return;
            }

            _ceilingCollider.localPosition = new Vector3(0f, _parameters.Description.CeilingHeight, 0f);
            _ceilingCollider.localScale = new Vector3(_locationSize.x, CeilingColliderThickness, _locationSize.y);
        }

        // PORTED_RVA: 0x55963cc
        protected override bool IsWalkableHeight(sbyte height)
        {
            return height < WalkableHeightThreshold;
        }

        // PORTED_RVA: 0x5595434
        private void CreateFollowingWaterPlane()
        {
            GameObject prefab = _parameters.BundleLoader.Get<GameObject>("prefab/SwampWater");
            GameObject instance = Instantiate(prefab, Vector3.zero, Quaternion.identity, transform);
            _waterFollowComponent = instance.GetComponent<GameObjectFollowTarget>();
            Renderer waterRenderer = instance.GetComponentInChildren<Renderer>();
            SetWaterMapOnRenderer(waterRenderer, WaterMap);
        }

        // PORTED_RVA: 0x55963e4
        private static void SetWaterMapOnRenderer(Renderer waterRenderer, Texture2D waterMap)
        {
            if (waterRenderer == null || waterMap == null)
            {
                return;
            }

            MaterialPropertyBlock propertyBlock = new MaterialPropertyBlock();
            waterRenderer.GetPropertyBlock(propertyBlock);
            propertyBlock.SetTexture(RGHATexDebug, waterMap);
            waterRenderer.SetPropertyBlock(propertyBlock);
        }

        // PORTED_RVA: 0x55942d0
        public Texture2D BuildWaterMap(Texture2D harMap)
        {
            Texture2D waterMap = new Texture2D(harMap.width, harMap.height, TextureFormat.RGBA32, false);
            Material material = CreateWaterDataMaterial(harMap, null, 0f, 1.5f, 0f);
            RenderTexture tempRt = RenderTexture.GetTemporary(harMap.width, harMap.height, 0, RenderTextureFormat.ARGB32);
            RenderTexture prevRt = RenderTexture.active;

            Graphics.Blit(null, tempRt, material);
            RenderTexture.active = tempRt;
            waterMap.ReadPixels(new Rect(0f, 0f, harMap.width, harMap.height), 0, 0);
            waterMap.Apply();
            RenderTexture.active = prevRt;
            RenderTexture.ReleaseTemporary(tempRt);

            if (Application.isPlaying)
            {
                Destroy(material);
            }
            else
            {
                DestroyImmediate(material);
            }

            return waterMap;
        }

        // PORTED_RVA: 0x5596518
        private Material CreateWaterDataMaterial(Texture2D source, Texture2D additionalRTexture = default, float additionalMin = 0f, float additionalMax = 1.5f, float sadditionalStrength = 0f)
        {
            Material material = Instantiate(_waterMapMaterial);
            material.SetTexture(SourceTex, source);
            if (additionalRTexture != null)
            {
                material.SetTexture(Noise, additionalRTexture);
                material.SetVector(Texture, new Vector4(additionalMin, additionalMax, 0f, 0f));
                material.SetFloat(NoiseStrength, sadditionalStrength);
            }
            return material;
        }

        // PORTED_RVA: 0x5596690
        private void Update()
        {
            if (!InitedController || _waterFollowFrozen)
            {
                return;
            }

            _waterFollowComponent?.UpdatePosition(_parameters.Context.Player.Character.Position);
        }

        // PORTED_RVA: 0x5596780
        protected override void OnFullScenePreviewApplied()
        {
            if (_waterFollowComponent == null)
            {
                return;
            }

            _waterFollowFrozen = true;
            Transform waterTransform = _waterFollowComponent.transform;
            waterTransform.position = Vector3.zero;
            waterTransform.localScale = Vector3.one;

            MeshFilter meshFilter = _waterFollowComponent.GetComponentInChildren<MeshFilter>();
            if (meshFilter != null)
            {
                StretchWaterToPlane(meshFilter, new Vector2(_locationSize.x, _locationSize.y));
            }
        }

        // PORTED_RVA: 0x559693c
        private static void StretchWaterToPlane(MeshFilter waterMeshFilter, Vector2 worldSize)
        {
            GameObject plane = GameObject.CreatePrimitive(PrimitiveType.Plane);
            Mesh planeMesh = plane.GetComponent<MeshFilter>().sharedMesh;
            DestroyImmediate(plane);

            waterMeshFilter.sharedMesh = planeMesh;
            Vector3 boundsSize = planeMesh.bounds.size;
            Transform meshTransform = waterMeshFilter.transform;
            meshTransform.localRotation = Quaternion.identity;
            meshTransform.localScale = new Vector3(worldSize.x / boundsSize.x, 1f, worldSize.y / boundsSize.z);
        }

        // PORTED_RVA: 0x5596aa8
        private void StretchEditorWaterPlane(Vector2 worldSize)
        {
            if (_waterPrefab == null)
            {
                return;
            }

            MeshFilter meshFilter = _waterPrefab.GetComponentInChildren<MeshFilter>();
            if (meshFilter == null)
            {
                return;
            }

            if (!_waterScaleOriginalEditor.HasValue)
            {
                Transform meshTransform = meshFilter.transform;
                _waterMeshOriginalEditor = meshFilter.sharedMesh;
                _waterRotationOriginalEditor = meshTransform.localRotation;
                _waterScaleOriginalEditor = meshTransform.localScale;
            }

            StretchWaterToPlane(meshFilter, worldSize);
        }

        // PORTED_RVA: 0x5596c80
        private void ResetEditorWaterPlane()
        {
            if (_waterPrefab == null || !_waterScaleOriginalEditor.HasValue)
            {
                return;
            }

            MeshFilter meshFilter = _waterPrefab.GetComponentInChildren<MeshFilter>();
            if (meshFilter == null)
            {
                return;
            }

            Transform meshTransform = meshFilter.transform;
            meshFilter.sharedMesh = _waterMeshOriginalEditor;
            meshTransform.localRotation = _waterRotationOriginalEditor.Value;
            meshTransform.localScale = _waterScaleOriginalEditor.Value;
        }

        // PORTED_RVA: 0x5596dd8
        public void ResizeWaterPreviewEditor(Vector2 worldSize)
        {
            StretchEditorWaterPlane(worldSize);
        }

        // PORTED_RVA: 0x5596ddc
        protected override byte[] CreateOrderMap(LsdZoneType zoneType, Vector2Int locationSize, Vector2Int ceilLocationSize, Vector2Int minBound, Vector2Int maxBound)
        {
            return zoneType switch
            {
                LsdZoneType.Avatars => ProcessHARMapJob.GetChannel(HarMap, 1),
                LsdZoneType.Resources => ProcessHARMapJob.GetChannel(HarMap, 2),
                LsdZoneType.ArtDecors => ProcessHARMapJob.GetChannel(HarMap, 3),
                _ => new byte[_heightMap.Length]
            };
        }

        // PORTED_RVA: 0x5596e78
        protected override bool IsValidSpawnPoint(int index, PlacementZoneDescription zone, byte orderValue)
        {
            return _heightMap[index] < WalkableHeightThreshold && orderValue <= zone.Order;
        }

        // PORTED_RVA: 0x5596ec8
        protected override Vector3 GetSpawnPosition(Vector3 originalPoint, int heightMapIndex)
        {
            originalPoint.y = _heightMap[heightMapIndex] * HeightToWorldScale;
            return originalPoint;
        }

        // PORTED_RVA: 0x5594520
        private void CreateBumpersZones()
        {
            _bumperZones.Clear();
            _bumperCurves.Clear();
            _splineBoundarySystem = new SplineBoundarySystem();

            foreach (string key in _parameters.SettingsDescription.RoadSettings.Keys)
            {
                _bumperZones.TryAdd(_parameters.SettingsDescription.RoadSettings[key].RoadType, new List<IList<Vector3>>());
                _bumperCurves.TryAdd(_parameters.SettingsDescription.RoadSettings[key].RoadType, new List<BoundaryCurve>());
            }

            foreach (BumpersZoneDescription zone in _parameters.Description.BumperZones)
            {
                _bumperZones[zone.RoadType].Add(zone.Points);
            }
        }

        // PORTED_RVA: 0x5594b88
        private void CreateRoads()
        {
            Dictionary<string, Transform> roadRoots = CollectionPool<Dictionary<string, Transform>, KeyValuePair<string, Transform>>.Get();
            Ribbons = new List<Ribbon>(_parameters.Description.Roads.Count);

            for (int i = 0; i < _parameters.Description.Roads.Count; i++)
            {
                RoadDescription road = _parameters.Description.Roads[i];
                RoadSettingsDescription settings = _parameters.SettingsDescription.RoadSettings[road.RoadSettings];

                if (!roadRoots.TryGetValue(road.RoadSettings, out Transform groupRoot))
                {
                    groupRoot = new GameObject(road.RoadSettings).transform;
                    groupRoot.parent = _roadsRoot;
                    groupRoot.localPosition = Vector3.zero;
                    roadRoots.Add(road.RoadSettings, groupRoot);
                }

                Curve curve = CurveFactory.CreateCurve((List<Vector3>)road.Points, CurveType.CatmullRom, road.Density);
                GenerateBoundaryCurves(settings.RoadType, settings.Width, curve);

                RibbonParams ribbonParams = RibbonParams.Instance(settings, road.SecondaryMarking, road.PrimaryMarking);
                Material material = GetRoadMaterial(settings.Material);
                Ribbon ribbon = new Ribbon(curve, Camera, ColorizeRoad, ribbonParams, road.StartJoint.Get(), road.EndJoint.Get());
                Ribbons.Add(ribbon);

                GameObject roadGo = new GameObject("Road " + i.ToString());
                MeshFilter meshFilter = roadGo.AddComponent<MeshFilter>();
                meshFilter.sharedMesh = ribbon.Mesh;
                MeshRenderer meshRenderer = roadGo.AddComponent<MeshRenderer>();
                meshRenderer.shadowCastingMode = ShadowCastingMode.On;
                meshRenderer.receiveShadows = true;
                meshRenderer.allowOcclusionWhenDynamic = true;
                meshRenderer.staticShadowCaster = false;
                meshRenderer.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion;
                meshRenderer.sharedMaterial = material;
                roadGo.layer = LayerMask.NameToLayer("DisableReflections");

                Transform parent = settings.RoadType switch
                {
                    RoadType.Path => _pathRoadsRoot,
                    RoadType.Ground => _groundRoadsRoot,
                    RoadType.Asphalt => _asphaltRoadsRoot,
                    _ => _roadsRoot
                };
                roadGo.transform.parent = parent;
                roadGo.transform.localPosition = Vector3.zero;
            }

            for (int i = 0; i < Ribbons.Count; i++)
            {
                Ribbons[i].GenerateFullRibbonWithFixedJoints();
                BendToHeightMap(Ribbons[i].Mesh);
            }

            CollectionPool<Dictionary<string, Transform>, KeyValuePair<string, Transform>>.Release(roadRoots);
        }

        // PORTED_RVA: 0x559700c
        private Material GetRoadMaterial(string address)
        {
            if (_roadMaterials.TryGetValue(address, out Material material) && material != null)
            {
                return material;
            }

            material = _parameters.BundleLoader.Get<Material>(address);
            _roadMaterials[address] = material;
            return material;
        }

        // PORTED_RVA: 0x5597270
        private static Color ColorizeRoad(Vector3 pos, Vector3 scale, Vector4 overrideScale)
        {
            Vector3 noise = LocationControllerGeneratorNoise.GetRiggedBillowValueRoads(pos, scale.x, scale.y, scale.z);
            float r = overrideScale.x < 0f ? Mathf.Pow(noise.x, 0.5f) : overrideScale.x;
            float g = overrideScale.y < 0f ? noise.y : overrideScale.y;
            float b = overrideScale.z < 0f ? noise.z : overrideScale.z;
            float a = overrideScale.w < 0f ? 1f - g : overrideScale.w;
            return new Color(r, g, b, a);
        }

        // PORTED_RVA: 0x5597118
        private void BendToHeightMap(Mesh mesh)
        {
            Vector3[] vertices = mesh.vertices;
            Vector2Int gridSize = new Vector2Int(HarMap.width, HarMap.height);
            for (int i = 0; i < vertices.Length; i++)
            {
                int index = Mathf.Clamp(GetNearestIndex1D(vertices[i], _locationSize, gridSize), 0, _heightMap.Length - 1);
                vertices[i].y = _heightMap[index] * HeightToWorldScale;
            }
            mesh.vertices = vertices;
            mesh.RecalculateBounds();
            mesh.RecalculateNormals();
        }

        // PORTED_RVA: 0x5596efc
        private void GenerateBoundaryCurves(RoadType roadType, float offset, Curve curve)
        {
            BumperData bumperData = roadType == RoadType.Asphalt ? _mainBumperData : _minorBumperData;
            _bumperCurves[roadType].AddRange(_splineBoundarySystem.GenerateBoundaries(curve.Points, _bumperZones[roadType], bumperData.CenterRoadOffset + offset));
        }

        // PORTED_RVA: 0x559737c
        private void CreateBumpers(Transform bumperRoot, Transform bumperColliderRoot)
        {
            bumperRoot.Clear();
            foreach (KeyValuePair<RoadType, List<BoundaryCurve>> kvp in _bumperCurves)
            {
                BumperData bumperData = kvp.Key == RoadType.Asphalt ? _mainBumperData : _minorBumperData;
                AdjacentCurveSpawner.InstantiateBumpers(kvp.Value, bumperRoot, bumperData);
            }
        }

        // PORTED_RVA: 0x5595640
        private IAwaiter<GameObject[]> CreateCrossroads()
        {
            _crossroadsCreationAwaiters.Clear();
            _crossroadsInstances.Clear();
            _crossroadsPrefabAddresses.Clear();
            PlacedCrossroads.Clear();

            Dictionary<string, GameObject> prefabs = CollectionPool<Dictionary<string, GameObject>, KeyValuePair<string, GameObject>>.Get();

            for (int i = 0; i < _parameters.Description.EntitySlots.Count; i++)
            {
                EntitySlotDescription slot = _parameters.Description.EntitySlots[i];
                if (slot.Type != EntitySlotDescription.SlotType.Crossroad)
                {
                    continue;
                }

                CrossroadDescription crossroad = _parameters.SettingsDescription.Crossroads[slot.Id];
                string addressable = crossroad.Addressable;
                string maskAddressable = crossroad.MaskAddressable;

                for (int j = 0; j < slot.Positions.Count; j++)
                {
                    Vector3 point = slot.Positions[j];
                    Vector3 position = new Vector3(point.x, 0.012f, point.z);
                    Quaternion rotation = Quaternion.Euler(0f, point.y, 0f);

                    if (!string.IsNullOrEmpty(maskAddressable))
                    {
                        PlacedCrossroads.Add(new PlacedCrossroad(position, rotation, Vector2.one * crossroad.Size, maskAddressable));
                    }

                    if (!prefabs.TryGetValue(addressable, out GameObject prefab))
                    {
                        prefab = _parameters.BundleLoader.Get<GameObject>(addressable);
                        prefabs[addressable] = prefab;
                        _crossroadsPrefabAddresses.Add(addressable);
                    }

                    GameObject instance = Instantiate(prefab, position, rotation, _crossroadsRoot);
                    _crossroadsInstances.Add(instance);
                    _crossroadsCreationAwaiters.Add(CompletedAwaiter.Of(instance));
                }
            }

            CollectionPool<Dictionary<string, GameObject>, KeyValuePair<string, GameObject>>.Release(prefabs);
            return _crossroadsCreationAwaiters.WhenAll();
        }

        // PORTED_RVA: 0x5597fac
        public bool InitGeneratorEditor(LocationStructureDescription description, LocationStructureSettingsDescription settingsDescription, IReadOnlyDictionary<string, MajorMinorPointOfInterestDescription> poiDescriptions, IReadOnlyDictionary<string, UltraMinorPointOfInterestDescription> microPoiDescriptions, Action onComplete, IReadOnlyList<PlacedPoiHeightZones> placedPoiHeightZones, IReadOnlyList<PoiTerrainCompositor.Patch> dynamicPatches)
        {
            BundleLoader bundleLoader = new BundleLoader("generator_controller");
            _parameters = new GeneratorParameters(null, description, settingsDescription, poiDescriptions, microPoiDescriptions, "", SandboxTerrainPreviewMode.None, bundleLoader);
            RandomHeights = new System.Random(description.Seed);
            RandomRoads = new System.Random(description.Seed);
            _chunkSize = _parameters.Description.ChunkSize;
            _terrainSize = Vector2Int.CeilToInt(_parameters.Description.LocationSize);
            _locationSize = _terrainSize * _chunkSize;
            StretchEditorWaterPlane(new Vector2(_locationSize.x, _locationSize.y));

            byte minHeight = GetMinHeight(settingsDescription);
            (HarMap, WaterMap) = BuildHarWaterMaps(minHeight, placedPoiHeightZones, dynamicPatches);
            _heightMap = ProcessHeightJob.GetHeights(HarMap);
            ApplyWaterMapToShaderEditor(WaterMap);
            StartCoroutine(EditorCoroutine(onComplete));
            return true;
        }

        // PORTED_RVA: 0x5595e38
        public (float, float, byte) GetHeightBlurSettings()
        {
            return (_lowBlurFactor, _highBlurFactor, _heightThreshold);
        }

        // PORTED_RVA: 0x5595ea8
        public static byte GetMinHeight(LocationStructureSettingsDescription settingsDescription)
        {
            foreach (HeightLevelDescription heightLevel in settingsDescription.HeightLevels.Values)
            {
                return (byte)(heightLevel.Height + HeightBias);
            }
            return 0;
        }

        // PORTED_RVA: 0x55982ec
        private (Texture2D, Texture2D) BuildHarWaterMaps(byte minHeight, IReadOnlyList<PlacedPoiHeightZones> placedPoiHeightZones, IReadOnlyList<PoiTerrainCompositor.Patch> dynamicPatches)
        {
            Texture2D harMap = BuildHarMap(minHeight, placedPoiHeightZones);
            Texture2D composited = PoiTerrainCompositor.Compose(harMap, _locationSize, dynamicPatches);
            if (composited != harMap)
            {
                DestroyImmediate(harMap);
                harMap = composited;
            }
            Texture2D waterMap = BuildWaterMap(harMap);
            return (harMap, waterMap);
        }

        // PORTED_RVA: 0x55960a8
        private Texture2D BuildHarMap(byte minHeight, IReadOnlyList<PlacedPoiHeightZones> placedPoiHeightZones)
        {
            NativeArray<Color32> heightPixels = RasterizeHeightZones(minHeight, placedPoiHeightZones);
            NativeArray<Color32> avatarPixels = RasterizeAvatarsZones();
            NativeArray<Color32> resourcePixels = RasterizeResourceZones();
            NativeArray<Color32> artDecorPixels = RasterizeArtDecorsZones();

            byte[] blurredHeights = GaussianBlurJob.Blur(heightPixels, _locationSize.x, _locationSize.y, _lowBlurFactor, _highBlurFactor, _heightThreshold);

            Texture2D texture = new Texture2D(_locationSize.x, _locationSize.y, TextureFormat.RGBA32, false);
            NativeArray<Color32> output = texture.GetPixelData<Color32>(0);
            for (int i = 0; i < output.Length; i++)
            {
                output[i] = new Color32(blurredHeights[i], avatarPixels[i].g, resourcePixels[i].b, artDecorPixels[i].r);
            }
            texture.SetPixelData(output, 0, 0);
            texture.Apply();
            return texture;
        }

        // PORTED_RVA: 0x5598d7c
        public Texture2D BuildHarMapEditor(LocationStructureDescription description, LocationStructureSettingsDescription settingsDescription, IReadOnlyList<PlacedPoiHeightZones> placedPoiHeightZones)
        {
            BundleLoader bundleLoader = new BundleLoader("generator_controller");
            _parameters = new GeneratorParameters(null, description, settingsDescription, null, null, "", SandboxTerrainPreviewMode.None, bundleLoader);
            _chunkSize = description.ChunkSize;
            _terrainSize = Vector2Int.CeilToInt(description.LocationSize);
            _locationSize = _terrainSize * _chunkSize;
            return BuildHarMap(GetMinHeight(settingsDescription), placedPoiHeightZones);
        }

        // PORTED_RVA: 0x55984b0
        private IEnumerator EditorCoroutine(Action onComplete)
        {
            TerrainGenerator.Init(
                Camera,
                _heightMap,
                new Vector2Int(_locationSize.x / 10, _locationSize.y / 10),
                _parameters.Description.ChunkResolution,
                10);
            TerrainGenerator.CreateFullMesh();
            onComplete?.Invoke();
            yield return null;
        }

        // PORTED_RVA: 0x5598d64
        private NativeArray<Color32> RasterizeAvatarsZones()
        {
            return RasterizePlacementZones(LsdZoneType.Avatars);
        }

        // PORTED_RVA: 0x5598d6c
        private NativeArray<Color32> RasterizeResourceZones()
        {
            return RasterizePlacementZones(LsdZoneType.Resources);
        }

        // PORTED_RVA: 0x5598d74
        private NativeArray<Color32> RasterizeArtDecorsZones()
        {
            return RasterizePlacementZones(LsdZoneType.ArtDecors);
        }

        // PORTED_RVA: 0x5598fb8
        private NativeArray<Color32> RasterizePlacementZones(LsdZoneType zoneType)
        {
            ZoneRasterizer rasterizer = new ZoneRasterizer(_locationSize, true);

            using (CollectionPool<List<PlacementZoneDescription>, PlacementZoneDescription>.Get(out List<PlacementZoneDescription> filtered))
            {
                foreach (PlacementZoneDescription zone in _parameters.Description.PlacementZones)
                {
                    if (zone.ZoneType == zoneType)
                    {
                        filtered.Add(zone);
                    }
                }

                filtered.Sort(CompareByOrder);

                using (CollectionPool<List<(Color, List<Vector3>)>, (Color, List<Vector3>)>.Get(out List<(Color, List<Vector3>)> shapes))
                {
                    foreach (PlacementZoneDescription zone in filtered)
                    {
                        shapes.Add(CreateShape(zone));
                    }

                    rasterizer.DrawHardShapes(shapes);
                    return rasterizer.Rasterize().GetPixelData<Color32>(0);
                }
            }

            // PORTED_RVA: 0x559abb8
            static int CompareByOrder(PlacementZoneDescription a, PlacementZoneDescription b)
            {
                return a.Order.CompareTo(b.Order);
            }
        }

        // PORTED_RVA: 0x5598538
        private NativeArray<Color32> RasterizeHeightZones(byte minValue, IReadOnlyList<PlacedPoiHeightZones> placedPoiHeightZones)
        {
            ZoneRasterizer rasterizer = new ZoneRasterizer(_locationSize, true, new Color32(minValue, 0, 0, 255));

            using (CollectionPool<List<HeightZoneDescription>, HeightZoneDescription>.Get(out List<HeightZoneDescription> sorted))
            {
                foreach (HeightZoneDescription zone in _parameters.Description.HeightZones)
                {
                    sorted.Add(zone);
                }

                sorted.Sort(CompareHeightZonesByOrderThenStep);

                using (CollectionPool<List<(Color, List<Vector3>)>, (Color, List<Vector3>)>.Get(out List<(Color, List<Vector3>)> shapes))
                {
                    foreach (HeightZoneDescription zone in sorted)
                    {
                        shapes.Add(CreateShape(zone));
                    }

                    AppendPlacedPoiHeightShapes(shapes, placedPoiHeightZones);
                    rasterizer.DrawSmoothShapes(shapes);
                    return rasterizer.Rasterize().GetPixelData<Color32>(0);
                }
            }
        }

        // PORTED_RVA: 0x55999c8
        private static void AppendPlacedPoiHeightShapes(List<(Color, List<Vector3>)> shapes, IReadOnlyList<PlacedPoiHeightZones> placedPoiHeightZones)
        {
            using (CollectionPool<List<HeightZoneDescription>, HeightZoneDescription>.Get(out List<HeightZoneDescription> sorted))
            {
                foreach (PlacedPoiHeightZones placed in placedPoiHeightZones)
                {
                    sorted.Clear();
                    foreach (HeightZoneDescription zone in placed.Zones)
                    {
                        sorted.Add(zone);
                    }

                    sorted.Sort(CompareHeightZonesByOrderThenStep);

                    foreach (HeightZoneDescription zone in sorted)
                    {
                        if (zone.Points.Count > 2)
                        {
                            (Color color, _) = CreateShape(zone);
                            shapes.Add((color, placed.ToWorldPoints(zone)));
                        }
                    }
                }
            }
        }

        // PORTED_RVA: 0x559a3e4
        private static int CompareHeightZonesByOrderThenStep(HeightZoneDescription a, HeightZoneDescription b)
        {
            int cmp = a.Order.CompareTo(b.Order);
            if (cmp == 0)
            {
                return a.HeightStep.CompareTo(b.HeightStep);
            }
            return cmp;
        }

        // PORTED_RVA: 0x55998f8
        private static (Color, List<Vector3>) CreateShape(HeightZoneDescription description)
        {
            float r = (byte)(description.HeightStep + HeightBias) / 255f;
            return (new Color(r, 0f, 0f, 1f), description.Points as List<Vector3>);
        }

        // PORTED_RVA: 0x55997d0
        private static (Color, List<Vector3>) CreateShape(PlacementZoneDescription description)
        {
            Color color = description.ZoneType switch
            {
                LsdZoneType.Avatars => new Color(0f, description.Order / 255f, 0f, 1f),
                LsdZoneType.Resources => new Color(0f, 0f, description.Order / 255f, 1f),
                LsdZoneType.ArtDecors => new Color(description.Order / 255f, 0f, 0f, 1f),
                _ => new Color(0f, 0f, 0f, 1f)
            };
            return (color, description.Points as List<Vector3>);
        }

        // PORTED_RVA: 0x559a448
        public void GenerateBumpersEditor(Transform root, LocationStructureDescription description, LocationStructureSettingsDescription settingsDescription)
        {
            CreateBumpersZones();
            for (int i = 0; i < description.Roads.Count; i++)
            {
                RoadDescription road = description.Roads[i];
                RoadSettingsDescription settings = settingsDescription.RoadSettings[road.RoadSettings];
                Curve curve = CurveFactory.CreateCurve((List<Vector3>)road.Points, CurveType.CatmullRom, road.Density);
                GenerateBoundaryCurves(settings.RoadType, settings.Width, curve);
            }
            CreateBumpers(root, root);
        }

        // PORTED_RVA: 0x5590e80
        public byte[] BuildBlurredCoverageEditor(Texture2D rawCoverage)
        {
            return GaussianBlurJob.Blur(rawCoverage.GetPixelData<Color32>(0), rawCoverage.width, rawCoverage.height, _lowBlurFactor, _highBlurFactor, _heightThreshold);
        }

        // PORTED_RVA: 0x5590cc8
        public Texture2D BuildBlurredHarMapEditor(Texture2D rawData)
        {
            byte[] blurred = GaussianBlurJob.Blur(rawData.GetPixelData<Color32>(0), rawData.width, rawData.height, _lowBlurFactor, _highBlurFactor, _heightThreshold);
            Texture2D result = new Texture2D(rawData.width, rawData.height, TextureFormat.RGBA32, false);
            NativeArray<Color32> pixels = result.GetPixelData<Color32>(0);
            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = new Color32(blurred[i], 0, 0, 255);
            }
            result.SetPixelData(pixels, 0, 0);
            result.Apply();
            return result;
        }

        // PORTED_RVA: 0x559a674
        public void BuildWaterPreviewEditor(Texture2D harMap, Vector2Int sizeChunks, int chunkSize)
        {
            if (harMap == null)
            {
                ResetEditorWaterPlane();
                return;
            }

            StretchEditorWaterPlane(new Vector2(sizeChunks.x * chunkSize, sizeChunks.y * chunkSize));
            WaterMap = BuildWaterMap(harMap);
            ApplyWaterMapToShaderEditor(WaterMap);

            float worldSize = Mathf.Max(sizeChunks.x, sizeChunks.y) * chunkSize;
            Shader.SetGlobalFloat(WorldSizeId, worldSize);
            Shader.SetGlobalFloat(WorldSizeHalfId, worldSize * 0.5f);
        }

        // PORTED_RVA: 0x55983d0
        private void ApplyWaterMapToShaderEditor(Texture2D waterMap)
        {
            if (_waterPrefab == null)
            {
                return;
            }

            Renderer waterRenderer = _waterPrefab.GetComponentInChildren<Renderer>();
            SetWaterMapOnRenderer(waterRenderer, waterMap);
        }
    }
}

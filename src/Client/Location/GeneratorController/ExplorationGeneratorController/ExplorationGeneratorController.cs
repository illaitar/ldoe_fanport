// PORTED_CLASS: Location.GeneratorController.ExplorationGeneratorController.ExplorationGeneratorController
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

namespace Location.GeneratorController.ExplorationGeneratorController
{
    public class ExplorationGeneratorController : GeneratorController
    {
        [Header("Root Objects")]
        [SerializeField]
        private Transform _bumperRoot;

        [SerializeField]
        private Transform _decorRoot;

        [SerializeField]
        private Transform _roadsRoot;

        [SerializeField]
        private Transform _asphaltRoadsRoot;

        [SerializeField]
        private Transform _groundRoadsRoot;

        [SerializeField]
        private Transform _pathRoadsRoot;

        [SerializeField]
        private Transform _crossroadsRoot;

        [Header("Bumpers Settings")]
        [SerializeField]
        private BumperData _mainBumperData;

        [SerializeField]
        private BumperData _minorBumperData;

        [Header("Additiional Settings")]
        [SerializeField]
        private int _screeningMaskOffsetDistance = 2;

        [SerializeField]
        private Texture2D _noiseTexture;

        [SerializeField]
        private float _noisePower = 0.1f;

        private readonly Dictionary<RoadType, List<IList<Vector3>>> _bumperZones = new Dictionary<RoadType, List<IList<Vector3>>>();
        private readonly Dictionary<RoadType, List<BoundaryCurve>> _bumperCurves = new Dictionary<RoadType, List<BoundaryCurve>>();
        private readonly List<GameObject> _crossroadsInstances = new List<GameObject>();
        private readonly HashSet<string> _crossroadsPrefabAddresses = new HashSet<string>();
        private readonly Dictionary<string, Material> _roadMaterials = new Dictionary<string, Material>();
        private NativeArray<bool> _walkableGrid;
        private bool[] _initialWalkableGrid;
        private BitArray _initialHeightMap;
        private SplineBoundarySystem _splineBoundarySystem;
        private readonly List<IAwaiter<GameObject>> _crossroadsCreationAwaiters = new List<IAwaiter<GameObject>>();

        // PORTED_RVA: 0x55a5b74
        public override bool BoundaryOnlyPositiveHeights
        {
            get => false;
        }

        // PORTED_RVA: 0x55a60f4
        public ExplorationGeneratorController()
        {
        }

        // PORTED_RVA: 0x55a2704
        private IEnumerator InitialHeightMapProcess(Vector2Int locationSize, Vector2Int terrainSize, int screeningMargin)
        {
            _walkableGrid = LevelOccupancyUtility.GetLevelOccupancy(terrainSize, 10f, 1f);
            _initialWalkableGrid = _walkableGrid.ToArray();
            Generator.PrepareHeightMap(_walkableGrid, locationSize.x, locationSize.y, 2);
            Generator.PrepareHeightMap(_walkableGrid, locationSize.x, locationSize.y, screeningMargin);
            Generator.DilateEdges(_walkableGrid, locationSize.x, locationSize.y);
            yield return null;
        }

        // PORTED_RVA: 0x55a27bc
        private IEnumerator SecondHeightmapProcess(NativeArray<bool> walkableGrid, Vector2Int locationSize, Vector4 weights)
        {
            NativeArray<Color32> pixels = RasterizeZones(walkableGrid, locationSize, out Texture2D rasterizedTexture);
            _heightMap = GenerateHeightMap(locationSize.x, locationSize.y, walkableGrid, pixels, weights);
            SafeDestroy(rasterizedTexture);

            sbyte[] noise = ConvertTextureNoise(_noiseTexture, locationSize.x, locationSize.y);
            _heightMap = Generator.ApplyRadiantNoise(_heightMap, noise, locationSize.x, locationSize.y, _noisePower);

            Generator.PrepareHeightMap(walkableGrid, locationSize.x, locationSize.y, Generator.locationGeneratorData.lowDecorMargin);
            Generator.DilateEdges(walkableGrid, locationSize.x, locationSize.y);
            walkableGrid.Dispose();

            _heightMap = Generator.HeightSecondPostProcess(_heightMap, locationSize.x, locationSize.y);
            _heightMap = Generator.CrutchHeightPostProcess(_heightMap, locationSize.x, locationSize.y);
            yield return null;
        }

        // PORTED_RVA: 0x55a289c
        private NativeArray<Color32> RasterizeZones(NativeArray<bool> walkableGrid, Vector2Int locationSize, out Texture2D rasterizedTexture)
        {
            List<List<Vector3>> positiveZones = new List<List<Vector3>>();
            List<List<Vector3>> negativeZones = new List<List<Vector3>>();
            List<List<Vector3>> zeroZones = new List<List<Vector3>>();

            IList<SimpleZoneDescription> simpleZones = _parameters.Description.SimpleZones;
            for (int i = 0; i < simpleZones.Count; i++)
            {
                if (simpleZones[i].ZoneType == LsdZoneType.PositiveHeight)
                {
                    positiveZones.Add(new List<Vector3>(simpleZones[i].Points));
                }
                if (simpleZones[i].ZoneType == LsdZoneType.NegativeHeight)
                {
                    negativeZones.Add(new List<Vector3>(simpleZones[i].Points));
                }
                if (simpleZones[i].ZoneType == LsdZoneType.ZeroHeight)
                {
                    zeroZones.Add(new List<Vector3>(simpleZones[i].Points));
                }
            }

            ZoneRasterizer rasterizer = new ZoneRasterizer(locationSize, false);
            rasterizer.DrawPolygonShapes(positiveZones, ZoneRasterizer.ColorChannel.Red);
            rasterizer.DrawPolygonShapes(negativeZones, ZoneRasterizer.ColorChannel.Green);
            rasterizer.DrawPolygonShapes(zeroZones, ZoneRasterizer.ColorChannel.Blue);
            rasterizedTexture = rasterizer.Rasterize();

            NativeArray<Color32> pixels = rasterizedTexture.GetPixelData<Color32>(0);
            for (int i = 0; i < walkableGrid.Length; i++)
            {
                walkableGrid[i] = pixels[i].b != 0 || walkableGrid[i];
            }
            return pixels;
        }

        // PORTED_RVA: 0x55a2f64
        private static sbyte[] ConvertTextureNoise(Texture2D texture, int width, int height)
        {
            sbyte[] result = new sbyte[width * height];
            NativeArray<Color32> pixels = texture.GetPixelData<Color32>(0);
            int texWidth = texture.width;
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    result[x + y * width] = (sbyte)(pixels[x + y * texWidth].r - 128);
                }
            }
            return result;
        }

        // PORTED_RVA: 0x55a3070
        private static sbyte[] GenerateHeightMap(int sizeX, int sizeY, NativeArray<bool> walkableGrid, NativeArray<Color32> pixels, Vector4 weights)
        {
            sbyte[] result = new sbyte[sizeX * sizeY];
            int offsetX = RandomHeights.Next(-2000, 2000);
            int offsetY = RandomHeights.Next(-2000, 2000);

            for (int x = 0; x < sizeX; x++)
            {
                for (int y = 0; y < sizeY; y++)
                {
                    Vector2 noiseA = LocationControllerGeneratorNoise.GetRiggedBillowValue(
                        new Vector3(offsetX + x, 0f, offsetY + y),
                        Vector3.zero,
                        weights.x,
                        Vector3.zero,
                        weights.y);
                    Vector2 noiseB = LocationControllerGeneratorNoise.GetRiggedBillowValue(
                        new Vector3(x - offsetX * 3.1415f, 0f, y - offsetY * 3.1415f),
                        Vector3.zero,
                        weights.z,
                        Vector3.zero,
                        weights.w);

                    int index = x + y * sizeX;
                    float baseHeight = (noiseA.y - 0.25f) * 1.5f + 0.25f + 1f;
                    float combined = (noiseB.x - 0.5f) * 0.1f + baseHeight * baseHeight - 1f;

                    float value;
                    float weight;
                    if (walkableGrid[index])
                    {
                        weight = 0f;
                        value = combined;
                    }
                    else
                    {
                        Color32 pixel = pixels[index];
                        float r = pixel.r / 255f;
                        float g = pixel.g / 255f;
                        weight = r + g;
                        if (weight > 1f)
                        {
                            weight = 1f;
                        }

                        if (weight > 0f)
                        {
                            value = r;
                        }
                        else if (pixel.b / 255f > 0f)
                        {
                            weight = 0f;
                            value = combined;
                        }
                        else
                        {
                            bool left = x != 0 && walkableGrid[index - 1];
                            bool down = y != 0 && walkableGrid[index - sizeX];
                            weight = (left || down) ? 0.5f : 9999f;
                            value = combined;
                        }
                    }

                    float scaled = (value * 255f - 128f) * weight;
                    float clamped = Mathf.Clamp(scaled, -128f, 127f);
                    result[index] = (sbyte)(int)clamped;
                }
            }

            return result;
        }

        // PORTED_RVA: 0x55a33f4
        private static bool HasTrueInRadius(bool[] map, int width, int height, int index, int distance)
        {
            int cy = index / width;
            int cx = index - cy * width;
            int minX = Math.Max(0, cx - distance);
            int maxX = Math.Min(width - 1, cx + distance);
            int minY = Math.Max(0, cy - distance);
            int maxY = Math.Min(height - 1, cy + distance);
            int distSq = distance * distance;

            for (int y = minY; y <= maxY; y++)
            {
                int rowOffset = y * width;
                for (int x = minX; x <= maxX; x++)
                {
                    int dx = x - cx;
                    int dy = y - cy;
                    if (dy * dy + dx * dx <= distSq && map[rowOffset + x])
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        // PORTED_RVA: 0x55a355c
        private static int SlopeInRadius(sbyte[] map, int width, int height, int index, int distance)
        {
            int cy = index / width;
            int cx = index - cy * width;
            int minX = Math.Max(0, cx - distance);
            int maxX = Math.Min(width - 1, cx + distance);
            int minY = Math.Max(0, cy - distance);
            int maxY = Math.Min(height - 1, cy + distance);
            int distSq = distance * distance;
            sbyte minAbs = sbyte.MaxValue;

            for (int y = minY; y <= maxY; y++)
            {
                int rowOffset = y * width;
                for (int x = minX; x <= maxX; x++)
                {
                    int dx = x - cx;
                    int dy = y - cy;
                    if (dy * dy + dx * dx <= distSq)
                    {
                        sbyte val = map[rowOffset + x];
                        if (val != 0)
                        {
                            sbyte absVal = (sbyte)Math.Abs((int)val);
                            if (absVal < minAbs)
                            {
                                minAbs = absVal;
                            }
                        }
                    }
                }
            }

            return minAbs;
        }

        // PORTED_RVA: 0x55a3700
        private void CreateBumpers(Transform bumperRoot, Transform bumperColliderRoot)
        {
            bumperRoot.Clear();
            foreach (KeyValuePair<RoadType, List<BoundaryCurve>> kvp in _bumperCurves)
            {
                BumperData bumperData = kvp.Key == RoadType.Asphalt ? _mainBumperData : _minorBumperData;
                AdjacentCurveSpawner.InstantiateBumpers(kvp.Value, bumperRoot, bumperData);
                GeneratorColliderSystem.CreateBoundaryColliders(kvp.Value, bumperColliderRoot, 0.5f, 5f, 0.7f, 3f, 6f);
            }
        }

        // PORTED_RVA: 0x55a38e4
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

        // PORTED_RVA: 0x55a3f4c
        private void CreateRoads()
        {
            Dictionary<string, Transform> roadRoots = CollectionPool<Dictionary<string, Transform>, KeyValuePair<string, Transform>>.Get();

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
            }

            CollectionPool<Dictionary<string, Transform>, KeyValuePair<string, Transform>>.Release(roadRoots);
        }

        // PORTED_RVA: 0x55a480c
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

        // PORTED_RVA: 0x55a4918
        private static Color ColorizeRoad(Vector3 pos, Vector3 scale, Vector4 overrideScale)
        {
            Vector3 noise = LocationControllerGeneratorNoise.GetRiggedBillowValueRoads(pos, scale.x, scale.y, scale.z);
            float r = overrideScale.x < 0f ? Mathf.Pow(noise.x, 0.5f) : overrideScale.x;
            float g = overrideScale.y < 0f ? noise.y : overrideScale.y;
            float b = overrideScale.z < 0f ? noise.z : overrideScale.z;
            float a = overrideScale.w < 0f ? 1f - g : overrideScale.w;
            return new Color(r, g, b, a);
        }

        // PORTED_RVA: 0x55a46fc
        private void GenerateBoundaryCurves(RoadType roadType, float offset, Curve curve)
        {
            BumperData bumperData = roadType == RoadType.Asphalt ? _mainBumperData : _minorBumperData;
            _bumperCurves[roadType].AddRange(_splineBoundarySystem.GenerateBoundaries(curve.Points, _bumperZones[roadType], bumperData.CenterRoadOffset + offset));
        }

        // PORTED_RVA: 0x55a4a24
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

        // PORTED_RVA: 0x55a521c
        protected override byte[] CreateOrderMap(LsdZoneType zoneType, Vector2Int locationSize, Vector2Int ceilLocationSize, Vector2Int minBound, Vector2Int maxBound)
        {
            LocationStructureDescription description = _parameters.Description;
            byte[] orderMap = new byte[_heightMap.Length];

            for (int i = 0; i < description.PlacementZones.Count; i++)
            {
                if (description.PlacementZones[i].ZoneType != zoneType)
                {
                    continue;
                }

                IList<Vector3> points = description.PlacementZones[i].Points;
                int minX = int.MaxValue;
                int minZ = int.MaxValue;
                int maxX = int.MinValue;
                int maxZ = int.MinValue;

                for (int j = 0; j < points.Count; j++)
                {
                    Vector3 point = points[j];
                    int px = (int)point.x;
                    int pz = (int)point.z;
                    minX = Math.Min(minX, px);
                    minZ = Math.Min(minZ, pz);
                    maxX = Math.Max(maxX, px);
                    maxZ = Math.Max(maxZ, pz);
                }

                for (int x = minX; x <= maxX; x++)
                {
                    int clampedX = Mathf.Clamp(x, minBound.x, maxBound.x);
                    for (int z = minZ; z <= maxZ; z++)
                    {
                        if (SplineBoundarySystem.IsPointInPolygon(new Vector2(x, z), points))
                        {
                            int clampedZ = Mathf.Clamp(z, minBound.y, maxBound.y);
                            int index = GetNearestIndex1D(new Vector2(clampedX, clampedZ), locationSize, ceilLocationSize);
                            byte current = orderMap[index];
                            byte order = description.PlacementZones[i].Order;
                            orderMap[index] = current > order ? current : order;
                        }
                    }
                }
            }

            return orderMap;
        }

        // PORTED_RVA: 0x55a5790
        protected override bool IsValidSpawnPoint(int index, PlacementZoneDescription zone, byte orderValue)
        {
            if (zone.ZoneType != LsdZoneType.Avatars
                && HasTrueInRadius(_initialWalkableGrid, _locationSize.x, _locationSize.y, index, _screeningMaskOffsetDistance))
            {
                return false;
            }
            return _heightMap[index] == 0 && orderValue <= zone.Order;
        }

        // PORTED_RVA: 0x55a5824
        protected override void BeforeStart()
        {
            Ribbons = new List<Ribbon>();
        }

        // PORTED_RVA: 0x55a58a0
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
            _roadMaterials.Clear();
        }

        // PORTED_RVA: 0x55a5a98
        protected override IAwaiter<object> Initialize()
        {
            CreateBumpersZones();
            CreateRoads();
            return CreateCrossroads();
        }

        // PORTED_RVA: 0x55a5ab8
        protected override IEnumerator Finalize(NavMeshSurface surface)
        {
            LocationStructureDescription description = _parameters.Description;
            yield return InitialHeightMapProcess(_locationSize, _terrainSize, description.ScreeningMargin);
            yield return SecondHeightmapProcess(_walkableGrid, _locationSize, description.HeightMapWeights);
            yield return BuildNavMeshFromHeightMap(surface);
            yield return GenerateBoundaryColliders();
            CreateBumpers(_bumperRoot, _colliderRoot);
        }

        // PORTED_RVA: 0x55a5b68
        protected override bool IsWalkableHeight(sbyte height)
        {
            return height == 0;
        }

        // PORTED_RVA: 0x55a5b7c
        public bool InitGeneratorEditor(LocationStructureDescription description, LocationStructureSettingsDescription settingsDescription, IReadOnlyDictionary<string, MajorMinorPointOfInterestDescription> poiDescriptions, IReadOnlyDictionary<string, UltraMinorPointOfInterestDescription> microPoiDescriptions, Action onComplete)
        {
            BundleLoader bundleLoader = new BundleLoader("generator_controller");
            _parameters = new GeneratorParameters(null, description, settingsDescription, poiDescriptions, microPoiDescriptions, "", SandboxTerrainPreviewMode.None, bundleLoader);
            RandomHeights = new System.Random(description.Seed);
            RandomRoads = new System.Random(description.Seed);
            _chunkSize = _parameters.Description.ChunkSize;
            _terrainSize = Vector2Int.CeilToInt(_parameters.Description.LocationSize);
            _locationSize = _terrainSize * _chunkSize;
            StartCoroutine(EditorCoroutine(onComplete));
            return true;
        }

        // PORTED_RVA: 0x55a5e14
        private IEnumerator EditorCoroutine(Action onComplete)
        {
            yield return InitialHeightMapProcess(_locationSize, _terrainSize, _parameters.Description.ScreeningMargin);
            yield return SecondHeightmapProcess(_walkableGrid, _locationSize, _parameters.Description.HeightMapWeights);
            TerrainGenerator.Init(
                Camera,
                _heightMap,
                new Vector2Int(_locationSize.x / 10, _locationSize.y / 10),
                _parameters.Description.ChunkResolution,
                10);
            TerrainGenerator.CreateFullMesh();
            onComplete?.Invoke();
        }

        // PORTED_RVA: 0x55a5ec4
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
    }
}

// PORTED_CLASS: Location.GeneratorController.GeneratorController
using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Game;
using Assets.Core.Game.UI.State;
using Assets.Core.Models.Location;
using Assets.LocationGenerator;
using Framework.Legacy.Core.Awaiter;
using Location.GeneratorController.NavMeshBaking;
using Location.GeneratorController.SwampGeneratorController;
using Models.Unit;
using RoadGenerator;
using Unity.AI.Navigation;
using Unity.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Pool;

namespace Location.GeneratorController
{
    public abstract class GeneratorController : ControllerBase
    {
        [SerializeField]
        protected Transform _colliderRoot;

        protected static System.Random Random;
        protected static System.Random RandomHeights;
        protected static System.Random RandomRoads;

        protected GeneratorParameters _parameters;
        protected sbyte[] _heightMap;
        protected int _chunkSize;
        protected Vector2Int _terrainSize;
        protected Vector2Int _locationSize;

        private LocationNavMeshRebuildHandler _navMeshRebuild;
        private readonly Awaiter<Unit> _creationAwaiter = new Awaiter<Unit>();
        private readonly Awaiter<GeneratorController> _finalizationAwaiter = new Awaiter<GeneratorController>();
        private bool _fullScenePreviewApplied;

        // PORTED_RVA: 0x544d40c
        // PORTED_RVA: 0x544d454
        public static bool FullScenePreviewEnabled { get; set; }

        // PORTED_RVA: 0x544d4a4
        // PORTED_RVA: 0x544d4ac
        [field: SerializeField]
        public Generator Generator { get; private set; }

        // PORTED_RVA: 0x544d4b4
        // PORTED_RVA: 0x544d4bc
        [field: SerializeField]
        public TerrainGenerator TerrainGenerator { get; set; }

        // PORTED_RVA: 0x544d4c4
        // PORTED_RVA: 0x544d4cc
        [field: SerializeField]
        public Camera Camera { get; set; }

        // PORTED_RVA: 0x544d4d4
        // PORTED_RVA: 0x544d4dc
        [field: SerializeField]
        public float RibbonMarkStep { get; private set; } = 0.5f;

        // PORTED_RVA: 0x544d4e4
        // PORTED_RVA: 0x544d4ec
        [field: SerializeField]
        public List<PlacedCrossroad> PlacedCrossroads { get; private set; } = new List<PlacedCrossroad>();

        // PORTED_RVA: 0x544d4f4
        // PORTED_RVA: 0x544d4fc
        [field: SerializeField]
        public List<StateMeshMaterialList> RoadsMaterialStates { get; private set; }

        // PORTED_RVA: 0x544d504
        public sbyte[] HeightMap
        {
            get => _heightMap;
        }

        // PORTED_RVA: 0x544d50c
        public virtual Vector2Int HeightMapSize
        {
            get => _locationSize;
        }

        // PORTED_RVA: 0x544d514
        public virtual bool HasTerrainMeshCollider
        {
            get => false;
        }

        // PORTED_RVA: 0x544d51c
        // PORTED_RVA: 0x544d524
        public List<Ribbon> Ribbons { get; protected set; }

        // PORTED_RVA: 0x544d52c
        public LocationNavMeshStampRegistry NavMeshStampRegistry { get; } = new LocationNavMeshStampRegistry();

        public abstract bool BoundaryOnlyPositiveHeights { get; }

        // PORTED_RVA: 0x5450098
        protected GeneratorController()
        {
        }

        // PORTED_RVA: 0x544d534
        public IAwaiter<Unit> WaitCreation()
        {
            return _creationAwaiter;
        }

        protected abstract void BeforeStart();

        // PORTED_RVA: 0x544d53c
        private void Start()
        {
            Camera = GameObject.Find("GameCamera").GetComponent<Camera>();
            BeforeStart();
            _creationAwaiter.Complete(Unit.unit);
        }

        protected abstract void BeforeDestroy();

        // PORTED_RVA: 0x544d5fc
        private void OnDestroy()
        {
            Dispose();
        }

        // PORTED_RVA: 0x544d608
        public override void Dispose()
        {
            CallDisposed();
            _navMeshRebuild?.Dispose();
            _parameters.BundleLoader.ReleaseAll();
            LevelOccupancyUtility.DisposeAll();
            GeneratorColliderSystem.ClearGenerated();
            if (Ribbons != null)
            {
                foreach (Ribbon ribbon in Ribbons)
                {
                    ribbon?.Dispose();
                }
                Ribbons.Clear();
            }
            SafeDestroy(TerrainGenerator);
            BeforeDestroy();
        }

        protected abstract IAwaiter<object> Initialize();

        // PORTED_RVA: 0x544d808
        public async IAwaiter<object> InitGenerator(GeneratorParameters parameters)
        {
            _parameters = parameters;
            RandomHeights = new System.Random(parameters.Description.Seed);
            RandomRoads = new System.Random(parameters.Description.Seed);
            _chunkSize = _parameters.Description.ChunkSize;
            _terrainSize = Vector2Int.CeilToInt(_parameters.Description.LocationSize);
            _locationSize = _terrainSize * _chunkSize;
            _navMeshRebuild = new LocationNavMeshRebuildHandler(NavMeshStampRegistry);
            object result = await Initialize();
            CallInited();
            return result;
        }

        protected abstract IEnumerator Finalize(NavMeshSurface surface);

        protected abstract bool IsWalkableHeight(sbyte height);

        // PORTED_RVA: 0x544d908
        public bool IsNonPlayableHeight(sbyte height)
        {
            return BoundaryOnlyPositiveHeights ? height > 0 : height != 0;
        }

        // PORTED_RVA: 0x544d94c
        protected IEnumerator GenerateBoundaryColliders()
        {
            GeneratorColliderSystem.Generate(
                _heightMap,
                _locationSize.x,
                _locationSize.y,
                _colliderRoot,
                new Vector3(-_locationSize.x * 0.5f, 0f, -_locationSize.y * 0.5f),
                BoundaryOnlyPositiveHeights,
                20,
                5f,
                0.2f,
                4);
            yield return null;
        }

        // PORTED_RVA: 0x544d9e0
        protected IEnumerator BuildNavMeshFromHeightMap(NavMeshSurface surface)
        {
            NativeArray<bool> walkableGrid = BuildWalkableGrid();
            NativeArray<bool> carveGrid = BuildCarveGrid();
            try
            {
                yield return BuildNavMeshFromWalkableGrid(
                    surface,
                    walkableGrid,
                    carveGrid,
                    _locationSize.x,
                    _locationSize.y,
                    1f,
                    new Vector3(-_locationSize.x * 0.5f, 0f, -_locationSize.y * 0.5f));
            }
            finally
            {
                if (walkableGrid.IsCreated)
                {
                    walkableGrid.Dispose();
                }
                if (carveGrid.IsCreated)
                {
                    carveGrid.Dispose();
                }
            }
        }

        // PORTED_RVA: 0x544da90
        private NativeArray<bool> BuildWalkableGrid()
        {
            NativeArray<bool> grid = new NativeArray<bool>(_heightMap.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
            Span<bool> span = grid.AsSpan();
            for (int i = 0; i < _heightMap.Length; i++)
            {
                span[i] = IsWalkableHeight(_heightMap[i]);
            }
            return grid;
        }

        // PORTED_RVA: 0x544db8c
        private NativeArray<bool> BuildCarveGrid()
        {
            NativeArray<bool> grid = new NativeArray<bool>(_heightMap.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
            Span<bool> span = grid.AsSpan();
            for (int i = 0; i < _heightMap.Length; i++)
            {
                span[i] = IsNonPlayableHeight(_heightMap[i]);
            }
            return grid;
        }

        // PORTED_RVA: 0x544dcac
        public NavMeshData BuildNavMeshPreviewData(IReadOnlyList<PrefabNavMeshBaker> sceneBakers = default)
        {
            if (_locationSize.x * _locationSize.y != _heightMap.Length)
            {
                return null;
            }

            NativeArray<bool> walkableGrid = BuildWalkableGrid();
            NativeArray<bool> carveGrid = BuildCarveGrid();
            LocationNavMeshStampRegistry registry = new LocationNavMeshStampRegistry();
            if (sceneBakers != null)
            {
                for (int i = 0; i < sceneBakers.Count; i++)
                {
                    registry.Register(sceneBakers[i]);
                }
            }

            using (CollectionPool<List<NavMeshBuildSource>, NavMeshBuildSource>.Get(out List<NavMeshBuildSource> additionalSources))
            using (CollectionPool<List<Mesh>, Mesh>.Get(out List<Mesh> temporaryMeshes))
            {
                Mesh unitQuad = NavMeshBakeAlgorithm.CreateUnitQuadMesh();
                try
                {
                    additionalSources.Clear();
                    temporaryMeshes.Clear();
                    PrefabNavMeshStampBuilder.BuildSources(registry, additionalSources, temporaryMeshes, unitQuad);
                    NavMeshBuildSettings settings = NavMeshBakeAlgorithm.ResolveAgentBuildSettings(null, NavMeshBakeAlgorithm.DefaultAgentTypeId);
                    return NavMeshBakeAlgorithm.BuildNavMeshData(
                        walkableGrid,
                        carveGrid,
                        _locationSize.x,
                        _locationSize.y,
                        1f,
                        new Vector3(-_locationSize.x * 0.5f, 0f, -_locationSize.y * 0.5f),
                        settings,
                        additionalSources,
                        unitQuad);
                }
                finally
                {
                    PrefabNavMeshStampBuilder.DestroyTemporaryMeshes(temporaryMeshes);
                    SafeDestroy(unitQuad);
                    if (walkableGrid.IsCreated)
                    {
                        walkableGrid.Dispose();
                    }
                    if (carveGrid.IsCreated)
                    {
                        carveGrid.Dispose();
                    }
                }
            }
        }

        // PORTED_RVA: 0x544e254
        public IAwaiter<GeneratorController> FinalizeGenerator(NavMeshSurface surface)
        {
            StartCoroutine(FinalizationCoroutine(surface));
            return _finalizationAwaiter;
        }

        // PORTED_RVA: 0x544e27c
        private IEnumerator FinalizationCoroutine(NavMeshSurface surface)
        {
            yield return Finalize(surface);
            TerrainGenerator.Init(
                Camera,
                _heightMap,
                new Vector2Int(_locationSize.x / 10, _locationSize.y / 10),
                _parameters.Description.ChunkResolution,
                10);
            _finalizationAwaiter.Complete(this);
        }

        // PORTED_RVA: 0x544e32c
        public void TryToApplyFullScenePreview()
        {
            if (_fullScenePreviewApplied || !FullScenePreviewEnabled)
            {
                return;
            }
            _fullScenePreviewApplied = true;
            StartCoroutine(ApplyFullScenePreviewDeferred());
        }

        // PORTED_RVA: 0x544e3ac
        private IEnumerator ApplyFullScenePreviewDeferred()
        {
            yield return null;
            if (TerrainGenerator != null)
            {
                TerrainGenerator.CreateFullMesh();
            }
            OnFullScenePreviewApplied();
        }

        // PORTED_RVA: 0x544e440
        protected virtual void OnFullScenePreviewApplied()
        {
        }

        // PORTED_RVA: 0x544e444
        public static void StaticReset()
        {
            Random = null;
            RandomHeights = null;
            RandomRoads = null;
        }

        // PORTED_RVA: 0x544e4cc
        public static Vector3 GetPositionFromIndex(int index, Vector2Int worldSize, Vector2Int gridSize)
        {
            int y = index / gridSize.x;
            int x = index - y * gridSize.x;
            float px = ((x + 0.5f) / gridSize.x - 0.5f) * worldSize.x;
            float pz = ((y + 0.5f) / gridSize.y - 0.5f) * worldSize.y;
            return new Vector3(px, 0f, pz);
        }

        // PORTED_RVA: 0x544e524
        protected IEnumerator BuildNavMeshFromWalkableGrid(NavMeshSurface surface, NativeArray<bool> walkableGrid, NativeArray<bool> carveGrid, int width, int height, float cellScale, Vector3 worldOffset)
        {
            ApplyNavMeshFromWalkableGrid(surface, walkableGrid, carveGrid, width, height, cellScale, worldOffset);
            yield return null;
        }

        // PORTED_RVA: 0x544e638
        private void ApplyNavMeshFromWalkableGrid(NavMeshSurface surface, NativeArray<bool> walkableGrid, NativeArray<bool> carveGrid, int width, int height, float cellScale, Vector3 worldOffset)
        {
            _navMeshRebuild.CaptureBaseSurface(walkableGrid, carveGrid, width, height, cellScale, worldOffset);

            using (CollectionPool<List<NavMeshBuildSource>, NavMeshBuildSource>.Get(out List<NavMeshBuildSource> additionalSources))
            using (CollectionPool<List<Mesh>, Mesh>.Get(out List<Mesh> temporaryMeshes))
            {
                Mesh unitQuad = NavMeshBakeAlgorithm.CreateUnitQuadMesh();
                try
                {
                    additionalSources.Clear();
                    temporaryMeshes.Clear();
                    PrefabNavMeshStampBuilder.BuildSources(NavMeshStampRegistry, additionalSources, temporaryMeshes, unitQuad);
                    NavMeshBakeAlgorithm.Bake(surface, walkableGrid, carveGrid, width, height, cellScale, worldOffset, additionalSources, unitQuad);
                }
                finally
                {
                    PrefabNavMeshStampBuilder.DestroyTemporaryMeshes(temporaryMeshes);
                    SafeDestroy(unitQuad);
                }
            }
        }

        // PORTED_RVA: 0x544ea28
        public void RebuildNavMesh(NavMeshSurface surface)
        {
            _navMeshRebuild.Request(surface);
        }

        // PORTED_RVA: 0x5440388
        public static void SafeDestroy(UnityEngine.Object obj)
        {
            if (Application.isPlaying)
            {
                Destroy(obj);
            }
            else
            {
                DestroyImmediate(obj);
            }
        }

        // PORTED_RVA: 0x544ea40
        public PooledObject<List<SpawnDataPoint>> GetZonePoints(out IReadOnlyList<SpawnDataPoint> result, LsdPlacementZone filterMask = (LsdPlacementZone)7, IReadOnlyList<PointOfInterestPlacement> dynamicPoiPlacements = default)
        {
            LocationStructureDescription description = _parameters.Description;
            Vector2Int locationSize = new Vector2Int(
                (int)description.LocationSize.x * description.ChunkSize,
                (int)description.LocationSize.y * description.ChunkSize);
            Vector2Int minBound = new Vector2Int(1 - locationSize.x / 2, 1 - locationSize.y / 2);
            Vector2Int maxBound = new Vector2Int(locationSize.x / 2 - 1, locationSize.y / 2 - 1);
            Vector2Int ceilLocationSize = Vector2Int.CeilToInt(locationSize);

            PooledObject<List<SpawnDataPoint>> pooled = CollectionPool<List<SpawnDataPoint>, SpawnDataPoint>.Get(out List<SpawnDataPoint> points);
            List<BoundingCircle> circles = CollectionPool<List<BoundingCircle>, BoundingCircle>.Get();
            List<BoundingRect> rects = CollectionPool<List<BoundingRect>, BoundingRect>.Get();

            PopulateMaskingShapes(circles, rects);
            AddDynamicPoiCircles(circles, dynamicPoiPlacements);

            ZoneSpawnPlacer placer = new ZoneSpawnPlacer(
                description.Seed,
                description.PlacementZones,
                locationSize,
                ceilLocationSize,
                minBound,
                maxBound,
                circles,
                rects,
                IsValidSpawnPoint,
                GetSpawnPosition);

            bool wantAvatars = (filterMask & LsdPlacementZone.Avatars) != 0;
            bool wantResources = (filterMask & LsdPlacementZone.Resources) != 0;
            bool wantArtDecors = (filterMask & LsdPlacementZone.ArtDecors) != 0;

            if (wantAvatars || wantResources || wantArtDecors)
            {
                byte[] orderMap = CreateOrderMap(LsdZoneType.Avatars, locationSize, ceilLocationSize, minBound, maxBound);
                int startIndex = points.Count;
                placer.AppendZonePoints(LsdZoneType.Avatars, orderMap, points);
                AddMaskingCircles(circles, points, startIndex);
                if (!wantAvatars)
                {
                    points.RemoveRange(startIndex, points.Count - startIndex);
                }
            }

            if (wantResources || wantArtDecors)
            {
                byte[] orderMap = CreateOrderMap(LsdZoneType.Resources, locationSize, ceilLocationSize, minBound, maxBound);
                int startIndex = points.Count;
                placer.AppendZonePoints(LsdZoneType.Resources, orderMap, points);
                AddMaskingCircles(circles, points, startIndex);
                if (!wantResources)
                {
                    points.RemoveRange(startIndex, points.Count - startIndex);
                }
            }

            if (wantArtDecors)
            {
                byte[] orderMap = CreateOrderMap(LsdZoneType.ArtDecors, locationSize, ceilLocationSize, minBound, maxBound);
                placer.AppendZonePoints(LsdZoneType.ArtDecors, orderMap, points);
            }

            CollectionPool<List<BoundingCircle>, BoundingCircle>.Release(circles);
            CollectionPool<List<BoundingRect>, BoundingRect>.Release(rects);
            result = points;
            return pooled;
        }

        protected abstract byte[] CreateOrderMap(LsdZoneType zoneType, Vector2Int locationSize, Vector2Int ceilLocationSize, Vector2Int minBound, Vector2Int maxBound);

        protected abstract bool IsValidSpawnPoint(int index, PlacementZoneDescription zone, byte orderValue);

        // PORTED_RVA: 0x544fe78
        protected virtual Vector3 GetSpawnPosition(Vector3 originalPoint, int heightMapIndex)
        {
            return originalPoint;
        }

        // PORTED_RVA: 0x544ef88
        private void PopulateMaskingShapes(List<BoundingCircle> circles, List<BoundingRect> rects)
        {
            foreach (EntitySlotDescription slot in _parameters.Description.EntitySlots)
            {
                if (slot.Type == EntitySlotDescription.SlotType.Poi)
                {
                    MajorMinorPointOfInterestDescription poi = _parameters.PoiDescriptions[slot.Id];
                    if (poi.ExcludePlacementByBoundingCircle)
                    {
                        foreach (Vector3 pos in slot.Positions)
                        {
                            Vector3 offset = Quaternion.Euler(0f, pos.y, 0f) * poi.BoundingCircle.Origin;
                            circles.Add(new BoundingCircle(new Vector3(pos.x + offset.x, 0f, pos.z + offset.z), poi.BoundingCircle.Radius));
                        }
                    }
                }
                else if (slot.Type == EntitySlotDescription.SlotType.MicroPoi)
                {
                    UltraMinorPointOfInterestDescription microPoi = _parameters.MicroPoiDescriptions[slot.Id];
                    UltraMinorPointOfInterestDescription.Rect rect = microPoi.BoundingRect;
                    foreach (Vector3 pos in slot.Positions)
                    {
                        Vector3 offset = Quaternion.Euler(0f, pos.y, 0f) * new Vector3(rect.Origin.x, 0f, rect.Origin.z);
                        Quaternion rotation = Quaternion.Euler(0f, rect.Origin.y + pos.y, 0f);
                        rects.Add(new BoundingRect(
                            new Vector3(pos.x + offset.x, offset.y, pos.z + offset.z),
                            new Vector2(rect.Width, rect.Height),
                            rotation));
                    }
                }
            }
        }

        // PORTED_RVA: 0x544fa7c
        private void AddDynamicPoiCircles(List<BoundingCircle> circles, IReadOnlyList<PointOfInterestPlacement> placements)
        {
            if (placements == null)
            {
                return;
            }

            for (int i = 0; i < placements.Count; i++)
            {
                PointOfInterestPlacement placement = placements[i];
                if (_parameters.PoiDescriptions.TryGetValue(placement.PoiId, out MajorMinorPointOfInterestDescription poi)
                    && poi.ExcludePlacementByBoundingCircle)
                {
                    Vector3 offset = Quaternion.Euler(0f, placement.Rotation, 0f) * poi.BoundingCircle.Origin;
                    circles.Add(new BoundingCircle(
                        new Vector3(placement.Position.x + offset.x, 0f, placement.Position.y + offset.z),
                        poi.BoundingCircle.Radius));
                }
            }
        }

        // PORTED_RVA: 0x544fd54
        private static void AddMaskingCircles(List<BoundingCircle> circles, List<SpawnDataPoint> points, int fromIndex)
        {
            for (int i = fromIndex; i < points.Count; i++)
            {
                circles.Add(new BoundingCircle(points[i].Position, 1f));
            }
        }

        // PORTED_RVA: 0x544fe8c
        protected static int GetNearestIndex1D(Vector3 position, Vector2 worldSize, Vector2Int gridSize)
        {
            return GetNearestIndex1D(new Vector2(position.x / worldSize.x + 0.5f, position.z / worldSize.y + 0.5f), gridSize);
        }

        // PORTED_RVA: 0x544ff74
        protected static int GetNearestIndex1D(Vector2 position, Vector2 worldSize, Vector2Int gridSize)
        {
            return GetNearestIndex1D(new Vector2(position.x / worldSize.x, position.y / worldSize.y) + Vector2.one * 0.5f, gridSize);
        }

        // PORTED_RVA: 0x544fea4
        private static int GetNearestIndex1D(Vector2 position, Vector2Int gridSize)
        {
            int x = Mathf.FloorToInt(position.x * gridSize.x);
            int y = Mathf.FloorToInt(position.y * gridSize.y);
            return x + y * gridSize.x;
        }

        // PORTED_RVA: 0x5450000
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            FullScenePreviewEnabled = false;
            Random = null;
            RandomHeights = null;
            RandomRoads = null;
        }
    }
}

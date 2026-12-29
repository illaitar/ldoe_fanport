using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Location.Generation;
using Assets.Core.Game.Battle.Location.Generation.LocationTerrain;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Location;
using Assets.Core.Models.ResourceObjects;
using Assets.Core.Models.ResourceObjects.Views;
using Client.Core.OpenWorld;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.AI;
using UnityEngine.Rendering;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Assets.Core.Game.OpenWorld
{
    /// <summary>
    /// True single-scene seamless Open World chunk streamer inside Battle.unity.
    /// Keeps the entry cell at world (0,0,0) and streams a live sliding 3x3 grid of surrounding
    /// 64x64 world cells using real LDOE terrain/grass shaders, REAL interactive choppable/mineable
    /// LDOE trees/rocks/ores/berries/logs loaded via Addressables ResourceObjectViews,
    /// staggered live LDOE enemies/animals, physical impassable barriers, continuous ground collision,
    /// and async 3x3 NavMesh expansion with ZERO scene reloads, ZERO teleports, and ZERO crossing stutter.
    /// </summary>
    public sealed class OpenWorldSeamlessStreamer : MonoBehaviour
    {
        private struct ResourcePrefabEntry
        {
            public string ResourceId;
            public ResourceObjectDescription Desc;
            public ResourceObjectView View;
            public GameObject Prefab;
        }

        private struct SpawnedResourcePair
        {
            public ResourceObjectModel Model;
            public LocationResourceController View;
            public Action<int, int> AmountHandler;
        }

        private struct PendingMobSpawn
        {
            public GridCoord Coord;
            public string AvatarId;
            public Vector3 WorldPos;
            public float YawDeg;
            public string Uid;
        }

        private sealed class StreamedCellEntry
        {
            public GridCoord Coord;
            public CellBlueprint Blueprint;
            public Vector3 WorldCenter;
            public GameObject Root;
            public MeshRenderer GroundRenderer;
            public readonly List<Mesh> OwnedMeshes = new List<Mesh>();
            public readonly List<SpawnedResourcePair> SpawnedResources = new List<SpawnedResourcePair>();
            public readonly List<CharacterModel> SpawnedMobs = new List<CharacterModel>();
            public bool ResourcesPopulated;
            public bool MobsEnqueued;
            public bool PendingUnload;
        }

        private OpenWorldRuntime _runtime;
        private BattleController _activeBattle;
        private GameObject _streamRoot;
        private GameObject _continuousGroundObj;
        private Material _fallbackChunkMat;
        private Material _barrierRockMat;
        private Material _barrierWinterRockMat;
        private Material _barrierWallMat;
        private Material _barrierOceanMat;
        private Material _barrierSwampWaterMat;
        private Material _groundMat;
        private Material _grassMat;

        private readonly Dictionary<BiomeType, Material> _biomeGroundMats = new Dictionary<BiomeType, Material>();
        private readonly List<AsyncOperationHandle<Texture2D>> _loadedTextureHandles = new List<AsyncOperationHandle<Texture2D>>();
        private readonly Dictionary<string, List<ResourcePrefabEntry>> _resourcePrefabs = new Dictionary<string, List<ResourcePrefabEntry>>(StringComparer.Ordinal);
        private readonly List<AsyncOperationHandle<GameObject>> _loadedPrefabHandles = new List<AsyncOperationHandle<GameObject>>();
        private readonly Dictionary<GridCoord, StreamedCellEntry> _streamedCells = new Dictionary<GridCoord, StreamedCellEntry>();
        private readonly Queue<GridCoord> _buildQueue = new Queue<GridCoord>();
        private readonly HashSet<GridCoord> _queuedSet = new HashSet<GridCoord>();
        private readonly Queue<StreamedCellEntry> _resourcePopulateQueue = new Queue<StreamedCellEntry>();
        private readonly Queue<PendingMobSpawn> _mobSpawnQueue = new Queue<PendingMobSpawn>();
        private readonly Queue<StreamedCellEntry> _unloadQueue = new Queue<StreamedCellEntry>();

        private NavMeshData _expandedNavMeshData;
        private NavMeshDataInstance _expandedNavMeshInstance;
        private Coroutine _preloadCoroutine;
        private Coroutine _workerCoroutine;
        private Coroutine _navMeshCoroutine;
        private bool _prefabsReady;
        private float _lastAsyncNavMeshMs;
        private float _lastCrossingMs;
        private int _seamlessCellCrossings;
        private float _lastBarrierNotifyTime = -10f;

        public GridCoord OriginCell { get; private set; }
        public float CellSpanX { get; private set; } = 80f;
        public float CellSpanZ { get; private set; } = 80f;
        public bool IsActiveInBattle => _activeBattle != null && _streamRoot != null;
        public int ActiveNeighborCount => _streamedCells.Count;
        public int ActiveStreamedResourceCount
        {
            get
            {
                int total = 0;
                foreach (StreamedCellEntry e in _streamedCells.Values)
                {
                    if (!e.PendingUnload) total += e.SpawnedResources.Count;
                }
                return total;
            }
        }
        public float LastAsyncNavMeshMs => _lastAsyncNavMeshMs;
        public float LastCrossingMs => _lastCrossingMs;
        public int SeamlessInPlaceShifts => _seamlessCellCrossings;

        public void Init(OpenWorldRuntime runtime)
        {
            _runtime = runtime;
            _runtime.OnBattleEnteredExt += OnBattleEntered;
            _runtime.OnBattleDisposingExt += OnBattleDisposing;

            Shader shader = Shader.Find("Hidden/Internal-Colored") ?? Shader.Find("Sprites/Default");
            _fallbackChunkMat = new Material(shader);
            _fallbackChunkMat.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
            _fallbackChunkMat.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
            _fallbackChunkMat.SetInt("_Cull", (int)CullMode.Back);
            _fallbackChunkMat.SetInt("_ZWrite", 1);

            Shader litShader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Universal Render Pipeline/Simple Lit") ?? shader;
            _barrierRockMat = CreateBarrierLitMaterial(litShader, new Color(0.39f, 0.37f, 0.34f, 1f), 0.18f);
            _barrierWinterRockMat = CreateBarrierLitMaterial(litShader, new Color(0.68f, 0.74f, 0.80f, 1f), 0.25f);
            _barrierWallMat = CreateBarrierLitMaterial(litShader, new Color(0.50f, 0.51f, 0.53f, 1f), 0.12f);
            _barrierOceanMat = CreateBarrierLitMaterial(litShader, new Color(0.11f, 0.34f, 0.50f, 1f), 0.72f);
            _barrierSwampWaterMat = CreateBarrierLitMaterial(litShader, new Color(0.19f, 0.28f, 0.17f, 1f), 0.55f);
        }

        private static Material CreateBarrierLitMaterial(Shader s, Color color, float smoothness)
        {
            Material m = new Material(s);
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", color);
            else if (m.HasProperty("_Color")) m.SetColor("_Color", color);
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smoothness);
            if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", 0f);
            return m;
        }

        public Vector3 CellToBattleWorld(GridCoord c)
        {
            return new Vector3((c.X - OriginCell.X) * CellSpanX, 0f, (c.Y - OriginCell.Y) * CellSpanZ);
        }

        public GridCoord BattleWorldToCell(Vector3 pos)
        {
            int dx = Mathf.RoundToInt(pos.x / CellSpanX);
            int dy = Mathf.RoundToInt(pos.z / CellSpanZ);
            return new GridCoord(OriginCell.X + dx, OriginCell.Y + dy);
        }

        private void OnBattleEntered(BattleController battle)
        {
            ClearAllStreamed();
            if (_runtime?.Session == null || battle?.Location?.Description == null) return;
            if (_runtime.Manager.Player.GlobalMapMovement.CurrentLevel > 0) return;

            _activeBattle = battle;
            OriginCell = _runtime.Session.ActiveCell;

            LocationDescription desc = battle.Location.Description;
            CellSpanX = Mathf.Max(60f, desc.ChunksCountX * desc.ChunkScale);
            CellSpanZ = Mathf.Max(60f, desc.ChunksCountZ * desc.ChunkScale);

            _groundMat = battle.LocationController?.Generator?.Terrain?.GroundMaterial;
            _grassMat = battle.LocationController?.Generator?.Terrain?.GrassMaterial;

            _streamRoot = new GameObject("OpenWorldSeamlessRoot");
            CreateContinuousGroundCollider(CellToBattleWorld(OriginCell));

            Enqueue3x3Around(OriginCell);
            _preloadCoroutine = StartCoroutine(PreloadBiomeResourcePrefabsRoutine());
            _workerCoroutine = StartCoroutine(StreamWorkerRoutine());
            RestartAsyncNavMesh(OriginCell);

            Debug.Log($"[OpenWorldSeamless] Single-scene world ready origin={OriginCell} span={CellSpanX:F0}x{CellSpanZ:F0} groundMat={(_groundMat != null)}");
        }

        private void OnBattleDisposing(BattleController battle)
        {
            if (_activeBattle == battle)
            {
                ClearAllStreamed();
            }
        }

        private void Update()
        {
            if (!IsActiveInBattle || _runtime?.Session == null) return;
            if (_activeBattle.Character == null || _activeBattle.Location == null) return;
            if (_runtime.Manager?.Player?.GlobalMapMovement?.CurrentLevel > 0) return;
            if (_activeBattle.Character.Stats["health"].GetAmount() <= 0.0) return;

            GridCoord activeCell = _runtime.Session.ActiveCell;
            Vector3 activeCenter = CellToBattleWorld(activeCell);
            Vector3 pos = _activeBattle.Character.Position;
            float halfX = CellSpanX * 0.5f;
            float halfZ = CellSpanZ * 0.5f;
            float localX = pos.x - activeCenter.x;
            float localZ = pos.z - activeCenter.z;

            TravelCapabilities caps = _runtime.GetTravelCapabilities();

            // 1. Clamp ONLY along truly impassable borders (mountains, concrete wall, ocean, world edge)
            float clampInset = 2.0f;
            Vector3 clamped = pos;
            bool clampedAny = false;
            string blockedReason = null;

            if (localX > halfX - clampInset && !GridPathfinder.CanEnterCell(_runtime.Session.World, _runtime.Session.Meta, activeCell.Step(GridDirection.East), caps, out string eastReason))
            {
                clamped.x = activeCenter.x + halfX - clampInset;
                clampedAny = true;
                blockedReason = eastReason;
            }
            else if (localX < -(halfX - clampInset) && !GridPathfinder.CanEnterCell(_runtime.Session.World, _runtime.Session.Meta, activeCell.Step(GridDirection.West), caps, out string westReason))
            {
                clamped.x = activeCenter.x - (halfX - clampInset);
                clampedAny = true;
                blockedReason = westReason;
            }

            if (localZ > halfZ - clampInset && !GridPathfinder.CanEnterCell(_runtime.Session.World, _runtime.Session.Meta, activeCell.Step(GridDirection.North), caps, out string northReason))
            {
                clamped.z = activeCenter.z + halfZ - clampInset;
                clampedAny = true;
                blockedReason = northReason;
            }
            else if (localZ < -(halfZ - clampInset) && !GridPathfinder.CanEnterCell(_runtime.Session.World, _runtime.Session.Meta, activeCell.Step(GridDirection.South), caps, out string southReason))
            {
                clamped.z = activeCenter.z - (halfZ - clampInset);
                clampedAny = true;
                blockedReason = southReason;
            }

            if (clampedAny)
            {
                if (_activeBattle.Characters != null && _activeBattle.Characters.TryGetValue(_activeBattle.Character, out var chCtrl) && chCtrl != null)
                {
                    chCtrl.CharacterContainer.Transfrom.position = clamped;
                }
                _activeBattle.Character.SetCustomPosition(clamped);
                ShowThrottledBarrierNotify(blockedReason);
                return;
            }

            // 2. Seamless border crossing into passable neighbor cell (with 1.5m hysteresis -> zero ping-pong!)
            const float crossMargin = 1.5f;
            GridCoord nextCell = activeCell;
            if (localX > halfX + crossMargin) nextCell = activeCell.Step(GridDirection.East);
            else if (localX < -(halfX + crossMargin)) nextCell = activeCell.Step(GridDirection.West);
            else if (localZ > halfZ + crossMargin) nextCell = activeCell.Step(GridDirection.North);
            else if (localZ < -(halfZ + crossMargin)) nextCell = activeCell.Step(GridDirection.South);

            if (nextCell != activeCell && nextCell.IsValid)
            {
                if (GridPathfinder.CanEnterCell(_runtime.Session.World, _runtime.Session.Meta, nextCell, caps, out string reason))
                {
                    HandleSeamlessCellCrossing(activeCell, nextCell);
                }
                else
                {
                    ShowThrottledBarrierNotify(reason);
                }
            }
        }

        private void HandleSeamlessCellCrossing(GridCoord prevCell, GridCoord nextCell)
        {
            float t0 = Time.realtimeSinceStartup;
            _seamlessCellCrossings++;
            Vector3 nextCenter = CellToBattleWorld(nextCell);

            if (_continuousGroundObj != null)
            {
                _continuousGroundObj.transform.position = nextCenter;
            }

            // ZERO synchronous disk I/O! In-memory update + debounced background save!
            _runtime.OnSeamlessCellWalked(_activeBattle, prevCell, nextCell, nextCenter);

            // Queue ambient wild enemies lazily (spawned 1 every 3 frames in worker coroutine -> zero hitch!)
            if (_streamedCells.TryGetValue(nextCell, out StreamedCellEntry enteredEntry)
                && !enteredEntry.MobsEnqueued)
            {
                enteredEntry.MobsEnqueued = true;
                CellBlueprint nextBp = _runtime.Session.World.GetCell(nextCell);
                if (nextBp.Barrier == BarrierType.None)
                {
                    EnqueueAmbientWildEnemies(nextBp, nextCenter);
                }
            }

            // Queue far cells for staggered background cleanup & enqueue newly adjacent horizon cells
            ScheduleUnloadOutside3x3(nextCell);
            Enqueue3x3Around(nextCell);
            RestartAsyncNavMesh(nextCell);

            _lastCrossingMs = (Time.realtimeSinceStartup - t0) * 1000f;
            Debug.Log($"[OpenWorldSeamless] Seamless crossing #{_seamlessCellCrossings}: {prevCell} -> {nextCell} frameMs={_lastCrossingMs:F2}ms streamed={_streamedCells.Count} resources={ActiveStreamedResourceCount}");
        }

        private void ShowThrottledBarrierNotify(string reason)
        {
            if (string.IsNullOrEmpty(reason)) return;
            if (Time.unscaledTime - _lastBarrierNotifyTime < 3.0f) return;
            _lastBarrierNotifyTime = Time.unscaledTime;
            _runtime?.ShowNativeNotification(reason, OpenWorldToastKind.Barrier);
        }

        private void CreateContinuousGroundCollider(Vector3 center)
        {
            _continuousGroundObj = new GameObject("OpenWorldContinuousGround");
            _continuousGroundObj.transform.SetParent(_streamRoot.transform, false);
            _continuousGroundObj.transform.position = center;
            int groundLayer = LayerMask.NameToLayer("Ground");
            if (groundLayer >= 0) _continuousGroundObj.layer = groundLayer;

            BoxCollider bc = _continuousGroundObj.AddComponent<BoxCollider>();
            bc.center = new Vector3(0f, -0.5f, 0f);
            bc.size = new Vector3(CellSpanX * 5f, 1f, CellSpanZ * 5f);
        }

        private IEnumerator PreloadBiomeResourcePrefabsRoutine()
        {
            _prefabsReady = false;
            _resourcePrefabs.Clear();

            var resViews = _activeBattle?.Manager?.References?.ResourceObjectViews;
            var resDescs = _activeBattle?.Manager?.References?.ResourceObjects;
            if (resViews == null || resDescs == null)
            {
                _prefabsReady = true;
                yield break;
            }

            // Pick authentic LDOE resource definitions per biome category directly from ResourceObjectViews!
            var wanted = new Dictionary<string, List<(string id, ResourceObjectDescription desc, ResourceObjectView view, string addr)>>(StringComparer.Ordinal);

            void TryAdd(string group, string id, ResourceObjectDescription d, ResourceObjectView v)
            {
                if (v.Addressables == null || v.Addressables.Count == 0) return;
                if (!wanted.TryGetValue(group, out var list))
                {
                    list = new List<(string, ResourceObjectDescription, ResourceObjectView, string)>(4);
                    wanted[group] = list;
                }
                if (list.Count >= 3) return;
                for (int a = 0; a < v.Addressables.Count && list.Count < 3; a++)
                {
                    string addr = v.Addressables[a];
                    if (string.IsNullOrEmpty(addr)) continue;
                    string al = addr.ToLowerInvariant();
                    if (group == "pine" && (al.Contains("winter") || al.Contains("snow") || al.Contains("ice") || al.Contains("frost")
                        || al.Contains("oak") || al.Contains("swamp") || al.Contains("ash") || al.Contains("palm")
                        || al.Contains("dead") || al.Contains("dry") || al.Contains("burnt") || al.Contains("xmas")))
                    {
                        continue;
                    }
                    bool dup = false;
                    for (int j = 0; j < list.Count; j++) if (list[j].addr == addr) { dup = true; break; }
                    if (!dup) list.Add((id, d, v, addr));
                }
            }

            foreach (var kv in resViews)
            {
                string id = kv.Key;
                ResourceObjectView view = kv.Value;
                if (view == null || view.Addressables == null || view.Addressables.Count == 0) continue;
                if (!resDescs.TryGetValue(id, out ResourceObjectDescription desc) || desc == null) continue;

                string low = id.ToLowerInvariant();
                // Skip quest/event/seasonal/crater special props
                if (low.Contains("quest") || low.Contains("event") || low.Contains("halloween") || low.Contains("ny_")
                    || low.Contains("newyear") || low.Contains("christmas") || low.Contains("season") || low.Contains("spore")
                    || low.Contains("tutorial") || low.Contains("coop") || low.Contains("sync") || low.Contains("clan"))
                {
                    continue;
                }

                if ((low.Contains("winter") || low.Contains("snow") || low.Contains("frost") || low.Contains("ice"))
                    && (low.Contains("tree") || low.Contains("pine")))
                {
                    TryAdd("winter_tree", id, desc, view);
                }
                else if (low.Contains("oak"))
                {
                    TryAdd("oak", id, desc, view);
                }
                else if ((low.Contains("ash") || low.Contains("swamp")) && low.Contains("tree"))
                {
                    TryAdd("swamp_tree", id, desc, view);
                }
                else if ((low.Contains("pine") || low.Contains("tree"))
                    && !low.Contains("winter") && !low.Contains("snow") && !low.Contains("frost") && !low.Contains("ice")
                    && !low.Contains("oak") && !low.Contains("ash") && !low.Contains("swamp") && !low.Contains("palm")
                    && !low.Contains("dead") && !low.Contains("dry") && !low.Contains("burnt"))
                {
                    TryAdd("pine", id, desc, view);
                }
                else if (low.Contains("iron"))
                {
                    TryAdd("iron", id, desc, view);
                }
                else if (low.Contains("copper"))
                {
                    TryAdd("copper", id, desc, view);
                }
                else if (low.Contains("stone") || low.Contains("limestone") || low.Contains("rock"))
                {
                    TryAdd("stone", id, desc, view);
                }
                else if (low.Contains("berry") || low.Contains("bush"))
                {
                    TryAdd("berry", id, desc, view);
                }
                else if (low.Contains("wood") || low.Contains("log") || low.Contains("branch") || low.Contains("stick"))
                {
                    TryAdd("wood", id, desc, view);
                }
                else if (low.Contains("grass") || low.Contains("fiber") || low.Contains("hemp") || low.Contains("plant"))
                {
                    TryAdd("grass", id, desc, view);
                }
            }

            // Fire async Addressables loads for all selected biome resource prefabs in parallel!
            var pendingLoads = new List<(string group, string id, ResourceObjectDescription desc, ResourceObjectView view, AsyncOperationHandle<GameObject> handle)>();
            foreach (var kv in wanted)
            {
                for (int i = 0; i < kv.Value.Count; i++)
                {
                    var item = kv.Value[i];
                    try
                    {
                        AsyncOperationHandle<GameObject> h = Addressables.LoadAssetAsync<GameObject>(item.addr);
                        _loadedPrefabHandles.Add(h);
                        pendingLoads.Add((kv.Key, item.id, item.desc, item.view, h));
                    }
                    catch { }
                }
            }

            // Wait asynchronously (never blocks frame!) up to 3 seconds for prefabs to finish loading
            float deadline = Time.realtimeSinceStartup + 3.0f;
            while (IsActiveInBattle && Time.realtimeSinceStartup < deadline)
            {
                bool allDone = true;
                for (int i = 0; i < pendingLoads.Count; i++)
                {
                    if (!pendingLoads[i].handle.IsDone)
                    {
                        allDone = false;
                        break;
                    }
                }
                if (allDone) break;
                yield return null;
            }

            if (!IsActiveInBattle) yield break;

            int loadedTotal = 0;
            for (int i = 0; i < pendingLoads.Count; i++)
            {
                var p = pendingLoads[i];
                if (!p.handle.IsDone || p.handle.Status != AsyncOperationStatus.Succeeded || p.handle.Result == null) continue;
                if (p.handle.Result.GetComponent<LocationResourceController>() == null) continue;

                if (!_resourcePrefabs.TryGetValue(p.group, out List<ResourcePrefabEntry> list))
                {
                    list = new List<ResourcePrefabEntry>(4);
                    _resourcePrefabs[p.group] = list;
                }
                list.Add(new ResourcePrefabEntry
                {
                    ResourceId = p.id,
                    Desc = p.desc,
                    View = p.view,
                    Prefab = p.handle.Result
                });
                loadedTotal++;
            }

            _prefabsReady = true;
            Debug.Log($"[OpenWorldSeamless] Preloaded real LDOE resource prefabs: groups={_resourcePrefabs.Count} totalPrefabs={loadedTotal}");

            // Queue any already-built cells so they immediately receive their real interactive biome resources!
            foreach (StreamedCellEntry entry in _streamedCells.Values)
            {
                if (!entry.PendingUnload && !entry.ResourcesPopulated && entry.Blueprint.Barrier == BarrierType.None)
                {
                    _resourcePopulateQueue.Enqueue(entry);
                }
            }

            // Also preload authentic LDOE biome ground layer textures (Winter/Swamp/Oak/Quarry) off the main hitch path!
            yield return StartCoroutine(PreloadBiomeGroundMaterialsRoutine());
            _preloadCoroutine = null;
        }

        private IEnumerator PreloadBiomeGroundMaterialsRoutine()
        {
            if (!IsActiveInBattle || _groundMat == null) yield break;
            var locViews = _activeBattle?.Manager?.References?.LocationsView;
            var groundSets = _activeBattle?.Manager?.References?.GroundSettings;
            var player = _activeBattle?.Manager?.Player;
            if (locViews == null || groundSets == null || player == null) yield break;

            (BiomeType biome, string tplId)[] targets =
            {
                (BiomeType.SnowyPine, "tier_02_winter_normal_forest"),
                (BiomeType.CopperQuarry, "tier_02_winter_normal_forest"),
                (BiomeType.AshSwamp, "tier_03_normal_swamp"),
                (BiomeType.OakForest, "tier_02_oak_normal_forest"),
                (BiomeType.LimestoneQuarry, "normal_rocks"),
                (BiomeType.UrbanRuins, "normal_rocks")
            };

            var pending = new List<(BiomeType biome, AsyncOperationHandle<Texture2D> l0, AsyncOperationHandle<Texture2D> l1, AsyncOperationHandle<Texture2D> l2)>();
            for (int i = 0; i < targets.Length; i++)
            {
                var (biome, tplId) = targets[i];
                if (_biomeGroundMats.ContainsKey(biome)) continue;
                if (!locViews.TryGetValue(tplId, out LocationViewDescription lv) || lv?.GroundSettings == null) continue;
                string gsId = lv.GroundSettings.CalcGroundSettingsId(player, null);
                if (string.IsNullOrEmpty(gsId) || !groundSets.TryGetValue(gsId, out GroundSettingsDescription gsd) || gsd?.MaterialSettings == null) continue;
                var ms = gsd.MaterialSettings;
                if (string.IsNullOrEmpty(ms.Layer0TexPathAddressable)) continue;

                try
                {
                    var h0 = Addressables.LoadAssetAsync<Texture2D>(ms.Layer0TexPathAddressable);
                    _loadedTextureHandles.Add(h0);
                    AsyncOperationHandle<Texture2D> h1 = default;
                    AsyncOperationHandle<Texture2D> h2 = default;
                    if (!string.IsNullOrEmpty(ms.Layer1TexPathAddressable))
                    {
                        h1 = Addressables.LoadAssetAsync<Texture2D>(ms.Layer1TexPathAddressable);
                        _loadedTextureHandles.Add(h1);
                    }
                    if (!string.IsNullOrEmpty(ms.Layer2TexPathAddressable))
                    {
                        h2 = Addressables.LoadAssetAsync<Texture2D>(ms.Layer2TexPathAddressable);
                        _loadedTextureHandles.Add(h2);
                    }
                    pending.Add((biome, h0, h1, h2));
                }
                catch { }
            }

            if (pending.Count == 0) yield break;

            float deadline = Time.realtimeSinceStartup + 2.5f;
            while (IsActiveInBattle && Time.realtimeSinceStartup < deadline)
            {
                bool allDone = true;
                for (int i = 0; i < pending.Count; i++)
                {
                    if (!pending[i].l0.IsDone
                        || (pending[i].l1.IsValid() && !pending[i].l1.IsDone)
                        || (pending[i].l2.IsValid() && !pending[i].l2.IsDone))
                    {
                        allDone = false;
                        break;
                    }
                }
                if (allDone) break;
                yield return null;
            }

            if (!IsActiveInBattle || _groundMat == null) yield break;

            int matsBuilt = 0;
            for (int i = 0; i < pending.Count; i++)
            {
                var p = pending[i];
                if (!p.l0.IsDone || p.l0.Status != AsyncOperationStatus.Succeeded || p.l0.Result == null) continue;
                Material cloned = new Material(_groundMat);
                if (cloned.HasProperty("_Layer0")) cloned.SetTexture("_Layer0", p.l0.Result);
                if (p.l1.IsValid() && p.l1.IsDone && p.l1.Status == AsyncOperationStatus.Succeeded && p.l1.Result != null && cloned.HasProperty("_Layer1"))
                    cloned.SetTexture("_Layer1", p.l1.Result);
                if (p.l2.IsValid() && p.l2.IsDone && p.l2.Status == AsyncOperationStatus.Succeeded && p.l2.Result != null && cloned.HasProperty("_Layer2"))
                    cloned.SetTexture("_Layer2", p.l2.Result);
                _biomeGroundMats[p.biome] = cloned;
                matsBuilt++;
            }

            if (matsBuilt > 0)
            {
                foreach (StreamedCellEntry entry in _streamedCells.Values)
                {
                    if (!entry.PendingUnload && entry.GroundRenderer != null
                        && _biomeGroundMats.TryGetValue(entry.Blueprint.Biome, out Material bMat))
                    {
                        entry.GroundRenderer.sharedMaterial = bMat;
                    }
                }
                Debug.Log($"[OpenWorldSeamless] Preloaded {matsBuilt} biome-specific LDOE ground materials.");
            }
        }

        private void Enqueue3x3Around(GridCoord center)
        {
            for (int dy = -1; dy <= 1; dy++)
            {
                for (int dx = -1; dx <= 1; dx++)
                {
                    GridCoord nb = new GridCoord(center.X + dx, center.Y + dy);
                    if (!nb.IsValid || nb == OriginCell) continue;
                    if (_streamedCells.ContainsKey(nb)) continue;
                    if (_queuedSet.Add(nb))
                    {
                        _buildQueue.Enqueue(nb);
                    }
                }
            }
        }

        private void ScheduleUnloadOutside3x3(GridCoord center)
        {
            List<GridCoord> toUnload = null;
            foreach (var kv in _streamedCells)
            {
                GridCoord c = kv.Key;
                if (Mathf.Abs(c.X - center.X) > 1 || Mathf.Abs(c.Y - center.Y) > 1)
                {
                    if (toUnload == null) toUnload = new List<GridCoord>(4);
                    toUnload.Add(c);
                }
            }

            if (toUnload == null) return;
            for (int i = 0; i < toUnload.Count; i++)
            {
                GridCoord c = toUnload[i];
                if (_streamedCells.TryGetValue(c, out StreamedCellEntry entry))
                {
                    _streamedCells.Remove(c);
                    entry.PendingUnload = true;
                    _unloadQueue.Enqueue(entry);
                }
            }
        }

        private IEnumerator StreamWorkerRoutine()
        {
            int mobTick = 0;
            while (IsActiveInBattle)
            {
                bool didWork = false;

                // 1. Build 1 terrain/grass cell per frame (lightweight mesh build)
                if (_buildQueue.Count > 0)
                {
                    GridCoord coord = _buildQueue.Dequeue();
                    _queuedSet.Remove(coord);

                    GridCoord active = _runtime.Session.ActiveCell;
                    if (coord != OriginCell
                        && !_streamedCells.ContainsKey(coord)
                        && Mathf.Abs(coord.X - active.X) <= 1
                        && Mathf.Abs(coord.Y - active.Y) <= 1)
                    {
                        BuildStreamedCellTerrain(coord);
                        didWork = true;
                    }
                }

                // 2. Populate interactive real LDOE biome resources staggered at 6 per frame (zero stutter!)
                if (!didWork && _prefabsReady && _resourcePopulateQueue.Count > 0)
                {
                    StreamedCellEntry entry = _resourcePopulateQueue.Dequeue();
                    if (!entry.PendingUnload && !entry.ResourcesPopulated && entry.Root != null)
                    {
                        entry.ResourcesPopulated = true;
                        yield return StartCoroutine(PopulateRealInteractiveResourcesRoutine(entry));
                        didWork = true;
                    }
                }

                // 3. Stagger ambient wild enemy spawning (1 mob every 3 frames -> zero crossing spike!)
                if (!didWork && _mobSpawnQueue.Count > 0)
                {
                    mobTick++;
                    if (mobTick >= 3)
                    {
                        mobTick = 0;
                        PendingMobSpawn ms = _mobSpawnQueue.Dequeue();
                        if (_streamedCells.TryGetValue(ms.Coord, out StreamedCellEntry entry) && !entry.PendingUnload)
                        {
                            try
                            {
                                CharacterModel mob = _activeBattle.Location.Characters.AddAvatar(
                                    ms.AvatarId,
                                    ms.WorldPos,
                                    _activeBattle.Location,
                                    _activeBattle.Manager.Player,
                                    ms.YawDeg,
                                    ms.Uid);
                                if (mob != null) entry.SpawnedMobs.Add(mob);
                            }
                            catch { }
                        }
                        didWork = true;
                    }
                }

                // 4. Stagger far-cell unloads (8 resources disposed per frame -> zero Destroy spike!)
                if (!didWork && _unloadQueue.Count > 0)
                {
                    StreamedCellEntry doomed = _unloadQueue.Peek();
                    if (StepUnloadCell(doomed, 8))
                    {
                        _unloadQueue.Dequeue();
                    }
                }

                yield return null;
            }
        }

        private bool StepUnloadCell(StreamedCellEntry entry, int resBudget)
        {
            if (entry == null) return true;

            var objs = _activeBattle?.LocationController?.ObjectsCollection;
            int removed = 0;
            while (entry.SpawnedResources.Count > 0 && removed < resBudget)
            {
                int last = entry.SpawnedResources.Count - 1;
                SpawnedResourcePair pair = entry.SpawnedResources[last];
                entry.SpawnedResources.RemoveAt(last);
                if (pair.Model != null && pair.AmountHandler != null)
                {
                    pair.Model.OnAmountChanged -= pair.AmountHandler;
                }
                if (objs != null && pair.Model != null)
                {
                    objs.LocationResources.Remove(pair.Model);
                    objs.RemoveFromMain(pair.Model);
                }
                if (pair.View != null)
                {
                    try { pair.View.Dispose(); } catch { }
                }
                removed++;
            }
            if (entry.SpawnedResources.Count > 0) return false;

            if (_activeBattle?.Location?.Characters != null)
            {
                for (int i = 0; i < entry.SpawnedMobs.Count; i++)
                {
                    CharacterModel mob = entry.SpawnedMobs[i];
                    if (mob == null || mob.IsDead) continue;
                    try
                    {
                        string key = _activeBattle.Location.Characters.GetIndex(mob);
                        if (!string.IsNullOrEmpty(key)) _activeBattle.Location.Characters.RemoveItem(key);
                    }
                    catch { }
                }
                entry.SpawnedMobs.Clear();
            }

            for (int i = 0; i < entry.OwnedMeshes.Count; i++)
            {
                if (entry.OwnedMeshes[i] != null) Destroy(entry.OwnedMeshes[i]);
            }
            entry.OwnedMeshes.Clear();

            if (entry.Root != null)
            {
                Destroy(entry.Root);
                entry.Root = null;
            }
            return true;
        }

        private void BuildStreamedCellTerrain(GridCoord coord)
        {
            if (_activeBattle == null || _runtime?.Session == null || _streamRoot == null) return;

            CellBlueprint bp = _runtime.Session.World.GetCell(coord);
            Vector3 worldCenter = CellToBattleWorld(coord);

            GameObject root = new GameObject($"OWCell_{coord.X}_{coord.Y}_{bp.Biome}");
            root.transform.SetParent(_streamRoot.transform, false);
            root.transform.position = worldCenter;

            StreamedCellEntry entry = new StreamedCellEntry
            {
                Coord = coord,
                Blueprint = bp,
                WorldCenter = worldCenter,
                Root = root
            };

            // 1. Real LDOE terrain mesh seamlessly aligned at Y = 0 with continuous world-space RiggedBillow noise
            BuildSeamlessTerrainMesh(bp, worldCenter, entry);

            // 2. Real LDOE grass on vegetated biomes
            if (bp.Barrier == BarrierType.None
                && _grassMat != null
                && (bp.Biome == BiomeType.Meadow || bp.Biome == BiomeType.PineForest || bp.Biome == BiomeType.OakForest || bp.Biome == BiomeType.AshSwamp))
            {
                BuildSeamlessGrassMesh(bp, worldCenter, entry);
            }

            // 3. Physical blocking barrier OR queue dense real interactive LDOE biome resources
            if (bp.Barrier != BarrierType.None)
            {
                BuildBarrierVisualsAndColliders(bp, entry);
                entry.ResourcesPopulated = true;
            }
            else if (_prefabsReady)
            {
                _resourcePopulateQueue.Enqueue(entry);
            }

            _streamedCells[coord] = entry;
        }

        private IEnumerator PopulateRealInteractiveResourcesRoutine(StreamedCellEntry entry)
        {
            if (!IsActiveInBattle || entry == null || entry.PendingUnload || entry.Root == null) yield break;
            if (_resourcePrefabs.Count == 0) yield break;

            CellBlueprint bp = entry.Blueprint;
            int targetCount = GetBiomeResourceDensity(bp);
            float usableX = CellSpanX * 0.44f;
            float usableZ = CellSpanZ * 0.44f;
            var placed = new List<Vector2>(targetCount);
            var objs = _activeBattle.LocationController?.ObjectsCollection;
            HashSet<int> harvestedNodes = _runtime?.GetKnownHarvestedNodes(bp.Coord);
            int spawnedThisFrame = 0;

            for (int i = 0; i < targetCount; i++)
            {
                if (!IsActiveInBattle || entry.PendingUnload || entry.Root == null) yield break;

                int h = WorldGenerator64.HashCellSeed((ulong)bp.CellSeed, i, 73);
                float rx = (((h & 1023) / 1023f) * 2f - 1f) * usableX;
                float rz = ((((h >> 10) & 1023) / 1023f) * 2f - 1f) * usableZ;
                if (bp.HasRoad && Mathf.Abs(rx) < 5.0f) continue;

                // Prevent two trees/rocks overlapping on top of each other
                bool tooClose = false;
                for (int p = 0; p < placed.Count; p++)
                {
                    float dx = placed[p].x - rx;
                    float dz = placed[p].y - rz;
                    if (dx * dx + dz * dz < 11.5f) { tooClose = true; break; }
                }
                if (tooClose) continue;

                ResourcePrefabEntry chosen = PickBiomeResourcePrefab(bp.Biome, bp.Danger, (h >> 20) & 255, i);
                if (chosen.Prefab == null || chosen.Desc == null) continue;

                placed.Add(new Vector2(rx, rz));
                if (harvestedNodes != null && harvestedNodes.Contains(i)) continue;

                Vector3 worldPos = entry.WorldCenter + new Vector3(rx, 0f, rz);
                float yaw = ((h >> 24) & 255) * (360f / 255f);
                Vector2 scRange = chosen.View != null ? chosen.View.Scale : new Vector2(0.92f, 1.12f);
                float sc = Mathf.Lerp(Mathf.Max(0.75f, scRange.x), Mathf.Max(0.95f, scRange.y), ((h >> 6) & 31) / 31f);

                try
                {
                    var initNode = new Dictionary<string, object>(2)
                    {
                        ["position"] = new List<object> { worldPos.x, yaw, worldPos.z },
                        ["amount"] = Mathf.Max(1, chosen.Desc.Health)
                    };
                    ResourceObjectModel model = new ResourceObjectModel(chosen.ResourceId, chosen.Desc, initNode);
                    model.SetUId($"ow_res_{bp.Gx}_{bp.Gy}_{i}");
                    GridCoord cellCoord = bp.Coord;
                    int nodeIdx = i;
                    Action<int, int> harvestHandler = (oldAmt, newAmt) =>
                    {
                        if (newAmt <= 0)
                        {
                            _runtime?.ScheduleStreamedCellHarvestSave(cellCoord, nodeIdx);
                        }
                    };
                    model.OnAmountChanged += harvestHandler;

                    GameObject go = Instantiate(chosen.Prefab, entry.Root.transform);
                    go.name = $"OWRes_{chosen.ResourceId}_{i}";
                    go.SetActive(true);

                    LocationResourceController lrc = go.GetComponent<LocationResourceController>();
                    if (lrc != null)
                    {
                        lrc.Init(_activeBattle.Manager, _activeBattle, null, model);
                        lrc.SetPosition(worldPos, Quaternion.Euler(0f, yaw, 0f), Vector3.one * sc);
                        if (lrc.Container?.ResourceRenderer != null) lrc.Container.ResourceRenderer.enabled = true;
                        if (lrc.Container?.MiniMapIconLive != null) lrc.Container.MiniMapIconLive.SetActive(true);

                        if (objs != null)
                        {
                            objs.LocationResources[model] = lrc;
                            objs.AddToMain(model, lrc);
                        }
                        entry.SpawnedResources.Add(new SpawnedResourcePair { Model = model, View = lrc, AmountHandler = harvestHandler });
                    }
                }
                catch (Exception ex)
                {
                    Debug.LogWarning($"[OpenWorldSeamless] Resource spawn warning ({chosen.ResourceId}): {ex.Message}");
                }

                spawnedThisFrame++;
                if (spawnedThisFrame >= 6)
                {
                    spawnedThisFrame = 0;
                    yield return null;
                }
            }
        }

        private static int GetBiomeResourceDensity(CellBlueprint bp)
        {
            switch (bp.Biome)
            {
                case BiomeType.PineForest:
                    return bp.Danger == DangerTier.Red ? 44 : (bp.Danger == DangerTier.Yellow ? 40 : 36);
                case BiomeType.OakForest:
                case BiomeType.SnowyPine:
                    return 38;
                case BiomeType.LimestoneQuarry:
                case BiomeType.CopperQuarry:
                    return 36;
                case BiomeType.AshSwamp:
                    return 34;
                case BiomeType.UrbanRuins:
                    return 26;
                default:
                    return 30;
            }
        }

        private ResourcePrefabEntry PickBiomeResourcePrefab(BiomeType biome, DangerTier danger, int roll256, int idx)
        {
            int pct = (roll256 * 100) / 256;
            string group;
            switch (biome)
            {
                case BiomeType.PineForest:
                    group = pct < 56 ? "pine" : (pct < 70 ? "stone" : (pct < 82 ? "berry" : (pct < 92 ? "wood" : "grass")));
                    break;
                case BiomeType.OakForest:
                    group = pct < 52 ? "oak" : (pct < 68 ? (danger == DangerTier.Green ? "stone" : "iron") : (pct < 80 ? "berry" : (pct < 90 ? "wood" : "grass")));
                    break;
                case BiomeType.SnowyPine:
                    group = pct < 48 ? "winter_tree" : (pct < 62 ? "copper" : (pct < 74 ? "iron" : (pct < 84 ? "stone" : (pct < 92 ? "wood" : "berry"))));
                    break;
                case BiomeType.LimestoneQuarry:
                    group = pct < 48 ? "stone" : (pct < 70 ? "iron" : (pct < 84 ? "pine" : (pct < 92 ? "wood" : "grass")));
                    break;
                case BiomeType.CopperQuarry:
                    group = pct < 38 ? "copper" : (pct < 68 ? "stone" : (pct < 82 ? "iron" : (pct < 92 ? "winter_tree" : "wood")));
                    break;
                case BiomeType.AshSwamp:
                    group = pct < 44 ? "swamp_tree" : (pct < 62 ? "berry" : (pct < 78 ? "wood" : (pct < 90 ? "stone" : "grass")));
                    break;
                case BiomeType.UrbanRuins:
                    group = pct < 34 ? "stone" : (pct < 58 ? "iron" : (pct < 78 ? "wood" : (pct < 90 ? "pine" : "grass")));
                    break;
                default: // Meadow
                    group = pct < 34 ? "pine" : (pct < 54 ? "stone" : (pct < 72 ? "berry" : (pct < 86 ? "wood" : "grass")));
                    break;
            }

            if (TryGetPrefabFromGroup(group, idx, out ResourcePrefabEntry res)) return res;

            // Clean fallback chain so no biome slot is ever left blank!
            string[] fallbacks = group == "oak" || group == "winter_tree" || group == "swamp_tree"
                ? new[] { "pine", "oak", "wood", "stone", "berry" }
                : (group == "copper" || group == "iron"
                    ? new[] { "iron", "stone", "pine", "wood" }
                    : new[] { "pine", "stone", "berry", "wood", "grass" });

            for (int i = 0; i < fallbacks.Length; i++)
            {
                if (TryGetPrefabFromGroup(fallbacks[i], idx, out res)) return res;
            }

            foreach (var list in _resourcePrefabs.Values)
            {
                if (list.Count > 0) return list[idx % list.Count];
            }
            return default;
        }

        private bool TryGetPrefabFromGroup(string group, int idx, out ResourcePrefabEntry entry)
        {
            if (_resourcePrefabs.TryGetValue(group, out List<ResourcePrefabEntry> list) && list.Count > 0)
            {
                entry = list[idx % list.Count];
                return true;
            }
            entry = default;
            return false;
        }

        private void BuildSeamlessTerrainMesh(CellBlueprint bp, Vector3 worldCenter, StreamedCellEntry entry)
        {
            const int res = 17;
            int shadowLayer = LayerMask.NameToLayer("ShadowCasterDynamic");
            if (shadowLayer < 0) shadowLayer = 0;

            Material cellGroundMat = _biomeGroundMats.TryGetValue(bp.Biome, out Material bMat)
                ? bMat
                : (_groundMat != null ? _groundMat : _fallbackChunkMat);

            GameObject groundGo = ProceduralHelper.CreateEmptyGameObject(
                cellGroundMat,
                "Ground",
                shadowLayer,
                false,
                true);
            groundGo.transform.SetParent(entry.Root.transform, false);
            entry.GroundRenderer = groundGo.GetComponent<MeshRenderer>();

            Mesh mesh = ProceduralHelper.GeneratePlaneMesh(groundGo, res, res, CellSpanX, CellSpanZ);
            entry.OwnedMeshes.Add(mesh);

            Vector3[] verts = mesh.vertices;
            Color32[] cols = new Color32[verts.Length];
            ILocationNoiseData noiseData = _activeBattle.Location;

            if (_groundMat != null && noiseData != null)
            {
                float halfX = CellSpanX * 0.5f;
                float halfZ = CellSpanZ * 0.5f;
                for (int i = 0; i < verts.Length; i++)
                {
                    Vector3 wp = worldCenter + verts[i];
                    Vector3 noise = LocationControllerGeneratorNoise.GetRiggedBillowValue(
                        noiseData.NoiseRgbIntensity,
                        wp,
                        noiseData.NoiseShiftA,
                        noiseData.NoiseScaleA,
                        noiseData.NoiseShiftB,
                        noiseData.NoiseScaleB,
                        noiseData.NoiseShiftC,
                        noiseData.NoiseScaleC);

                    float rF = Mathf.Clamp01(noise.x * (1f - noise.y));
                    float gF = Mathf.Clamp01(noise.y);
                    float bF = Mathf.Clamp01(noise.z);

                    float ex = 1f - Mathf.Clamp01((Mathf.Abs(verts[i].x) - halfX * 0.72f) / (halfX * 0.28f));
                    float ez = 1f - Mathf.Clamp01((Mathf.Abs(verts[i].z) - halfZ * 0.72f) / (halfZ * 0.28f));
                    float interior = ex * ez;

                    if (bp.Biome == BiomeType.LimestoneQuarry || bp.Biome == BiomeType.CopperQuarry || bp.Biome == BiomeType.UrbanRuins)
                    {
                        bF = Mathf.Lerp(bF, Mathf.Clamp01(bF + 0.55f), interior);
                        rF = Mathf.Lerp(rF, rF * 0.35f, interior);
                    }
                    else if (bp.HasRoad && Mathf.Abs(verts[i].x) < 4.5f)
                    {
                        bF = Mathf.Lerp(bF, 0.85f, interior);
                        gF = Mathf.Lerp(gF, 0.65f, interior);
                    }

                    cols[i] = new Color32(
                        (byte)(Mathf.Clamp01(rF) * 255f),
                        (byte)(Mathf.Clamp01(gF) * 255f),
                        (byte)(Mathf.Clamp01(bF) * 255f),
                        255);
                }
            }
            else
            {
                Color32 tint = GetGroundTint(bp);
                for (int i = 0; i < verts.Length; i++) cols[i] = tint;
            }

            mesh.colors32 = cols;
        }

        private void BuildSeamlessGrassMesh(CellBlueprint bp, Vector3 worldCenter, StreamedCellEntry entry)
        {
            GrassSettings gs = _activeBattle.Location.GetActiveGroundSettings().GrassSettings;
            if (gs == null || !gs.GenerateTerrainGrass) return;

            int shadowLayer = LayerMask.NameToLayer("ShadowCasterDynamic");
            if (shadowLayer < 0) shadowLayer = 0;

            GameObject grassGo = ProceduralHelper.CreateEmptyGameObject(_grassMat, "Grass", shadowLayer, false, true);
            grassGo.transform.SetParent(entry.Root.transform, false);

            int gridRes = 18;
            List<ProceduralHelper.GrassInfo> infos = new List<ProceduralHelper.GrassInfo>(gridRes * gridRes);
            ILocationNoiseData noiseData = _activeBattle.Location;

            System.Random rng = new System.Random(bp.CellSeed ^ 0x51F2A3);
            for (int gz = 0; gz < gridRes; gz++)
            {
                for (int gx = 0; gx < gridRes; gx++)
                {
                    float lx = ((gx + 0.5f) / gridRes - 0.5f) * CellSpanX;
                    float lz = ((gz + 0.5f) / gridRes - 0.5f) * CellSpanZ;
                    if (bp.HasRoad && Mathf.Abs(lx) < 4.5f) continue;

                    Vector3 wp = worldCenter + new Vector3(lx, 0f, lz);
                    Vector2 noise = LocationControllerGeneratorNoise.GetRiggedBillowValue(
                        wp, noiseData.NoiseShiftA, noiseData.NoiseScaleA, noiseData.NoiseShiftB, noiseData.NoiseScaleB);
                    float valA = noise.x;
                    if ((float)rng.NextDouble() * valA > 1f - gs.GrassDensity * 0.85f)
                    {
                        float jx = ((float)rng.NextDouble() - 0.5f) * 2.2f;
                        float jz = ((float)rng.NextDouble() - 0.5f) * 2.2f;
                        Vector3 pos = new Vector3(lx + jx, 0f, lz + jz);
                        float scaleFactor = Mathf.Lerp(gs.GrassScale.x, gs.GrassScale.y, (float)rng.NextDouble());
                        float scaled = valA * scaleFactor;
                        Quaternion rot = Quaternion.Euler(20f, 30f + (float)rng.NextDouble() * 30f, 0f);
                        infos.Add(new ProceduralHelper.GrassInfo
                        {
                            Position = pos,
                            Rotation = rot,
                            Scale = new Vector3(scaled, scaled, valA),
                            Tiling = gs.GrassAtlasTiling,
                            IsBorder = false,
                            OrderX = pos.x,
                            OrderZ = pos.z
                        });
                    }
                }
            }

            if (infos.Count > 0)
            {
                infos.Sort(LocationControllerStatic.GrassInfosSortOrder);
                Mesh gm = ProceduralHelper.GenerateGrassMesh(grassGo, infos);
                entry.OwnedMeshes.Add(gm);
            }
            else
            {
                Destroy(grassGo);
            }
        }

        private void BuildBarrierVisualsAndColliders(CellBlueprint bp, StreamedCellEntry entry)
        {
            GameObject colGo = new GameObject("BarrierCollider");
            colGo.transform.SetParent(entry.Root.transform, false);
            BoxCollider bc = colGo.AddComponent<BoxCollider>();
            bc.center = new Vector3(0f, 3.0f, 0f);
            bc.size = new Vector3(CellSpanX * 0.96f, 6.0f, CellSpanZ * 0.96f);

            List<Vector3> verts = new List<Vector3>(512);
            List<Color32> cols = new List<Color32>(512);
            List<int> tris = new List<int>(768);

            Material barrierMat = _fallbackChunkMat;
            if (bp.Barrier == BarrierType.MountainRidge || bp.Barrier == BarrierType.WorldEdge)
            {
                barrierMat = bp.Region == RegionId.NorthOakWinter ? _barrierWinterRockMat : _barrierRockMat;
                Color cliff = Color.white;
                System.Random rng = new System.Random(bp.CellSeed ^ 0x3A17B);
                for (int i = -3; i <= 3; i++)
                {
                    float px = i * (CellSpanX * 0.135f) + ((float)rng.NextDouble() - 0.5f) * 3.5f;
                    float pz = ((float)rng.NextDouble() - 0.5f) * (CellSpanZ * 0.25f);
                    float h = 8.5f + (float)rng.NextDouble() * 7.5f;
                    float w = CellSpanX * (0.16f + (float)rng.NextDouble() * 0.08f);
                    float d = CellSpanZ * (0.42f + (float)rng.NextDouble() * 0.22f);
                    AddBox(verts, cols, tris, new Vector3(px, h * 0.5f - 0.2f, pz), new Vector3(w, h, d), cliff);
                    AddBox(verts, cols, tris, new Vector3(px + w * 0.2f, h * 0.25f, pz + d * 0.28f), new Vector3(w * 0.7f, h * 0.5f, d * 0.45f), cliff);
                }
            }
            else if (bp.Barrier == BarrierType.ConcreteWall)
            {
                barrierMat = _barrierWallMat;
                AddBox(verts, cols, tris, new Vector3(0f, 3.0f, 0f), new Vector3(4.2f, 6.0f, CellSpanZ * 0.98f), Color.white);
                AddBox(verts, cols, tris, new Vector3(0f, 6.15f, 0f), new Vector3(4.8f, 0.45f, CellSpanZ * 0.99f), Color.white);
                for (int p = -3; p <= 3; p++)
                {
                    float pz = p * (CellSpanZ * 0.145f);
                    AddBox(verts, cols, tris, new Vector3(0f, 3.3f, pz), new Vector3(5.6f, 6.6f, 2.2f), Color.white);
                }
            }
            else if (bp.Barrier == BarrierType.OceanWater || bp.Barrier == BarrierType.SwampRiver)
            {
                barrierMat = bp.Barrier == BarrierType.OceanWater ? _barrierOceanMat : _barrierSwampWaterMat;
                AddQuad(verts, cols, tris,
                    new Vector3(-CellSpanX * 0.5f, 0.12f, -CellSpanZ * 0.5f),
                    new Vector3(-CellSpanX * 0.5f, 0.12f,  CellSpanZ * 0.5f),
                    new Vector3( CellSpanX * 0.5f, 0.12f,  CellSpanZ * 0.5f),
                    new Vector3( CellSpanX * 0.5f, 0.12f, -CellSpanZ * 0.5f),
                    Color.white);
            }

            if (verts.Count > 0)
            {
                GameObject visGo = new GameObject("BarrierMesh");
                visGo.transform.SetParent(entry.Root.transform, false);
                Mesh m = new Mesh { name = visGo.name };
                m.SetVertices(verts);
                m.SetColors(cols);
                m.SetTriangles(tris, 0);
                m.RecalculateNormals();
                m.RecalculateBounds();
                entry.OwnedMeshes.Add(m);
                visGo.AddComponent<MeshFilter>().sharedMesh = m;
                MeshRenderer mr = visGo.AddComponent<MeshRenderer>();
                mr.sharedMaterial = barrierMat != null ? barrierMat : _fallbackChunkMat;
                mr.shadowCastingMode = bp.Barrier == BarrierType.OceanWater || bp.Barrier == BarrierType.SwampRiver
                    ? ShadowCastingMode.Off
                    : ShadowCastingMode.On;
            }
        }

        private void EnqueueAmbientWildEnemies(CellBlueprint bp, Vector3 worldCenter)
        {
            if (_activeBattle?.Location?.Characters == null || _activeBattle.Manager?.References?.Avatars == null) return;
            if (bp.Poi == PoiType.Home) return;

            var avatars = _activeBattle.Manager.References.Avatars;
            string[] candidates = bp.Danger == DangerTier.Red
                ? new[] { "zombie_toxic", "zombie_fast", "zombie_normal" }
                : (bp.Danger == DangerTier.Yellow
                    ? new[] { "zombie_fast", "zombie_normal", "wolf" }
                    : new[] { "zombie_normal", "deer", "wolf" });

            int targetCount = bp.Danger == DangerTier.Red ? 4 : (bp.Danger == DangerTier.Yellow ? 3 : 2);
            for (int i = 0; i < targetCount; i++)
            {
                string pickId = null;
                for (int c = 0; c < candidates.Length; c++)
                {
                    string cand = candidates[(i + c) % candidates.Length];
                    if (avatars.ContainsKey(cand))
                    {
                        pickId = cand;
                        break;
                    }
                }
                if (pickId == null) break;

                int h = WorldGenerator64.HashCellSeed((ulong)bp.CellSeed, i, 199);
                float ox = (((h & 255) / 255f) * 2f - 1f) * (CellSpanX * 0.34f);
                float oz = ((((h >> 8) & 255) / 255f) * 2f - 1f) * (CellSpanZ * 0.34f);

                _mobSpawnQueue.Enqueue(new PendingMobSpawn
                {
                    Coord = bp.Coord,
                    AvatarId = pickId,
                    WorldPos = worldCenter + new Vector3(ox, 0f, oz),
                    YawDeg = ((h >> 16) & 255) * (360f / 255f),
                    Uid = $"ow_mob_{bp.Gx}_{bp.Gy}_{i}"
                });
            }
        }

        private void RestartAsyncNavMesh(GridCoord center)
        {
            if (_navMeshCoroutine != null)
            {
                StopCoroutine(_navMeshCoroutine);
                _navMeshCoroutine = null;
            }
            _navMeshCoroutine = StartCoroutine(BuildAsync3x3NavMeshRoutine(center));
        }

        private IEnumerator BuildAsync3x3NavMeshRoutine(GridCoord center)
        {
            if (!IsActiveInBattle || _runtime?.Session == null) yield break;
            float t0 = Time.realtimeSinceStartup;

            Mesh quad = CreateUnitQuad();
            List<NavMeshBuildSource> sources = new List<NavMeshBuildSource>(9);
            TravelCapabilities caps = _runtime.GetTravelCapabilities();

            for (int dy = -1; dy <= 1; dy++)
            {
                for (int dx = -1; dx <= 1; dx++)
                {
                    GridCoord nb = new GridCoord(center.X + dx, center.Y + dy);
                    if (!nb.IsValid || nb == OriginCell) continue;
                    if (!GridPathfinder.CanEnterCell(_runtime.Session.World, _runtime.Session.Meta, nb, caps, out _)) continue;

                    Vector3 cPos = CellToBattleWorld(nb);
                    NavMeshBuildSource src = new NavMeshBuildSource
                    {
                        shape = NavMeshBuildSourceShape.Mesh,
                        sourceObject = quad,
                        area = 0,
                        transform = Matrix4x4.TRS(
                            new Vector3(cPos.x - CellSpanX * 0.5f, 0f, cPos.z - CellSpanZ * 0.5f),
                            Quaternion.identity,
                            new Vector3(CellSpanX, 1f, CellSpanZ))
                    };
                    sources.Add(src);
                }
            }

            // Bridge OriginCell's outer ChunkBorder strip (~11m) on every passable edge so mobs/bots never snag on the seam!
            float halfX = CellSpanX * 0.5f;
            float halfZ = CellSpanZ * 0.5f;
            const float stripW = 12.0f;
            if (Mathf.Abs(center.X - OriginCell.X) <= 1 && Mathf.Abs(center.Y - OriginCell.Y) <= 1)
            {
                if (GridPathfinder.CanEnterCell(_runtime.Session.World, _runtime.Session.Meta, OriginCell.Step(GridDirection.East), caps, out _))
                {
                    sources.Add(new NavMeshBuildSource
                    {
                        shape = NavMeshBuildSourceShape.Mesh, sourceObject = quad, area = 0,
                        transform = Matrix4x4.TRS(new Vector3(halfX - stripW, 0f, -halfZ), Quaternion.identity, new Vector3(stripW + 1.5f, 1f, CellSpanZ))
                    });
                }
                if (GridPathfinder.CanEnterCell(_runtime.Session.World, _runtime.Session.Meta, OriginCell.Step(GridDirection.West), caps, out _))
                {
                    sources.Add(new NavMeshBuildSource
                    {
                        shape = NavMeshBuildSourceShape.Mesh, sourceObject = quad, area = 0,
                        transform = Matrix4x4.TRS(new Vector3(-halfX - 1.5f, 0f, -halfZ), Quaternion.identity, new Vector3(stripW + 1.5f, 1f, CellSpanZ))
                    });
                }
                if (GridPathfinder.CanEnterCell(_runtime.Session.World, _runtime.Session.Meta, OriginCell.Step(GridDirection.North), caps, out _))
                {
                    sources.Add(new NavMeshBuildSource
                    {
                        shape = NavMeshBuildSourceShape.Mesh, sourceObject = quad, area = 0,
                        transform = Matrix4x4.TRS(new Vector3(-halfX, 0f, halfZ - stripW), Quaternion.identity, new Vector3(CellSpanX, 1f, stripW + 1.5f))
                    });
                }
                if (GridPathfinder.CanEnterCell(_runtime.Session.World, _runtime.Session.Meta, OriginCell.Step(GridDirection.South), caps, out _))
                {
                    sources.Add(new NavMeshBuildSource
                    {
                        shape = NavMeshBuildSourceShape.Mesh, sourceObject = quad, area = 0,
                        transform = Matrix4x4.TRS(new Vector3(-halfX, 0f, -halfZ - 1.5f), Quaternion.identity, new Vector3(CellSpanX, 1f, stripW + 1.5f))
                    });
                }
            }

            if (sources.Count > 0)
            {
                NavMeshBuildSettings settings = NavMesh.GetSettingsByIndex(0);
                Bounds bounds = new Bounds(CellToBattleWorld(center), new Vector3(CellSpanX * 3.2f, 8f, CellSpanZ * 3.2f));
                NavMeshData newData = new NavMeshData(settings.agentTypeID);
                AsyncOperation op = NavMeshBuilder.UpdateNavMeshDataAsync(newData, settings, sources, bounds);
                while (!op.isDone)
                {
                    yield return null;
                }

                if (_expandedNavMeshInstance.valid) _expandedNavMeshInstance.Remove();
                if (_expandedNavMeshData != null) Destroy(_expandedNavMeshData);

                _expandedNavMeshData = newData;
                _expandedNavMeshInstance = NavMesh.AddNavMeshData(_expandedNavMeshData);
            }

            Destroy(quad);
            _lastAsyncNavMeshMs = (Time.realtimeSinceStartup - t0) * 1000f;
            _navMeshCoroutine = null;
        }

        private void ClearAllStreamed()
        {
            if (_preloadCoroutine != null) { StopCoroutine(_preloadCoroutine); _preloadCoroutine = null; }
            if (_workerCoroutine != null) { StopCoroutine(_workerCoroutine); _workerCoroutine = null; }
            if (_navMeshCoroutine != null) { StopCoroutine(_navMeshCoroutine); _navMeshCoroutine = null; }

            _buildQueue.Clear();
            _queuedSet.Clear();
            _resourcePopulateQueue.Clear();
            _mobSpawnQueue.Clear();

            while (_unloadQueue.Count > 0)
            {
                StepUnloadCell(_unloadQueue.Dequeue(), int.MaxValue);
            }

            foreach (StreamedCellEntry entry in _streamedCells.Values)
            {
                StepUnloadCell(entry, int.MaxValue);
            }
            _streamedCells.Clear();
            _resourcePrefabs.Clear();
            _prefabsReady = false;

            for (int i = 0; i < _loadedPrefabHandles.Count; i++)
            {
                try
                {
                    if (_loadedPrefabHandles[i].IsValid()) Addressables.Release(_loadedPrefabHandles[i]);
                }
                catch { }
            }
            _loadedPrefabHandles.Clear();

            foreach (Material bm in _biomeGroundMats.Values)
            {
                if (bm != null) Destroy(bm);
            }
            _biomeGroundMats.Clear();

            for (int i = 0; i < _loadedTextureHandles.Count; i++)
            {
                try
                {
                    if (_loadedTextureHandles[i].IsValid()) Addressables.Release(_loadedTextureHandles[i]);
                }
                catch { }
            }
            _loadedTextureHandles.Clear();

            if (_expandedNavMeshInstance.valid) _expandedNavMeshInstance.Remove();
            if (_expandedNavMeshData != null) { Destroy(_expandedNavMeshData); _expandedNavMeshData = null; }
            if (_streamRoot != null) { Destroy(_streamRoot); _streamRoot = null; }

            _continuousGroundObj = null;
            _groundMat = null;
            _grassMat = null;
            _activeBattle = null;
        }

        private static Mesh CreateUnitQuad()
        {
            Mesh m = new Mesh();
            m.vertices = new[] { new Vector3(0, 0, 0), new Vector3(0, 0, 1), new Vector3(1, 0, 1), new Vector3(1, 0, 0) };
            m.triangles = new[] { 0, 1, 2, 0, 2, 3 };
            return m;
        }

        private static Color GetGroundTint(CellBlueprint bp)
        {
            switch (bp.Biome)
            {
                case BiomeType.SnowyPine:
                case BiomeType.CopperQuarry: return new Color(0.70f, 0.76f, 0.80f, 1f);
                case BiomeType.OakForest: return new Color(0.36f, 0.38f, 0.20f, 1f);
                case BiomeType.AshSwamp: return new Color(0.20f, 0.27f, 0.17f, 1f);
                case BiomeType.LimestoneQuarry: return new Color(0.42f, 0.41f, 0.36f, 1f);
                case BiomeType.UrbanRuins: return new Color(0.32f, 0.33f, 0.31f, 1f);
                case BiomeType.Ocean: return new Color(0.11f, 0.32f, 0.45f, 1f);
                default: return new Color(0.22f, 0.34f, 0.18f, 1f);
            }
        }

        private static void AddQuad(List<Vector3> v, List<Color32> c, List<int> t, Vector3 a, Vector3 b, Vector3 cPt, Vector3 d, Color col)
        {
            Color32 c32 = col;
            int idx = v.Count;
            v.Add(a); v.Add(b); v.Add(cPt); v.Add(d);
            c.Add(c32); c.Add(c32); c.Add(c32); c.Add(c32);
            t.Add(idx); t.Add(idx + 1); t.Add(idx + 2);
            t.Add(idx); t.Add(idx + 2); t.Add(idx + 3);
        }

        private static void AddBox(List<Vector3> v, List<Color32> c, List<int> t, Vector3 center, Vector3 size, Color col)
        {
            float hx = size.x * 0.5f, hy = size.y * 0.5f, hz = size.z * 0.5f;
            Vector3 p000 = center + new Vector3(-hx, -hy, -hz);
            Vector3 p100 = center + new Vector3( hx, -hy, -hz);
            Vector3 p101 = center + new Vector3( hx, -hy,  hz);
            Vector3 p001 = center + new Vector3(-hx, -hy,  hz);
            Vector3 p010 = center + new Vector3(-hx,  hy, -hz);
            Vector3 p110 = center + new Vector3( hx,  hy, -hz);
            Vector3 p111 = center + new Vector3( hx,  hy,  hz);
            Vector3 p011 = center + new Vector3(-hx,  hy,  hz);

            AddQuad(v, c, t, p010, p011, p111, p110, col * 1.05f);
            AddQuad(v, c, t, p000, p010, p110, p100, col * 0.85f);
            AddQuad(v, c, t, p101, p111, p011, p001, col * 0.78f);
            AddQuad(v, c, t, p001, p011, p010, p000, col * 0.80f);
            AddQuad(v, c, t, p100, p110, p111, p101, col * 0.90f);
        }
    }
}

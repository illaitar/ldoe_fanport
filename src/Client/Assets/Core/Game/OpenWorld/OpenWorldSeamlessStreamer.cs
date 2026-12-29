using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Location.Generation;
using Assets.Core.Game.Battle.Location.Generation.LocationTerrain;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Location;
using Client.Core.OpenWorld;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;

namespace Assets.Core.Game.OpenWorld
{
    /// <summary>
    /// True single-scene seamless Open World chunk streamer inside Battle.unity.
    /// Keeps the entry cell at world (0,0,0) and streams a live sliding 3x3 grid of surrounding
    /// 64x64 world cells using real LDOE terrain/grass shaders, cloned LDOE trees/rocks/bushes,
    /// live LDOE enemies/animals, physical impassable barriers, continuous ground collision,
    /// and async 3x3 NavMesh expansion with ZERO scene reloads, ZERO teleports, and ZERO flicker.
    /// </summary>
    public sealed class OpenWorldSeamlessStreamer : MonoBehaviour
    {
        private sealed class StreamedCellEntry
        {
            public GridCoord Coord;
            public GameObject Root;
            public readonly List<Mesh> OwnedMeshes = new List<Mesh>();
            public readonly List<CharacterModel> SpawnedMobs = new List<CharacterModel>();
        }

        private OpenWorldRuntime _runtime;
        private BattleController _activeBattle;
        private GameObject _streamRoot;
        private GameObject _templatesRoot;
        private GameObject _continuousGroundObj;
        private Material _fallbackChunkMat;
        private Material _groundMat;
        private Material _grassMat;

        private readonly Dictionary<string, List<GameObject>> _propTemplates = new Dictionary<string, List<GameObject>>(StringComparer.Ordinal);
        private readonly Dictionary<GridCoord, StreamedCellEntry> _streamedCells = new Dictionary<GridCoord, StreamedCellEntry>();
        private readonly Queue<GridCoord> _buildQueue = new Queue<GridCoord>();
        private readonly HashSet<GridCoord> _queuedSet = new HashSet<GridCoord>();

        private NavMeshData _expandedNavMeshData;
        private NavMeshDataInstance _expandedNavMeshInstance;
        private Coroutine _workerCoroutine;
        private Coroutine _navMeshCoroutine;
        private float _lastAsyncNavMeshMs;
        private int _seamlessCellCrossings;
        private float _lastBarrierNotifyTime = -10f;

        public GridCoord OriginCell { get; private set; }
        public float CellSpanX { get; private set; } = 80f;
        public float CellSpanZ { get; private set; } = 80f;
        public bool IsActiveInBattle => _activeBattle != null && _streamRoot != null;
        public int ActiveNeighborCount => _streamedCells.Count;
        public float LastAsyncNavMeshMs => _lastAsyncNavMeshMs;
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
            HarvestLivePropTemplates(battle);

            Enqueue3x3Around(OriginCell);
            _workerCoroutine = StartCoroutine(StreamWorkerRoutine());
            RestartAsyncNavMesh(OriginCell);

            Debug.Log($"[OpenWorldSeamless] Single-scene world ready origin={OriginCell} span={CellSpanX:F0}x{CellSpanZ:F0} groundMat={(_groundMat != null)} propGroups={_propTemplates.Count}");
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
            _seamlessCellCrossings++;
            Vector3 nextCenter = CellToBattleWorld(nextCell);

            if (_continuousGroundObj != null)
            {
                _continuousGroundObj.transform.position = nextCenter;
            }

            _runtime.OnSeamlessCellWalked(_activeBattle, prevCell, nextCell, nextCenter);

            // Spawn ambient wild enemies lazily ONLY when player actually steps into this neighbor cell
            // (avoids mutating Location.Characters during initial CryptoManager MakeLocalSave!)
            if (_streamedCells.TryGetValue(nextCell, out StreamedCellEntry enteredEntry)
                && enteredEntry.SpawnedMobs.Count == 0)
            {
                CellBlueprint nextBp = _runtime.Session.World.GetCell(nextCell);
                if (nextBp.Barrier == BarrierType.None)
                {
                    SpawnAmbientWildEnemies(nextBp, nextCenter, enteredEntry);
                }
            }

            // Slide the 3x3 streaming window cleanly: unload far cells (> 1 step away), enqueue newly adjacent horizon cells
            UnloadCellsOutside3x3(nextCell);
            Enqueue3x3Around(nextCell);
            RestartAsyncNavMesh(nextCell);

            Debug.Log($"[OpenWorldSeamless] Seamless crossing #{_seamlessCellCrossings}: {prevCell} -> {nextCell} worldCenter={nextCenter} streamed={_streamedCells.Count}");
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

        private void HarvestLivePropTemplates(BattleController battle)
        {
            _propTemplates.Clear();
            _templatesRoot = new GameObject("_OWSeamlessTemplates");
            _templatesRoot.transform.SetParent(_streamRoot.transform, false);
            _templatesRoot.SetActive(false);

            var resDict = battle?.LocationController?.ObjectsCollection?.LocationResources;
            if (resDict == null) return;

            foreach (var kv in resDict)
            {
                string id = kv.Key?.Id ?? string.Empty;
                LocationResourceController lrc = kv.Value;
                if (lrc == null) continue;

                string group = null;
                if (id.IndexOf("pine_tree", StringComparison.OrdinalIgnoreCase) >= 0 || id.IndexOf("tree", StringComparison.OrdinalIgnoreCase) >= 0)
                    group = "tree";
                else if (id.IndexOf("stone", StringComparison.OrdinalIgnoreCase) >= 0 || id.IndexOf("iron", StringComparison.OrdinalIgnoreCase) >= 0 || id.IndexOf("ore", StringComparison.OrdinalIgnoreCase) >= 0)
                    group = "rock";
                else if (id.IndexOf("bush", StringComparison.OrdinalIgnoreCase) >= 0 || id.IndexOf("berry", StringComparison.OrdinalIgnoreCase) >= 0 || id.IndexOf("grass", StringComparison.OrdinalIgnoreCase) >= 0)
                    group = "bush";
                else if (id.IndexOf("wood", StringComparison.OrdinalIgnoreCase) >= 0 || id.IndexOf("stump", StringComparison.OrdinalIgnoreCase) >= 0)
                    group = "log";

                if (group == null) continue;

                if (!_propTemplates.TryGetValue(group, out List<GameObject> list))
                {
                    list = new List<GameObject>(4);
                    _propTemplates[group] = list;
                }
                if (list.Count >= 4) continue;

                GameObject tpl = BuildVisualPropTemplate(lrc.gameObject, $"{group}_{list.Count}", group == "tree" || group == "rock");
                if (tpl != null)
                {
                    tpl.transform.SetParent(_templatesRoot.transform, false);
                    list.Add(tpl);
                }
            }
        }

        private static GameObject BuildVisualPropTemplate(GameObject src, string name, bool addTrunkCollider)
        {
            GameObject root = new GameObject("PropTpl_" + name);
            MeshFilter[] mfs = src.GetComponentsInChildren<MeshFilter>(false);
            Matrix4x4 invRoot = src.transform.worldToLocalMatrix;
            int added = 0;

            for (int i = 0; i < mfs.Length; i++)
            {
                MeshFilter mf = mfs[i];
                if (mf == null || mf.sharedMesh == null) continue;
                MeshRenderer mr = mf.GetComponent<MeshRenderer>();
                if (mr == null || !mr.enabled || mr.sharedMaterial == null) continue;

                string n = mf.gameObject.name;
                if (mf.gameObject.layer == LayerMask.NameToLayer("MiniMapObjects")) continue;
                if (n.IndexOf("Fracture", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                if (n.IndexOf("Minimap", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                if (n.IndexOf("Icon", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                if (n.IndexOf("Outline", StringComparison.OrdinalIgnoreCase) >= 0) continue;

                GameObject part = new GameObject(n);
                part.transform.SetParent(root.transform, false);
                Matrix4x4 rel = invRoot * mf.transform.localToWorldMatrix;
                part.transform.localPosition = rel.GetColumn(3);
                part.transform.localRotation = rel.rotation;
                part.transform.localScale = rel.lossyScale;
                part.layer = mf.gameObject.layer;

                part.AddComponent<MeshFilter>().sharedMesh = mf.sharedMesh;
                MeshRenderer pmr = part.AddComponent<MeshRenderer>();
                pmr.sharedMaterials = mr.sharedMaterials;
                pmr.shadowCastingMode = mr.shadowCastingMode;
                pmr.receiveShadows = mr.receiveShadows;
                added++;
            }

            if (added == 0)
            {
                Destroy(root);
                return null;
            }

            if (addTrunkCollider)
            {
                CapsuleCollider cc = root.AddComponent<CapsuleCollider>();
                cc.center = new Vector3(0f, 1.0f, 0f);
                cc.radius = 0.45f;
                cc.height = 2.0f;
            }

            return root;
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

        private void UnloadCellsOutside3x3(GridCoord center)
        {
            List<GridCoord> toUnload = null;
            foreach (GridCoord c in _streamedCells.Keys)
            {
                if (Mathf.Abs(c.X - center.X) > 1 || Mathf.Abs(c.Y - center.Y) > 1)
                {
                    if (toUnload == null) toUnload = new List<GridCoord>(4);
                    toUnload.Add(c);
                }
            }

            if (toUnload == null) return;
            for (int i = 0; i < toUnload.Count; i++)
            {
                UnloadCell(toUnload[i]);
            }
        }

        private void UnloadCell(GridCoord c)
        {
            if (!_streamedCells.TryGetValue(c, out StreamedCellEntry entry)) return;
            _streamedCells.Remove(c);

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
            }

            for (int i = 0; i < entry.OwnedMeshes.Count; i++)
            {
                if (entry.OwnedMeshes[i] != null) Destroy(entry.OwnedMeshes[i]);
            }
            if (entry.Root != null) Destroy(entry.Root);
        }

        private IEnumerator StreamWorkerRoutine()
        {
            while (IsActiveInBattle)
            {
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
                        BuildStreamedCell(coord);
                    }
                }
                yield return null;
            }
        }

        private void BuildStreamedCell(GridCoord coord)
        {
            if (_activeBattle == null || _runtime?.Session == null || _streamRoot == null) return;

            CellBlueprint bp = _runtime.Session.World.GetCell(coord);
            Vector3 worldCenter = CellToBattleWorld(coord);

            GameObject root = new GameObject($"OWCell_{coord.X}_{coord.Y}_{bp.Biome}");
            root.transform.SetParent(_streamRoot.transform, false);
            root.transform.position = worldCenter;

            StreamedCellEntry entry = new StreamedCellEntry { Coord = coord, Root = root };

            // 1. Real LDOE terrain mesh seamlessly aligned at Y = 0 with continuous world-space RiggedBillow noise
            BuildSeamlessTerrainMesh(bp, worldCenter, entry);

            // 2. Real LDOE grass on vegetated biomes
            if (bp.Barrier == BarrierType.None
                && _grassMat != null
                && (bp.Biome == BiomeType.Meadow || bp.Biome == BiomeType.PineForest || bp.Biome == BiomeType.OakForest || bp.Biome == BiomeType.AshSwamp))
            {
                BuildSeamlessGrassMesh(bp, worldCenter, entry);
            }

            // 3. Barrier geometry + physical blocking colliders OR live biome props
            if (bp.Barrier != BarrierType.None)
            {
                BuildBarrierVisualsAndColliders(bp, entry);
            }
            else
            {
                PopulateRealBiomeProps(bp, entry);
            }

            _streamedCells[coord] = entry;
        }

        private void BuildSeamlessTerrainMesh(CellBlueprint bp, Vector3 worldCenter, StreamedCellEntry entry)
        {
            const int res = 17;
            int shadowLayer = LayerMask.NameToLayer("ShadowCasterDynamic");
            if (shadowLayer < 0) shadowLayer = 0;

            GameObject groundGo = ProceduralHelper.CreateEmptyGameObject(
                _groundMat != null ? _groundMat : _fallbackChunkMat,
                "Ground",
                shadowLayer,
                false,
                true);
            groundGo.transform.SetParent(entry.Root.transform, false);

            Mesh mesh = ProceduralHelper.GeneratePlaneMesh(groundGo, res, res, CellSpanX, CellSpanZ);
            entry.OwnedMeshes.Add(mesh);

            Vector3[] verts = mesh.vertices;
            Color32[] cols = new Color32[verts.Length];
            ILocationNoiseData noiseData = _activeBattle.Location;

            if (_groundMat != null && noiseData != null)
            {
                // Exact continuous LDOE noise matching LocationControllerChunkTerrain.ColorizeGround
                // with subtle biome channel bias inside the cell interior (smoothly fading to 0 at edges for invisible seams!)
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

                    // Soft edge blend factor (0 at cell border -> 1 inside cell) so biome texture weights never pop at the seam!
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

        private void PopulateRealBiomeProps(CellBlueprint bp, StreamedCellEntry entry)
        {
            if (!_propTemplates.ContainsKey("tree") || !_propTemplates.ContainsKey("rock"))
            {
                HarvestLivePropTemplates(_activeBattle);
            }
            _propTemplates.TryGetValue("tree", out List<GameObject> trees);
            _propTemplates.TryGetValue("rock", out List<GameObject> rocks);
            _propTemplates.TryGetValue("bush", out List<GameObject> bushes);
            _propTemplates.TryGetValue("log", out List<GameObject> logs);

            bool hasRealTrees = trees != null && trees.Count > 0;
            bool hasRealRocks = rocks != null && rocks.Count > 0;
            bool hasRealBushes = bushes != null && bushes.Count > 0;

            int propCount = bp.Biome == BiomeType.Meadow ? 18 : (bp.Biome == BiomeType.UrbanRuins ? 14 : 26);
            float usableX = CellSpanX * 0.44f;
            float usableZ = CellSpanZ * 0.44f;

            for (int i = 0; i < propCount; i++)
            {
                int h = WorldGenerator64.HashCellSeed((ulong)bp.CellSeed, i, 73);
                float rx = (((h & 1023) / 1023f) * 2f - 1f) * usableX;
                float rz = ((((h >> 10) & 1023) / 1023f) * 2f - 1f) * usableZ;
                if (bp.HasRoad && Mathf.Abs(rx) < 5.5f) continue;

                GameObject tpl = null;
                int pick = (h >> 20) & 15;
                if (bp.Biome == BiomeType.LimestoneQuarry || bp.Biome == BiomeType.CopperQuarry)
                {
                    tpl = (pick < 11 && hasRealRocks) ? rocks[pick % rocks.Count]
                        : (hasRealTrees ? trees[pick % trees.Count] : null);
                }
                else
                {
                    if (pick < 9 && hasRealTrees) tpl = trees[pick % trees.Count];
                    else if (pick < 12 && hasRealRocks) tpl = rocks[pick % rocks.Count];
                    else if (pick < 15 && hasRealBushes) tpl = bushes[pick % bushes.Count];
                    else if (logs != null && logs.Count > 0) tpl = logs[pick % logs.Count];
                    else if (hasRealTrees) tpl = trees[pick % trees.Count];
                }

                if (tpl == null) continue;

                GameObject inst = Instantiate(tpl, entry.Root.transform);
                inst.name = $"Prop_{i}";
                inst.transform.localPosition = new Vector3(rx, 0f, rz);
                inst.transform.localRotation = Quaternion.Euler(0f, ((h >> 24) & 255) * (360f / 255f), 0f);
                float s = 0.88f + (((h >> 6) & 31) / 31f) * 0.28f;
                inst.transform.localScale = Vector3.one * s;
                inst.SetActive(true);
            }
        }

        private void BuildBarrierVisualsAndColliders(CellBlueprint bp, StreamedCellEntry entry)
        {
            // Solid physical BoxCollider covering the entire impassable cell so CharacterController cannot enter
            GameObject colGo = new GameObject("BarrierCollider");
            colGo.transform.SetParent(entry.Root.transform, false);
            BoxCollider bc = colGo.AddComponent<BoxCollider>();
            bc.center = new Vector3(0f, 3.0f, 0f);
            bc.size = new Vector3(CellSpanX * 0.96f, 6.0f, CellSpanZ * 0.96f);

            List<Vector3> verts = new List<Vector3>(512);
            List<Color32> cols = new List<Color32>(512);
            List<int> tris = new List<int>(768);

            if (bp.Barrier == BarrierType.MountainRidge || bp.Barrier == BarrierType.WorldEdge)
            {
                Color cliff = bp.Region == RegionId.NorthOakWinter
                    ? new Color(0.55f, 0.60f, 0.66f, 1f)
                    : new Color(0.36f, 0.34f, 0.32f, 1f);
                for (int i = -2; i <= 2; i++)
                {
                    AddBox(verts, cols, tris, new Vector3(i * (CellSpanX * 0.19f), 5.5f, 0f), new Vector3(CellSpanX * 0.22f, 11f, CellSpanZ * 0.65f), cliff);
                }
            }
            else if (bp.Barrier == BarrierType.ConcreteWall)
            {
                AddBox(verts, cols, tris, new Vector3(0f, 3.2f, 0f), new Vector3(5.5f, 6.4f, CellSpanZ * 0.98f), new Color(0.45f, 0.46f, 0.48f, 1f));
            }
            else if (bp.Barrier == BarrierType.OceanWater || bp.Barrier == BarrierType.SwampRiver)
            {
                Color water = bp.Barrier == BarrierType.OceanWater
                    ? new Color(0.11f, 0.34f, 0.48f, 1f)
                    : new Color(0.18f, 0.26f, 0.17f, 1f);
                AddQuad(verts, cols, tris,
                    new Vector3(-CellSpanX * 0.5f, 0.15f, -CellSpanZ * 0.5f),
                    new Vector3(-CellSpanX * 0.5f, 0.15f,  CellSpanZ * 0.5f),
                    new Vector3( CellSpanX * 0.5f, 0.15f,  CellSpanZ * 0.5f),
                    new Vector3( CellSpanX * 0.5f, 0.15f, -CellSpanZ * 0.5f),
                    water);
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
                visGo.AddComponent<MeshRenderer>().sharedMaterial = _fallbackChunkMat;
            }
        }

        private void SpawnAmbientWildEnemies(CellBlueprint bp, Vector3 worldCenter, StreamedCellEntry entry)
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
                Vector3 spawnPos = worldCenter + new Vector3(ox, 0f, oz);

                try
                {
                    CharacterModel mob = _activeBattle.Location.Characters.AddAvatar(
                        pickId,
                        spawnPos,
                        _activeBattle.Location,
                        _activeBattle.Manager.Player,
                        ((h >> 16) & 255) * (360f / 255f),
                        $"ow_mob_{bp.Gx}_{bp.Gy}_{i}");
                    if (mob != null)
                    {
                        entry.SpawnedMobs.Add(mob);
                    }
                }
                catch { }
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
            if (_workerCoroutine != null) { StopCoroutine(_workerCoroutine); _workerCoroutine = null; }
            if (_navMeshCoroutine != null) { StopCoroutine(_navMeshCoroutine); _navMeshCoroutine = null; }

            _buildQueue.Clear();
            _queuedSet.Clear();

            foreach (var entry in _streamedCells.Values)
            {
                for (int i = 0; i < entry.OwnedMeshes.Count; i++)
                {
                    if (entry.OwnedMeshes[i] != null) Destroy(entry.OwnedMeshes[i]);
                }
                if (entry.Root != null) Destroy(entry.Root);
            }
            _streamedCells.Clear();
            _propTemplates.Clear();

            if (_expandedNavMeshInstance.valid) _expandedNavMeshInstance.Remove();
            if (_expandedNavMeshData != null) { Destroy(_expandedNavMeshData); _expandedNavMeshData = null; }
            if (_streamRoot != null) { Destroy(_streamRoot); _streamRoot = null; }

            _templatesRoot = null;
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

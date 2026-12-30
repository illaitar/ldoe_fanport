using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.GlobalMap;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Manager.ModelViews;
using Client.Core.OpenWorld;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Assets.Core.Game.OpenWorld
{
    /// <summary>
    /// Transforms the real native GlobalMap.unity scene (either standalone OR loaded additively over live Battle.unity)
    /// into the rich 64x64 Open World 3D Grid Map:
    /// - Sculpted 3D rolling relief with multi-biome LDOE ground blending (Grass/Sand, Rocky Stone/Urban Creep,
    ///   Murky Swamp, Crisp Winter Snow, Water) using GlobalMapGround + GlobalMapGroundOnTop shaders.
    /// - Organic winding cracked-asphalt highways & weathered dirt roads with strict on-road prop clearance
    ///   (keeping trees & rocks growing naturally right up to the roadside).
    /// - Dense full-scale 3D biome clusters (Pine, Oak, diverse Stone Quarries/Mines, Winter, Swamp),
    ///   impassable alpine Mountain Ranges, fortified Sector-7 Concrete Wall with Watchtower gates, and all 3D POIs.
    /// - Approved Variant 4 danger visualization: soft cartographic watercolor edge vignette + crisp thin dark grid.
    /// - Fixed native MapPointPlayer survivor/chopper icon via FollowPoint + animated Walk/Run/Ride travel.
    /// </summary>
    public sealed class OpenWorldGlobalMapSceneAdapter : MonoBehaviour
    {
        public const float TileSize = 4.5f;
        private const int FogOfWarLayer = 2;
        private const int TerrainLayer = 26;
        private const int PropLayer = 30;
        private const int OverlayLayer = 0;
        private const int SubDiv = 2; // 129x129 shared relief grid across 64x64 = silky smooth & fast!
        private const float HalfGrid = GridCoord.GridSize * 0.5f;
        private const float MapPitchDeg = 49f;

        private struct RoadSeg2D
        {
            public Vector2 A;
            public Vector2 B;
            public bool IsHighway;
            public float CumDist;
        }

        private struct RoadPoint
        {
            public Vector2 Pos;
            public Vector2 Perp;
            public float CumDist;
        }

        private sealed class RoadPolyline
        {
            public readonly List<RoadPoint> Points = new List<RoadPoint>();
            public bool IsHighway;
        }

        private OpenWorldRuntime _runtime;
        private GlobalMapController _gmCtrl;
        private Scene _ownerScene;
        private bool _isAdditiveOverlay;
        private float _worldOffsetY;

        private Transform _camSystem;
        private Camera _sceneCam;
        private Camera _iconsCam;
        private Camera _cloudsCam;
        private Light _mapSunLight;
        private QualitySetterGlobalMap _qualitySetter;

        private GameObject _worldRoot;
        private GameObject _propsRoot;
        private GameObject _eventsRoot;
        private GameObject _fogMasksRoot;
        private MeshFilter _fogMaskFilter;
        private GameObject _templatesRoot;
        private MeshFilter _gridOverlayFilter;
        private MeshFilter _dynamicOverlayFilter;
        private Material _overlayMat;

        // Harvested native LDOE materials
        private Material _matGrass;
        private Material _matSnow;
        private Material _matSwamp;
        private Material _matSwampOnTop;
        private Material _matCreep;
        private Material _matWater;
        private Material _matWall;
        private Material _matAsphalt;
        private Material _matDirtDecalSrc;
        private Material _fogDiscMat;

        private readonly Dictionary<string, GameObject> _sceneObjsByName = new Dictionary<string, GameObject>(StringComparer.Ordinal);
        private readonly Dictionary<string, GameObject> _templates = new Dictionary<string, GameObject>(StringComparer.Ordinal);
        private readonly List<UnityEngine.Object> _ownedAssets = new List<UnityEngine.Object>();
        private readonly HashSet<int> _spawnedPropCells = new HashSet<int>();
        private readonly HashSet<int> _spawnedWallCells = new HashSet<int>();
        private readonly Dictionary<int, List<RoadSeg2D>> _roadSegmentsByCell = new Dictionary<int, List<RoadSeg2D>>();
        private readonly List<RoadSeg2D> _allRoadSegments = new List<RoadSeg2D>(2048);
        private readonly List<RoadPolyline> _roadPolylines = new List<RoadPolyline>(512);
        private readonly Dictionary<int, List<Vector2>> _poiPadsByCell = new Dictionary<int, List<Vector2>>();

        private float[,] _cellHeightOffset;
        private int _lastFogDiscCount = -1;
        private int _lastTravelOverlayStamp = -1;
        private string _lastEventsSignature = string.Empty;

        // Camera control (North-Up, generous zoom 16..185)
        private Vector3 _camFocus;
        private float _camDistance = 54f;
        private bool _isDragging;
        private Vector2 _pressStartPos;
        private Vector2 _lastPointerPos;

        private GridCoord? _selectedCell;
        private FastTravelPlan _activePlan;
        private Selection<MapPoint> _owMapSelection;

        public bool IsAdditiveOverlay => _isAdditiveOverlay;
        public float WorldOffsetY => _worldOffsetY;

        public static Vector3 CellToWorld(int gx, int gy, float y = 0f)
        {
            return new Vector3((gx - HalfGrid + 0.5f) * TileSize, y, (gy - HalfGrid + 0.5f) * TileSize);
        }

        public static Vector3 CellToWorld(GridCoord c, float y = 0f) => CellToWorld(c.X, c.Y, y);

        public static GridCoord WorldToCell(Vector3 w)
        {
            int gx = Mathf.FloorToInt(w.x / TileSize + HalfGrid);
            int gy = Mathf.FloorToInt(w.z / TileSize + HalfGrid);
            return new GridCoord(gx, gy);
        }

        public Vector3 CellToWorldOnTerrain(GridCoord c, float extraLift = 0f)
        {
            Vector3 p = CellToWorld(c, 0f);
            p.y = SampleHeight(p.x, p.z) + _worldOffsetY + extraLift;
            return p;
        }

        public Vector3 WorldPointOnTerrain(float wx, float wz, float extraLift = 0f)
        {
            return new Vector3(wx, SampleHeight(wx, wz) + _worldOffsetY + extraLift, wz);
        }

        public void Init(OpenWorldRuntime runtime, GlobalMapController gmCtrl, bool isAdditiveOverlay = false, float worldOffsetY = 0f)
        {
            _runtime = runtime;
            _gmCtrl = gmCtrl;
            _isAdditiveOverlay = isAdditiveOverlay;
            _worldOffsetY = worldOffsetY;
            _ownerScene = gmCtrl != null ? gmCtrl.gameObject.scene : gameObject.scene;
            if (_runtime?.Session == null || _gmCtrl == null) return;

            IndexSceneObjects(_ownerScene);

            _camSystem = _gmCtrl.GlobalMapUiController?.Container?.CameraSystemTransform;
            MapFogOfWar initFow = FindComponentInScene<MapFogOfWar>(_ownerScene);
            _sceneCam = (initFow != null && initFow.ViewCamera != null)
                ? initFow.ViewCamera
                : (_camSystem != null ? _camSystem.Find("SceneCamera")?.GetComponent<Camera>() : null)
                  ?? _gmCtrl.GlobalMapUiController?.Container?.MapCamera;
            _iconsCam = _gmCtrl.GlobalMapUiController?.Container?.MapCamera;
            if (_camSystem != null)
            {
                Transform scTr = _camSystem.Find("SceneCamera");
                if (scTr != null)
                {
                    _cloudsCam = scTr.Find("CloudsCamera")?.GetComponent<Camera>();
                    if (_iconsCam == null || _iconsCam == _sceneCam)
                    {
                        _iconsCam = scTr.Find("IconsCamera")?.GetComponent<Camera>();
                    }
                }
            }

            _qualitySetter = FindComponentInScene<QualitySetterGlobalMap>(_ownerScene);
            _mapSunLight = _qualitySetter != null ? _qualitySetter.SunLight : FindComponentInScene<Light>(_ownerScene);
            _owMapSelection = new Selection<MapPoint>();

            if (_gmCtrl.GlobalMapUiController?.Container?.MapCameraDrag != null)
            {
                _gmCtrl.GlobalMapUiController.Container.MapCameraDrag.enabled = false;
            }

            CreateOverlayMaterial();
            HarvestNativeAssetsAndTemplates();
            HideLegacyStaticGlobalMapAndAllLayer2Fog();
            ConfigureCamerasLightingAndClouds(initFow);

            PrecomputeHeightsAndWindingRoads();
            BuildSculptedMultiBiomeTerrain();
            BuildWindingAsphaltRoads();
            BuildOverlayMeshes();
            RefreshFogAndProps();

            // Position native MapPointPlayer icon & GoIn button cleanly via FollowPoint (NEVER touch PlayerPoint.transform.position!)
            SyncPlayerIconAndGoInButton();

            CenterOnCell(_runtime.Session.ActiveCell);
            _selectedCell = _runtime.Session.ActiveCell;
            RebuildDynamicOverlay();

            Debug.Log($"[OpenWorldMap1to1] Ready 64x64 v2 GlobalMap (additive={_isAdditiveOverlay}, offsetY={_worldOffsetY:F0}): templates={_templates.Count} roads={_allRoadSegments.Count} clearCells={_lastFogDiscCount} props={_spawnedPropCells.Count}");
        }

        private void OnDestroy()
        {
            for (int i = 0; i < _ownedAssets.Count; i++)
            {
                if (_ownedAssets[i] != null) Destroy(_ownedAssets[i]);
            }
            _ownedAssets.Clear();
        }

        public void SetZoomForDiagnostics(float distance)
        {
            _camDistance = Mathf.Clamp(distance, 16f, 185f);
            ApplyCameraTransform();
        }

        public void CenterOnCell(GridCoord coord)
        {
            Vector3 p = CellToWorldOnTerrain(coord, 0f);
            _camFocus = new Vector3(p.x, _worldOffsetY, p.z);
            ClampCameraFocus();
            ApplyCameraTransform();
        }

        public void SelectCellForDiagnostics(GridCoord coord, bool openNativeDialog = false)
        {
            _selectedCell = coord;
            if (_runtime?.Session != null)
            {
                TravelCapabilities caps = _runtime.GetTravelCapabilities();
                _activePlan = _runtime.Session.PlanFastTravel(coord, caps);
            }
            RebuildDynamicOverlay();
            if (openNativeDialog)
            {
                OpenNativeGoToDialogForCell(coord);
            }
        }

        public void RefreshFogAndProps()
        {
            if (_runtime?.Session == null) return;
            WorldDefinition world = _runtime.Session.World;
            WorldMetaSave meta = _runtime.Session.Meta;

            RebuildCombinedFogClearMesh(meta);

            bool wallChanged = false;
            for (int i = 0; i < meta.Fog.Length; i++)
            {
                if (meta.Fog[i] < (byte)FogState.Scouted) continue;
                GridCoord gc = GridCoord.FromIndex(i);
                CellBlueprint bp = world.GetCell(gc);
                if ((bp.Barrier == BarrierType.ConcreteWall || bp.Poi == PoiType.WatchtowerEast) && _spawnedWallCells.Add(i))
                {
                    wallChanged = true;
                }
                if (_spawnedPropCells.Add(i))
                {
                    SpawnCell3DModels(bp, meta);
                }
            }

            if (wallChanged)
            {
                RebuildConcreteWallMesh();
            }

            RefreshDynamicEventProps(meta);
            RebuildStaticGridAndWatercolorOverlay();
            RebuildDynamicOverlay();
        }

        private void Update()
        {
            if (_runtime?.Session == null || _sceneCam == null) return;

            bool anyDialogOpen = _runtime.Manager?.ModelView?.DialogsModel != null
                && _runtime.Manager.ModelView.DialogsModel.IsAnyDialogOpened;

            // Update active animated Walk / Run / Ride travel along the path
            UpdateActiveMapTravel(Time.unscaledDeltaTime);

            Keyboard kb = Keyboard.current;
            if (kb != null && !anyDialogOpen)
            {
                if (kb.mKey.wasPressedThisFrame || (_isAdditiveOverlay && kb.escapeKey.wasPressedThisFrame))
                {
                    if (_isAdditiveOverlay)
                    {
                        _runtime.CloseAdditiveGlobalMapOverlay();
                    }
                    else if (!_runtime.IsMapTravelActive)
                    {
                        _runtime.ReturnFromGlobalMapToActiveCell();
                    }
                    return;
                }
                if (kb.spaceKey.wasPressedThisFrame)
                {
                    CenterOnCell(_runtime.Session.ActiveCell);
                }
                if (kb.equalsKey.isPressed || kb.numpadPlusKey.isPressed)
                {
                    _camDistance = Mathf.Clamp(_camDistance - 55f * Time.unscaledDeltaTime, 16f, 185f);
                }
                if (kb.minusKey.isPressed || kb.numpadMinusKey.isPressed)
                {
                    _camDistance = Mathf.Clamp(_camDistance + 55f * Time.unscaledDeltaTime, 16f, 185f);
                }

                float panSpeed = _camDistance * 1.15f * Time.unscaledDeltaTime;
                Vector3 move = Vector3.zero;
                if (kb.wKey.isPressed || kb.upArrowKey.isPressed) move.z += panSpeed;
                if (kb.sKey.isPressed || kb.downArrowKey.isPressed) move.z -= panSpeed;
                if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) move.x += panSpeed;
                if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) move.x -= panSpeed;
                if (move.sqrMagnitude > 0f)
                {
                    _camFocus += move;
                    ClampCameraFocus();
                }
            }

            Mouse mouse = Mouse.current;
            if (mouse != null && !anyDialogOpen)
            {
                bool overUi = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
                Vector2 curPos = mouse.position.ReadValue();

                float scrollY = mouse.scroll.ReadValue().y;
                if (Mathf.Abs(scrollY) > 0.01f && !overUi)
                {
                    _camDistance = Mathf.Clamp(_camDistance - scrollY * 0.35f, 16f, 185f);
                }

                if (mouse.leftButton.wasPressedThisFrame && !overUi)
                {
                    _isDragging = true;
                    _pressStartPos = curPos;
                    _lastPointerPos = curPos;
                }
                else if (mouse.leftButton.isPressed && _isDragging)
                {
                    Vector2 delta = curPos - _lastPointerPos;
                    _lastPointerPos = curPos;
                    float scale = _camDistance * 0.0022f;
                    _camFocus.x -= delta.x * scale;
                    _camFocus.z -= delta.y * scale;
                    ClampCameraFocus();
                }
                else if (mouse.leftButton.wasReleasedThisFrame && _isDragging)
                {
                    _isDragging = false;
                    if (Vector2.Distance(curPos, _pressStartPos) < 8f)
                    {
                        HandleCellClickAtScreenPos(curPos);
                    }
                }
            }

            ApplyCameraTransform();
        }

        private void LateUpdate()
        {
            if (_runtime?.Session == null) return;

            // Keep GlobalMap shader globals intact when running additively over Battle.unity!
            if (_isAdditiveOverlay)
            {
                ApplyGlobalMapShaderGlobals();
            }

            SyncPlayerIconAndGoInButton();
            HideLegacyObjectPoolPoints();
        }

        private void UpdateActiveMapTravel(float dt)
        {
            var tr = _runtime.ActiveMapTravel;
            if (tr == null || tr.Completed) return;

            tr.RemainingRealSec = Mathf.Max(0f, tr.RemainingRealSec - dt);
            float progress = tr.TotalRealSec > 0.01f ? Mathf.Clamp01(1f - tr.RemainingRealSec / tr.TotalRealSec) : 1f;

            // Compute current world position & facing direction along the A* path
            Vector3 curPos = EvaluateTravelPathWorldPos(tr, progress, out bool flipLeft, out GridCoord steppedCell);
            tr.CurrentWorldPos = curPos;
            tr.FlipLeft = flipLeft;

            // Smoothly follow moving player if user isn't dragging the camera
            if (!_isDragging)
            {
                _camFocus = Vector3.Lerp(_camFocus, new Vector3(curPos.x, _worldOffsetY, curPos.z), Mathf.Clamp01(dt * 4.5f));
                ClampCameraFocus();
            }

            // Progressively reveal radius-1 fog as the survivor crosses intermediate cells!
            if (steppedCell.IsValid && steppedCell != tr.LastRevealedCell)
            {
                tr.LastRevealedCell = steppedCell;
                _runtime.Session.RevealRadius1Around(steppedCell);
                RefreshFogAndProps();
            }

            int stamp = Mathf.FloorToInt(progress * 20f);
            if (stamp != _lastTravelOverlayStamp)
            {
                _lastTravelOverlayStamp = stamp;
                RebuildDynamicOverlay();
            }

            if (tr.RemainingRealSec <= 0f)
            {
                _runtime.FinishActiveMapTravel();
                _selectedCell = _runtime.Session.ActiveCell;
                _activePlan = null;
                RefreshFogAndProps();
                SyncPlayerIconAndGoInButton();
                _gmCtrl?.GlobalMapUiController?.Container?.MainUiController?.Container?.DestinationInfoController?.UpdateView();
                RebuildDynamicOverlay();
            }
        }

        private Vector3 EvaluateTravelPathWorldPos(OpenWorldMapTravelState tr, float t, out bool flipLeft, out GridCoord steppedCell)
        {
            flipLeft = tr.FlipLeft;
            steppedCell = tr.Start;
            if (tr.Path == null || tr.Path.Count == 0)
            {
                return CellToWorldOnTerrain(tr.Target, 0.2f);
            }
            if (tr.Path.Count == 1)
            {
                steppedCell = tr.Path[0];
                return CellToWorldOnTerrain(tr.Path[0], 0.2f);
            }

            float scaled = Mathf.Clamp01(t) * (tr.Path.Count - 1);
            int seg = Mathf.Min(tr.Path.Count - 2, Mathf.FloorToInt(scaled));
            float localT = scaled - seg;
            GridCoord a = tr.Path[seg];
            GridCoord b = tr.Path[seg + 1];
            steppedCell = localT < 0.5f ? a : b;

            Vector2 pa = EvalRoadCurveOrStraight(a, b, localT);
            Vector2 pNext = EvalRoadCurveOrStraight(a, b, Mathf.Min(1f, localT + 0.05f));
            float dx = pNext.x - pa.x;
            if (Mathf.Abs(dx) > 0.001f) flipLeft = dx < 0f;
            return WorldPointOnTerrain(pa.x, pa.y, 0.20f);
        }

        private void SyncPlayerIconAndGoInButton()
        {
            if (_runtime?.Session == null || _gmCtrl == null) return;
            var tr = _runtime.ActiveMapTravel;
            bool isMoving = tr != null && !tr.Completed;

            Vector3 pWorld = isMoving
                ? tr.CurrentWorldPos
                : CellToWorldOnTerrain(_runtime.Session.ActiveCell, 0.20f);

            // Drive native MapPointPlayer properly via SetOpenWorldPose (FollowPoint on UICanvas — NEVER overwrite transform.position!)
            if (_gmCtrl.Container?.PlayerPoint != null)
            {
                bool isRide = isMoving && tr.Mode == OpenWorldTravelMode.Ride;
                bool showTimer = isMoving && tr.Mode == OpenWorldTravelMode.Walk;
                int remSec = isMoving ? Mathf.CeilToInt(tr.RemainingRealSec) : 0;
                _gmCtrl.Container.PlayerPoint.SetOpenWorldPose(pWorld, isRide, isMoving && tr.FlipLeft, showTimer, remSec);
            }

            // Native "ВОЙТИ" button: visible when stationary, hidden while traveling
            var goIn = _gmCtrl.GlobalMapUiController?.Container?.GoInButtonController;
            if (goIn != null && goIn.GoInContainer != null)
            {
                bool showGoIn = !isMoving;
                if (goIn.GoInContainer.Root != null && goIn.GoInContainer.Root.activeSelf != showGoIn)
                {
                    goIn.GoInContainer.Root.SetActive(showGoIn);
                }
                if (showGoIn)
                {
                    goIn.GoInContainer.FollowPoint.Follow(pWorld + new Vector3(0f, 0f, -2.5f));
                }
            }
        }

        private void HandleCellClickAtScreenPos(Vector2 screenPos)
        {
            if (_sceneCam == null) return;
            if (_runtime.IsMapTravelActive)
            {
                _runtime.ShowNativeNotification("Вы в пути — дождитесь прибытия или нажмите Ускорить", OpenWorldToastKind.Info);
                return;
            }

            Ray ray = _sceneCam.ScreenPointToRay(screenPos);
            Plane groundPlane = new Plane(Vector3.up, new Vector3(0f, _worldOffsetY, 0f));
            if (!groundPlane.Raycast(ray, out float enter)) return;
            GridCoord picked = WorldToCell(ray.GetPoint(enter));
            if (!picked.IsValid) return;

            _runtime.Manager?.SoundManager?.PlaySound("sounds_interface_main_click");
            _selectedCell = picked;

            if (picked == _runtime.Session.ActiveCell)
            {
                _activePlan = null;
                RebuildDynamicOverlay();
                CenterOnCell(picked);
                return;
            }

            TravelCapabilities caps = _runtime.GetTravelCapabilities();
            _activePlan = _runtime.Session.PlanFastTravel(picked, caps);
            RebuildDynamicOverlay();

            if (_activePlan == null || !_activePlan.Reachable)
            {
                string reason = _activePlan?.BlockedReasonRu ?? "Ячейка скрыта туманом войны";
                _runtime.ShowNativeNotification(reason, OpenWorldToastKind.Barrier);
                return;
            }

            OpenNativeGoToDialogForCell(picked);
        }

        public void OpenNativeGoToDialogForCell(GridCoord target)
        {
            if (_runtime?.Session == null || _runtime.Manager == null) return;
            TravelCapabilities caps = _runtime.GetTravelCapabilities();
            FastTravelPlan plan = _runtime.Session.PlanFastTravel(target, caps);
            if (target != _runtime.Session.ActiveCell && (plan == null || !plan.Reachable))
            {
                _runtime.ShowNativeNotification(plan?.BlockedReasonRu ?? "Ячейка недоступна", OpenWorldToastKind.Barrier);
                return;
            }

            CellBlueprint bp = _runtime.Session.World.GetCell(target);
            string gmLocId = _runtime.ResolveValidGlobalMapLocationId(bp);
            if (!_runtime.Manager.References.GlobalMaps["0"].Locations.TryGetValue(gmLocId, out GlobalMapLocationDescription gmDesc))
            {
                return;
            }

            _runtime.SetPendingGoToCell(target, plan);
            MapPoint mapPoint = new MapPoint(gmDesc, CellToWorldOnTerrain(target, 0f));
            _owMapSelection.Item = mapPoint;

            Dictionary<string, object> dlgArgs = new Dictionary<string, object>
            {
                ["map_point_selection"] = _owMapSelection,
                ["map_point"] = mapPoint
            };
            _runtime.Manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams("go_to_location", dlgArgs), false);
        }

        private void ClampCameraFocus()
        {
            float lim = HalfGrid * TileSize + 10f;
            _camFocus.x = Mathf.Clamp(_camFocus.x, -lim, lim);
            _camFocus.z = Mathf.Clamp(_camFocus.z, -lim, lim);
            _camFocus.y = _worldOffsetY;
        }

        private void ApplyCameraTransform()
        {
            if (_camSystem != null)
            {
                _camSystem.position = _camFocus;
                _camSystem.rotation = Quaternion.identity;
            }
            if (_sceneCam != null)
            {
                Quaternion pitchRot = Quaternion.Euler(MapPitchDeg, 0f, 0f);
                _sceneCam.transform.localRotation = pitchRot;
                _sceneCam.transform.localPosition = pitchRot * new Vector3(0f, 0f, -_camDistance);
            }
        }

        private void CreateOverlayMaterial()
        {
            Shader shader = Shader.Find("Hidden/Internal-Colored") ?? Shader.Find("Sprites/Default");
            _overlayMat = new Material(shader);
            _overlayMat.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
            _overlayMat.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
            _overlayMat.SetInt("_Cull", (int)CullMode.Off);
            _overlayMat.SetInt("_ZWrite", 0);
            _ownedAssets.Add(_overlayMat);
        }

        private void IndexSceneObjects(Scene scene)
        {
            _sceneObjsByName.Clear();
            if (!scene.IsValid()) return;
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                IndexRecursive(root.transform, "");
            }
        }

        private void IndexRecursive(Transform tr, string parentPath)
        {
            string path = string.IsNullOrEmpty(parentPath) ? tr.name : (parentPath + "/" + tr.name);
            _sceneObjsByName[path] = tr.gameObject;
            if (!_sceneObjsByName.ContainsKey(tr.name))
            {
                _sceneObjsByName[tr.name] = tr.gameObject;
            }
            for (int i = 0; i < tr.childCount; i++)
            {
                IndexRecursive(tr.GetChild(i), path);
            }
        }

        private GameObject FindObj(string pathOrName)
        {
            if (_sceneObjsByName.TryGetValue(pathOrName, out GameObject go)) return go;
            return GameObject.Find(pathOrName);
        }

        private static T FindComponentInScene<T>(Scene scene) where T : Component
        {
            if (!scene.IsValid()) return UnityEngine.Object.FindFirstObjectByType<T>();
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                T c = root.GetComponentInChildren<T>(true);
                if (c != null) return c;
            }
            return null;
        }

        private Material FindMat(string path)
        {
            GameObject go = FindObj(path);
            if (go == null) return null;
            Renderer r = go.GetComponent<Renderer>() ?? go.GetComponentInChildren<Renderer>(true);
            return r != null ? r.sharedMaterial : null;
        }

        private void HarvestNativeAssetsAndTemplates()
        {
            _templatesRoot = new GameObject("_OWMapTemplates");
            _templatesRoot.transform.SetParent(transform, false);
            _templatesRoot.SetActive(false);

            _matGrass = FindMat("GlobalMap/Plane") ?? FindMat("Plane");
            _matSnow = FindMat("GlobalMap/PlaneSnow") ?? FindMat("PlaneSnow") ?? _matGrass;
            _matSwamp = FindMat("GlobalMap/PlaneSwamp") ?? FindMat("PlaneSwamp") ?? _matGrass;
            _matCreep = FindMat("GlobalMap/PlaneCreep") ?? FindMat("PlaneCreep") ?? _matGrass;
            _matWater = FindMat("GlobalMap/Water") ?? FindMat("Water") ?? _matGrass;
            _matWall = FindMat("GlobalMap/WastelandWall") ?? FindMat("WastelandWall") ?? _matCreep;
            _matAsphalt = FindMat("globalMapTown/road") ?? FindMat("road");
            _matDirtDecalSrc = FindMat("globalMapTown/grunt_road") ?? FindMat("grunt_road");

            // Create silky-blended GlobalMapGroundOnTop Swamp overlay using authentic Swamp textures!
            if (_matSwamp != null && _matCreep != null)
            {
                _matSwampOnTop = new Material(_matCreep);
                Texture swCoast = _matSwamp.GetTexture("_Tex3");
                Texture swMain = _matSwamp.GetTexture("_Tex4");
                if (swCoast != null) _matSwampOnTop.SetTexture("_MainTex", swCoast);
                if (swMain != null) _matSwampOnTop.SetTexture("_Tex2", swMain);
                _matSwampOnTop.SetTextureScale("_Tex2", new Vector2(0.045f, 0.045f));
                _ownedAssets.Add(_matSwampOnTop);
            }

            GameObject fogStart = FindObj("FogOfWar/DefaultZones/FogOfWarZone_Starting") ?? FindObj("FogOfWarZone_Starting");
            if (fogStart != null)
            {
                MeshRenderer mr = fogStart.GetComponent<MeshRenderer>();
                if (mr != null) _fogDiscMat = mr.sharedMaterial;
            }

            // Pure 3D biome templates (strip flat Dirt pads so trees & rocks stay full-scale!)
            HarvestVisualTemplate("pine_1", "GlobalMapLocations/Tier_0_Points/Trees_01_1", stripDirt: true, targetSize: 4.3f);
            HarvestVisualTemplate("pine_2", "GlobalMapLocations/Tier_1_Points/Trees_01_2", stripDirt: true, targetSize: 4.6f);
            HarvestVisualTemplate("oak", "GlobalMapLocations/Tier_2_Points/Trees_02_14", stripDirt: true, targetSize: 4.4f);
            HarvestVisualTemplate("stone_1", "GlobalMapLocations/Tier_0_Points/Stones_01_5", stripDirt: true, targetSize: 3.2f);
            HarvestVisualTemplate("stone_2", "GlobalMapLocations/Tier_1_Points/Stones_01_6", stripDirt: true, targetSize: 3.7f);
            HarvestVisualTemplate("stone_3", "GlobalMapLocations/Tier_1_Points/Stones_01_7", stripDirt: true, targetSize: 4.2f);
            HarvestVisualTemplate("quarry", "Quarry_GlobalMap_Main", stripDirt: true, targetSize: 3.9f);
            HarvestVisualTemplate("old_mine", "GlobalMap_OldMine_Main", stripDirt: true, targetSize: 3.8f);
            HarvestVisualTemplate("cliff_rock", "GlobalMapLocations/Tier_1_Points/Stones_01_7", stripDirt: true, targetSize: 5.2f);
            HarvestVisualTemplate("winter_1", "GlobalMapLocations/Tier_2_Points/Winter_Forest_normal", stripDirt: true, targetSize: 4.5f);
            HarvestVisualTemplate("winter_2", "GlobalMapLocations/Tier_2_Points/Winter_Forest_Hard", stripDirt: true, targetSize: 4.7f);
            HarvestVisualTemplate("swamp_1", "GlobalMapLocations/Tier_3_Points/GlobalMap_Wild_Mire", stripDirt: true, targetSize: 4.1f);
            HarvestVisualTemplate("swamp_2", "GlobalMapLocations/Tier_3_Points/GlobalMap_Sunk_Forest", stripDirt: true, targetSize: 4.1f);

            // Full 3D POI landmarks: strip flat Dirt skirts so MainBase/Bunker/Farm/Watchtower keep true scale & never sink!
            HarvestVisualTemplate("home", "GlobalMapLocations/MainBase/Mesh", stripDirt: true, targetSize: 3.35f);
            HarvestVisualTemplate("bunker_alpha", "GlobalMapLocations/Tier_1_Points/Shelter_01_8", stripDirt: true, targetSize: 3.70f);
            HarvestVisualTemplate("bunker_bravo", "GlobalMapLocations/Tier_1_Points/Shelter_02_19", stripDirt: true, targetSize: 3.70f);
            HarvestVisualTemplate("farm", "GlobalMapLocations/Tier_1_Points/Farm_01", stripDirt: true, targetSize: 3.75f);
            HarvestVisualTemplate("motel", "GlobalMapLocations/Tier_1_Points/Motel", stripDirt: true, targetSize: 3.55f);
            HarvestVisualTemplate("gas", "GlobalMapLocations/Tier_1_Points/New_Gas_Station_01", stripDirt: true, targetSize: 3.55f);
            HarvestVisualTemplate("police", "GlobalMapLocations/Town_Points/PoliceStation", stripDirt: true, targetSize: 3.80f);
            HarvestVisualTemplate("port", "GlobalMapLocations/Tier_1_Points/Port", stripDirt: true, targetSize: 4.10f);
            HarvestVisualTemplate("hub", "GlobalMapLocations/Town_Points/TransportHub", stripDirt: true, targetSize: 4.10f);
            HarvestVisualTemplate("fishing", "GlobalMapLocations/Tier_1_Points/FishingPier", stripDirt: true, targetSize: 3.50f);
            HarvestVisualTemplate("tower_east", "GlobalMapLocations/Tier_1_Points/Tower_town", stripDirt: true, targetSize: 1.75f);
            HarvestVisualTemplate("tower_north", "GlobalMapLocations/Tier_1_Points/Tower_1", stripDirt: true, targetSize: 1.75f);
            HarvestVisualTemplate("tower_west", "GlobalMapLocations/Tier_1_Points/GlobalMap_Swamp_TowerBoss", stripDirt: true, targetSize: 2.20f);
            HarvestVisualTemplate("tower_south", "GlobalMapLocations/Tier_1_Points/GlobalMap_WatchTower_Island", stripDirt: true, targetSize: 2.20f);
            HarvestVisualTemplate("bot_base", "GlobalMapLocations/Tier_1_5_Points/NewBase", stripDirt: true, targetSize: 3.15f);
            HarvestVisualTemplate("event", "GlobalMapLocations/Tier_2_Points/GlobalMap_Fall_BikeEvent", stripDirt: true, targetSize: 3.20f);
            HarvestVisualTemplate("ev_bike_fall", "GlobalMapLocations/Tier_2_Points/GlobalMap_Fall_BikeEvent", stripDirt: true, targetSize: 3.20f);
            HarvestVisualTemplate("ev_bike_summer", "GlobalMapLocations/Town_Points/GlobalMap_Summer_BikeEvent", stripDirt: true, targetSize: 3.25f);
            HarvestVisualTemplate("ev_bike_winter", "GlobalMapLocations/Tier_2_Points/GlobalMap_Winter_BikeEvent", stripDirt: true, targetSize: 3.25f);
            HarvestVisualTemplate("ev_oak", "GlobalMapLocations/Tier_2_Points/Trees_02_14", stripDirt: true, targetSize: 4.10f);
            HarvestVisualTemplate("ev_fishing", "GlobalMapLocations/Tier_1_Points/FishingPier", stripDirt: true, targetSize: 3.40f);
            HarvestVisualTemplate("ev_ship", "GlobalMapLocations/Upper_Sea_Points/GlobalMap_DeadIsland", stripDirt: true, targetSize: 3.60f);
            HarvestVisualTemplate("ev_camp", "GlobalMapLocations/Tier_1_Points/Boss_12", stripDirt: true, targetSize: 3.30f);
            HarvestVisualTemplate("ev_airdrop", "GlobalMapLocations/Tier_1_Points/Shelter_01_60", stripDirt: true, targetSize: 3.10f);
        }

        private void HarvestVisualTemplate(string key, string path, bool stripDirt, float targetSize)
        {
            GameObject src = FindObj(path);
            if (src == null)
            {
                string shortName = path.Substring(path.LastIndexOf('/') + 1);
                src = FindObj(shortName);
            }
            if (src == null) return;
            CloneMeshTemplate(key, src, stripDirt, targetSize);
        }

        private void CloneMeshTemplate(string key, GameObject src, bool stripDirt, float targetSize)
        {
            GameObject root = new GameObject("Tpl_" + key);
            root.transform.SetParent(_templatesRoot.transform, false);

            MeshFilter[] mfs = src.GetComponentsInChildren<MeshFilter>(true);
            Bounds combined = new Bounds();
            bool hasBounds = false;
            Matrix4x4 invRoot = src.transform.worldToLocalMatrix;

            for (int i = 0; i < mfs.Length; i++)
            {
                MeshFilter mf = mfs[i];
                if (mf == null || mf.sharedMesh == null) continue;
                MeshRenderer mr = mf.GetComponent<MeshRenderer>();
                if (mr == null || mr.sharedMaterial == null) continue;

                string n = mf.gameObject.name;
                if (mf.gameObject.layer == FogOfWarLayer || mf.gameObject.layer == 5) continue;
                if (n.IndexOf("FogOfWar", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                if (n.IndexOf("Marker", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                if (n.IndexOf("Tutorial", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                if (n.IndexOf("Overlay", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                if (n.IndexOf("Outline", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                if (n.IndexOf("ZombieAttack", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                if (n.IndexOf("Lines", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                if (n.Equals("Place", StringComparison.OrdinalIgnoreCase)) continue;
                if (mf.GetComponent<TMP_Text>() != null) continue;
                if (stripDirt && (n.IndexOf("Dirt", StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Sand", StringComparison.OrdinalIgnoreCase) >= 0
                    || n.Equals("Snow", StringComparison.OrdinalIgnoreCase)))
                {
                    continue;
                }

                GameObject part = new GameObject(n);
                part.layer = PropLayer;
                part.transform.SetParent(root.transform, false);
                Matrix4x4 rel = invRoot * mf.transform.localToWorldMatrix;
                part.transform.localPosition = rel.GetColumn(3);
                part.transform.localRotation = rel.rotation;
                part.transform.localScale = rel.lossyScale;

                part.AddComponent<MeshFilter>().sharedMesh = mf.sharedMesh;
                MeshRenderer pmr = part.AddComponent<MeshRenderer>();
                pmr.sharedMaterials = mr.sharedMaterials;
                pmr.shadowCastingMode = ShadowCastingMode.On;
                pmr.receiveShadows = true;

                Bounds localB = TransformBounds(rel, mf.sharedMesh.bounds);
                if (!hasBounds) { combined = localB; hasBounds = true; }
                else combined.Encapsulate(localB);
            }

            if (!hasBounds)
            {
                Destroy(root);
                return;
            }

            Vector3 shift = new Vector3(-combined.center.x, -combined.min.y, -combined.center.z);
            float maxFootprint = Mathf.Max(0.25f, Mathf.Max(combined.size.x, combined.size.z));
            float normScale = targetSize / maxFootprint;

            for (int i = 0; i < root.transform.childCount; i++)
            {
                Transform c = root.transform.GetChild(i);
                c.localPosition = (c.localPosition + shift) * normScale;
                c.localScale = c.localScale * normScale;
            }

            _templates[key] = root;
        }

        private static Bounds TransformBounds(Matrix4x4 m, Bounds b)
        {
            Vector3 c = m.MultiplyPoint3x4(b.center);
            Vector3 e = b.extents;
            Vector3 ax = m.MultiplyVector(new Vector3(e.x, 0f, 0f));
            Vector3 ay = m.MultiplyVector(new Vector3(0f, e.y, 0f));
            Vector3 az = m.MultiplyVector(new Vector3(0f, 0f, e.z));
            Vector3 ne = new Vector3(
                Mathf.Abs(ax.x) + Mathf.Abs(ay.x) + Mathf.Abs(az.x),
                Mathf.Abs(ax.y) + Mathf.Abs(ay.y) + Mathf.Abs(az.y),
                Mathf.Abs(ax.z) + Mathf.Abs(ay.z) + Mathf.Abs(az.z));
            return new Bounds(c, ne * 2f);
        }

        private void HideLegacyStaticGlobalMapAndAllLayer2Fog()
        {
            string[] rootsToHide = { "GlobalMap", "GlobalMapLocations", "Road", "globalMapTown", "WastelandClouds", "GrassGenerator" };
            for (int i = 0; i < rootsToHide.Length; i++)
            {
                GameObject go = FindObj(rootsToHide[i]);
                if (go != null) go.SetActive(false);
            }

            if (_gmCtrl?.Container != null)
            {
                if (_gmCtrl.Container.LocationPoints != null) _gmCtrl.Container.LocationPoints.gameObject.SetActive(false);
                if (_gmCtrl.Container.EventPoints != null) _gmCtrl.Container.EventPoints.gameObject.SetActive(false);
                if (_gmCtrl.Container.HordePoints != null) _gmCtrl.Container.HordePoints.gameObject.SetActive(false);
                if (_gmCtrl.Container.RaidPoints != null) _gmCtrl.Container.RaidPoints.gameObject.SetActive(false);
                if (_gmCtrl.Container.RepeatablePoints != null) _gmCtrl.Container.RepeatablePoints.gameObject.SetActive(false);
            }

            if (_ownerScene.IsValid())
            {
                foreach (GameObject root in _ownerScene.GetRootGameObjects())
                {
                    TextMeshPro[] worldLabels = root.GetComponentsInChildren<TextMeshPro>(true);
                    for (int i = 0; i < worldLabels.Length; i++)
                    {
                        if (worldLabels[i] != null && worldLabels[i].gameObject.layer != 5)
                        {
                            worldLabels[i].gameObject.SetActive(false);
                        }
                    }

                    Renderer[] allRenderers = root.GetComponentsInChildren<Renderer>(true);
                    for (int i = 0; i < allRenderers.Length; i++)
                    {
                        Renderer r = allRenderers[i];
                        if (r == null) continue;
                        if (r.gameObject.layer == FogOfWarLayer)
                        {
                            r.enabled = false;
                            r.gameObject.SetActive(false);
                        }
                        else if (r.gameObject.layer == 1 && r.gameObject.name != "Clouds" && r.gameObject.name != "DistortQuad")
                        {
                            r.enabled = false;
                            r.gameObject.SetActive(false);
                        }
                    }
                }
            }

            HideLegacyObjectPoolPoints();

            if (_gmCtrl.GlobalMapUiController?.Container?.MapPointersController != null)
            {
                _gmCtrl.GlobalMapUiController.Container.MapPointersController.gameObject.SetActive(false);
            }
        }

        private void HideLegacyObjectPoolPoints()
        {
            Transform pt = _gmCtrl?.ObjectPool?.CachedTransform;
            if (pt == null) return;
            for (int i = 0; i < pt.childCount; i++)
            {
                GameObject ch = pt.GetChild(i).gameObject;
                if (ch.activeSelf && (ch.name.IndexOf("Point", StringComparison.OrdinalIgnoreCase) >= 0
                    || ch.name.IndexOf("Raid", StringComparison.OrdinalIgnoreCase) >= 0
                    || ch.name.IndexOf("Horde", StringComparison.OrdinalIgnoreCase) >= 0
                    || ch.name.IndexOf("Event", StringComparison.OrdinalIgnoreCase) >= 0))
                {
                    ch.SetActive(false);
                }
            }
        }

        private void ConfigureCamerasLightingAndClouds(MapFogOfWar fow)
        {
            if (_sceneCam != null)
            {
                _sceneCam.farClipPlane = 550f;
                if (_isAdditiveOverlay) _sceneCam.depth = 30f;
            }
            if (_iconsCam != null && _iconsCam != _sceneCam)
            {
                _iconsCam.farClipPlane = 550f;
                _iconsCam.transform.localPosition = Vector3.zero;
                _iconsCam.transform.localRotation = Quaternion.identity;
            }
            if (_cloudsCam != null)
            {
                _cloudsCam.farClipPlane = 550f;
                _cloudsCam.transform.localPosition = Vector3.zero;
                _cloudsCam.transform.localRotation = Quaternion.identity;
            }

            if (_isAdditiveOverlay)
            {
                // Elevate GlobalMap UI cameras above Battle cameras & disable duplicate AudioListener / EventSystem
                foreach (GameObject root in _ownerScene.GetRootGameObjects())
                {
                    foreach (Camera cam in root.GetComponentsInChildren<Camera>(true))
                    {
                        if (cam == _sceneCam || cam == _iconsCam || cam == _cloudsCam) continue;
                        if (cam.name.Contains("UICamera")) cam.depth = 35f;
                        else if (cam.name.Contains("UIPointsCamera")) cam.depth = 32f;
                    }
                    foreach (AudioListener al in root.GetComponentsInChildren<AudioListener>(true))
                    {
                        al.enabled = false;
                    }
                    foreach (EventSystem es in root.GetComponentsInChildren<EventSystem>(true))
                    {
                        es.enabled = false;
                    }
                }
            }

            if (_camSystem != null)
            {
                // Keep Clouds' original camera-facing localRotation (Euler 35,0,0) — NEVER reset to identity!
                Transform cloudsTr = _camSystem.Find("Clouds");
                if (cloudsTr != null)
                {
                    cloudsTr.localScale = new Vector3(600f, 600f, 600f);
                }
            }

            GameObject paper = FindObj("Paper");
            if (paper != null)
            {
                paper.transform.position = new Vector3(0f, _worldOffsetY - 3.5f, 0f);
                paper.transform.localScale = new Vector3(1600f, 1600f, 100f);
            }

            if (fow != null)
            {
                if (fow.DistortQuad != null)
                {
                    fow.DistortQuad.transform.position = new Vector3(0f, _worldOffsetY, 0f);
                    fow.DistortQuad.transform.localScale = new Vector3(800f, 800f, 1f);
                }
                fow.enabled = true;
            }

            ApplyGlobalMapShaderGlobals();
        }

        private void ApplyGlobalMapShaderGlobals()
        {
            Shader.DisableKeyword("FOGMASKDISABLED");
            Shader.EnableKeyword("FOG");
            Shader.EnableKeyword("ULTRA");
            if (_qualitySetter != null)
            {
                if (_qualitySetter._cloudTexture != null)
                {
                    Shader.SetGlobalTexture("_CloudShadowTex", _qualitySetter._cloudTexture);
                    Shader.SetGlobalVector("_CloudShadowTex_ST", _qualitySetter._cloudTileOffset);
                }
                Shader.SetGlobalColor("_FogColor", _qualitySetter.FogColor);
                float diff = Mathf.Max(0.01f, _qualitySetter.FogDistance.y - _qualitySetter.FogDistance.x);
                Shader.SetGlobalFloat("_FogParamZ", -1f / diff);
                Shader.SetGlobalFloat("_FogParamW", _qualitySetter.FogDistance.y / diff);
                Shader.SetGlobalFloat("_FarFogPower", 1f);
            }
            if (_mapSunLight != null)
            {
                Vector3 fwd = _mapSunLight.transform.forward;
                Shader.SetGlobalVector("_SunLightData", new Vector4(-fwd.x, -fwd.y, -fwd.z, 0f));
                Shader.SetGlobalColor("_SunLightColor", _mapSunLight.color * _mapSunLight.intensity);
            }
        }

        private void PrecomputeHeightsAndWindingRoads()
        {
            WorldDefinition world = _runtime.Session.World;
            int N = GridCoord.GridSize;
            _cellHeightOffset = new float[N, N];
            _roadSegmentsByCell.Clear();
            _allRoadSegments.Clear();
            _roadPolylines.Clear();
            _poiPadsByCell.Clear();

            for (int y = 0; y < N; y++)
            {
                for (int x = 0; x < N; x++)
                {
                    CellBlueprint bp = world.GetCell(x, y);
                    if (bp.Barrier == BarrierType.MountainRidge || bp.Barrier == BarrierType.WorldEdge)
                        _cellHeightOffset[x, y] = 2.25f;
                    else if (bp.Barrier == BarrierType.OceanWater || bp.Barrier == BarrierType.SwampRiver || bp.Biome == BiomeType.Ocean)
                        _cellHeightOffset[x, y] = -0.45f;
                    else if (bp.Biome == BiomeType.AshSwamp)
                        _cellHeightOffset[x, y] = -0.20f;
                    else if (bp.Biome == BiomeType.LimestoneQuarry || bp.Biome == BiomeType.CopperQuarry)
                        _cellHeightOffset[x, y] = 0.25f;
                    else if (bp.Poi != PoiType.None || bp.HasRoad || bp.Barrier == BarrierType.ConcreteWall)
                        _cellHeightOffset[x, y] = 0.0f;
                    else
                        _cellHeightOffset[x, y] = 0.08f;

                    if (bp.Poi != PoiType.None && bp.PoiAnchor == bp.Coord)
                    {
                        Vector3 pc = CellToWorld(bp.Coord, 0f);
                        bool isLarge = bp.Poi == PoiType.BunkerAlpha || bp.Poi == PoiType.BunkerBravo
                            || bp.Poi == PoiType.Farm || bp.Poi == PoiType.PoliceStation
                            || bp.Poi == PoiType.TransportHub || bp.Poi == PoiType.Port;
                        if (isLarge) pc += new Vector3(TileSize * 0.5f, 0f, TileSize * 0.5f);
                        RegisterPoiPad(bp.Coord, new Vector2(pc.x, pc.z));
                    }

                    if (!bp.HasRoad) continue;
                    GridCoord a = bp.Coord;
                    if ((bp.RoadMask & RoadEdgeFlags.East) != 0 && x + 1 < N)
                        BuildWindingRoadEdge(world, a, new GridCoord(x + 1, y));
                    if ((bp.RoadMask & RoadEdgeFlags.North) != 0 && y + 1 < N)
                        BuildWindingRoadEdge(world, a, new GridCoord(x, y + 1));
                }
            }
        }

        private void RegisterPoiPad(GridCoord anchor, Vector2 centerXZ)
        {
            for (int dy = -1; dy <= 1; dy++)
            {
                for (int dx = -1; dx <= 1; dx++)
                {
                    GridCoord nb = new GridCoord(anchor.X + dx, anchor.Y + dy);
                    if (!nb.IsValid) continue;
                    int idx = nb.ToIndex();
                    if (!_poiPadsByCell.TryGetValue(idx, out List<Vector2> list))
                    {
                        list = new List<Vector2>(4);
                        _poiPadsByCell[idx] = list;
                    }
                    list.Add(centerXZ);
                }
            }
        }

        private float DistToNearestPoi(float wx, float wz)
        {
            GridCoord c = WorldToCell(new Vector3(wx, 0f, wz));
            if (!c.IsValid || !_poiPadsByCell.TryGetValue(c.ToIndex(), out List<Vector2> pads)) return 99f;
            float md = 99f;
            for (int i = 0; i < pads.Count; i++)
            {
                float dx = wx - pads[i].x, dz = wz - pads[i].y;
                float d = Mathf.Sqrt(dx * dx + dz * dz);
                if (d < md) md = d;
            }
            return md;
        }

        private Vector2 GetCellRoadAnchor(WorldDefinition world, GridCoord c)
        {
            Vector3 ctr = CellToWorld(c, 0f);
            CellBlueprint bp = world.GetCell(c);
            // Keep road anchors exact at POIs, Watchtower gates & concrete wall crossings so roads enter gates cleanly!
            if (bp.Poi != PoiType.None || bp.IsWatchtowerPass || bp.Barrier != BarrierType.None)
                return new Vector2(ctr.x, ctr.z);

            int h = WorldGenerator64.HashCellSeed(world.Seed, c.X, c.Y);
            float ox = (((h & 255) / 255f) * 2f - 1f) * 0.72f;
            float oz = ((((h >> 8) & 255) / 255f) * 2f - 1f) * 0.72f;
            return new Vector2(ctr.x + ox, ctr.z + oz);
        }

        private Vector2 EvalRoadCurveOrStraight(GridCoord a, GridCoord b, float t)
        {
            WorldDefinition world = _runtime.Session.World;
            Vector2 p0 = GetCellRoadAnchor(world, a);
            Vector2 p2 = GetCellRoadAnchor(world, b);
            Vector2 dir = p2 - p0;
            float len = dir.magnitude;
            if (len < 0.01f) return p0;
            Vector2 perp = new Vector2(-dir.y / len, dir.x / len);
            int h = WorldGenerator64.HashCellSeed(world.Seed ^ 0x9E3779B9UL, a.X + b.X * 67, a.Y + b.Y * 131);
            float bend = (((h & 511) / 511f) * 2f - 1f) * 1.15f;
            // Dampen bend right next to gates/barriers
            CellBlueprint bpa = world.GetCell(a);
            CellBlueprint bpb = world.GetCell(b);
            if (bpa.IsWatchtowerPass || bpb.IsWatchtowerPass) bend *= 0.25f;
            Vector2 p1 = (p0 + p2) * 0.5f + perp * bend;

            float u = 1f - t;
            return u * u * p0 + 2f * u * t * p1 + t * t * p2;
        }

        private void BuildWindingRoadEdge(WorldDefinition world, GridCoord a, GridCoord b)
        {
            CellBlueprint bpa = world.GetCell(a);
            CellBlueprint bpb = world.GetCell(b);
            // Variant 3: main weathered asphalt highways connect Home/Watchtowers/Bunkers/City;
            // side trails to Farm/Motel/Quarries render as soft noise-feathered dirt roads!
            bool isHighway = bpa.Region == RegionId.EastCity || bpb.Region == RegionId.EastCity
                || bpa.Poi == PoiType.Home || bpb.Poi == PoiType.Home
                || bpa.IsWatchtowerPass || bpb.IsWatchtowerPass
                || bpa.Poi == PoiType.BunkerAlpha || bpb.Poi == PoiType.BunkerAlpha
                || bpa.Poi == PoiType.BunkerBravo || bpb.Poi == PoiType.BunkerBravo
                || ((a.X == world.HomeCell.X && b.X == world.HomeCell.X) || (a.Y == world.HomeCell.Y && b.Y == world.HomeCell.Y));

            const int steps = 8;
            List<Vector2> raw = new List<Vector2>(steps + 1);
            for (int s = 0; s <= steps; s++)
            {
                raw.Add(EvalRoadCurveOrStraight(a, b, s / (float)steps));
            }

            RoadPolyline poly = new RoadPolyline { IsHighway = isHighway };
            float cumBase = ((a.X * 13 + a.Y * 29) & 63) * 0.41f;
            float cum = cumBase;
            for (int i = 0; i < raw.Count; i++)
            {
                if (i > 0) cum += Vector2.Distance(raw[i - 1], raw[i]);
                Vector2 pPrev = raw[Mathf.Max(0, i - 1)];
                Vector2 pNext = raw[Mathf.Min(raw.Count - 1, i + 1)];
                Vector2 dir = pNext - pPrev;
                if (dir.sqrMagnitude < 1e-6f) dir = Vector2.up;
                else dir.Normalize();
                poly.Points.Add(new RoadPoint { Pos = raw[i], Perp = new Vector2(-dir.y, dir.x), CumDist = cum });

                if (i > 0)
                {
                    RoadSeg2D seg = new RoadSeg2D { A = raw[i - 1], B = raw[i], IsHighway = isHighway, CumDist = cum };
                    _allRoadSegments.Add(seg);
                    RegisterRoadSegInCell(a.ToIndex(), seg);
                    RegisterRoadSegInCell(b.ToIndex(), seg);
                }
            }
            _roadPolylines.Add(poly);
        }

        private void RegisterRoadSegInCell(int cellIdx, RoadSeg2D seg)
        {
            if (!_roadSegmentsByCell.TryGetValue(cellIdx, out List<RoadSeg2D> list))
            {
                list = new List<RoadSeg2D>(8);
                _roadSegmentsByCell[cellIdx] = list;
            }
            list.Add(seg);
        }

        private float DistToWindingRoad(float wx, float wz)
        {
            GridCoord c = WorldToCell(new Vector3(wx, 0f, wz));
            float minDist = 99f;
            for (int dy = -1; dy <= 1; dy++)
            {
                for (int dx = -1; dx <= 1; dx++)
                {
                    GridCoord nb = new GridCoord(c.X + dx, c.Y + dy);
                    if (!nb.IsValid) continue;
                    if (!_roadSegmentsByCell.TryGetValue(nb.ToIndex(), out List<RoadSeg2D> segs)) continue;
                    for (int i = 0; i < segs.Count; i++)
                    {
                        float d = DistPointToSeg2D(wx, wz, segs[i].A.x, segs[i].A.y, segs[i].B.x, segs[i].B.y);
                        if (d < minDist) minDist = d;
                    }
                }
            }
            return minDist;
        }

        private static float DistPointToSeg2D(float px, float pz, float ax, float az, float bx, float bz)
        {
            float vx = bx - ax, vz = bz - az;
            float wx = px - ax, wz = pz - az;
            float lenSq = vx * vx + vz * vz;
            float t = lenSq > 1e-5f ? Mathf.Clamp01((wx * vx + wz * vz) / lenSq) : 0f;
            float dx = px - (ax + vx * t);
            float dz = pz - (az + vz * t);
            return Mathf.Sqrt(dx * dx + dz * dz);
        }

        private float SampleBilinear(float wx, float wz, Func<int, int, float> cellVal)
        {
            int N = GridCoord.GridSize;
            float fx = wx / TileSize + HalfGrid - 0.5f;
            float fz = wz / TileSize + HalfGrid - 0.5f;
            int x0 = Mathf.Clamp(Mathf.FloorToInt(fx), 0, N - 1);
            int z0 = Mathf.Clamp(Mathf.FloorToInt(fz), 0, N - 1);
            int x1 = Mathf.Clamp(x0 + 1, 0, N - 1);
            int z1 = Mathf.Clamp(z0 + 1, 0, N - 1);
            float tx = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(fx - x0));
            float tz = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(fz - z0));
            return Mathf.Lerp(
                Mathf.Lerp(cellVal(x0, z0), cellVal(x1, z0), tx),
                Mathf.Lerp(cellVal(x0, z1), cellVal(x1, z1), tx),
                tz);
        }

        private float SampleHeight(float wx, float wz)
        {
            if (_cellHeightOffset == null) return 0f;
            float n1 = Mathf.PerlinNoise(wx * 0.05f + 13.7f, wz * 0.05f + 7.3f);
            float n2 = Mathf.PerlinNoise(wx * 0.13f + 41.1f, wz * 0.13f + 29.4f);
            float hills = ((n1 * 0.72f + n2 * 0.28f) - 0.42f) * 0.85f;
            float baseOffset = SampleBilinear(wx, wz, (x, y) => _cellHeightOffset[x, y]);

            WorldDefinition world = _runtime.Session.World;
            float mtnW = SampleBilinear(wx, wz, (x, y) =>
            {
                BarrierType bt = world.GetCell(x, y).Barrier;
                return (bt == BarrierType.MountainRidge || bt == BarrierType.WorldEdge) ? 1f : 0f;
            });
            if (mtnW > 0.05f)
            {
                float crag = Mathf.Abs(Mathf.PerlinNoise(wx * 0.22f + 5f, wz * 0.22f + 9f) - 0.45f) * 2.2f;
                hills += crag * mtnW;
            }

            float h = hills + baseOffset;

            float roadDist = DistToWindingRoad(wx, wz);
            float roadFlatten = 1f - Mathf.SmoothStep(0.35f, 1.15f, roadDist);
            h = Mathf.Lerp(h, baseOffset * 0.20f, roadFlatten * 0.85f);

            // Smoothly level flat foundation pad under EVERY POI (Home, Bunker, Farm, Motel, Watchtowers) -> zero sinking!
            float poiDist = DistToNearestPoi(wx, wz);
            float poiFlatten = 1f - Mathf.SmoothStep(1.45f, 2.75f, poiDist);
            h = Mathf.Lerp(h, 0.05f, poiFlatten);

            return h;
        }

        private float CellGrassAlpha(int gx, int gy)
        {
            CellBlueprint bp = _runtime.Session.World.GetCell(gx, gy);
            if (bp.Barrier == BarrierType.MountainRidge || bp.Barrier == BarrierType.WorldEdge) return 0.0f;
            if (bp.Barrier == BarrierType.ConcreteWall) return 0.05f;
            if (bp.Poi == PoiType.Home) return 0.22f;
            if (bp.Poi == PoiType.BunkerAlpha || bp.Poi == PoiType.BunkerBravo || bp.IsWatchtowerPass) return 0.10f;
            if (bp.Poi == PoiType.Motel || bp.Poi == PoiType.GasStation || bp.Poi == PoiType.PoliceStation) return 0.18f;
            if (bp.Poi == PoiType.Farm) return 0.42f;
            switch (bp.Biome)
            {
                case BiomeType.LimestoneQuarry:
                case BiomeType.CopperQuarry:
                    return bp.Danger == DangerTier.Red ? 0.0f : (bp.Danger == DangerTier.Yellow ? 0.04f : 0.10f);
                case BiomeType.UrbanRuins: return 0.05f;
                case BiomeType.OakForest: return 0.36f;
                case BiomeType.PineForest:
                    return bp.Danger == DangerTier.Red ? 0.48f : (bp.Danger == DangerTier.Yellow ? 0.72f : 0.90f);
                case BiomeType.Meadow: return 1.0f;
                default: return 0.75f;
            }
        }

        private void BuildSculptedMultiBiomeTerrain()
        {
            _worldRoot = new GameObject("_OW64GlobalMapWorld");
            _worldRoot.transform.SetParent(transform, false);

            _propsRoot = new GameObject("_OW64Props");
            _propsRoot.transform.SetParent(_worldRoot.transform, false);

            _eventsRoot = new GameObject("_OW64Events");
            _eventsRoot.transform.SetParent(_worldRoot.transform, false);

            _fogMasksRoot = new GameObject("_OW64FogClearMasks");
            _fogMasksRoot.layer = FogOfWarLayer;
            _fogMasksRoot.transform.SetParent(_worldRoot.transform, false);
            _fogMaskFilter = _fogMasksRoot.AddComponent<MeshFilter>();
            MeshRenderer fogMr = _fogMasksRoot.AddComponent<MeshRenderer>();
            fogMr.sharedMaterial = _fogDiscMat;
            fogMr.shadowCastingMode = ShadowCastingMode.Off;
            fogMr.receiveShadows = false;

            WorldDefinition world = _runtime.Session.World;

            // 1. Base Grass/Sand terrain with organic roadbed shoulder + POI sandy courtyard clearings
            BuildTerrainLayerMesh(_matGrass, 0f, isOnTopShader: false,
                (wx, wz) => 1f,
                (wx, wz) =>
                {
                    float baseA = SampleBilinear(wx, wz, CellGrassAlpha);
                    float rd = DistToWindingRoad(wx, wz);
                    float noiseEdge = (Mathf.PerlinNoise(wx * 0.45f + 2f, wz * 0.45f + 5f) - 0.5f) * 0.50f;
                    float roadCarve = 1f - Mathf.SmoothStep(0.36f, 1.30f + noiseEdge, rd);
                    float a = Mathf.Lerp(baseA, 0.02f, roadCarve * 0.92f);
                    float pd = DistToNearestPoi(wx, wz);
                    float poiClearing = 1f - Mathf.SmoothStep(1.10f, 2.35f, pd);
                    return Mathf.Lerp(a, 0.08f, poiClearing * 0.85f);
                }, "TerrainBase");

            // 2. Rocky Stone & Urban Creep overlay (GlobalMapGroundOnTop: g = 1 - opacity!)
            if (_matCreep != null && _matCreep != _matGrass)
            {
                BuildTerrainLayerMesh(_matCreep, 0.020f, isOnTopShader: true,
                    (wx, wz) => SampleBilinear(wx, wz, (x, y) =>
                    {
                        CellBlueprint bp = world.GetCell(x, y);
                        if (bp.Biome == BiomeType.UrbanRuins || bp.Barrier == BarrierType.ConcreteWall) return 1.0f;
                        if (bp.Barrier == BarrierType.MountainRidge || bp.Barrier == BarrierType.WorldEdge) return 1.0f;
                        if (bp.Biome == BiomeType.LimestoneQuarry || bp.Biome == BiomeType.CopperQuarry)
                            return bp.Danger == DangerTier.Red ? 0.98f : (bp.Danger == DangerTier.Yellow ? 0.88f : 0.76f);
                        if (bp.Poi == PoiType.BunkerAlpha || bp.Poi == PoiType.BunkerBravo) return 0.65f;
                        return 0f;
                    }),
                    (wx, wz) => SampleBilinear(wx, wz, (x, y) =>
                    {
                        CellBlueprint bp = world.GetCell(x, y);
                        if (bp.Biome == BiomeType.LimestoneQuarry && bp.Danger == DangerTier.Green) return 0.45f;
                        if (bp.Biome == BiomeType.LimestoneQuarry && bp.Danger == DangerTier.Yellow) return 0.75f;
                        return 1.0f;
                    }), "TerrainRockyAndUrban");
            }

            // 3. Murky Swamp overlay (GlobalMapGroundOnTop clone with Swamp textures!)
            if (_matSwampOnTop != null)
            {
                BuildTerrainLayerMesh(_matSwampOnTop, 0.026f, isOnTopShader: true,
                    (wx, wz) => SampleBilinear(wx, wz, (x, y) => world.GetCell(x, y).Biome == BiomeType.AshSwamp ? 1.0f : 0f),
                    (wx, wz) => 0.92f, "TerrainSwamp");
            }

            // 4. Winter Snow overlay (GlobalMapTerrainSnow)
            if (_matSnow != null && _matSnow != _matGrass)
            {
                BuildTerrainLayerMesh(_matSnow, 0.034f, isOnTopShader: true,
                    (wx, wz) => SampleBilinear(wx, wz, (x, y) =>
                    {
                        CellBlueprint bp = world.GetCell(x, y);
                        if (bp.Biome == BiomeType.SnowyPine || bp.Biome == BiomeType.CopperQuarry) return 1.0f;
                        if (bp.Barrier == BarrierType.MountainRidge && bp.Gy > 42) return 0.85f;
                        return 0f;
                    }),
                    (wx, wz) => SampleBilinear(wx, wz, (x, y) => world.GetCell(x, y).Biome == BiomeType.SnowyPine ? 0.85f : 0.40f),
                    "TerrainSnow");
            }

            // 5. Ocean & Swamp River Water plane
            if (_matWater != null && _matWater != _matGrass)
            {
                BuildWaterCellsMesh();
            }
        }

        private void BuildTerrainLayerMesh(Material mat, float yOffset, bool isOnTopShader, Func<float, float, float> opacityFunc, Func<float, float, float> mixFunc, string name)
        {
            if (mat == null) return;
            int N = GridCoord.GridSize;
            int vxCount = N * SubDiv + 1;
            float halfW = N * TileSize * 0.5f;
            float step = TileSize / SubDiv;

            Vector3[] verts = new Vector3[vxCount * vxCount];
            Color32[] cols = new Color32[verts.Length];
            Vector2[] uvs = new Vector2[verts.Length];
            List<int> tris = new List<int>((vxCount - 1) * (vxCount - 1) * 6);

            for (int vz = 0; vz < vxCount; vz++)
            {
                float wz = -halfW + vz * step;
                for (int vx = 0; vx < vxCount; vx++)
                {
                    float wx = -halfW + vx * step;
                    float wy = SampleHeight(wx, wz) + _worldOffsetY + yOffset;
                    float op = Mathf.Clamp01(opacityFunc(wx, wz));
                    float mix = Mathf.Clamp01(mixFunc(wx, wz));
                    int idx = vz * vxCount + vx;
                    verts[idx] = new Vector3(wx, wy, wz);
                    cols[idx] = isOnTopShader
                        ? new Color32(255, (byte)((1f - op) * 255f), 255, (byte)(mix * 255f))
                        : new Color32(255, 255, 255, (byte)(mix * 255f));
                    uvs[idx] = new Vector2(wx, wz);
                }
            }

            for (int vz = 0; vz < vxCount - 1; vz++)
            {
                for (int vx = 0; vx < vxCount - 1; vx++)
                {
                    int i00 = vz * vxCount + vx;
                    int i10 = i00 + 1;
                    int i01 = i00 + vxCount;
                    int i11 = i01 + 1;
                    if (isOnTopShader && cols[i00].g == 255 && cols[i10].g == 255 && cols[i01].g == 255 && cols[i11].g == 255)
                        continue;
                    tris.Add(i00); tris.Add(i01); tris.Add(i11);
                    tris.Add(i00); tris.Add(i11); tris.Add(i10);
                }
            }

            if (tris.Count == 0) return;
            GameObject go = new GameObject(name);
            go.layer = TerrainLayer;
            go.transform.SetParent(_worldRoot.transform, false);
            Mesh m = new Mesh { name = name };
            if (verts.Length > 60000) m.indexFormat = IndexFormat.UInt32;
            m.vertices = verts;
            m.colors32 = cols;
            m.uv = uvs;
            m.SetTriangles(tris, 0);
            m.RecalculateNormals();
            m.RecalculateBounds();
            _ownedAssets.Add(m);
            go.AddComponent<MeshFilter>().sharedMesh = m;
            MeshRenderer mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.receiveShadows = true;
            mr.shadowCastingMode = ShadowCastingMode.Off;
        }

        private void BuildWaterCellsMesh()
        {
            WorldDefinition world = _runtime.Session.World;
            List<Vector3> v = new List<Vector3>(2048);
            List<Vector2> uv = new List<Vector2>(2048);
            List<int> t = new List<int>(3072);
            float wy = _worldOffsetY - 0.14f;

            for (int y = 0; y < GridCoord.GridSize; y++)
            {
                for (int x = 0; x < GridCoord.GridSize; x++)
                {
                    CellBlueprint bp = world.GetCell(x, y);
                    if (bp.Biome != BiomeType.Ocean && bp.Barrier != BarrierType.OceanWater && bp.Barrier != BarrierType.SwampRiver)
                        continue;
                    float x0 = (x - HalfGrid) * TileSize;
                    float z0 = (y - HalfGrid) * TileSize;
                    float x1 = x0 + TileSize;
                    float z1 = z0 + TileSize;
                    int idx = v.Count;
                    v.Add(new Vector3(x0, wy, z0)); v.Add(new Vector3(x0, wy, z1));
                    v.Add(new Vector3(x1, wy, z1)); v.Add(new Vector3(x1, wy, z0));
                    uv.Add(new Vector2(x0, z0)); uv.Add(new Vector2(x0, z1));
                    uv.Add(new Vector2(x1, z1)); uv.Add(new Vector2(x1, z0));
                    t.Add(idx); t.Add(idx + 1); t.Add(idx + 2);
                    t.Add(idx); t.Add(idx + 2); t.Add(idx + 3);
                }
            }

            if (v.Count == 0) return;
            GameObject go = new GameObject("TerrainWater");
            go.layer = TerrainLayer;
            go.transform.SetParent(_worldRoot.transform, false);
            Mesh m = new Mesh { name = "TerrainWater" };
            if (v.Count > 60000) m.indexFormat = IndexFormat.UInt32;
            m.SetVertices(v); m.SetUVs(0, uv); m.SetTriangles(t, 0);
            m.RecalculateNormals(); m.RecalculateBounds();
            _ownedAssets.Add(m);
            go.AddComponent<MeshFilter>().sharedMesh = m;
            MeshRenderer mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = _matWater;
            mr.shadowCastingMode = ShadowCastingMode.Off;
        }

        private void BuildWindingAsphaltRoads()
        {
            if (_roadPolylines.Count == 0) return;

            // Variant 3: Smart 3-tier GlobalMapDecalUV noise-masked road blending (zero sharp cuts!)
            // Tier 1: Continuous noise-feathered dirt roadbed + winding dirt side-trails
            // Tier 2: Shattered cracked asphalt slabs (bottom half of GlobalMapRoad.png)
            // Tier 3: Intact striped highway core (top-left of GlobalMapRoad.png)
            if (_matDirtDecalSrc != null)
            {
                const float maskTiling = 0.32f;
                const float highwayHW = 0.64f;
                const float dirtHW = 0.62f;
                const float crackedFloor = 0.20f;
                const float intactFloor = 0.42f;

                Material matDirt = new Material(_matDirtDecalSrc);
                matDirt.SetTextureScale("_Mask", new Vector2(maskTiling * 0.85f, maskTiling * 0.85f));
                matDirt.renderQueue = 2010;
                _ownedAssets.Add(matDirt);

                Texture roadAtlas = _matAsphalt != null ? _matAsphalt.GetTexture("_MainTex") : null;
                Material matCracked = new Material(_matDirtDecalSrc);
                if (roadAtlas != null) matCracked.SetTexture("_MainTex", roadAtlas);
                matCracked.SetTextureScale("_Mask", new Vector2(maskTiling, maskTiling));
                matCracked.renderQueue = 2011;
                _ownedAssets.Add(matCracked);

                Material matIntact = new Material(_matDirtDecalSrc);
                if (roadAtlas != null) matIntact.SetTexture("_MainTex", roadAtlas);
                matIntact.SetTextureScale("_Mask", new Vector2(maskTiling * 1.15f, maskTiling * 1.15f));
                matIntact.renderQueue = 2012;
                _ownedAssets.Add(matIntact);

                BuildDecalRibbonLayer("RoadTier1_DirtBed", matDirt, true, true, highwayHW * 1.28f, dirtHW * 1.24f, 0.042f, false, true,
                    (pos, isHwy) =>
                    {
                        float poiFade = Mathf.SmoothStep(0.85f, 1.85f, DistToNearestPoi(pos.x, pos.y));
                        if (!isHwy)
                        {
                            float n = Mathf.PerlinNoise(pos.x * 0.28f + 3.1f, pos.y * 0.28f + 9.4f);
                            return Mathf.Lerp(0.55f, 0.90f, n) * poiFade;
                        }
                        return 0.88f * poiFade;
                    });

                BuildDecalRibbonLayer("RoadTier2_CrackedAsphalt", matCracked, true, false, highwayHW * 1.06f, dirtHW, 0.050f, true, false,
                    (pos, isHwy) =>
                    {
                        float poiFade = Mathf.SmoothStep(1.05f, 2.15f, DistToNearestPoi(pos.x, pos.y));
                        float n1 = Mathf.PerlinNoise(pos.x * 0.19f + 11.4f, pos.y * 0.19f + 4.7f);
                        float n2 = Mathf.PerlinNoise(pos.x * 0.44f + 27.2f, pos.y * 0.44f + 18.9f);
                        float wear = n1 * 0.72f + n2 * 0.28f;
                        float op = Mathf.SmoothStep(crackedFloor - 0.12f, crackedFloor + 0.34f, wear);
                        return Mathf.Lerp(0.18f, 0.96f, op) * poiFade;
                    });

                BuildDecalRibbonLayer("RoadTier3_IntactAsphalt", matIntact, true, false, highwayHW * 0.94f, dirtHW, 0.058f, false, false,
                    (pos, isHwy) =>
                    {
                        float poiFade = Mathf.SmoothStep(1.25f, 2.35f, DistToNearestPoi(pos.x, pos.y));
                        float n1 = Mathf.PerlinNoise(pos.x * 0.19f + 11.4f, pos.y * 0.19f + 4.7f);
                        float n2 = Mathf.PerlinNoise(pos.x * 0.44f + 27.2f, pos.y * 0.44f + 18.9f);
                        float wear = n1 * 0.72f + n2 * 0.28f;
                        float op = Mathf.SmoothStep(intactFloor - 0.10f, intactFloor + 0.32f, wear);
                        return op * 0.98f * poiFade;
                    });
                return;
            }

            // Fallback if grunt_road decal material wasn't found in scene
            if (_matAsphalt == null || _allRoadSegments.Count == 0) return;
            List<Vector3> v = new List<Vector3>(_allRoadSegments.Count * 4);
            List<Vector2> uv = new List<Vector2>(_allRoadSegments.Count * 4);
            List<int> t = new List<int>(_allRoadSegments.Count * 6);
            for (int i = 0; i < _allRoadSegments.Count; i++)
            {
                RoadSeg2D seg = _allRoadSegments[i];
                if (!seg.IsHighway) continue;
                Vector2 d = seg.B - seg.A;
                float len = d.magnitude;
                if (len < 0.02f) continue;
                Vector2 dir = d / len;
                Vector2 perp = new Vector2(-dir.y, dir.x);
                Vector2 q0 = seg.A - perp * 0.54f, q1 = seg.A + perp * 0.54f, q2 = seg.B + perp * 0.54f, q3 = seg.B - perp * 0.54f;
                int idx = v.Count;
                v.Add(WorldPointOnTerrain(q0.x, q0.y, 0.065f));
                v.Add(WorldPointOnTerrain(q1.x, q1.y, 0.065f));
                v.Add(WorldPointOnTerrain(q2.x, q2.y, 0.065f));
                v.Add(WorldPointOnTerrain(q3.x, q3.y, 0.065f));
                float uSpan = Mathf.Clamp(len * 0.14f, 0.08f, 0.44f);
                uv.Add(new Vector2(0.03f, 0.53f)); uv.Add(new Vector2(0.03f, 0.96f));
                uv.Add(new Vector2(0.03f + uSpan, 0.96f)); uv.Add(new Vector2(0.03f + uSpan, 0.53f));
                t.Add(idx); t.Add(idx + 1); t.Add(idx + 2);
                t.Add(idx); t.Add(idx + 2); t.Add(idx + 3);
            }
            if (v.Count == 0) return;
            GameObject go = new GameObject("OWWindingHighways");
            go.layer = PropLayer;
            go.transform.SetParent(_worldRoot.transform, false);
            Mesh m = new Mesh { name = "OWWindingHighways" };
            if (v.Count > 60000) m.indexFormat = IndexFormat.UInt32;
            m.SetVertices(v); m.SetUVs(0, uv); m.SetTriangles(t, 0);
            m.RecalculateNormals(); m.RecalculateBounds();
            _ownedAssets.Add(m);
            go.AddComponent<MeshFilter>().sharedMesh = m;
            MeshRenderer mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = _matAsphalt; mr.receiveShadows = true; mr.shadowCastingMode = ShadowCastingMode.Off;
        }

        private void BuildDecalRibbonLayer(
            string layerName,
            Material mat,
            bool includeHighways,
            bool includeDirtTrails,
            float highwayHalfWidth,
            float dirtHalfWidth,
            float yLift,
            bool isAtlasCracked,
            bool isDirtAtlas,
            Func<Vector2, bool, float> centerOpacityEval)
        {
            List<Vector3> verts = new List<Vector3>(8192);
            List<Color32> cols = new List<Color32>(8192);
            List<Vector2> uvs = new List<Vector2>(8192);
            List<int> tris = new List<int>(16384);

            float[] crossPos = new[] { -1.0f, -0.52f, 0.52f, 1.0f };
            float[] crossWeight = new[] { 0.0f, 1.0f, 1.0f, 0.0f };

            for (int r = 0; r < _roadPolylines.Count; r++)
            {
                RoadPolyline route = _roadPolylines[r];
                if (route.IsHighway && !includeHighways) continue;
                if (!route.IsHighway && !includeDirtTrails) continue;
                if (route.Points.Count < 2) continue;

                float baseHW = route.IsHighway ? highwayHalfWidth : dirtHalfWidth;
                int baseVert = verts.Count;

                for (int i = 0; i < route.Points.Count; i++)
                {
                    RoadPoint rp = route.Points[i];
                    float centerOp = Mathf.Clamp01(centerOpacityEval(rp.Pos, route.IsHighway));
                    float wBreath = 0.88f + 0.24f * Mathf.PerlinNoise(rp.Pos.x * 0.35f + 5.5f, rp.Pos.y * 0.35f + 2.3f);
                    float hw = baseHW * wBreath;

                    float uAlong;
                    if (isDirtAtlas)
                    {
                        uAlong = rp.CumDist * 0.28f;
                    }
                    else if (isAtlasCracked)
                    {
                        uAlong = 0.04f + Mathf.PingPong(rp.CumDist * 0.14f, 0.90f);
                    }
                    else
                    {
                        uAlong = 0.02f + Mathf.PingPong(rp.CumDist * 0.13f, 0.44f);
                    }

                    for (int k = 0; k < 4; k++)
                    {
                        Vector2 wp = rp.Pos + rp.Perp * (crossPos[k] * hw);
                        verts.Add(WorldPointOnTerrain(wp.x, wp.y, yLift));

                        float w = centerOp * crossWeight[k];
                        byte rByte = (byte)Mathf.Clamp(Mathf.RoundToInt((1f - w) * 255f), 0, 255);
                        cols.Add(new Color32(rByte, 255, 255, 255));

                        float crossT = (crossPos[k] + 1f) * 0.5f;
                        if (isDirtAtlas)
                            uvs.Add(new Vector2(Mathf.Lerp(0.37f, 0.63f, crossT), uAlong));
                        else if (isAtlasCracked)
                            uvs.Add(new Vector2(uAlong, Mathf.Lerp(0.05f, 0.45f, crossT)));
                        else
                            uvs.Add(new Vector2(uAlong, Mathf.Lerp(0.55f, 0.94f, crossT)));
                    }

                    if (i > 0)
                    {
                        int rowPrev = baseVert + (i - 1) * 4;
                        int rowCur = baseVert + i * 4;
                        for (int s = 0; s < 3; s++)
                        {
                            int a = rowPrev + s;
                            int b = rowPrev + s + 1;
                            int c = rowCur + s + 1;
                            int d = rowCur + s;
                            tris.Add(a); tris.Add(b); tris.Add(c);
                            tris.Add(a); tris.Add(c); tris.Add(d);
                        }
                    }
                }
            }

            if (tris.Count == 0) return;
            GameObject go = new GameObject(layerName);
            go.layer = TerrainLayer;
            go.transform.SetParent(_worldRoot.transform, false);
            Mesh m = new Mesh { name = layerName };
            if (verts.Count > 60000) m.indexFormat = IndexFormat.UInt32;
            m.SetVertices(verts);
            m.SetColors(cols);
            m.SetUVs(0, uvs);
            m.SetTriangles(tris, 0);
            m.RecalculateNormals();
            m.RecalculateBounds();
            _ownedAssets.Add(m);
            go.AddComponent<MeshFilter>().sharedMesh = m;
            MeshRenderer mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.receiveShadows = true;
            mr.shadowCastingMode = ShadowCastingMode.Off;
        }

        private GameObject _concreteWallGo;
        private void RebuildConcreteWallMesh()
        {
            if (_matWall == null || _runtime?.Session == null) return;
            if (_concreteWallGo != null) Destroy(_concreteWallGo);

            WorldDefinition world = _runtime.Session.World;
            List<Vector3> v = new List<Vector3>(2048);
            List<Vector2> uv = new List<Vector2>(2048);
            List<int> t = new List<int>(3072);

            Rect concreteSideUv = new Rect(0.02f, 0.65f, 0.80f, 0.18f);
            Rect darkTopUv = new Rect(0.02f, 0.85f, 0.80f, 0.13f);
            Rect radPylonUv = new Rect(0.02f, 0.38f, 0.31f, 0.25f);

            foreach (int cellIdx in _spawnedWallCells)
            {
                GridCoord gc = GridCoord.FromIndex(cellIdx);
                CellBlueprint bp = world.GetCell(gc);
                Vector3 c = CellToWorldOnTerrain(gc, -0.15f);

                if (bp.Barrier == BarrierType.ConcreteWall)
                {
                    AddAtlasBox(v, uv, t, new Vector3(c.x, c.y + 1.25f, c.z), new Vector3(1.15f, 2.5f, TileSize + 0.08f), concreteSideUv, darkTopUv);
                    AddAtlasBox(v, uv, t, new Vector3(c.x, c.y + 1.45f, c.z - TileSize * 0.32f), new Vector3(1.75f, 2.9f, 0.85f), concreteSideUv, darkTopUv);
                    AddAtlasBox(v, uv, t, new Vector3(c.x, c.y + 1.45f, c.z + TileSize * 0.32f), new Vector3(1.75f, 2.9f, 0.85f), concreteSideUv, darkTopUv);
                    AddAtlasBox(v, uv, t, new Vector3(c.x, c.y + 2.65f, c.z), new Vector3(1.38f, 0.35f, TileSize + 0.08f), darkTopUv, darkTopUv);
                }
                else if (bp.Poi == PoiType.WatchtowerEast)
                {
                    AddAtlasBox(v, uv, t, new Vector3(c.x, c.y + 1.65f, c.z + 1.75f), new Vector3(1.85f, 3.3f, 1.05f), radPylonUv, darkTopUv);
                    AddAtlasBox(v, uv, t, new Vector3(c.x, c.y + 1.65f, c.z - 1.75f), new Vector3(1.85f, 3.3f, 1.05f), radPylonUv, darkTopUv);
                    AddAtlasBox(v, uv, t, new Vector3(c.x, c.y + 3.05f, c.z), new Vector3(1.35f, 0.55f, 4.4f), darkTopUv, darkTopUv);
                }
            }

            if (v.Count == 0) return;
            _concreteWallGo = new GameObject("OWSector7ConcreteWall");
            _concreteWallGo.layer = PropLayer;
            _concreteWallGo.transform.SetParent(_worldRoot.transform, false);
            Mesh m = new Mesh { name = "OWSector7Wall" };
            if (v.Count > 60000) m.indexFormat = IndexFormat.UInt32;
            m.SetVertices(v); m.SetUVs(0, uv); m.SetTriangles(t, 0);
            m.RecalculateNormals(); m.RecalculateBounds();
            _ownedAssets.Add(m);
            _concreteWallGo.AddComponent<MeshFilter>().sharedMesh = m;
            MeshRenderer mr = _concreteWallGo.AddComponent<MeshRenderer>();
            mr.sharedMaterial = _matWall;
            mr.shadowCastingMode = ShadowCastingMode.On;
            mr.receiveShadows = true;
        }

        private void BuildOverlayMeshes()
        {
            GameObject gridGo = new GameObject("OWGridAndWatercolor");
            gridGo.layer = OverlayLayer;
            gridGo.transform.SetParent(_worldRoot.transform, false);
            _gridOverlayFilter = gridGo.AddComponent<MeshFilter>();
            gridGo.AddComponent<MeshRenderer>().sharedMaterial = _overlayMat;

            GameObject dynGo = new GameObject("OWDynamicOverlay");
            dynGo.layer = OverlayLayer;
            dynGo.transform.SetParent(_worldRoot.transform, false);
            _dynamicOverlayFilter = dynGo.AddComponent<MeshFilter>();
            dynGo.AddComponent<MeshRenderer>().sharedMaterial = _overlayMat;
        }

        private static Color32 DangerColor(DangerTier tier, byte alpha)
        {
            if (tier == DangerTier.Red) return new Color32(214, 62, 52, alpha);
            if (tier == DangerTier.Yellow) return new Color32(236, 182, 46, alpha);
            return new Color32(82, 196, 94, alpha);
        }

        private void RebuildStaticGridAndWatercolorOverlay()
        {
            if (_gridOverlayFilter == null || _runtime?.Session == null) return;
            if (_gridOverlayFilter.sharedMesh != null) Destroy(_gridOverlayFilter.sharedMesh);

            List<Vector3> verts = new List<Vector3>(16384);
            List<Color32> cols = new List<Color32>(16384);
            List<int> tris = new List<int>(24576);

            WorldDefinition world = _runtime.Session.World;
            WorldMetaSave meta = _runtime.Session.Meta;
            Color32 gridLineCol = new Color32(28, 32, 24, 100);
            Color32 barrierGridCol = new Color32(30, 30, 28, 55);
            float half = TileSize * 0.5f;
            float inH = half * 0.62f;

            for (int i = 0; i < meta.Fog.Length; i++)
            {
                if (meta.Fog[i] < (byte)FogState.Scouted) continue;
                GridCoord c = GridCoord.FromIndex(i);
                CellBlueprint bp = world.GetCell(c);
                Vector3 center = CellToWorld(c, 0f);
                bool isBarrier = bp.Barrier != BarrierType.None;

                // Clean thin dark grid line conforming to terrain relief
                AddReliefFrame(verts, cols, tris, center.x, center.z, half, 0.055f, 0.13f, isBarrier ? barrierGridCol : gridLineCol);

                // Approved Variant 4: soft watercolor edge vignette fading to 0 toward cell center!
                if (!isBarrier && bp.Poi == PoiType.None)
                {
                    Color32 outerCol = DangerColor(bp.Danger, bp.Danger == DangerTier.Green ? (byte)62 : (byte)92);
                    Color32 innerCol = DangerColor(bp.Danger, 0);
                    AddGradientStrip(verts, cols, tris, center.x - half, center.z + half, center.x + half, center.z + half, center.x + inH, center.z + inH, center.x - inH, center.z + inH, 0.12f, outerCol, innerCol);
                    AddGradientStrip(verts, cols, tris, center.x + half, center.z - half, center.x - half, center.z - half, center.x - inH, center.z - inH, center.x + inH, center.z - inH, 0.12f, outerCol, innerCol);
                    AddGradientStrip(verts, cols, tris, center.x - half, center.z - half, center.x - half, center.z + half, center.x - inH, center.z + inH, center.x - inH, center.z - inH, 0.12f, outerCol, innerCol);
                    AddGradientStrip(verts, cols, tris, center.x + half, center.z + half, center.x + half, center.z - half, center.x + inH, center.z - inH, center.x + inH, center.z + inH, 0.12f, outerCol, innerCol);
                }
            }

            Mesh m = new Mesh { name = "OWGridWatercolor" };
            if (verts.Count > 60000) m.indexFormat = IndexFormat.UInt32;
            m.SetVertices(verts);
            m.SetColors(cols);
            m.SetTriangles(tris, 0);
            m.RecalculateBounds();
            _gridOverlayFilter.sharedMesh = m;
        }

        private void RebuildDynamicOverlay()
        {
            if (_dynamicOverlayFilter == null || _runtime?.Session == null) return;
            if (_dynamicOverlayFilter.sharedMesh != null) Destroy(_dynamicOverlayFilter.sharedMesh);

            List<Vector3> verts = new List<Vector3>(2048);
            List<Color32> cols = new List<Color32>(2048);
            List<int> tris = new List<int>(3072);

            // 1. Subtle glowing turquoise locator halo under player's current position
            var tr = _runtime.ActiveMapTravel;
            Vector3 pGround = (tr != null && !tr.Completed)
                ? new Vector3(tr.CurrentWorldPos.x, tr.CurrentWorldPos.y - 0.02f, tr.CurrentWorldPos.z)
                : CellToWorldOnTerrain(_runtime.Session.ActiveCell, 0.16f);
            AddLocatorRing(verts, cols, tris, pGround, 1.15f, 1.44f, new Color32(82, 232, 210, 230));

            // 2. Dashed A* travel path (either active travel OR selected plan preview)
            List<GridCoord> routePath = (tr != null && !tr.Completed) ? tr.Path : (_activePlan != null && _activePlan.Reachable ? _activePlan.Path : null);
            if (routePath != null && routePath.Count >= 2)
            {
                Color32 pathCol = new Color32(255, 246, 202, 230);
                for (int i = 0; i < routePath.Count - 1; i++)
                {
                    for (int d = 0; d < 4; d++)
                    {
                        float t0 = (d + 0.16f) / 4f;
                        float t1 = (d + 0.72f) / 4f;
                        Vector2 p0 = EvalRoadCurveOrStraight(routePath[i], routePath[i + 1], t0);
                        Vector2 p1 = EvalRoadCurveOrStraight(routePath[i], routePath[i + 1], t1);
                        AddReliefLine(verts, cols, tris, p0.x, p0.y, p1.x, p1.y, 0.15f, 0.22f, pathCol);
                    }
                }
            }

            // 3. Clean selection outline when selecting a cell other than ActiveCell
            GridCoord? highlight = (tr != null && !tr.Completed) ? (GridCoord?)tr.Target : _selectedCell;
            if (highlight.HasValue && highlight.Value.IsValid && highlight.Value != _runtime.Session.ActiveCell)
            {
                Vector3 sPos = CellToWorld(highlight.Value, 0f);
                bool ok = (tr != null && !tr.Completed) || (_activePlan != null && _activePlan.Reachable);
                Color32 selCol = ok ? new Color32(255, 244, 186, 235) : new Color32(215, 92, 62, 180);
                AddReliefFrame(verts, cols, tris, sPos.x, sPos.z, TileSize * 0.485f, 0.12f, 0.20f, selCol);
            }

            // 4. Active Dynamic Event rings (golden beacon, crimson if contested by a rival bot)
            WorldMetaSave meta = _runtime.Session.Meta;
            if (meta?.ActiveEvents != null)
            {
                for (int i = 0; i < meta.ActiveEvents.Count; i++)
                {
                    DynamicEventRecord ev = meta.ActiveEvents[i];
                    if (ev.Cleared || meta.WorldTimeSec >= ev.ExpireWorldTimeSec || !ev.Cell.IsValid) continue;
                    if (meta.Fog[ev.Cell.ToIndex()] < (byte)FogState.Scouted) continue;
                    Vector3 evCenter = CellToWorldOnTerrain(ev.Cell, 0.18f);
                    Color32 ringCol = !string.IsNullOrEmpty(ev.ContestedByBotId)
                        ? new Color32(236, 78, 56, 225)
                        : new Color32(252, 208, 68, 225);
                    AddLocatorRing(verts, cols, tris, evCenter, 1.55f, 1.88f, ringCol);
                }
            }

            Mesh m = new Mesh { name = "OWDynamicOverlay" };
            m.SetVertices(verts);
            m.SetColors(cols);
            m.SetTriangles(tris, 0);
            m.RecalculateBounds();
            _dynamicOverlayFilter.sharedMesh = m;
        }

        private void RebuildCombinedFogClearMesh(WorldMetaSave meta)
        {
            if (_fogMaskFilter == null || _fogDiscMat == null || meta?.Fog == null) return;

            int count = 0;
            for (int i = 0; i < meta.Fog.Length; i++)
            {
                if (meta.Fog[i] >= (byte)FogState.Scouted) count++;
            }
            if (count == _lastFogDiscCount) return;
            _lastFogDiscCount = count;

            if (_fogMaskFilter.sharedMesh != null) Destroy(_fogMaskFilter.sharedMesh);

            const int segments = 24;
            const float innerR = 0.68f;
            float r = TileSize * 1.15f;
            Color32 clearCol = new Color32(0, 0, 0, 255);
            Color32 fadeCol = new Color32(255, 255, 255, 255);

            int vertsPerDisc = 1 + segments * 2;
            List<Vector3> verts = new List<Vector3>(Mathf.Max(64, count * vertsPerDisc));
            List<Color32> cols = new List<Color32>(Mathf.Max(64, count * vertsPerDisc));
            List<int> tris = new List<int>(Mathf.Max(128, count * segments * 9));

            for (int idx = 0; idx < meta.Fog.Length; idx++)
            {
                if (meta.Fog[idx] < (byte)FogState.Scouted) continue;
                Vector3 center = CellToWorld(GridCoord.FromIndex(idx), _worldOffsetY + 0.05f);
                int baseV = verts.Count;

                verts.Add(center);
                cols.Add(clearCol);
                for (int s = 0; s < segments; s++)
                {
                    float ang = (s / (float)segments) * Mathf.PI * 2f;
                    verts.Add(new Vector3(center.x + Mathf.Cos(ang) * r * innerR, center.y, center.z + Mathf.Sin(ang) * r * innerR));
                    cols.Add(clearCol);
                }
                for (int s = 0; s < segments; s++)
                {
                    float ang = (s / (float)segments) * Mathf.PI * 2f;
                    verts.Add(new Vector3(center.x + Mathf.Cos(ang) * r, center.y, center.z + Mathf.Sin(ang) * r));
                    cols.Add(fadeCol);
                }
                for (int s = 0; s < segments; s++)
                {
                    int next = (s + 1) % segments;
                    int in0 = baseV + 1 + s, in1 = baseV + 1 + next;
                    int out0 = baseV + 1 + segments + s, out1 = baseV + 1 + segments + next;
                    tris.Add(baseV); tris.Add(in1); tris.Add(in0);
                    tris.Add(in0); tris.Add(in1); tris.Add(out1);
                    tris.Add(in0); tris.Add(out1); tris.Add(out0);
                }
            }

            Mesh m = new Mesh { name = "OWFogCombinedMask" };
            if (verts.Count > 60000) m.indexFormat = IndexFormat.UInt32;
            m.SetVertices(verts);
            m.SetColors(cols);
            m.SetTriangles(tris, 0);
            m.RecalculateNormals();
            m.RecalculateBounds();
            _fogMaskFilter.sharedMesh = m;
        }

        private void SpawnCell3DModels(CellBlueprint bp, WorldMetaSave meta)
        {
            if (bp.Poi != PoiType.None && bp.PoiAnchor != bp.Coord) return;
            if (bp.Barrier == BarrierType.ConcreteWall || bp.Barrier == BarrierType.OceanWater || bp.Barrier == BarrierType.SwampRiver) return;

            Vector3 center = CellToWorld(bp.Coord, 0f);
            System.Random rng = new System.Random(bp.CellSeed ^ 0x2F6E2B1);

            // 1. Impassable Alpine Mountain Range
            if (bp.Barrier == BarrierType.MountainRidge || bp.Barrier == BarrierType.WorldEdge)
            {
                for (int i = 0; i < 4; i++)
                {
                    float ox = ((i % 2 == 0 ? -0.26f : 0.26f) + ((float)rng.NextDouble() - 0.5f) * 0.20f) * TileSize;
                    float oz = ((i < 2 ? -0.20f : 0.20f) + ((float)rng.NextDouble() - 0.5f) * 0.20f) * TileSize;
                    Vector3 p = center + new Vector3(ox, 0f, oz);
                    if (DistToWindingRoad(p.x, p.z) < 0.95f) continue;
                    string mk = i % 2 == 0 ? "cliff_rock" : "stone_3";
                    GameObject inst = SpawnProp(mk, p, (float)rng.NextDouble() * 360f, 1.0f);
                    if (inst != null)
                    {
                        float w = 1.05f + (float)rng.NextDouble() * 0.45f;
                        float h = 1.25f + (float)rng.NextDouble() * 0.55f;
                        inst.transform.localScale = new Vector3(w, h, w);
                    }
                }
                if (bp.Gy > 40)
                {
                    Vector3 fp = center + new Vector3(0f, 0f, -TileSize * 0.44f);
                    if (DistToWindingRoad(fp.x, fp.z) >= 0.95f) SpawnProp("winter_1", fp, (float)rng.NextDouble() * 360f, 0.74f);
                }
                return;
            }

            // 2. Landmark POI or Player Outpost (active events render in dynamic _eventsRoot)
            if (bp.Poi != PoiType.None || meta.PlayerOutpostCellIndices.Contains(bp.Coord.ToIndex()))
            {
                string poiKey = PickPoiTemplateKey(bp);
                if (!string.IsNullOrEmpty(poiKey))
                {
                    Vector3 poiPos = center;
                    float sc = 1.0f;
                    bool isLarge = bp.Poi == PoiType.BunkerAlpha || bp.Poi == PoiType.BunkerBravo
                        || bp.Poi == PoiType.Farm || bp.Poi == PoiType.PoliceStation
                        || bp.Poi == PoiType.TransportHub || bp.Poi == PoiType.Port;
                    if (isLarge)
                    {
                        poiPos += new Vector3(TileSize * 0.5f, 0f, TileSize * 0.5f);
                        sc = 1.45f;
                    }
                    else if (bp.Poi == PoiType.WatchtowerEast)
                    {
                        poiPos += new Vector3(-1.35f, 0f, 1.25f);
                        sc = 0.92f;
                    }
                    else if (bp.Poi == PoiType.WatchtowerNorth)
                    {
                        poiPos += new Vector3(1.1f, 0f, -0.4f);
                        sc = 0.95f;
                    }
                    SpawnPoiProp(poiKey, poiPos, 0f, sc);
                }
                return;
            }

            // 4. Dense Biome Clusters — strictly cleared ONLY when directly ON the winding road (dist < 0.86m),
            //    keeping trees & boulders thriving right beside the road!
            const float roadClearDist = 0.86f;

            switch (bp.Biome)
            {
                case BiomeType.PineForest:
                {
                    int cnt = bp.Danger == DangerTier.Green ? 3 : (bp.Danger == DangerTier.Yellow ? 4 : 5);
                    for (int i = 0; i < cnt; i++)
                    {
                        float ang = (i / (float)cnt) * Mathf.PI * 2f + (float)rng.NextDouble() * 0.7f;
                        float rad = (i == 0 ? 0.08f : 0.25f + (float)rng.NextDouble() * 0.15f) * TileSize;
                        Vector3 p = center + new Vector3(Mathf.Cos(ang) * rad, 0f, Mathf.Sin(ang) * rad);
                        if (DistToWindingRoad(p.x, p.z) < roadClearDist) continue;
                        string tk = (i % 2 == 0) ? "pine_1" : "pine_2";
                        float sc = (0.85f + (float)rng.NextDouble() * 0.34f) * (bp.Danger == DangerTier.Red ? 1.12f : 1f);
                        SpawnProp(tk, p, (float)rng.NextDouble() * 360f, sc);
                    }
                    break;
                }
                case BiomeType.OakForest:
                {
                    int cnt = bp.Danger == DangerTier.Red ? 4 : 3;
                    for (int i = 0; i < cnt; i++)
                    {
                        float ang = (i / (float)cnt) * Mathf.PI * 2f + (float)rng.NextDouble() * 0.6f;
                        float rad = (i == 0 ? 0.08f : 0.25f + (float)rng.NextDouble() * 0.14f) * TileSize;
                        Vector3 p = center + new Vector3(Mathf.Cos(ang) * rad, 0f, Mathf.Sin(ang) * rad);
                        if (DistToWindingRoad(p.x, p.z) < roadClearDist) continue;
                        SpawnProp("oak", p, (float)rng.NextDouble() * 360f, 0.88f + (float)rng.NextDouble() * 0.30f);
                    }
                    break;
                }
                case BiomeType.SnowyPine:
                {
                    int cnt = bp.Danger == DangerTier.Red ? 4 : 3;
                    for (int i = 0; i < cnt; i++)
                    {
                        float ang = (i / (float)cnt) * Mathf.PI * 2f + (float)rng.NextDouble() * 0.6f;
                        float rad = (i == 0 ? 0.08f : 0.25f + (float)rng.NextDouble() * 0.14f) * TileSize;
                        Vector3 p = center + new Vector3(Mathf.Cos(ang) * rad, 0f, Mathf.Sin(ang) * rad);
                        if (DistToWindingRoad(p.x, p.z) < roadClearDist) continue;
                        SpawnProp(i % 2 == 0 ? "winter_1" : "winter_2", p, (float)rng.NextDouble() * 360f, 0.88f + (float)rng.NextDouble() * 0.28f);
                    }
                    break;
                }
                case BiomeType.LimestoneQuarry:
                case BiomeType.CopperQuarry:
                {
                    int variant = Math.Abs(bp.Gx * 7 + bp.Gy * 13) % 4;
                    if (variant == 0 && _templates.ContainsKey("quarry") && DistToWindingRoad(center.x, center.z) >= roadClearDist + 0.3f)
                    {
                        GameObject q = SpawnProp("quarry", center, (float)rng.NextDouble() * 360f, 0.85f);
                        if (q != null) q.transform.localScale = new Vector3(0.95f, 0.85f + (float)rng.NextDouble() * 0.35f, 0.82f);
                    }
                    else if (variant == 1 && bp.Danger != DangerTier.Green && _templates.ContainsKey("old_mine") && DistToWindingRoad(center.x, center.z) >= roadClearDist + 0.3f)
                    {
                        SpawnProp("old_mine", center, (float)rng.NextDouble() * 360f, 0.82f);
                    }

                    int cnt = bp.Danger == DangerTier.Green ? 3 : (bp.Danger == DangerTier.Yellow ? 4 : 5);
                    for (int i = 0; i < cnt; i++)
                    {
                        float ang = (i / (float)cnt) * Mathf.PI * 2f + (float)rng.NextDouble() * 0.9f;
                        float rad = (i == 0 && variant > 1 ? 0.08f : 0.24f + (float)rng.NextDouble() * 0.16f) * TileSize;
                        Vector3 p = center + new Vector3(Mathf.Cos(ang) * rad, 0f, Mathf.Sin(ang) * rad);
                        if (DistToWindingRoad(p.x, p.z) < roadClearDist) continue;
                        string sk = (i + bp.Gx + bp.Gy) % 3 == 0 ? "stone_3" : ((i + bp.Gx) % 2 == 0 ? "stone_2" : "stone_1");
                        GameObject st = SpawnProp(sk, p, (float)rng.NextDouble() * 360f, 1.0f);
                        if (st != null)
                        {
                            float sx = 0.72f + (float)rng.NextDouble() * 0.56f;
                            float sy = 0.65f + (float)rng.NextDouble() * 0.82f;
                            float sz = 0.72f + (float)rng.NextDouble() * 0.56f;
                            st.transform.localScale = new Vector3(sx, sy, sz);
                        }
                    }
                    if (bp.Danger != DangerTier.Red && rng.NextDouble() < 0.60)
                    {
                        Vector3 p = center + new Vector3(((float)rng.NextDouble() - 0.5f) * TileSize * 0.65f, 0f, ((float)rng.NextDouble() - 0.5f) * TileSize * 0.65f);
                        if (DistToWindingRoad(p.x, p.z) >= roadClearDist)
                            SpawnProp(bp.Biome == BiomeType.CopperQuarry ? "winter_1" : "pine_1", p, (float)rng.NextDouble() * 360f, 0.44f);
                    }
                    break;
                }
                case BiomeType.AshSwamp:
                {
                    if (DistToWindingRoad(center.x, center.z) >= roadClearDist)
                        SpawnProp((bp.Gx + bp.Gy) % 2 == 0 ? "swamp_1" : "swamp_2", center, ((bp.Gx * 7 + bp.Gy) & 3) * 90f, 1.05f);
                    break;
                }
                case BiomeType.UrbanRuins:
                {
                    if (DistToWindingRoad(center.x, center.z) >= roadClearDist + 0.25f)
                    {
                        string uk = (bp.Gx + bp.Gy) % 3 == 0 ? "police" : ((bp.Gx + bp.Gy) % 3 == 1 ? "motel" : "gas");
                        SpawnProp(uk, center, ((bp.Gx * 3 + bp.Gy) & 3) * 90f, 0.82f);
                    }
                    break;
                }
                case BiomeType.Meadow:
                {
                    if (rng.NextDouble() < 0.35)
                    {
                        Vector3 p = center + new Vector3(((float)rng.NextDouble() - 0.5f) * TileSize * 0.55f, 0f, ((float)rng.NextDouble() - 0.5f) * TileSize * 0.55f);
                        if (DistToWindingRoad(p.x, p.z) >= roadClearDist)
                            SpawnProp("pine_1", p, (float)rng.NextDouble() * 360f, 0.48f);
                    }
                    break;
                }
            }
        }

        private string PickPoiTemplateKey(CellBlueprint bp)
        {
            switch (bp.Poi)
            {
                case PoiType.Home: return "home";
                case PoiType.BunkerAlpha: return "bunker_alpha";
                case PoiType.BunkerBravo: return "bunker_bravo";
                case PoiType.Farm: return "farm";
                case PoiType.Motel: return "motel";
                case PoiType.GasStation: return "gas";
                case PoiType.PoliceStation: return "police";
                case PoiType.Port: return "port";
                case PoiType.TransportHub: return "hub";
                case PoiType.IslandQuarry: return "quarry";
                case PoiType.OldMine: return "old_mine";
                case PoiType.FishingPier: return "fishing";
                case PoiType.Factory: return _templates.ContainsKey("hub") ? "hub" : "quarry";
                case PoiType.WatchtowerEast: return "tower_east";
                case PoiType.WatchtowerNorth: return "tower_north";
                case PoiType.WatchtowerSwamp: return "tower_west";
                case PoiType.WatchtowerIsland: return "tower_south";
                case PoiType.BotBase: return _templates.ContainsKey("bot_base") ? "bot_base" : "home";
                default: return "home";
            }
        }

        private void RefreshDynamicEventProps(WorldMetaSave meta)
        {
            if (_eventsRoot == null || meta?.ActiveEvents == null) return;

            System.Text.StringBuilder sb = new System.Text.StringBuilder(128);
            for (int i = 0; i < meta.ActiveEvents.Count; i++)
            {
                DynamicEventRecord ev = meta.ActiveEvents[i];
                if (ev.Cleared || meta.WorldTimeSec >= ev.ExpireWorldTimeSec || !ev.Cell.IsValid) continue;
                if (meta.Fog[ev.Cell.ToIndex()] < (byte)FogState.Scouted) continue;
                sb.Append(ev.EventId).Append('@').Append(ev.Cell.X).Append(',').Append(ev.Cell.Y).Append(';');
            }
            string sig = sb.ToString();
            if (sig == _lastEventsSignature) return;
            _lastEventsSignature = sig;

            for (int i = _eventsRoot.transform.childCount - 1; i >= 0; i--)
            {
                Destroy(_eventsRoot.transform.GetChild(i).gameObject);
            }

            for (int i = 0; i < meta.ActiveEvents.Count; i++)
            {
                DynamicEventRecord ev = meta.ActiveEvents[i];
                if (ev.Cleared || meta.WorldTimeSec >= ev.ExpireWorldTimeSec || !ev.Cell.IsValid) continue;
                if (meta.Fog[ev.Cell.ToIndex()] < (byte)FogState.Scouted) continue;
                string key = PickEventTemplateKey(ev.Type);
                if (string.IsNullOrEmpty(key) || !_templates.TryGetValue(key, out GameObject tpl)) continue;
                Vector3 pos = CellToWorld(ev.Cell, 0f);
                pos.y = SampleHeight(pos.x, pos.z) + _worldOffsetY + 0.08f;
                GameObject inst = Instantiate(tpl, _eventsRoot.transform);
                inst.name = "Ev_" + ev.EventId;
                inst.transform.position = pos;
                inst.transform.rotation = Quaternion.identity;
                inst.transform.localScale = Vector3.one * 1.02f;
                inst.SetActive(true);
            }
        }

        private string PickEventTemplateKey(DynamicEventType type)
        {
            switch (type)
            {
                case DynamicEventType.RestStop: return PickFirstExistingTemplate("ev_bike_fall", "event");
                case DynamicEventType.Convoy:
                case DynamicEventType.Junkyard: return PickFirstExistingTemplate("ev_bike_summer", "ev_bike_fall", "event");
                case DynamicEventType.WinterBikeEvent: return PickFirstExistingTemplate("ev_bike_winter", "ev_bike_fall", "event");
                case DynamicEventType.OakClearing: return PickFirstExistingTemplate("ev_oak", "oak", "event");
                case DynamicEventType.FishingPond: return PickFirstExistingTemplate("ev_fishing", "fishing", "event");
                case DynamicEventType.Shipwreck: return PickFirstExistingTemplate("ev_ship", "port", "event");
                case DynamicEventType.Dealer:
                case DynamicEventType.HuntersCamp: return PickFirstExistingTemplate("ev_camp", "motel", "event");
                case DynamicEventType.PlaneCrash:
                case DynamicEventType.Airdrop:
                default: return PickFirstExistingTemplate("ev_airdrop", "event");
            }
        }

        private string PickFirstExistingTemplate(params string[] keys)
        {
            for (int i = 0; i < keys.Length; i++)
            {
                if (_templates.ContainsKey(keys[i])) return keys[i];
            }
            return null;
        }

        private GameObject SpawnProp(string key, Vector3 pos, float yaw, float scale)
        {
            if (!_templates.TryGetValue(key, out GameObject tpl)) return null;
            GameObject inst = Instantiate(tpl, _propsRoot.transform);
            pos.y = SampleHeight(pos.x, pos.z) + _worldOffsetY - 0.02f;
            inst.transform.position = pos;
            inst.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            inst.transform.localScale = Vector3.one * scale;
            inst.SetActive(true);
            return inst;
        }

        private GameObject SpawnPoiProp(string key, Vector3 pos, float yaw, float scale)
        {
            if (!_templates.TryGetValue(key, out GameObject tpl)) return null;
            GameObject inst = Instantiate(tpl, _propsRoot.transform);
            float maxH = SampleHeight(pos.x, pos.z);
            const float r = 1.0f;
            maxH = Mathf.Max(maxH, SampleHeight(pos.x - r, pos.z - r));
            maxH = Mathf.Max(maxH, SampleHeight(pos.x + r, pos.z - r));
            maxH = Mathf.Max(maxH, SampleHeight(pos.x - r, pos.z + r));
            maxH = Mathf.Max(maxH, SampleHeight(pos.x + r, pos.z + r));
            pos.y = maxH + _worldOffsetY + 0.05f;
            inst.transform.position = pos;
            inst.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            inst.transform.localScale = Vector3.one * scale;
            inst.SetActive(true);
            return inst;
        }

        private static void AddAtlasBox(List<Vector3> v, List<Vector2> uv, List<int> t, Vector3 center, Vector3 size, Rect sideUv, Rect topUv)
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

            AddUvQuad(v, uv, t, p010, p011, p111, p110, topUv);
            AddUvQuad(v, uv, t, p000, p010, p110, p100, sideUv);
            AddUvQuad(v, uv, t, p101, p111, p011, p001, sideUv);
            AddUvQuad(v, uv, t, p001, p011, p010, p000, sideUv);
            AddUvQuad(v, uv, t, p100, p110, p111, p101, sideUv);
        }

        private static void AddUvQuad(List<Vector3> v, List<Vector2> uv, List<int> t, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Rect r)
        {
            int idx = v.Count;
            v.Add(a); v.Add(b); v.Add(c); v.Add(d);
            uv.Add(new Vector2(r.xMin, r.yMin));
            uv.Add(new Vector2(r.xMin, r.yMax));
            uv.Add(new Vector2(r.xMax, r.yMax));
            uv.Add(new Vector2(r.xMax, r.yMin));
            t.Add(idx); t.Add(idx + 1); t.Add(idx + 2);
            t.Add(idx); t.Add(idx + 2); t.Add(idx + 3);
        }

        private void AddGradientStrip(List<Vector3> v, List<Color32> c, List<int> t,
            float ox0, float oz0, float ox1, float oz1, float ix1, float iz1, float ix0, float iz0, float lift, Color32 oCol, Color32 iCol)
        {
            int idx = v.Count;
            v.Add(WorldPointOnTerrain(ox0, oz0, lift));
            v.Add(WorldPointOnTerrain(ox1, oz1, lift));
            v.Add(WorldPointOnTerrain(ix1, iz1, lift));
            v.Add(WorldPointOnTerrain(ix0, iz0, lift));
            c.Add(oCol); c.Add(oCol); c.Add(iCol); c.Add(iCol);
            t.Add(idx); t.Add(idx + 1); t.Add(idx + 2);
            t.Add(idx); t.Add(idx + 2); t.Add(idx + 3);
        }

        private void AddReliefFrame(List<Vector3> v, List<Color32> c, List<int> t, float cx, float cz, float half, float width, float lift, Color32 col)
        {
            AddReliefLine(v, c, t, cx - half, cz + half, cx + half, cz + half, width, lift, col);
            AddReliefLine(v, c, t, cx - half, cz - half, cx + half, cz - half, width, lift, col);
            AddReliefLine(v, c, t, cx - half, cz - half, cx - half, cz + half, width, lift, col);
            AddReliefLine(v, c, t, cx + half, cz - half, cx + half, cz + half, width, lift, col);
        }

        private void AddReliefLine(List<Vector3> v, List<Color32> c, List<int> t, float x0, float z0, float x1, float z1, float width, float lift, Color32 col)
        {
            Vector2 d = new Vector2(x1 - x0, z1 - z0);
            float len = d.magnitude;
            if (len < 0.001f) return;
            Vector2 perp = new Vector2(-d.y / len, d.x / len) * (width * 0.5f);
            const int segs = 2;
            for (int s = 0; s < segs; s++)
            {
                float t0 = s / (float)segs;
                float t1 = (s + 1) / (float)segs;
                float ax = Mathf.Lerp(x0, x1, t0), az = Mathf.Lerp(z0, z1, t0);
                float bx = Mathf.Lerp(x0, x1, t1), bz = Mathf.Lerp(z0, z1, t1);
                int idx = v.Count;
                v.Add(WorldPointOnTerrain(ax - perp.x, az - perp.y, lift));
                v.Add(WorldPointOnTerrain(bx - perp.x, bz - perp.y, lift));
                v.Add(WorldPointOnTerrain(bx + perp.x, bz + perp.y, lift));
                v.Add(WorldPointOnTerrain(ax + perp.x, az + perp.y, lift));
                c.Add(col); c.Add(col); c.Add(col); c.Add(col);
                t.Add(idx); t.Add(idx + 1); t.Add(idx + 2);
                t.Add(idx); t.Add(idx + 2); t.Add(idx + 3);
            }
        }

        private static void AddLocatorRing(List<Vector3> v, List<Color32> c, List<int> t, Vector3 center, float rIn, float rOut, Color32 col)
        {
            const int segs = 32;
            for (int i = 0; i < segs; i++)
            {
                float a0 = (i / (float)segs) * Mathf.PI * 2f;
                float a1 = ((i + 1) / (float)segs) * Mathf.PI * 2f;
                int idx = v.Count;
                v.Add(center + new Vector3(Mathf.Cos(a0) * rIn, 0f, Mathf.Sin(a0) * rIn));
                v.Add(center + new Vector3(Mathf.Cos(a0) * rOut, 0f, Mathf.Sin(a0) * rOut));
                v.Add(center + new Vector3(Mathf.Cos(a1) * rOut, 0f, Mathf.Sin(a1) * rOut));
                v.Add(center + new Vector3(Mathf.Cos(a1) * rIn, 0f, Mathf.Sin(a1) * rIn));
                c.Add(col); c.Add(col); c.Add(col); c.Add(col);
                t.Add(idx); t.Add(idx + 1); t.Add(idx + 2);
                t.Add(idx); t.Add(idx + 2); t.Add(idx + 3);
            }
        }
    }
}

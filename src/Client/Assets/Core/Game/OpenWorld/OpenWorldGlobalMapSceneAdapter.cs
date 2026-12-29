using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Any.NotifyHud;
using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.GlobalMap;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Manager.ModelViews;
using Client.Core.OpenWorld;
using Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

namespace Assets.Core.Game.OpenWorld
{
    /// <summary>
    /// Transforms the real native GlobalMap.unity scene into the 64x64 Open World Grid Map
    /// using ONLY original LDOE materials, cloned 3D LDOE models, original MapFogOfWar volumetric
    /// cloud Fog of War (with clean circular clear-mask discs), and 100% original LDOE UI
    /// (GoInButtonController, GoToLocationDialog, DestinationInfoController, EnergyBar, NotificationController).
    /// </summary>
    public sealed class OpenWorldGlobalMapSceneAdapter : MonoBehaviour
    {
        public const float TileSize = 4.5f;
        private const int FogOfWarLayer = 2; // MapFogOfWar.FogOfWarLayers = m_Bits 4 (1 << 2)
        private const float HalfGrid = GridCoord.GridSize * 0.5f;

        private OpenWorldRuntime _runtime;
        private GlobalMapController _gmCtrl;
        private Transform _camSystem;
        private Camera _sceneCam;
        private Camera _cloudsCam;
        private GameObject _worldRoot;
        private GameObject _propsRoot;
        private GameObject _fogMasksRoot;
        private MeshFilter _fogMaskFilter;
        private GameObject _templatesRoot;
        private MeshFilter _gridOverlayFilter;
        private MeshFilter _dynamicOverlayFilter;
        private Material _lineMat;
        private Material _transMat;

        // Harvested native LDOE materials
        private Material _matGrass;
        private Material _matSnow;
        private Material _matSwamp;
        private Material _matUrban;
        private Material _matWater;
        private Material _matWall;
        private Material _matRoad;
        private Mesh _fogCircleMesh;
        private Material _fogDiscMat;

        // Harvested visual-only 3D LDOE templates
        private readonly Dictionary<string, GameObject> _templates = new Dictionary<string, GameObject>(StringComparer.Ordinal);
        private readonly HashSet<int> _spawnedPropCells = new HashSet<int>();
        private int _lastFogDiscCount = -1;

        // Camera control (generous zoom range 16..185)
        private Vector3 _camFocus;
        private float _camDistance = 42f;
        private bool _isDragging;
        private Vector2 _pressStartPos;
        private Vector2 _lastPointerPos;

        private GridCoord? _selectedCell;
        private FastTravelPlan _activePlan;
        private Selection<MapPoint> _owMapSelection;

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

        public void Init(OpenWorldRuntime runtime, GlobalMapController gmCtrl)
        {
            _runtime = runtime;
            _gmCtrl = gmCtrl;
            if (_runtime?.Session == null || _gmCtrl == null) return;

            _camSystem = _gmCtrl.GlobalMapUiController?.Container?.CameraSystemTransform;
            MapFogOfWar initFow = UnityEngine.Object.FindFirstObjectByType<MapFogOfWar>();
            _sceneCam = (initFow != null && initFow.ViewCamera != null)
                ? initFow.ViewCamera
                : (_camSystem != null ? _camSystem.Find("SceneCamera")?.GetComponent<Camera>() : null)
                  ?? _gmCtrl.GlobalMapUiController?.Container?.MapCamera;
            _owMapSelection = new Selection<MapPoint>();

            if (_gmCtrl.GlobalMapUiController?.Container?.MapCameraDrag != null)
            {
                _gmCtrl.GlobalMapUiController.Container.MapCameraDrag.enabled = false;
            }

            CreateOverlayMaterials();
            HarvestNativeAssetsAndTemplates();
            HideLegacyStaticGlobalMapAndAllLayer2Fog();
            ConfigureCamerasAndClouds();
            BuildTerrainGridMeshes();
            BuildRoadAndWallMeshes();
            BuildOverlayMeshes();
            RefreshFogAndProps();
            PositionRealPlayerAndGoInButton();

            CenterOnCell(_runtime.Session.ActiveCell);
            _selectedCell = _runtime.Session.ActiveCell;
            RebuildDynamicOverlay();

            Debug.Log($"[OpenWorldMap1to1] Ready 64x64 native GlobalMap: templates={_templates.Count} fogMat={(_fogDiscMat != null)} clearCells={_lastFogDiscCount} props={_spawnedPropCells.Count}");
        }

        public void SetZoomForDiagnostics(float distance)
        {
            _camDistance = Mathf.Clamp(distance, 16f, 185f);
            ApplyCameraTransform();
        }

        public void CenterOnCell(GridCoord coord)
        {
            _camFocus = CellToWorld(coord, 0f);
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

            // 1. Rebuild ONE combined Layer-2 FogOfWarZone clear-mask Mesh (1 draw call, avoids Unity Dynamic Batching corruption on Metal!)
            RebuildCombinedFogClearMesh(meta);

            // 2. Lazily spawn real cloned 3D LDOE models ONLY for explored/scouted cells (nothing pokes through fog edge!)
            for (int i = 0; i < meta.Fog.Length; i++)
            {
                if (meta.Fog[i] < (byte)FogState.Scouted) continue;
                if (_spawnedPropCells.Add(i))
                {
                    SpawnCell3DModel(world.GetCell(GridCoord.FromIndex(i)), meta);
                }
            }

            GridCoord home = world.HomeCell;
            if (_spawnedPropCells.Add(home.ToIndex())) SpawnCell3DModel(world.GetCell(home), meta);
            foreach (DynamicEventRecord ev in meta.ActiveEvents)
            {
                if (!ev.Cleared && ev.Cell.IsValid && meta.Fog[ev.Cell.ToIndex()] >= (byte)FogState.Scouted && _spawnedPropCells.Add(ev.Cell.ToIndex()))
                {
                    SpawnCell3DModel(world.GetCell(ev.Cell), meta);
                }
            }

            RebuildStaticGridAndDangerOverlay();
            RebuildDynamicOverlay();
        }

        private void Update()
        {
            if (_runtime?.Session == null || _sceneCam == null) return;

            bool anyDialogOpen = _runtime.Manager?.ModelView?.DialogsModel != null
                && _runtime.Manager.ModelView.DialogsModel.IsAnyDialogOpened;

            Keyboard kb = Keyboard.current;
            if (kb != null && !anyDialogOpen)
            {
                if (kb.mKey.wasPressedThisFrame)
                {
                    _runtime.ReturnFromGlobalMapToActiveCell();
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
            // Keep native survivor marker synced to ActiveCell on our 64x64 grid
            if (_gmCtrl?.Container?.PlayerPoint != null)
            {
                _gmCtrl.Container.PlayerPoint.transform.position = CellToWorld(_runtime.Session.ActiveCell, 0.05f);
            }
            HideLegacyObjectPoolPoints();
        }

        private void HideLegacyObjectPoolPoints()
        {
            Transform pt = _gmCtrl?.ObjectPool?.CachedTransform;
            if (pt == null)
            {
                GameObject pool = GameObject.Find("ObjectPool");
                if (pool != null) pt = pool.transform;
            }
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

        private void HandleCellClickAtScreenPos(Vector2 screenPos)
        {
            if (_sceneCam == null) return;
            Ray ray = _sceneCam.ScreenPointToRay(screenPos);
            Plane groundPlane = new Plane(Vector3.up, Vector3.zero);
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
            MapPoint mapPoint = new MapPoint(gmDesc, CellToWorld(target, 0f));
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
            _camFocus.y = 0f;
        }

        private void ApplyCameraTransform()
        {
            if (_camSystem != null)
            {
                _camSystem.position = _camFocus;
            }
            if (_sceneCam != null)
            {
                _sceneCam.transform.localPosition = new Vector3(0f, 0f, -_camDistance);
            }
        }

        private void CreateOverlayMaterials()
        {
            Shader shader = Shader.Find("Hidden/Internal-Colored") ?? Shader.Find("Sprites/Default");
            _lineMat = new Material(shader);
            _lineMat.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
            _lineMat.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
            _lineMat.SetInt("_Cull", (int)CullMode.Off);
            _lineMat.SetInt("_ZWrite", 0);

            _transMat = new Material(shader);
            _transMat.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
            _transMat.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
            _transMat.SetInt("_Cull", (int)CullMode.Off);
            _transMat.SetInt("_ZWrite", 0);

            _fogCircleMesh = CreateUnitCircleMesh(36);
        }

        private void HarvestNativeAssetsAndTemplates()
        {
            _templatesRoot = new GameObject("_OWMapTemplates");
            _templatesRoot.transform.SetParent(transform, false);
            _templatesRoot.SetActive(false);

            _matGrass = FindMaterial("GlobalMap/Plane") ?? FindMaterial("Plane");
            _matSnow = FindMaterial("GlobalMap/PlaneSnow") ?? FindMaterial("PlaneSnow") ?? _matGrass;
            _matSwamp = FindMaterial("GlobalMap/PlaneSwamp") ?? FindMaterial("PlaneSwamp") ?? _matGrass;
            _matUrban = FindMaterial("GlobalMap/PlaneCreep") ?? FindMaterial("PlaneCreep") ?? _matGrass;
            _matWater = FindMaterial("GlobalMap/Water") ?? FindMaterial("Water") ?? _matGrass;
            _matWall = FindMaterial("GlobalMap/WastelandWall") ?? FindMaterial("WastelandWall") ?? _matUrban;
            // Never pick animated dashed Road/Run material; find static dirt/asphalt road or use clean matte dirt mesh
            _matRoad = FindMaterialByName("GroundGlobalRoadGrunt") ?? FindMaterialByName("GroundGlobalRoad");

            // Harvest FogOfWarZone material ONLY (we replace the capsule mesh with a clean procedural circle!)
            GameObject fogStart = GameObject.Find("FogOfWar/DefaultZones/FogOfWarZone_Starting") ?? GameObject.Find("FogOfWarZone_Starting");
            if (fogStart != null)
            {
                MeshRenderer mr = fogStart.GetComponent<MeshRenderer>();
                if (mr != null) _fogDiscMat = mr.sharedMaterial;
            }

            HarvestVisualTemplate("home", "GlobalMapLocations/MainBase/Mesh", "MainBase");
            HarvestVisualTemplate("pine_1", "GlobalMapLocations/Tier_0_Points/Trees_01_1", "Trees_01_1");
            HarvestVisualTemplate("pine_2", "GlobalMapLocations/Tier_1_Points/Trees_01_2", "Trees_01_2");
            HarvestVisualTemplate("pine_3", "GlobalMapLocations/Tier_1_Points/Trees_01_3", "Trees_01_3");
            HarvestVisualTemplate("stone_1", "GlobalMapLocations/Tier_0_Points/Stones_01_5", "Stones_01_5");
            HarvestVisualTemplate("stone_2", "GlobalMapLocations/Tier_1_Points/Stones_01_6", "Stones_01_6");
            HarvestVisualTemplate("stone_3", "GlobalMapLocations/Tier_1_Points/Stones_01_7", "Stones_01_7");
            HarvestVisualTemplate("oak", "GlobalMapLocations/Tier_2_Points/Trees_02_14", "Trees_02_14");
            HarvestVisualTemplate("winter_1", "GlobalMapLocations/Tier_2_Points/Winter_Forest_normal", "Winter_Forest_normal");
            HarvestVisualTemplate("winter_2", "GlobalMapLocations/Tier_2_Points/Winter_Forest_Hard", "Winter_Forest_Hard");
            HarvestVisualTemplate("swamp_1", "GlobalMapLocations/Tier_3_Points/GlobalMap_Wild_Mire", "GlobalMap_Wild_Mire");
            HarvestVisualTemplate("swamp_2", "GlobalMapLocations/Tier_3_Points/GlobalMap_Sunk_Forest", "GlobalMap_Sunk_Forest");
            HarvestVisualTemplate("bunker_alpha", "GlobalMapLocations/Tier_1_Points/Shelter_01_8", "Shelter_01_8");
            HarvestVisualTemplate("bunker_bravo", "GlobalMapLocations/Tier_1_Points/Shelter_02_19", "Shelter_02_19");
            HarvestVisualTemplate("farm", "GlobalMapLocations/Tier_1_Points/Farm_01", "Farm_01");
            HarvestVisualTemplate("motel", "GlobalMapLocations/Tier_1_Points/Motel", "Motel");
            HarvestVisualTemplate("gas", "GlobalMapLocations/Tier_1_Points/New_Gas_Station_01", "New_Gas_Station_01");
            HarvestVisualTemplate("police", "GlobalMapLocations/Town_Points/PoliceStation", "PoliceStation");
            HarvestVisualTemplate("port", "GlobalMapLocations/Tier_1_Points/Port", "Port");
            HarvestVisualTemplate("hub", "GlobalMapLocations/Town_Points/TransportHub", "TransportHub");
            HarvestVisualTemplate("quarry", "GlobalMapLocations/Tier_1_Points/Quarry", "Quarry");
            HarvestVisualTemplate("fishing", "GlobalMapLocations/Tier_1_Points/FishingPier", "FishingPier");
            HarvestVisualTemplate("tower_east", "GlobalMapLocations/Tier_1_Points/Tower_town", "Tower_town");
            HarvestVisualTemplate("tower_north", "GlobalMapLocations/Tier_1_Points/Tower_1", "Tower_1");
            HarvestVisualTemplate("tower_west", "GlobalMapLocations/Tier_1_Points/GlobalMap_Swamp_TowerBoss", "GlobalMap_Swamp_TowerBoss");
            HarvestVisualTemplate("tower_south", "GlobalMapLocations/Tier_1_Points/GlobalMap_WatchTower_Island", "GlobalMap_WatchTower_Island");
            HarvestVisualTemplate("event", "GlobalMapLocations/Tier_2_Points/GlobalMap_Fall_BikeEvent", "GlobalMap_Fall_BikeEvent");

            GameObject mtRoot = GameObject.Find("GlobalMap/Mountains");
            if (mtRoot != null)
            {
                int harvested = 0;
                for (int i = 0; i < mtRoot.transform.childCount && harvested < 4; i++)
                {
                    Transform ch = mtRoot.transform.GetChild(i);
                    string n = ch.name;
                    string key = n.StartsWith("Mountain_01") ? "mt_0"
                        : (n.StartsWith("Mountain_02") ? "mt_1"
                        : (n.StartsWith("Mountain_03") ? "mt_2"
                        : (n.StartsWith("Mountain_04") ? "mt_3" : null)));
                    if (key != null && !_templates.ContainsKey(key))
                    {
                        CloneMeshTemplate(key, ch.gameObject);
                        harvested++;
                    }
                }
            }
        }

        private static Material FindMaterial(string path)
        {
            GameObject go = GameObject.Find(path);
            if (go == null) return null;
            Renderer r = go.GetComponent<Renderer>() ?? go.GetComponentInChildren<Renderer>(true);
            return r != null ? r.sharedMaterial : null;
        }

        private static Material FindMaterialByName(string matName)
        {
            Renderer[] all = UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < all.Length; i++)
            {
                Material[] mats = all[i].sharedMaterials;
                if (mats == null) continue;
                for (int j = 0; j < mats.Length; j++)
                {
                    if (mats[j] != null && string.Equals(mats[j].name, matName, StringComparison.OrdinalIgnoreCase))
                    {
                        return mats[j];
                    }
                }
            }
            return null;
        }

        private void HarvestVisualTemplate(string key, string primaryPath, string fallbackName)
        {
            GameObject src = GameObject.Find(primaryPath) ?? GameObject.Find(fallbackName);
            if (src == null) return;
            CloneMeshTemplate(key, src);
        }

        private void CloneMeshTemplate(string key, GameObject src)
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
                if (mf.GetComponent<TMP_Text>() != null) continue;

                GameObject part = new GameObject(n);
                part.transform.SetParent(root.transform, false);
                Matrix4x4 rel = invRoot * mf.transform.localToWorldMatrix;
                part.transform.localPosition = rel.GetColumn(3);
                part.transform.localRotation = rel.rotation;
                part.transform.localScale = rel.lossyScale;

                MeshFilter pmf = part.AddComponent<MeshFilter>();
                pmf.sharedMesh = mf.sharedMesh;
                MeshRenderer pmr = part.AddComponent<MeshRenderer>();
                pmr.sharedMaterials = mr.sharedMaterials;
                pmr.shadowCastingMode = mr.shadowCastingMode;
                pmr.receiveShadows = mr.receiveShadows;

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
            float maxFootprint = Mathf.Max(0.5f, Mathf.Max(combined.size.x, combined.size.z));
            float normScale = (TileSize * 0.84f) / maxFootprint;
            normScale = Mathf.Clamp(normScale, 0.25f, 1.35f);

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
            string[] rootsToHide =
            {
                "GlobalMap",
                "GlobalMapLocations",
                "Road",
                "globalMapTown",
                "WastelandClouds",
                "GrassGenerator"
            };
            for (int i = 0; i < rootsToHide.Length; i++)
            {
                GameObject go = GameObject.Find(rootsToHide[i]);
                if (go != null) go.SetActive(false);
            }

            // Disable ALL legacy static point containers (eliminates lingering labels like "IceCola"!)
            if (_gmCtrl?.Container != null)
            {
                if (_gmCtrl.Container.LocationPoints != null) _gmCtrl.Container.LocationPoints.gameObject.SetActive(false);
                if (_gmCtrl.Container.EventPoints != null) _gmCtrl.Container.EventPoints.gameObject.SetActive(false);
                if (_gmCtrl.Container.HordePoints != null) _gmCtrl.Container.HordePoints.gameObject.SetActive(false);
                if (_gmCtrl.Container.RaidPoints != null) _gmCtrl.Container.RaidPoints.gameObject.SetActive(false);
                if (_gmCtrl.Container.RepeatablePoints != null) _gmCtrl.Container.RepeatablePoints.gameObject.SetActive(false);
            }

            // Hide legacy static world-space TextMeshPro labels (e.g. opponent bases like "IceCola")
            TextMeshPro[] worldLabels = UnityEngine.Object.FindObjectsByType<TextMeshPro>(FindObjectsSortMode.None);
            for (int i = 0; i < worldLabels.Length; i++)
            {
                if (worldLabels[i] != null && worldLabels[i].gameObject.layer != 5)
                {
                    worldLabels[i].gameObject.SetActive(false);
                }
            }

            // Disable EVERY pre-existing Layer-2 FogOfWarZone Renderer across the entire scene (zero stray strips/streaks!)
            Renderer[] allRenderers = UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < allRenderers.Length; i++)
            {
                Renderer r = allRenderers[i];
                if (r != null && r.gameObject.layer == FogOfWarLayer)
                {
                    r.enabled = false;
                    r.gameObject.SetActive(false);
                }
            }

            // Hide legacy static raid points spawned inside ObjectPool (e.g. StartRaidPoint(Clone) red barn & watchtower!)
            HideLegacyObjectPoolPoints();

            // Hide legacy static MapPointers (world-space arrows to old coords), but KEEP GoInButtonController ("ВОЙТИ") & DestinationInfoController!
            if (_gmCtrl.GlobalMapUiController?.Container?.MapPointersController != null)
            {
                _gmCtrl.GlobalMapUiController.Container.MapPointersController.gameObject.SetActive(false);
            }
        }

        private void ConfigureCamerasAndClouds()
        {
            if (_sceneCam != null)
            {
                _sceneCam.farClipPlane = 550f;
            }
            Camera iconsCam = _gmCtrl.GlobalMapUiController?.Container?.MapCamera;
            if (iconsCam != null && iconsCam != _sceneCam)
            {
                iconsCam.farClipPlane = 550f;
                iconsCam.transform.localPosition = Vector3.zero;
            }

            if (_camSystem != null)
            {
                Transform cloudsTr = _camSystem.Find("Clouds");
                if (cloudsTr != null)
                {
                    cloudsTr.localScale = new Vector3(600f, 600f, 600f);
                }
                Transform scTr = _camSystem.Find("SceneCamera");
                if (scTr != null)
                {
                    Transform ccTr = scTr.Find("CloudsCamera");
                    if (ccTr != null)
                    {
                        _cloudsCam = ccTr.GetComponent<Camera>();
                        if (_cloudsCam != null) _cloudsCam.farClipPlane = 550f;
                    }
                }
            }

            GameObject paper = GameObject.Find("Paper");
            if (paper != null)
            {
                paper.transform.position = new Vector3(0f, -1.2f, 0f);
                paper.transform.localScale = new Vector3(1600f, 1600f, 100f);
            }

            MapFogOfWar fow = UnityEngine.Object.FindFirstObjectByType<MapFogOfWar>();
            if (fow != null)
            {
                if (fow.DistortQuad != null)
                {
                    fow.DistortQuad.transform.position = Vector3.zero;
                    fow.DistortQuad.transform.localScale = new Vector3(800f, 800f, 1f);
                }
                fow.enabled = true;
            }
        }

        private void BuildTerrainGridMeshes()
        {
            _worldRoot = new GameObject("_OW64GlobalMapWorld");
            _worldRoot.transform.SetParent(transform, false);

            _propsRoot = new GameObject("_OW64Props");
            _propsRoot.transform.SetParent(_worldRoot.transform, false);

            _fogMasksRoot = new GameObject("_OW64FogClearMasks");
            _fogMasksRoot.layer = FogOfWarLayer;
            _fogMasksRoot.transform.SetParent(_worldRoot.transform, false);
            _fogMaskFilter = _fogMasksRoot.AddComponent<MeshFilter>();
            MeshRenderer fogMr = _fogMasksRoot.AddComponent<MeshRenderer>();
            fogMr.sharedMaterial = _fogDiscMat;
            fogMr.shadowCastingMode = ShadowCastingMode.Off;
            fogMr.receiveShadows = false;

            var buckets = new Dictionary<Material, (List<Vector3> v, List<Vector2> uv, List<int> t)>();
            WorldDefinition world = _runtime.Session.World;

            for (int gy = 0; gy < GridCoord.GridSize; gy++)
            {
                for (int gx = 0; gx < GridCoord.GridSize; gx++)
                {
                    CellBlueprint bp = world.GetCell(gx, gy);
                    Material mat = PickTerrainMaterial(bp);
                    if (mat == null) continue;

                    if (!buckets.TryGetValue(mat, out var b))
                    {
                        b = (new List<Vector3>(8192), new List<Vector2>(8192), new List<int>(12288));
                        buckets[mat] = b;
                    }

                    float x0 = (gx - HalfGrid) * TileSize;
                    float z0 = (gy - HalfGrid) * TileSize;
                    float x1 = x0 + TileSize;
                    float z1 = z0 + TileSize;
                    float y = (bp.Biome == BiomeType.Ocean || bp.Barrier == BarrierType.OceanWater || bp.Barrier == BarrierType.SwampRiver) ? -0.06f : 0f;

                    int idx = b.v.Count;
                    b.v.Add(new Vector3(x0, y, z0));
                    b.v.Add(new Vector3(x0, y, z1));
                    b.v.Add(new Vector3(x1, y, z1));
                    b.v.Add(new Vector3(x1, y, z0));

                    b.uv.Add(new Vector2(x0, z0));
                    b.uv.Add(new Vector2(x0, z1));
                    b.uv.Add(new Vector2(x1, z1));
                    b.uv.Add(new Vector2(x1, z0));

                    b.t.Add(idx); b.t.Add(idx + 1); b.t.Add(idx + 2);
                    b.t.Add(idx); b.t.Add(idx + 2); b.t.Add(idx + 3);
                }
            }

            int bi = 0;
            foreach (var kv in buckets)
            {
                GameObject go = new GameObject($"TerrainBiome_{bi++}");
                go.transform.SetParent(_worldRoot.transform, false);
                Mesh m = new Mesh { name = go.name };
                if (kv.Value.v.Count > 60000) m.indexFormat = IndexFormat.UInt32;
                m.SetVertices(kv.Value.v);
                m.SetUVs(0, kv.Value.uv);
                m.SetTriangles(kv.Value.t, 0);
                m.RecalculateNormals();
                m.RecalculateBounds();
                go.AddComponent<MeshFilter>().sharedMesh = m;
                MeshRenderer mr = go.AddComponent<MeshRenderer>();
                mr.sharedMaterial = kv.Key;
                mr.receiveShadows = true;
                mr.shadowCastingMode = ShadowCastingMode.Off;
            }
        }

        private Material PickTerrainMaterial(CellBlueprint bp)
        {
            if (bp.Biome == BiomeType.Ocean || bp.Barrier == BarrierType.OceanWater || bp.Barrier == BarrierType.SwampRiver)
                return _matWater;
            if (bp.Biome == BiomeType.SnowyPine || bp.Biome == BiomeType.CopperQuarry)
                return _matSnow;
            if (bp.Biome == BiomeType.AshSwamp)
                return _matSwamp;
            if (bp.Biome == BiomeType.UrbanRuins)
                return _matUrban;
            return _matGrass;
        }

        private void BuildRoadAndWallMeshes()
        {
            WorldDefinition world = _runtime.Session.World;
            List<Vector3> wv = new List<Vector3>(1024);
            List<Vector2> wuv = new List<Vector2>(1024);
            List<int> wt = new List<int>(1536);

            List<Vector3> rv = new List<Vector3>(4096);
            List<Vector2> ruv = new List<Vector2>(4096);
            List<int> rt = new List<int>(6144);

            for (int gy = 0; gy < GridCoord.GridSize; gy++)
            {
                for (int gx = 0; gx < GridCoord.GridSize; gx++)
                {
                    CellBlueprint bp = world.GetCell(gx, gy);
                    Vector3 c = CellToWorld(gx, gy, 0f);

                    if (bp.Barrier == BarrierType.ConcreteWall)
                    {
                        AddTexturedBox(wv, wuv, wt, c + new Vector3(0f, 1.0f, 0f), new Vector3(1.1f, 2.0f, TileSize));
                    }

                    if (bp.HasRoad)
                    {
                        float rw = 0.45f;
                        float half = TileSize * 0.5f;
                        AddTexturedQuad(rv, ruv, rt,
                            new Vector3(c.x - rw, 0.045f, c.z - rw),
                            new Vector3(c.x - rw, 0.045f, c.z + rw),
                            new Vector3(c.x + rw, 0.045f, c.z + rw),
                            new Vector3(c.x + rw, 0.045f, c.z - rw));
                        if ((bp.RoadMask & RoadEdgeFlags.North) != 0)
                            AddTexturedQuad(rv, ruv, rt,
                                new Vector3(c.x - rw, 0.045f, c.z), new Vector3(c.x - rw, 0.045f, c.z + half),
                                new Vector3(c.x + rw, 0.045f, c.z + half), new Vector3(c.x + rw, 0.045f, c.z));
                        if ((bp.RoadMask & RoadEdgeFlags.East) != 0)
                            AddTexturedQuad(rv, ruv, rt,
                                new Vector3(c.x, 0.045f, c.z - rw), new Vector3(c.x, 0.045f, c.z + rw),
                                new Vector3(c.x + half, 0.045f, c.z + rw), new Vector3(c.x + half, 0.045f, c.z - rw));
                        if ((bp.RoadMask & RoadEdgeFlags.South) != 0)
                            AddTexturedQuad(rv, ruv, rt,
                                new Vector3(c.x - rw, 0.045f, c.z - half), new Vector3(c.x - rw, 0.045f, c.z),
                                new Vector3(c.x + rw, 0.045f, c.z), new Vector3(c.x + rw, 0.045f, c.z - half));
                        if ((bp.RoadMask & RoadEdgeFlags.West) != 0)
                            AddTexturedQuad(rv, ruv, rt,
                                new Vector3(c.x - half, 0.045f, c.z - rw), new Vector3(c.x - half, 0.045f, c.z + rw),
                                new Vector3(c.x, 0.045f, c.z + rw), new Vector3(c.x, 0.045f, c.z - rw));
                    }
                }
            }

            if (wv.Count > 0 && _matWall != null)
            {
                GameObject wallGo = new GameObject("EastHighwayConcreteWall");
                wallGo.transform.SetParent(_worldRoot.transform, false);
                Mesh wm = new Mesh { name = "OWConcreteWall" };
                wm.SetVertices(wv); wm.SetUVs(0, wuv); wm.SetTriangles(wt, 0);
                wm.RecalculateNormals(); wm.RecalculateBounds();
                wallGo.AddComponent<MeshFilter>().sharedMesh = wm;
                wallGo.AddComponent<MeshRenderer>().sharedMaterial = _matWall;
            }

            if (rv.Count > 0)
            {
                GameObject roadGo = new GameObject("OWRoadNetwork");
                roadGo.transform.SetParent(_worldRoot.transform, false);
                Mesh rm = new Mesh { name = "OWRoads" };
                if (rv.Count > 60000) rm.indexFormat = IndexFormat.UInt32;
                rm.SetVertices(rv); rm.SetUVs(0, ruv); rm.SetTriangles(rt, 0);
                if (_matRoad == null)
                {
                    Color32 dirtCol = new Color32(102, 88, 66, 215);
                    Color32[] rc = new Color32[rv.Count];
                    for (int i = 0; i < rc.Length; i++) rc[i] = dirtCol;
                    rm.SetColors(rc);
                }
                rm.RecalculateNormals(); rm.RecalculateBounds();
                roadGo.AddComponent<MeshFilter>().sharedMesh = rm;
                MeshRenderer rmr = roadGo.AddComponent<MeshRenderer>();
                rmr.sharedMaterial = _matRoad != null ? _matRoad : _transMat;
                rmr.shadowCastingMode = ShadowCastingMode.Off;
            }
        }

        private void BuildOverlayMeshes()
        {
            GameObject gridGo = new GameObject("OWGridAndDangerLines");
            gridGo.transform.SetParent(_worldRoot.transform, false);
            _gridOverlayFilter = gridGo.AddComponent<MeshFilter>();
            gridGo.AddComponent<MeshRenderer>().sharedMaterial = _lineMat;

            GameObject dynGo = new GameObject("OWDynamicOverlay");
            dynGo.transform.SetParent(_worldRoot.transform, false);
            _dynamicOverlayFilter = dynGo.AddComponent<MeshFilter>();
            dynGo.AddComponent<MeshRenderer>().sharedMaterial = _transMat;
        }

        private void RebuildStaticGridAndDangerOverlay()
        {
            if (_gridOverlayFilter == null || _runtime?.Session == null) return;
            if (_gridOverlayFilter.sharedMesh != null) Destroy(_gridOverlayFilter.sharedMesh);

            List<Vector3> verts = new List<Vector3>(16384);
            List<Color32> cols = new List<Color32>(16384);
            List<int> tris = new List<int>(24576);

            WorldDefinition world = _runtime.Session.World;
            WorldMetaSave meta = _runtime.Session.Meta;
            Color32 gridLineCol = new Color32(28, 30, 24, 52);

            for (int i = 0; i < meta.Fog.Length; i++)
            {
                if (meta.Fog[i] < (byte)FogState.Scouted) continue;
                GridCoord c = GridCoord.FromIndex(i);
                CellBlueprint bp = world.GetCell(c);
                Vector3 center = CellToWorld(c, 0.055f);

                AddColorFrame(verts, cols, tris, center.x, center.z, 0.055f, TileSize * 0.5f, 0.045f, gridLineCol);

                if (bp.Barrier == BarrierType.None && bp.Poi == PoiType.None)
                {
                    Color32 rimCol = bp.Danger == DangerTier.Red
                        ? new Color32(205, 52, 46, 110)
                        : (bp.Danger == DangerTier.Yellow
                            ? new Color32(224, 174, 42, 95)
                            : new Color32(66, 168, 78, 70));
                    AddColorFrame(verts, cols, tris, center.x, center.z, 0.065f, TileSize * 0.46f, 0.065f, rimCol);
                }
            }

            Mesh m = new Mesh { name = "OWGridLines" };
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

            // Subtle dashed A* travel route when a reachable destination cell is selected
            if (_activePlan != null && _activePlan.Reachable && _activePlan.Path != null && _activePlan.Path.Count >= 2)
            {
                Color32 pathCol = new Color32(236, 224, 176, 185);
                for (int i = 0; i < _activePlan.Path.Count - 1; i++)
                {
                    Vector3 a = CellToWorld(_activePlan.Path[i], 0.14f);
                    Vector3 bPos = CellToWorld(_activePlan.Path[i + 1], 0.14f);
                    AddDashedRibbon(verts, cols, tris, a, bPos, 0.12f, pathCol);
                }
            }

            // Clean thin selection outline ONLY when selecting a different cell
            if (_selectedCell.HasValue && _selectedCell.Value.IsValid && _selectedCell.Value != _runtime.Session.ActiveCell)
            {
                Vector3 sPos = CellToWorld(_selectedCell.Value, 0.16f);
                Color32 selCol = (_activePlan != null && _activePlan.Reachable)
                    ? new Color32(235, 222, 168, 200)
                    : new Color32(215, 92, 62, 165);
                AddColorFrame(verts, cols, tris, sPos.x, sPos.z, 0.16f, TileSize * 0.49f, 0.11f, selCol);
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

            if (_fogMaskFilter.sharedMesh != null)
            {
                Destroy(_fogMaskFilter.sharedMesh);
            }

            const int segments = 24;
            const float innerR = 0.68f;
            float r = TileSize * 1.12f;
            Color32 clearCol = new Color32(0, 0, 0, 255);
            Color32 fadeCol = new Color32(255, 255, 255, 255);

            int vertsPerDisc = 1 + segments * 2;
            List<Vector3> verts = new List<Vector3>(Mathf.Max(64, count * vertsPerDisc));
            List<Color32> cols = new List<Color32>(Mathf.Max(64, count * vertsPerDisc));
            List<int> tris = new List<int>(Mathf.Max(128, count * segments * 9));

            for (int idx = 0; idx < meta.Fog.Length; idx++)
            {
                if (meta.Fog[idx] < (byte)FogState.Scouted) continue;
                Vector3 center = CellToWorld(GridCoord.FromIndex(idx), 0.02f);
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
                    int in0 = baseV + 1 + s;
                    int in1 = baseV + 1 + next;
                    int out0 = baseV + 1 + segments + s;
                    int out1 = baseV + 1 + segments + next;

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

        private static Mesh CreateUnitCircleMesh(int segments)
        {
            // LDoE/GlobalMap/FogOfWarZone computes alpha = 1.0 - vertexColor.r!
            // Center & inner ring (r <= 0.68): Color32(0,0,0,255) => alpha = 1.0 (fully cleared!)
            // Outer feather ring (r = 1.0):   Color32(255,255,255,255) => alpha = 0.0 (soft cloud fade!)
            Color32 clearCol = new Color32(0, 0, 0, 255);
            Color32 fadeCol = new Color32(255, 255, 255, 255);
            float innerR = 0.68f;

            List<Vector3> verts = new List<Vector3>(1 + segments * 2);
            List<Color32> cols = new List<Color32>(1 + segments * 2);
            List<Vector2> uvs = new List<Vector2>(1 + segments * 2);
            List<int> tris = new List<int>(segments * 9);

            verts.Add(Vector3.zero);
            cols.Add(clearCol);
            uvs.Add(new Vector2(0.5f, 0.5f));

            // Inner ring indices: 1 .. segments
            for (int i = 0; i < segments; i++)
            {
                float ang = (i / (float)segments) * Mathf.PI * 2f;
                float x = Mathf.Cos(ang) * innerR;
                float z = Mathf.Sin(ang) * innerR;
                verts.Add(new Vector3(x, 0f, z));
                cols.Add(clearCol);
                uvs.Add(new Vector2(0.5f + x * 0.5f, 0.5f + z * 0.5f));
            }

            // Outer feather ring indices: 1 + segments .. 2 * segments
            for (int i = 0; i < segments; i++)
            {
                float ang = (i / (float)segments) * Mathf.PI * 2f;
                float x = Mathf.Cos(ang);
                float z = Mathf.Sin(ang);
                verts.Add(new Vector3(x, 0f, z));
                cols.Add(fadeCol);
                uvs.Add(new Vector2(0.5f + x * 0.5f, 0.5f + z * 0.5f));
            }

            for (int i = 0; i < segments; i++)
            {
                int next = (i + 1) % segments;
                int in0 = 1 + i;
                int in1 = 1 + next;
                int out0 = 1 + segments + i;
                int out1 = 1 + segments + next;

                // Inner solid circle (up-facing)
                tris.Add(0); tris.Add(in1); tris.Add(in0);
                // Outer radial feather quad (up-facing)
                tris.Add(in0); tris.Add(in1); tris.Add(out1);
                tris.Add(in0); tris.Add(out1); tris.Add(out0);
            }

            Mesh m = new Mesh { name = "OWFogUnitCircle" };
            m.SetVertices(verts);
            m.SetColors(cols);
            m.SetUVs(0, uvs);
            m.SetTriangles(tris, 0);
            m.RecalculateNormals();
            m.RecalculateBounds();
            return m;
        }

        private void SpawnCell3DModel(CellBlueprint bp, WorldMetaSave meta)
        {
            if (bp.Poi != PoiType.None && bp.PoiAnchor != bp.Coord) return;

            string tplKey = PickTemplateKey(bp, meta);
            if (string.IsNullOrEmpty(tplKey) || !_templates.TryGetValue(tplKey, out GameObject tpl)) return;

            GameObject inst = Instantiate(tpl, _propsRoot.transform);
            inst.name = $"Cell_{bp.Gx}_{bp.Gy}_{tplKey}";
            inst.SetActive(true);

            Vector3 pos = CellToWorld(bp.Coord, 0f);
            float scaleMul = 1.0f;
            bool isLargePoi = bp.Poi == PoiType.BunkerAlpha || bp.Poi == PoiType.BunkerBravo
                || bp.Poi == PoiType.Farm || bp.Poi == PoiType.PoliceStation
                || bp.Poi == PoiType.TransportHub || bp.Poi == PoiType.Port;
            if (isLargePoi)
            {
                pos += new Vector3(TileSize * 0.5f, 0f, TileSize * 0.5f);
                scaleMul = 1.75f;
            }
            else if (bp.Barrier == BarrierType.MountainRidge || bp.Barrier == BarrierType.WorldEdge)
            {
                scaleMul = 1.35f;
            }

            inst.transform.position = pos;
            float yaw = bp.Poi != PoiType.None ? 0f : (((bp.CellSeed >> 4) & 3) * 90f);
            inst.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            inst.transform.localScale = Vector3.one * scaleMul;
        }

        private string PickTemplateKey(CellBlueprint bp, WorldMetaSave meta)
        {
            if (bp.Barrier == BarrierType.MountainRidge || bp.Barrier == BarrierType.WorldEdge)
                return $"mt_{Math.Abs(bp.CellSeed) % 4}";
            if (bp.Barrier == BarrierType.ConcreteWall || bp.Barrier == BarrierType.OceanWater || bp.Barrier == BarrierType.SwampRiver)
                return null;

            DynamicEventRecord ev = DynamicEventService.FindActiveEventAt(meta, bp.Coord);
            if (ev != null && _templates.ContainsKey("event")) return "event";

            if (bp.Poi != PoiType.None)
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
                    case PoiType.OldMine: return "quarry";
                    case PoiType.FishingPier: return "fishing";
                    case PoiType.Factory: return _templates.ContainsKey("hub") ? "hub" : "quarry";
                    case PoiType.WatchtowerEast: return "tower_east";
                    case PoiType.WatchtowerNorth: return "tower_north";
                    case PoiType.WatchtowerSwamp: return "tower_west";
                    case PoiType.WatchtowerIsland: return "tower_south";
                    case PoiType.BotBase: return "home";
                }
            }

            if (meta.PlayerOutpostCellIndices.Contains(bp.Coord.ToIndex()))
                return "home";

            switch (bp.Biome)
            {
                case BiomeType.PineForest:
                    return bp.Danger == DangerTier.Red ? "pine_3" : (bp.Danger == DangerTier.Yellow ? "pine_2" : "pine_1");
                case BiomeType.LimestoneQuarry:
                    return bp.Danger == DangerTier.Red ? "stone_3" : (bp.Danger == DangerTier.Yellow ? "stone_2" : "stone_1");
                case BiomeType.OakForest: return "oak";
                case BiomeType.SnowyPine: return bp.Danger == DangerTier.Red ? "winter_2" : "winter_1";
                case BiomeType.CopperQuarry: return "stone_3";
                case BiomeType.AshSwamp: return bp.Danger == DangerTier.Red ? "swamp_2" : "swamp_1";
                case BiomeType.UrbanRuins: return _templates.ContainsKey("motel") ? "motel" : "stone_2";
                case BiomeType.Meadow: return (bp.CellSeed & 3) == 0 ? "pine_1" : null;
                default: return null;
            }
        }

        private void PositionRealPlayerAndGoInButton()
        {
            if (_runtime?.Session == null) return;
            Vector3 pWorld = CellToWorld(_runtime.Session.ActiveCell, 0.05f);
            if (_gmCtrl?.Container?.PlayerPoint != null)
            {
                _gmCtrl.Container.PlayerPoint.transform.position = pWorld;
            }
            // Keep LDOE's REAL native "ВОЙТИ" button active and floating right beneath the survivor!
            var goIn = _gmCtrl?.GlobalMapUiController?.Container?.GoInButtonController;
            if (goIn != null && goIn.GoInContainer != null)
            {
                goIn.gameObject.SetActive(true);
                goIn.GoInContainer.Root.SetActive(true);
                goIn.GoInContainer.FollowPoint.Follow(pWorld + new Vector3(0f, 0f, -2.5f));
            }
        }

        private static void AddTexturedQuad(List<Vector3> v, List<Vector2> uv, List<int> t, Vector3 a, Vector3 b, Vector3 c, Vector3 d)
        {
            int idx = v.Count;
            v.Add(a); v.Add(b); v.Add(c); v.Add(d);
            uv.Add(new Vector2(a.x * 0.25f, a.z * 0.25f));
            uv.Add(new Vector2(b.x * 0.25f, b.z * 0.25f));
            uv.Add(new Vector2(c.x * 0.25f, c.z * 0.25f));
            uv.Add(new Vector2(d.x * 0.25f, d.z * 0.25f));
            t.Add(idx); t.Add(idx + 1); t.Add(idx + 2);
            t.Add(idx); t.Add(idx + 2); t.Add(idx + 3);
        }

        private static void AddTexturedBox(List<Vector3> v, List<Vector2> uv, List<int> t, Vector3 center, Vector3 size)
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
            AddTexturedQuad(v, uv, t, p010, p011, p111, p110);
            AddTexturedQuad(v, uv, t, p000, p010, p110, p100);
            AddTexturedQuad(v, uv, t, p101, p111, p011, p001);
            AddTexturedQuad(v, uv, t, p001, p011, p010, p000);
            AddTexturedQuad(v, uv, t, p100, p110, p111, p101);
        }

        private static void AddColorQuad(List<Vector3> v, List<Color32> c, List<int> t, Vector3 a, Vector3 b, Vector3 ptC, Vector3 d, Color32 col)
        {
            int idx = v.Count;
            v.Add(a); v.Add(b); v.Add(ptC); v.Add(d);
            c.Add(col); c.Add(col); c.Add(col); c.Add(col);
            t.Add(idx); t.Add(idx + 1); t.Add(idx + 2);
            t.Add(idx); t.Add(idx + 2); t.Add(idx + 3);
        }

        private static void AddColorFrame(List<Vector3> v, List<Color32> c, List<int> t, float cx, float cz, float y, float halfOuter, float thickness, Color32 col)
        {
            float hi = halfOuter - thickness;
            AddColorQuad(v, c, t, new Vector3(cx - halfOuter, y, cz + hi), new Vector3(cx - halfOuter, y, cz + halfOuter),
                new Vector3(cx + halfOuter, y, cz + halfOuter), new Vector3(cx + halfOuter, y, cz + hi), col);
            AddColorQuad(v, c, t, new Vector3(cx - halfOuter, y, cz - halfOuter), new Vector3(cx - halfOuter, y, cz - hi),
                new Vector3(cx + halfOuter, y, cz - hi), new Vector3(cx + halfOuter, y, cz - halfOuter), col);
            AddColorQuad(v, c, t, new Vector3(cx - halfOuter, y, cz - hi), new Vector3(cx - halfOuter, y, cz + hi),
                new Vector3(cx - hi, y, cz + hi), new Vector3(cx - hi, y, cz - hi), col);
            AddColorQuad(v, c, t, new Vector3(cx + hi, y, cz - hi), new Vector3(cx + hi, y, cz + hi),
                new Vector3(cx + halfOuter, y, cz + hi), new Vector3(cx + halfOuter, y, cz - hi), col);
        }

        private static void AddDashedRibbon(List<Vector3> v, List<Color32> c, List<int> t, Vector3 a, Vector3 b, float halfW, Color32 col)
        {
            Vector3 d = b - a; d.y = 0f;
            float len = d.magnitude;
            if (len < 0.01f) return;
            Vector3 dir = d / len;
            Vector3 perp = new Vector3(-dir.z, 0f, dir.x) * halfW;
            const int dashes = 4;
            for (int i = 0; i < dashes; i++)
            {
                float t0 = (i + 0.15f) / dashes;
                float t1 = (i + 0.72f) / dashes;
                Vector3 p0 = Vector3.Lerp(a, b, t0);
                Vector3 p1 = Vector3.Lerp(a, b, t1);
                AddColorQuad(v, c, t, p0 - perp, p1 - perp, p1 + perp, p0 + perp, col);
            }
        }
    }
}

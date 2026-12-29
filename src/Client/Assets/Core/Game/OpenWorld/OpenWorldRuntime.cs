using System;
using System.Collections.Generic;
using System.IO;
using Assets.Core.Any;
using Assets.Core.Any.NotifyHud;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Game.GlobalMap;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Manager;
using Assets.Core.Models.Builder;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Location;
using Assets.Core.Models.ResourceObjects;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users;
using Client.Core.OpenWorld;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

namespace Assets.Core.Game.OpenWorld
{
    public enum OpenWorldToastKind
    {
        Info = 0,
        Discovery = 1,
        Barrier = 2,
        Raid = 3
    }

    public sealed class OpenWorldRuntime : MonoBehaviour
    {
        public static OpenWorldRuntime Instance { get; private set; }
        public static bool IsEnabled => Instance != null && Instance.Session != null;

        // 1 real second = 60 in-game seconds (1 real min = 1 in-game hour; 24 real min = 1 in-game day)
        public const double SimSecondsPerRealSecond = 60.0;

        public GameManager Manager { get; private set; }
        public OpenWorldSession Session { get; private set; }
        public BattleController CurrentBattle { get; private set; }
        public GlobalMapController CurrentGlobalMap { get; private set; }
        public OpenWorldGlobalMapSceneAdapter ActiveGlobalMapAdapter { get; private set; }
        public OpenWorldSeamlessStreamer ActiveStreamer { get; private set; }
        public OpenWorldBotBridge ActiveBotBridge { get; private set; }
        public GridCoord OriginBattleCell { get; private set; }
        public GridCoord? PendingGoToCell { get; private set; }
        public FastTravelPlan PendingGoToPlan { get; private set; }

        public void SetPendingGoToCell(GridCoord cell, FastTravelPlan plan)
        {
            PendingGoToCell = cell;
            PendingGoToPlan = plan;
        }

        public void ClearPendingGoToCell()
        {
            PendingGoToCell = null;
            PendingGoToPlan = null;
        }

        public string GetCellDisplayTitleRu(GridCoord coord)
        {
            if (Session == null || !coord.IsValid) return coord.ToString();
            CellBlueprint bp = Session.World.GetCell(coord);
            string name = !string.IsNullOrEmpty(bp.PoiNameRu) ? bp.PoiNameRu : BiomeToRu(bp.Biome);
            return $"{coord} · {name}";
        }

        public static string BiomeToRu(BiomeType b)
        {
            switch (b)
            {
                case BiomeType.Meadow: return "Луг";
                case BiomeType.PineForest: return "Сосновый лес";
                case BiomeType.LimestoneQuarry: return "Известняк";
                case BiomeType.UrbanRuins: return "Руины города";
                case BiomeType.OakForest: return "Дубовая роща";
                case BiomeType.SnowyPine: return "Зимний лес";
                case BiomeType.CopperQuarry: return "Медные скалы";
                case BiomeType.AshSwamp: return "Болота";
                case BiomeType.Ocean: return "Океан";
                case BiomeType.RockyIsland: return "Остров";
                default: return "Дикая зона";
            }
        }

        // Delegates plugged in by M2 (3D Map), M3 (Live Bot Bridge), M4 (Seamless 3x3 Streamer)
        public Action ToggleMapAction;
        public Func<bool> IsMapOpenFunc;
        public Action<BattleController> OnBattleEnteredExt;
        public Action<BattleController> OnBattleDisposingExt;
        public Action<RaidWarningRecord> OnLiveRaidExt;
        public Func<BattleController, GridDirection, Vector3, bool> TrySeamlessShiftExt;

        private Vector3? _pendingSpawnPosition;
        private Vector3? _pendingSpawnRotation;
        private float _simAccumSec;
        private float _lastBarrierToastTime = -10f;
        private bool _forceExitToGlobalMap;
        private bool _playerHasRadioCache;
        private GridCoord? _loadedCell;
        private string _loadedLocDescId;
        private LocationModel _loadedLocationModel;

        public bool PlayerHasRadio => _playerHasRadioCache;

        public bool ActiveBlueprintAllowsOutpost()
        {
            if (Session == null) return false;
            CellBlueprint bp = Session.ActiveBlueprint;
            return bp.Poi == PoiType.Home || bp.IsBuildableOutpostCell;
        }

        public static OpenWorldRuntime AttachTo(GameManager manager)
        {
            if (manager == null) return null;
            OpenWorldRuntime existing = manager.GetComponent<OpenWorldRuntime>();
            if (existing != null)
            {
                Instance = existing;
                return existing;
            }
            OpenWorldRuntime rt = manager.gameObject.AddComponent<OpenWorldRuntime>();
            rt.Manager = manager;
            Instance = rt;
            return rt;
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }
            Instance = this;
        }

        public void EnsureSessionInitialized()
        {
            if (Session != null) return;
            if (Manager == null) Manager = GameManager.Instance;
            if (Manager == null) return;

            string root = Path.Combine(Application.persistentDataPath, "openworld_64");
            Session = new OpenWorldSession(root);
            Session.NotificationEmitted += HandleSessionNotification;
            Session.LiveRaidArrived += HandleLiveRaidArrived;
            Session.ActiveCellChanged += HandleActiveCellChanged;

            IsMapOpenFunc = () => CurrentGlobalMap != null;

            OpenWorldBotBridge botBridge = gameObject.GetComponent<OpenWorldBotBridge>() ?? gameObject.AddComponent<OpenWorldBotBridge>();
            botBridge.Init(this);
            ActiveBotBridge = botBridge;

            OpenWorldSeamlessStreamer streamer = gameObject.GetComponent<OpenWorldSeamlessStreamer>() ?? gameObject.AddComponent<OpenWorldSeamlessStreamer>();
            streamer.Init(this);
            ActiveStreamer = streamer;

            Debug.Log($"[OpenWorld64] Session ready seed={Session.World.Seed} home={Session.World.HomeCell} active={Session.ActiveCell} visited={Session.CountVisitedCells()} bots={Session.Meta.Bots.Count}");
        }

        private void Update()
        {
            if (Manager == null) Manager = GameManager.Instance;
            if (Manager == null || Manager.Player == null || Manager.References == null) return;

            if (Session == null)
            {
                EnsureSessionInitialized();
                if (Session == null) return;
            }

            // Advance world clock & off-screen Bot/Event simulation every 10 real seconds (= 10 in-game min)
            _simAccumSec += Time.unscaledDeltaTime;
            if (_simAccumSec >= 10.0f)
            {
                double simDelta = _simAccumSec * SimSecondsPerRealSecond;
                _simAccumSec = 0f;
                int playerLvl = GetPlayerLevel();
                TravelCapabilities caps = GetTravelCapabilities();
                Session.AdvanceWorldTime(simDelta, playerLvl, caps.HasChopper, _playerHasRadioCache);
            }

            // Keyboard shortcuts (safe when no text input is focused)
            Keyboard kb = Keyboard.current;
            if (kb != null)
            {
                if (kb.mKey.wasPressedThisFrame && CurrentBattle != null)
                {
                    ToggleMap();
                }
                else if (kb.rKey.wasPressedThisFrame && CurrentBattle != null && !(IsMapOpenFunc != null && IsMapOpenFunc()))
                {
                    TriggerNativeRadioBroadcast();
                }
            }
        }

        public void ToggleMap()
        {
            if (Manager == null || Session == null) return;
            if (CurrentGlobalMap != null)
            {
                ReturnFromGlobalMapToActiveCell();
                return;
            }
            if (CurrentBattle != null)
            {
                SaveActiveBattleCell(CurrentBattle);
                _forceExitToGlobalMap = true;
                Manager.LoadingScreensManager.SetLocationScreen(true);
                Manager.GameSceneManager.SwitchLevel("global_map");
            }
        }

        public void ReturnFromGlobalMapToActiveCell()
        {
            if (Manager == null || Session == null) return;
            _pendingSpawnPosition = null;
            _pendingSpawnRotation = null;
            BindLocationToCell(Session.ActiveCell);
            CellBlueprint bp = Session.ActiveBlueprint;
            string gmLocId = ResolveValidGlobalMapLocationId(bp);
            GlobalMapLocationDescription gmDesc = Manager.References.GlobalMaps["0"].Locations[gmLocId];
            LocationModel nextLoc = Manager.LocationsManager.GetLocation(gmDesc.Id, 0);
            LocationViewDescription nextView = Manager.References.LocationsView[nextLoc.Description.Id];
            Manager.LoadingScreensManager.SetLocationScreen(true);
            Manager.GameSceneManager.SwitchLevel(nextView.Scene);
        }

        public void OnGlobalMapEntered(GlobalMapController gmCtrl)
        {
            EnsureSessionInitialized();
            CurrentGlobalMap = gmCtrl;
            if (gmCtrl == null || Session == null) return;
            OpenWorldGlobalMapSceneAdapter adapter = gmCtrl.gameObject.GetComponent<OpenWorldGlobalMapSceneAdapter>()
                ?? gmCtrl.gameObject.AddComponent<OpenWorldGlobalMapSceneAdapter>();
            ActiveGlobalMapAdapter = adapter;
            adapter.Init(this, gmCtrl);
        }

        public void OnGlobalMapDisposing(GlobalMapController gmCtrl)
        {
            if (CurrentGlobalMap == gmCtrl)
            {
                CurrentGlobalMap = null;
                ActiveGlobalMapAdapter = null;
            }
        }

        public void ShowNativeNotification(string message, OpenWorldToastKind kind, bool alsoFollowPopup = false)
        {
            if (string.IsNullOrEmpty(message)) return;
            NotifyHudType hudType = kind == OpenWorldToastKind.Discovery
                ? NotifyHudType.Good
                : (kind == OpenWorldToastKind.Barrier || kind == OpenWorldToastKind.Raid
                    ? NotifyHudType.Bad
                    : NotifyHudType.Neutral);

            try
            {
                if (CurrentBattle?.BattleUiController != null)
                {
                    CurrentBattle.BattleUiController.Notify(message, hudType, false);
                    if (alsoFollowPopup)
                    {
                        CurrentBattle.BattleUiController.FollowNotify(message, hudType, false);
                    }
                    return;
                }
                if (CurrentGlobalMap?.GlobalMapUiController?.Container?.NotificationController != null)
                {
                    CurrentGlobalMap.GlobalMapUiController.Container.NotificationController.Notify(message, hudType, false);
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[OpenWorld64] Native notification warning: {ex.Message}");
            }
        }

        public void TriggerNativeRadioBroadcast()
        {
            if (Session == null) return;
            string code = RadioBearingService.GetDailyBunkerCode(Session.World.Seed, Session.Meta.WorldTimeSec);
            ShowNativeNotification($"Радио · Код Бункера Альфа: {code}", OpenWorldToastKind.Info);
            Session.TriggerRadioScan(false, out _);
        }

        private void EnforceImpassableBarrierClamping(BattleController battle)
        {
            if (battle.Location.Description == null) return;
            if (Manager.Player.GlobalMapMovement.CurrentLevel > 0) return; // Underground bunker level

            LocationDescription desc = battle.Location.Description;
            if (desc.MaxBorderX <= 1f || desc.MaxBorderZ <= 1f) return;

            Vector3 pos = battle.Character.Position;
            float margin = 2.6f;
            float minX = desc.MinBorderX + margin;
            float maxX = desc.MaxBorderX - margin;
            float minZ = desc.MinBorderZ + margin;
            float maxZ = desc.MaxBorderZ - margin;

            GridDirection? blockedDir = null;
            Vector3 clamped = pos;
            TravelCapabilities caps = GetTravelCapabilities();

            if (pos.x > maxX && !GridPathfinder.CanEnterCell(Session.World, Session.Meta, Session.ActiveCell.Step(GridDirection.East), caps, out string eastReason))
            {
                clamped.x = maxX - 0.8f;
                blockedDir = GridDirection.East;
                ShowThrottledBarrierToast(eastReason);
            }
            else if (pos.x < minX && !GridPathfinder.CanEnterCell(Session.World, Session.Meta, Session.ActiveCell.Step(GridDirection.West), caps, out string westReason))
            {
                clamped.x = minX + 0.8f;
                blockedDir = GridDirection.West;
                ShowThrottledBarrierToast(westReason);
            }

            if (pos.z > maxZ && !GridPathfinder.CanEnterCell(Session.World, Session.Meta, Session.ActiveCell.Step(GridDirection.North), caps, out string northReason))
            {
                clamped.z = maxZ - 0.8f;
                blockedDir = GridDirection.North;
                ShowThrottledBarrierToast(northReason);
            }
            else if (pos.z < minZ && !GridPathfinder.CanEnterCell(Session.World, Session.Meta, Session.ActiveCell.Step(GridDirection.South), caps, out string southReason))
            {
                clamped.z = minZ + 0.8f;
                blockedDir = GridDirection.South;
                ShowThrottledBarrierToast(southReason);
            }

            if (blockedDir.HasValue)
            {
                battle.Character.SetPosition(clamped, true, false, true);
                if (battle.Characters != null && battle.Characters.TryGetValue(battle.Character, out var chCtrl) && chCtrl != null)
                {
                    NavMeshAgent agent = chCtrl.GetComponent<NavMeshAgent>();
                    if (agent != null && agent.enabled) agent.Warp(clamped);
                    chCtrl.transform.position = clamped;
                }
            }
        }

        private void ShowThrottledBarrierToast(string reason)
        {
            if (Time.unscaledTime - _lastBarrierToastTime < 3.0f) return;
            _lastBarrierToastTime = Time.unscaledTime;
            ShowNativeNotification(reason, OpenWorldToastKind.Barrier);
        }

        public bool TryConsumePendingSpawn(out Vector3 pos, out Vector3 rot)
        {
            if (_pendingSpawnPosition.HasValue)
            {
                pos = _pendingSpawnPosition.Value;
                rot = _pendingSpawnRotation ?? Vector3.zero;
                _pendingSpawnPosition = null;
                _pendingSpawnRotation = null;
                return true;
            }
            pos = Vector3.zero;
            rot = Vector3.zero;
            return false;
        }

        public void OnBattleEntered(BattleController battle)
        {
            EnsureSessionInitialized();
            CurrentBattle = battle;
            if (Session == null || battle == null) return;
            OriginBattleCell = Session.ActiveCell;

            // Update Radio ownership cache when visiting Home or any Outpost
            RefreshBuildingSummaryAndRadio(battle);

            // Auto-unlock Watchtower pass if player enters Eastern Watchtower (or if player clears it)
            CellBlueprint bp = Session.ActiveBlueprint;
            if (bp.IsWatchtowerPass && !Session.Meta.UnlockedPasses.Contains(bp.PassId))
            {
                if (bp.PassId == WorldGenerator64.PassEastId)
                {
                    ShowNativeNotification($"{bp.PoiNameRu} {bp.Coord}: зачистите вышку для открытия Города", OpenWorldToastKind.Info);
                }
            }

            // Ensure native [B] Build button and building categories are active on buildable wild Outpost cells
            EnsureWildOutpostBuilderReady(battle);

            // Apply gradual absence wild-resource ratio to fresh wild cells if partially harvested
            ApplySavedWildResourceRatio(battle);

            ShowNativeNotification(GetCellDisplayTitleRu(Session.ActiveCell), OpenWorldToastKind.Info);
            OnBattleEnteredExt?.Invoke(battle);

            Debug.Log($"[OpenWorld64] Entered cell {Session.ActiveCell} biome={bp.Biome} danger={bp.Danger} poi={bp.Poi} locId={battle.Location?.Description?.Id}");
        }

        public void OnSeamlessCellWalked(BattleController battle, GridCoord prevCell, GridCoord nextCell, Vector3 nextWorldCenter)
        {
            if (Session == null || battle == null) return;

            // Persist the origin cell cleanly if leaving it
            if (prevCell == OriginBattleCell)
            {
                SaveActiveBattleCell(battle);
            }

            Session.EnterCell(nextCell);
            ShowNativeNotification(GetCellDisplayTitleRu(nextCell), OpenWorldToastKind.Info);

            // Spawn any live persistent bots residing in nextCell at its actual world center!
            ActiveBotBridge?.SpawnBotsForSeamlessCell(battle, nextCell, nextWorldCenter);
        }

        private void EnsureWildOutpostBuilderReady(BattleController battle)
        {
            if (battle == null || !battle.CanBuild()) return;
            try
            {
                var bEither = battle.BattleUiController?.Container?.MainUiController?.TryGetUiItem<BuilderButtonContoller>("builder_button_controller");
                if (bEither != null && bEither.IsRight)
                {
                    BuilderButtonContoller btn = bEither.AsRight;
                    btn.gameObject.SetActive(true);
                    btn.SetActive(true);
                    if (btn.Container?.Group != null)
                    {
                        btn.Container.Group.alpha = 1f;
                        btn.Container.Group.interactable = true;
                        btn.Container.Group.blocksRaycasts = true;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[OpenWorld64] EnsureWildOutpostBuilderReady warning: {ex.Message}");
            }
        }

        public void OnBattleDisposing(BattleController battle)
        {
            if (Session != null && battle != null && battle.Location != null)
            {
                SaveActiveBattleCell(battle);
            }
            OnBattleDisposingExt?.Invoke(battle);
            if (CurrentBattle == battle)
            {
                CurrentBattle = null;
            }
        }

        public bool TryHandleBorderExit(BattleController battle)
        {
            if (Session == null || battle == null || battle.Location == null) return false;
            if (_forceExitToGlobalMap)
            {
                _forceExitToGlobalMap = false;
                return false;
            }
            if (Manager.Player.GlobalMapMovement.CurrentLevel > 0) return false; // Leaving underground bunker -> surface
            if (Manager.Player.GlobalMapMovement.NextLocation != global::Assets.Core.Models.GlobalMapMovementModel.NextLocation.GlobalMap) return false;
            if (battle.Character.Stats["health"].GetAmount() <= 0.0) return false;

            LocationDescription desc = battle.Location.Description;
            Vector3 pos = battle.Character.Position;
            GridDirection dir = DetermineExitDirection(pos, desc);
            TravelCapabilities caps = GetTravelCapabilities();

            // Check if M4 Seamless 3x3 Streamer wants to handle this shift in-place
            if (TrySeamlessShiftExt != null && TrySeamlessShiftExt(battle, dir, pos))
            {
                return true;
            }

            GridCoord targetCoord = Session.ActiveCell.Step(dir);
            if (!GridPathfinder.CanEnterCell(Session.World, Session.Meta, targetCoord, caps, out string blockedReason))
            {
                // Keep player inside current cell (recover cleanly if exit collider already fired)
                Vector3 safePos = ClampInsideBorder(pos, desc, 4.0f);
                _pendingSpawnPosition = safePos;
                _pendingSpawnRotation = battle.Character.Rotation;
                ShowNativeNotification(blockedReason, OpenWorldToastKind.Barrier);
                BindLocationToCell(Session.ActiveCell);
                return false; // Proceeds via NextLocation.Location back into current cell safely
            }

            // Save current cell state BEFORE leaving!
            SaveActiveBattleCell(battle);

            // Compute mirrored entry position on opposite border of target cell
            float halfX = Math.Max(20f, desc.MaxBorderX - 3.5f);
            float halfZ = Math.Max(20f, desc.MaxBorderZ - 3.5f);
            Vector3 mirroredPos = pos;
            Vector3 mirroredRot = battle.Character.Rotation;
            switch (dir)
            {
                case GridDirection.East:
                    mirroredPos = new Vector3(-halfX, 0f, Mathf.Clamp(pos.z, -halfZ, halfZ));
                    mirroredRot = new Vector3(0f, 90f, 0f);
                    break;
                case GridDirection.West:
                    mirroredPos = new Vector3(halfX, 0f, Mathf.Clamp(pos.z, -halfZ, halfZ));
                    mirroredRot = new Vector3(0f, -90f, 0f);
                    break;
                case GridDirection.North:
                    mirroredPos = new Vector3(Mathf.Clamp(pos.x, -halfX, halfX), 0f, -halfZ);
                    mirroredRot = new Vector3(0f, 0f, 0f);
                    break;
                case GridDirection.South:
                    mirroredPos = new Vector3(Mathf.Clamp(pos.x, -halfX, halfX), 0f, halfZ);
                    mirroredRot = new Vector3(0f, 180f, 0f);
                    break;
            }

            _pendingSpawnPosition = mirroredPos;
            _pendingSpawnRotation = mirroredRot;

            Session.EnterCell(targetCoord);
            BindLocationToCell(targetCoord);

            Debug.Log($"[OpenWorld64] Border transition {dir} -> {targetCoord} (mirroredSpawn={mirroredPos})");
            return false; // Let BattleController.LeaveLocation() execute NextLocation.Location cleanly!
        }

        public bool ExecuteFastTravelToCell(GridCoord target, bool useChopper, out string failReasonRu)
        {
            failReasonRu = null;
            if (Session == null || Manager == null)
            {
                failReasonRu = "Открытый мир не инициализирован";
                return false;
            }

            TravelCapabilities caps = GetTravelCapabilities();
            int playerLevel = GetPlayerLevel();

            if (!Session.TryExecuteFastTravel(target, useChopper, caps, playerLevel, _playerHasRadioCache, out FastTravelPlan plan, out failReasonRu))
            {
                ShowNativeNotification(failReasonRu, OpenWorldToastKind.Barrier);
                return false;
            }

            // Deduct real Energy or Chopper Fuel
            if (!useChopper)
            {
                DeductPlayerEnergy(plan.RunEnergyCost);
            }
            else
            {
                DeductChopperFuel(plan.ChopperFuelCost);
            }

            if (CurrentBattle != null)
            {
                SaveActiveBattleCell(CurrentBattle);
            }

            _pendingSpawnPosition = null;
            _pendingSpawnRotation = null;
            BindLocationToCell(target);

            // Transition smoothly straight into target cell's battle scene
            CellBlueprint bp = Session.World.GetCell(target);
            string gmLocId = ResolveValidGlobalMapLocationId(bp);
            GlobalMapLocationDescription gmDesc = Manager.References.GlobalMaps["0"].Locations[gmLocId];
            LocationModel nextLoc = Manager.LocationsManager.GetLocation(gmDesc.Id, 0);
            LocationViewDescription nextView = Manager.References.LocationsView[nextLoc.Description.Id];
            Manager.LoadingScreensManager.SetLocationScreen(true);
            Manager.GameSceneManager.SwitchLevel(nextView.Scene);

            string modeRu = useChopper ? $"Чоппер (-{plan.ChopperFuelCost} топл.)" : $"Бегом (-{plan.RunEnergyCost} энергии)";
            ShowNativeNotification($"Перемещение в {target}: {modeRu}", OpenWorldToastKind.Info, alsoFollowPopup: true);
            Debug.Log($"[OpenWorld64] FastTravel -> {target} mode={(useChopper ? "chopper" : "run")} energy={plan.RunEnergyCost} fuel={plan.ChopperFuelCost}");
            return true;
        }

        public LocationModel TryBuildCellLocation(
            GlobalMapModel gmModel,
            IEntity player,
            GlobalMapLocationDescription mapLocDesc,
            int level,
            Func<LocationDescription, IDictionary<string, object>, LocationModel> buildFunc)
        {
            if (Session == null || level != 0) return null;
            CellBlueprint bp = Session.ActiveBlueprint;
            LocationDescription locDesc = ResolveValidLocationDescription(bp, mapLocDesc);
            if (locDesc == null) return null;

            if (_loadedLocationModel != null && _loadedCell.HasValue && _loadedCell.Value == Session.ActiveCell && _loadedLocDescId == locDesc.Id)
            {
                return _loadedLocationModel;
            }

            CellSaveEnvelope env = Session.LoadActiveCellEnvelope();
            bool hasSnapshot = false;
            IDictionary<string, object> initNode = global::Extensions.EmptyRaw.Default;
            if (env.NativeLocationSnapshot != null && env.NativeLocationSnapshot.Count > 0)
            {
                if (!env.NativeLocationSnapshot.TryGetValue("__ow_tpl", out object tplObj) || (tplObj as string) == locDesc.Id)
                {
                    IDictionary<string, object> converted = ConvertNewtonsoftTree(env.NativeLocationSnapshot) as IDictionary<string, object>;
                    if (converted != null && converted.Count > 0)
                    {
                        converted.Remove("__ow_tpl");
                        initNode = converted;
                        hasSnapshot = true;
                    }
                }
            }

            LocationModel model = buildFunc(locDesc, initNode);
            if (!hasSnapshot)
            {
                model.Init(LocationScenarioRequestHelper.GetRequested(model.Context.Player.PlayerStorages, locDesc.Id));
            }
            _loadedCell = Session.ActiveCell;
            _loadedLocDescId = locDesc.Id;
            _loadedLocationModel = model;
            return model;
        }

        public void SaveActiveBattleCell(BattleController battle)
        {
            if (Session == null || battle == null || battle.Location == null) return;
            if (Manager.Player.GlobalMapMovement.CurrentLevel > 0) return;

            try
            {
                // Always persist battle.Location's native snapshot to OriginBattleCell so walking seamlessly
                // into another cell never overwrites that neighbor cell's save with OriginBattleCell's buildings!
                GridCoord saveCoord = OriginBattleCell.IsValid ? OriginBattleCell : Session.ActiveCell;
                CellBlueprint bp = Session.World.GetCell(saveCoord);
                CellSaveEnvelope env = Session.Store.LoadCell(saveCoord.X, saveCoord.Y)
                    ?? new CellSaveEnvelope { Gx = saveCoord.X, Gy = saveCoord.Y };
                env.LastVisitedWorldTimeSec = Session.Meta.WorldTimeSec;

                // Extract building summary
                CellBuildingSummary summary = ExtractBuildingSummary(battle.Location);
                env.BuildingSummary = summary;
                env.HasPlayerBuildings = summary.HasAnyPlayerBuilding || bp.Poi == PoiType.Home;
                if (summary.HasRadio) _playerHasRadioCache = true;

                // Compute remaining wild resource ratio
                int totalRes = 0, aliveRes = 0;
                if (battle.Location.ResourceObjects != null)
                {
                    foreach (ResourceObjectModel ro in battle.Location.ResourceObjects)
                    {
                        totalRes++;
                        if (ro.Amount > 0) aliveRes++;
                    }
                }
                if (totalRes > 0)
                {
                    env.WildResourceRatio = (float)aliveRes / totalRes;
                }

                // Serialize full native LocationModel state via LDOE's exact JsonWriter
                global::Assets.Core.Any.JsonWriter jw = new global::Assets.Core.Any.JsonWriter(new global::Assets.Core.Any.CustomStringBuilder(65536));
                battle.Location.Serialize(jw);
                string rawJson = jw.GetString();
                if (!string.IsNullOrEmpty(rawJson))
                {
                    Dictionary<string, object> snap = JsonConvert.DeserializeObject<Dictionary<string, object>>(rawJson);
                    if (snap != null)
                    {
                        snap["__ow_tpl"] = battle.Location.Description.Id;
                        env.NativeLocationSnapshot = snap;
                    }
                }

                Session.Store.SaveCell(env);
                Session.UpdatePlayerBuildingsInCell(saveCoord, summary);

                // If the player walked seamlessly into a different cell, also record its visit timestamp cleanly
                if (Session.ActiveCell != saveCoord)
                {
                    CellSaveEnvelope curEnv = Session.LoadActiveCellEnvelope();
                    curEnv.LastVisitedWorldTimeSec = Session.Meta.WorldTimeSec;
                    Session.Store.SaveCell(curEnv);
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[OpenWorld64] SaveActiveBattleCell warning: {ex.Message}");
            }
        }

        private void RefreshBuildingSummaryAndRadio(BattleController battle)
        {
            if (battle?.Location == null) return;
            CellBuildingSummary summary = ExtractBuildingSummary(battle.Location);
            if (summary.HasRadio)
            {
                _playerHasRadioCache = true;
            }
            else if (Session.ActiveCell != Session.World.HomeCell)
            {
                // Check saved Home cell for Radio
                CellSaveEnvelope homeEnv = Session.Store.LoadCell(Session.World.HomeCell.X, Session.World.HomeCell.Y);
                if (homeEnv?.BuildingSummary != null && homeEnv.BuildingSummary.HasRadio)
                {
                    _playerHasRadioCache = true;
                }
            }
        }

        public static CellBuildingSummary ExtractBuildingSummary(LocationModel loc)
        {
            CellBuildingSummary s = new CellBuildingSummary();
            IBuilderModel b = loc?.BuilderModel;
            if (b == null) return s;

            s.FoundationCount = b.Foundations != null ? b.Foundations.Count : 0;
            if (b.Walls != null)
            {
                s.WallCount = b.Walls.Count;
                foreach (IGradableBuilding wall in b.Walls.Values)
                {
                    int tier = Math.Max(1, wall.GradeIndex + 1);
                    if (tier > s.MaxWallTier) s.MaxWallTier = tier;
                    s.SumWallTierSquared += tier * tier;
                }
            }
            if (b.Furnitures != null)
            {
                foreach (IFurnitureBuilding furn in b.Furnitures.Values)
                {
                    string fid = furn.Id ?? string.Empty;
                    if (fid.Contains("chest") || fid.Contains("box") || fid.Contains("trunk") || fid.Contains("rack"))
                        s.ChestCount++;
                    else if (fid.Contains("workbench") || fid.Contains("furnace") || fid.Contains("campfire") || fid.Contains("sawmill") || fid.Contains("garden"))
                        s.WorkbenchCount++;
                    else if (fid.Contains("spike") || fid.Contains("trap"))
                        s.SpikeCount++;
                    else if (fid.Contains("turret"))
                        s.TurretCount++;
                    else if (fid.Contains("radiotable") || fid.Contains("radio"))
                        s.HasRadio = true;
                }
            }
            return s;
        }

        private void ApplySavedWildResourceRatio(BattleController battle)
        {
            if (battle?.Location?.ResourceObjects == null) return;
            CellBlueprint bp = Session.ActiveBlueprint;
            if (bp.Poi != PoiType.None || !string.IsNullOrEmpty(bp.BotOwnerId)) return;

            CellSaveEnvelope env = Session.LoadActiveCellEnvelope();
            if (env.HasPlayerBuildings || env.WildResourceRatio >= 0.99f) return;

            int alive = 0;
            int total = 0;
            foreach (ResourceObjectModel ro in battle.Location.ResourceObjects)
            {
                total++;
                if (ro.Amount > 0) alive++;
            }
            int targetAlive = Mathf.RoundToInt(total * env.WildResourceRatio);
            int toRestore = targetAlive - alive;
            if (toRestore <= 0) return;

            foreach (ResourceObjectModel ro in battle.Location.ResourceObjects)
            {
                if (toRestore <= 0) break;
                if (ro.Amount <= 0)
                {
                    ro.Amount = 3;
                    toRestore--;
                }
            }
        }

        private void BindLocationToCell(GridCoord coord)
        {
            _loadedCell = null;
            _loadedLocDescId = null;
            _loadedLocationModel = null;
            CellBlueprint bp = Session.World.GetCell(coord);
            string gmLocId = ResolveValidGlobalMapLocationId(bp);
            GlobalMapLocationDescription desc = Manager.References.GlobalMaps["0"].Locations[gmLocId];
            Manager.Player.GlobalMapMovement.SetLocation(desc, 0, null);
        }

        public string ResolveValidGlobalMapLocationId(CellBlueprint bp)
        {
            IDictionary<string, GlobalMapLocationDescription> gmLocs = Manager.References.GlobalMaps["0"].Locations;
            // Dynamic event overrides wild cell template
            DynamicEventRecord ev = DynamicEventService.FindActiveEventAt(Session.Meta, bp.Coord);
            if (ev != null && !string.IsNullOrEmpty(ev.GlobalMapLocationId) && gmLocs.ContainsKey(ev.GlobalMapLocationId))
            {
                return ev.GlobalMapLocationId;
            }
            if (!string.IsNullOrEmpty(bp.GlobalMapLocationId) && gmLocs.ContainsKey(bp.GlobalMapLocationId))
            {
                return bp.GlobalMapLocationId;
            }
            return "Trees_01_1";
        }

        private LocationDescription ResolveValidLocationDescription(CellBlueprint bp, GlobalMapLocationDescription mapLocDesc)
        {
            DynamicEventRecord ev = DynamicEventService.FindActiveEventAt(Session.Meta, bp.Coord);
            if (ev != null && !string.IsNullOrEmpty(ev.LocationTemplateId) && Manager.References.Locations.TryGetValue(ev.LocationTemplateId, out LocationDescription evDesc))
            {
                return evDesc;
            }
            if (!string.IsNullOrEmpty(bp.LocationTemplateId) && Manager.References.Locations.TryGetValue(bp.LocationTemplateId, out LocationDescription tplDesc))
            {
                return tplDesc;
            }
            return mapLocDesc != null && mapLocDesc.Levels.Count > 0 ? mapLocDesc.Levels[0] : null;
        }

        public TravelCapabilities GetTravelCapabilities()
        {
            TravelCapabilities caps = new TravelCapabilities
            {
                AvailableEnergy = GetPlayerEnergy(),
                AvailableFuel = GetChopperFuel(),
                HasChopper = HasBuiltTransport("motorcycle"),
                HasBoat = HasBuiltTransport("speedboat"),
                HasAtv = HasBuiltTransport("atv")
            };
            return caps;
        }

        public int GetPlayerLevel()
        {
            try
            {
                return Manager.Player.Resources.Get<IExperienceResource>("experience").CurrentLevelIndex + 1;
            }
            catch
            {
                return 1;
            }
        }

        public int GetPlayerEnergy()
        {
            try
            {
                return (int)Manager.SyncGameManager.Models.UserModel.Resources["energy"].Amount;
            }
            catch
            {
                return 200;
            }
        }

        private void DeductPlayerEnergy(int cost)
        {
            if (cost <= 0) return;
            try
            {
                var res = Manager.SyncGameManager.Models.UserModel.Resources["energy"];
                res.Amount = Math.Max(0L, res.Amount - cost);
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[OpenWorld64] DeductPlayerEnergy warning: {ex.Message}");
            }
        }

        private bool HasBuiltTransport(string transportId)
        {
            try
            {
                foreach (var t in Manager.Player.Transport.GetAllTransport())
                {
                    if (t.Id == transportId && !t.IsBroken()) return true;
                }
            }
            catch { }
            return false;
        }

        public int GetChopperFuel()
        {
            try
            {
                foreach (var t in Manager.Player.Transport.GetAllTransport())
                {
                    if (t.Id == "motorcycle" && t.Fuel != null)
                    {
                        return (int)t.Fuel.GetAmount();
                    }
                }
            }
            catch { }
            return 0;
        }

        private void DeductChopperFuel(int cost)
        {
            if (cost <= 0) return;
            try
            {
                foreach (var t in Manager.Player.Transport.GetAllTransport())
                {
                    if (t.Id == "motorcycle" && t.Fuel != null)
                    {
                        t.Fuel.SetAmount(Math.Max(0.0, t.Fuel.GetAmount() - cost));
                        return;
                    }
                }
            }
            catch { }
        }

        private static GridDirection DetermineExitDirection(Vector3 pos, LocationDescription desc)
        {
            float nx = desc.MaxBorderX > 1f ? pos.x / desc.MaxBorderX : pos.x;
            float nz = desc.MaxBorderZ > 1f ? pos.z / desc.MaxBorderZ : pos.z;
            if (Mathf.Abs(nx) >= Mathf.Abs(nz))
            {
                return nx >= 0f ? GridDirection.East : GridDirection.West;
            }
            return nz >= 0f ? GridDirection.North : GridDirection.South;
        }

        private static Vector3 ClampInsideBorder(Vector3 pos, LocationDescription desc, float inset)
        {
            return new Vector3(
                Mathf.Clamp(pos.x, desc.MinBorderX + inset, desc.MaxBorderX - inset),
                pos.y,
                Mathf.Clamp(pos.z, desc.MinBorderZ + inset, desc.MaxBorderZ - inset));
        }

        private static object ConvertNewtonsoftTree(object node)
        {
            if (node is Newtonsoft.Json.Linq.JObject jo)
            {
                Dictionary<string, object> dict = new Dictionary<string, object>(jo.Count);
                foreach (var prop in jo.Properties())
                {
                    dict[prop.Name] = ConvertNewtonsoftTree(prop.Value);
                }
                return dict;
            }
            if (node is Newtonsoft.Json.Linq.JArray ja)
            {
                List<object> list = new List<object>(ja.Count);
                for (int i = 0; i < ja.Count; i++) list.Add(ConvertNewtonsoftTree(ja[i]));
                return list;
            }
            if (node is Newtonsoft.Json.Linq.JValue jv)
            {
                return jv.Value;
            }
            if (node is IDictionary<string, object> rawDict)
            {
                Dictionary<string, object> copy = new Dictionary<string, object>(rawDict.Count);
                foreach (var kv in rawDict) copy[kv.Key] = ConvertNewtonsoftTree(kv.Value);
                return copy;
            }
            return node;
        }

        private void HandleSessionNotification(string msg)
        {
            OpenWorldToastKind kind = msg.Contains("Перехват") || msg.Contains("Рейд")
                ? OpenWorldToastKind.Raid
                : (msg.Contains("Обнаружен") || msg.Contains("Найдена") || msg.Contains("Открыт")
                    ? OpenWorldToastKind.Discovery
                    : (msg.Contains("закрыт") || msg.Contains("хребет") || msg.Contains("шоссе") || msg.Contains("море")
                        ? OpenWorldToastKind.Barrier
                        : OpenWorldToastKind.Info));
            ShowNativeNotification(msg, kind);
        }

        private void HandleLiveRaidArrived(RaidWarningRecord raid)
        {
            ShowNativeNotification($"АТАКА РЕЙДЕРОВ: {raid.BotName} штурмует {raid.TargetCell}!", OpenWorldToastKind.Raid, alsoFollowPopup: true);
            OnLiveRaidExt?.Invoke(raid);
        }

        private void HandleActiveCellChanged(GridCoord coord)
        {
            if (_loadedCell.HasValue && _loadedCell.Value != coord)
            {
                _loadedCell = null;
                _loadedLocDescId = null;
                _loadedLocationModel = null;
            }
        }
    }
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Assets.Core.Any;
using Assets.Core.Any.NotifyHud;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Game.Battle.Gui.MainUI.Dpad;
using Assets.Core.Game.Battle.InputModule;
using Assets.Core.Game.Battle.LootObjects;
using Assets.Core.Game.Dialogs;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Game.GlobalMap;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.GameCache;
using Assets.Core.Manager;
using Assets.Core.Models.Builder;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Location;
using Assets.Core.Models.LootObjects;
using Assets.Core.Models.ResourceObjects;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Scene.View;
using Assets.Core.Models.Users;
using Client.Core.OpenWorld;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

namespace Assets.Core.Game.OpenWorld
{
    public sealed class OpenWorldMapTravelState
    {
        public GridCoord Start;
        public GridCoord Target;
        public OpenWorldTravelMode Mode;
        public List<GridCoord> Path;
        public float TotalRealSec;
        public float RemainingRealSec;
        public double SimTimeSec;
        public int InitialRunEnergyCost;
        public Vector3 CurrentWorldPos;
        public bool FlipLeft;
        public GridCoord LastRevealedCell;
        public bool Completed;

        public int GetRemainingBoostEnergyCost()
        {
            if (TotalRealSec <= 0.01f || InitialRunEnergyCost <= 0) return 1;
            float frac = Mathf.Clamp01(RemainingRealSec / TotalRealSec);
            return Mathf.Max(1, Mathf.CeilToInt(InitialRunEnergyCost * frac));
        }
    }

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
        public OpenWorldMapTravelState ActiveMapTravel { get; private set; }
        public bool IsMapTravelActive => ActiveMapTravel != null && !ActiveMapTravel.Completed;
        public bool IsAdditiveMapOverlayOpen => _additiveMapController != null;
        public bool IsMapChanneling => _mapChannelActive;
        public float MapChannelProgress => _mapChannelActive && _mapChannelDuration > 0.01f ? Mathf.Clamp01(_mapChannelElapsed / _mapChannelDuration) : 0f;

        // 5-second native white progress bar state for opening map over live Battle
        public const float DefaultMapOpenChannelSeconds = 5.0f;
        private bool _mapChannelActive;
        private float _mapChannelElapsed;
        private float _mapChannelDuration;
        private Vector3 _mapChannelStartPos;
        private double _mapChannelStartHp;
        private LootChestProgressBarController _mapChannelBar;

        // Live additive GlobalMap overlay state (Battle.unity continues running underneath!)
        private bool _additiveMapLoading;
        private bool _hasAdditiveMapHandle;
        private AsyncOperationHandle<SceneInstance> _additiveMapHandle;
        private Scene _additiveMapScene;
        private GlobalMapController _additiveMapController;
        private DialogsController _savedBattleDialogs;
        private OverlayDialogsController _savedBattleOverlayDialogs;
        private double _lastOverlayBattleHp = -1.0;
        private float _lastUnderAttackAlertTime = -10f;
        private bool _hasSavedRenderSettings;
        private Color _savedAmbientSky;
        private Color _savedAmbientEquator;
        private Color _savedAmbientGround;
        private bool _savedFogEnabled;
        private Color _savedFogColor;
        private FogMode _savedFogMode;
        private float _savedFogStart;
        private float _savedFogEnd;
        private float _savedFogDensity;
        private readonly List<Canvas> _disabledBattleCanvases = new List<Canvas>();
        private readonly List<Camera> _disabledBattleCameras = new List<Camera>();

        // Deferred zero-hitch save state for seamless cell crossings & streamed cell harvests
        private float _deferredSaveDueTime = -1f;
        private GridCoord _deferredVisitedCell = new GridCoord(-1, -1);
        private bool _deferredOriginDirty;
        private readonly Dictionary<GridCoord, HashSet<int>> _pendingHarvestedNodes = new Dictionary<GridCoord, HashSet<int>>();
        private readonly Dictionary<GridCoord, HashSet<int>> _knownHarvestedCache = new Dictionary<GridCoord, HashSet<int>>();
        private Task _bgSaveTask;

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
            DynamicEventRecord ev = DynamicEventService.FindActiveEventAt(Session.Meta, coord);
            if (ev != null)
            {
                double remHours = Math.Max(0.5, (ev.ExpireWorldTimeSec - Session.Meta.WorldTimeSec) / 3600.0);
                string contested = !string.IsNullOrEmpty(ev.ContestedByBotName) ? $" · {ev.ContestedByBotName}" : string.Empty;
                return $"{coord} · {ev.NameRu} ({remHours:F0}ч{contested})";
            }
            CellBlueprint bp = Session.World.GetCell(coord);
            if (bp.Poi == PoiType.BotBase && !string.IsNullOrEmpty(bp.BotOwnerId))
            {
                BotProfile bot = BotSimService.FindBot(Session.Meta, bp.BotOwnerId);
                if (bot != null)
                {
                    string disp = BotSimService.GetDispositionLabelRu(bot.Disposition);
                    return $"{coord} · База {bot.DisplayName} (ур.{bot.Level}, T{bot.BaseWallTier}, {disp})";
                }
            }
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
                Session.AdvanceWorldTime(simDelta, playerLvl, caps.HasChopper, _playerHasRadioCache, caps.HasBoat, caps.HasAtv);
            }

            // Update 5-second map channel progress bar (interrupts on movement, damage, death, or dialog)
            UpdateMapChannelAction();

            // Monitor live Battle HP while additive GlobalMap overlay is open (just like Inventory!)
            MonitorLiveBattleUnderMapOverlay();

            // Flush deferred seamless crossing save off the crossing frame (zero hitch!)
            TickDeferredSave();

            // Keyboard shortcuts (safe when no text input is focused)
            Keyboard kb = Keyboard.current;
            if (kb != null)
            {
                bool anyDialog = Manager.ModelView?.DialogsModel != null && Manager.ModelView.DialogsModel.IsAnyDialogOpened;
                if (kb.mKey.wasPressedThisFrame && CurrentBattle != null && !IsAdditiveMapOverlayOpen && !_additiveMapLoading && !anyDialog)
                {
                    if (_mapChannelActive)
                    {
                        CancelMapChannelAction("Отменено");
                    }
                    else
                    {
                        StartMapChannelAction(DefaultMapOpenChannelSeconds);
                    }
                }
                else if (kb.rKey.wasPressedThisFrame && CurrentBattle != null && !IsAdditiveMapOverlayOpen && !(IsMapOpenFunc != null && IsMapOpenFunc()) && !anyDialog)
                {
                    TriggerNativeRadioBroadcast();
                }
            }
        }

        public void StartMapChannelAction(float durationSec = DefaultMapOpenChannelSeconds)
        {
            if (CurrentBattle == null || CurrentBattle.Character == null || IsAdditiveMapOverlayOpen || _additiveMapLoading) return;
            if (Manager.Player.GlobalMapMovement.CurrentLevel > 0)
            {
                ShowNativeNotification("Карта недоступна под землёй", OpenWorldToastKind.Barrier);
                return;
            }
            double hp = CurrentBattle.Character.Stats["health"].GetAmount();
            if (hp <= 0.0) return;

            CancelMapChannelAction(null);

            _mapChannelActive = true;
            _mapChannelElapsed = 0f;
            _mapChannelDuration = Mathf.Max(0.1f, durationSec);
            _mapChannelStartPos = CurrentBattle.Character.Position;
            _mapChannelStartHp = hp;

            // Spawn LDOE's exact native white horizontal progress bar ("loot_progress_bar") above the survivor!
            try
            {
                if (CurrentBattle.Characters != null
                    && CurrentBattle.Characters.TryGetValue(CurrentBattle.Character, out var chCtrl)
                    && chCtrl != null)
                {
                    _mapChannelBar = Manager.CacheManager.Take<LootChestProgressBarController>(CacheType.Object, "loot_progress_bar");
                    if (_mapChannelBar != null)
                    {
                        _mapChannelBar.IsAutoDispose = false;
                        _mapChannelBar.Init(Manager.CacheManager, Manager.TsNow, CurrentBattle.BattleUiController.MainCanvas, CurrentBattle.BattleUiController.MainCamera);
                        _mapChannelBar.Show(new FollowTransformTarget(chCtrl.CharacterContainer.Transfrom, true), _mapChannelDuration, 1f, Vector3.up * 160f);
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[OpenWorld64] loot_progress_bar warning: {ex.Message}");
            }

            ShowNativeNotification($"Открытие карты ({_mapChannelDuration:F0}с)...", OpenWorldToastKind.Info);
            Debug.Log($"[OpenWorld64] Map channel started duration={_mapChannelDuration:F1}s hp={hp:F0}");
        }

        public void CancelMapChannelAction(string reasonRu)
        {
            if (!_mapChannelActive && _mapChannelBar == null) return;
            _mapChannelActive = false;
            _mapChannelElapsed = 0f;
            if (_mapChannelBar != null)
            {
                try { _mapChannelBar.Dispose(); } catch { }
                _mapChannelBar = null;
            }
            if (!string.IsNullOrEmpty(reasonRu))
            {
                ShowNativeNotification(reasonRu, OpenWorldToastKind.Barrier);
            }
        }

        private void UpdateMapChannelAction()
        {
            if (!_mapChannelActive) return;
            if (CurrentBattle == null || CurrentBattle.Character == null || IsAdditiveMapOverlayOpen)
            {
                CancelMapChannelAction(null);
                return;
            }

            double curHp = CurrentBattle.Character.Stats["health"].GetAmount();
            if (curHp <= 0.0)
            {
                CancelMapChannelAction(null);
                return;
            }
            // Interrupt immediately if damaged while opening map!
            if (curHp < _mapChannelStartHp - 0.01)
            {
                Debug.Log($"[OpenWorld64] Map channel interrupted by damage ({_mapChannelStartHp:F0} -> {curHp:F0})");
                CancelMapChannelAction("Открытие карты прервано уроном!");
                return;
            }

            // Interrupt if player starts moving
            Vector3 curPos = CurrentBattle.Character.Position;
            if ((curPos - _mapChannelStartPos).sqrMagnitude > 0.06f || CurrentBattle.Character.CurrentDpadSpeed > 0.05f)
            {
                Debug.Log("[OpenWorld64] Map channel interrupted by movement");
                CancelMapChannelAction("Открытие карты отменено");
                return;
            }

            // Interrupt if another dialog opened
            if (Manager.ModelView?.DialogsModel != null && Manager.ModelView.DialogsModel.IsAnyDialogOpened)
            {
                CancelMapChannelAction(null);
                return;
            }

            _mapChannelElapsed += Time.deltaTime;
            if (_mapChannelElapsed >= _mapChannelDuration)
            {
                CancelMapChannelAction(null);
                OpenAdditiveGlobalMapOverlay();
            }
        }

        public void OpenAdditiveGlobalMapOverlay()
        {
            if (CurrentBattle == null || IsAdditiveMapOverlayOpen || _additiveMapLoading) return;
            StartCoroutine(LoadAdditiveGlobalMapRoutine());
        }

        private IEnumerator LoadAdditiveGlobalMapRoutine()
        {
            _additiveMapLoading = true;
            SaveActiveBattleCell(CurrentBattle);

            _savedBattleDialogs = Manager.ModelView.DialogsModel.Dialogs;
            _savedBattleOverlayDialogs = Manager.ModelView.DialogsModel.OverlayDialogs;
            _lastOverlayBattleHp = CurrentBattle?.Character?.Stats["health"]?.GetAmount() ?? 100.0;
            SaveBattleRenderSettings();

            // Hide Battle HUD canvas & pause Dpad movement while keeping Battle.unity 100% LIVE (zombies/bots still attack!)
            SetBattleUiVisibleForMapOverlay(false);

            string sceneAddress = "GlobalMap";
            if (Manager?.References?.SceneViews != null
                && Manager.References.SceneViews.TryGetValue("global_map", out GameSceneView gmView)
                && gmView?.MainScene != null
                && !string.IsNullOrEmpty(gmView.MainScene.Name))
            {
                sceneAddress = gmView.MainScene.Name;
            }

            Debug.Log($"[OpenWorld64] Loading additive GlobalMap via Addressables key='{sceneAddress}'");
            AsyncOperationHandle<SceneInstance> handle;
            try
            {
                handle = Addressables.LoadSceneAsync(sceneAddress, LoadSceneMode.Additive, true, 100);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[OpenWorld64] Addressables.LoadSceneAsync('{sceneAddress}') failed: {ex.Message}");
                SetBattleUiVisibleForMapOverlay(true);
                _additiveMapLoading = false;
                yield break;
            }

            _additiveMapHandle = handle;
            _hasAdditiveMapHandle = true;
            while (!handle.IsDone)
            {
                yield return null;
            }

            if (handle.Status != AsyncOperationStatus.Succeeded || !handle.Result.Scene.IsValid())
            {
                Debug.LogError($"[OpenWorld64] Failed to load additive GlobalMap '{sceneAddress}': status={handle.Status} err={handle.OperationException}");
                if (_hasAdditiveMapHandle)
                {
                    try { Addressables.Release(handle); } catch { }
                    _hasAdditiveMapHandle = false;
                }
                SetBattleUiVisibleForMapOverlay(true);
                _additiveMapLoading = false;
                ShowNativeNotification("Не удалось загрузить глобальную карту", OpenWorldToastKind.Barrier);
                yield break;
            }

            _additiveMapScene = handle.Result.Scene;

            // If player died while scene was loading, immediately abort & unload!
            if (CurrentBattle == null || CurrentBattle.Character == null || CurrentBattle.Character.Stats["health"].GetAmount() <= 0.0)
            {
                UnloadAdditiveMapSceneHandle();
                SetBattleUiVisibleForMapOverlay(true);
                _additiveMapLoading = false;
                yield break;
            }

            GlobalMapController gmCtrl = null;
            if (_additiveMapScene.IsValid())
            {
                foreach (GameObject root in _additiveMapScene.GetRootGameObjects())
                {
                    gmCtrl = root.GetComponentInChildren<GlobalMapController>(true);
                    if (gmCtrl != null) break;
                }
            }

            if (gmCtrl == null)
            {
                Debug.LogError("[OpenWorld64] Additive GlobalMap loaded but GlobalMapController not found!");
                UnloadAdditiveMapSceneHandle();
                SetBattleUiVisibleForMapOverlay(true);
                _additiveMapLoading = false;
                yield break;
            }

            _additiveMapController = gmCtrl;
            Manager.Context.InputModel.StateMachine.SetState(InputState.GlobalMap);
            gmCtrl.InitAsAdditiveOverlay(Manager);
            _additiveMapLoading = false;
            Debug.Log($"[OpenWorld64] Additive GlobalMap overlay opened over LIVE Battle.unity (scene='{_additiveMapScene.name}')");
        }

        private void UnloadAdditiveMapSceneHandle()
        {
            if (_hasAdditiveMapHandle)
            {
                AsyncOperationHandle<SceneInstance> h = _additiveMapHandle;
                _hasAdditiveMapHandle = false;
                _additiveMapScene = default;
                try
                {
                    Addressables.UnloadSceneAsync(h, true);
                }
                catch (Exception ex)
                {
                    Debug.LogWarning($"[OpenWorld64] Addressables.UnloadSceneAsync warning: {ex.Message}");
                }
            }
            else if (_additiveMapScene.IsValid() && _additiveMapScene.isLoaded)
            {
                Scene s = _additiveMapScene;
                _additiveMapScene = default;
                SceneManager.UnloadSceneAsync(s);
            }
        }

        public void OnAdditiveGlobalMapEntered(GlobalMapController gmCtrl)
        {
            EnsureSessionInitialized();
            CurrentGlobalMap = gmCtrl;
            if (gmCtrl == null || Session == null) return;
            OpenWorldGlobalMapSceneAdapter adapter = gmCtrl.gameObject.GetComponent<OpenWorldGlobalMapSceneAdapter>()
                ?? gmCtrl.gameObject.AddComponent<OpenWorldGlobalMapSceneAdapter>();
            ActiveGlobalMapAdapter = adapter;
            adapter.Init(this, gmCtrl, isAdditiveOverlay: true, worldOffsetY: -600f);
        }

        public void CloseAdditiveGlobalMapOverlay(bool skipRestoreBattleUi = false)
        {
            if (!_additiveMapLoading && _additiveMapController == null && !_hasAdditiveMapHandle && !_additiveMapScene.IsValid()) return;
            _additiveMapLoading = false;

            if (_additiveMapController != null)
            {
                try { _additiveMapController.DisposeAdditiveOverlay(); } catch (Exception ex) { Debug.LogWarning($"[OpenWorld64] DisposeAdditiveOverlay warning: {ex.Message}"); }
                if (CurrentGlobalMap == _additiveMapController)
                {
                    CurrentGlobalMap = null;
                    ActiveGlobalMapAdapter = null;
                }
                _additiveMapController = null;
            }

            UnloadAdditiveMapSceneHandle();

            // Restore Battle's DialogsController, OverlayDialogs, InputState, HUD & lighting (ZERO reload!)
            if (Manager?.ModelView?.DialogsModel != null)
            {
                if (_savedBattleDialogs != null)
                {
                    Manager.ModelView.DialogsModel.SetDialogs(_savedBattleDialogs);
                    _savedBattleDialogs.RebindCachedDialogs();
                }
                if (_savedBattleOverlayDialogs != null) Manager.ModelView.DialogsModel.SetOverlayDialogs(_savedBattleOverlayDialogs);
            }
            _savedBattleDialogs = null;
            _savedBattleOverlayDialogs = null;

            if (!skipRestoreBattleUi && CurrentBattle != null)
            {
                RestoreBattleRenderSettings();
                SetBattleUiVisibleForMapOverlay(true);
                Manager?.Context?.InputModel?.StateMachine?.SetState(InputState.Battle);
                try { CurrentBattle.SunLightController?.SetFogEnabled(_savedFogEnabled); } catch { }
            }

            Debug.Log("[OpenWorld64] Closed additive GlobalMap overlay (returned cleanly to live Battle.unity)");
        }

        private void SaveBattleRenderSettings()
        {
            _hasSavedRenderSettings = true;
            _savedAmbientSky = RenderSettings.ambientSkyColor;
            _savedAmbientEquator = RenderSettings.ambientEquatorColor;
            _savedAmbientGround = RenderSettings.ambientGroundColor;
            _savedFogEnabled = RenderSettings.fog;
            _savedFogColor = RenderSettings.fogColor;
            _savedFogMode = RenderSettings.fogMode;
            _savedFogStart = RenderSettings.fogStartDistance;
            _savedFogEnd = RenderSettings.fogEndDistance;
            _savedFogDensity = RenderSettings.fogDensity;
        }

        private void RestoreBattleRenderSettings()
        {
            if (!_hasSavedRenderSettings) return;
            _hasSavedRenderSettings = false;
            RenderSettings.ambientSkyColor = _savedAmbientSky;
            RenderSettings.ambientEquatorColor = _savedAmbientEquator;
            RenderSettings.ambientGroundColor = _savedAmbientGround;
            RenderSettings.fog = _savedFogEnabled;
            RenderSettings.fogColor = _savedFogColor;
            RenderSettings.fogMode = _savedFogMode;
            RenderSettings.fogStartDistance = _savedFogStart;
            RenderSettings.fogEndDistance = _savedFogEnd;
            RenderSettings.fogDensity = _savedFogDensity;
        }

        public HashSet<int> GetKnownHarvestedNodes(GridCoord coord)
        {
            if (Session == null || !coord.IsValid) return null;
            if (!_knownHarvestedCache.TryGetValue(coord, out HashSet<int> set))
            {
                set = new HashSet<int>();
                try
                {
                    CellBlueprint bp = Session.World.GetCell(coord);
                    CellSaveEnvelope env = Session.Store.LoadCell(coord.X, coord.Y);
                    if (env != null)
                    {
                        CellDiskStore.ApplyAbsenceRegen(env, bp, Session.Meta.WorldTimeSec);
                        if (env.HarvestedNodeIndices != null)
                        {
                            for (int i = 0; i < env.HarvestedNodeIndices.Count; i++)
                                set.Add(env.HarvestedNodeIndices[i]);
                        }
                    }
                }
                catch { }
                _knownHarvestedCache[coord] = set;
            }
            return set;
        }

        public void ScheduleStreamedCellHarvestSave(GridCoord coord, int nodeIndex)
        {
            if (Session == null || !coord.IsValid || nodeIndex < 0) return;
            HashSet<int> known = GetKnownHarvestedNodes(coord);
            known?.Add(nodeIndex);

            if (!_pendingHarvestedNodes.TryGetValue(coord, out HashSet<int> dirtySet))
            {
                dirtySet = new HashSet<int>();
                _pendingHarvestedNodes[coord] = dirtySet;
            }
            dirtySet.Add(nodeIndex);
            _deferredSaveDueTime = Time.unscaledTime + 1.8f;
        }

        private void OnApplicationQuit()
        {
            try
            {
                if (_bgSaveTask != null && !_bgSaveTask.IsCompleted)
                {
                    _bgSaveTask.Wait(1500);
                }
                FlushPendingHarvestsSync();
                if (CurrentBattle != null)
                {
                    SaveActiveBattleCell(CurrentBattle);
                }
                if (Session != null)
                {
                    if (_deferredVisitedCell.IsValid)
                    {
                        Session.PersistCellVisitAndMeta(_deferredVisitedCell);
                        _deferredVisitedCell = new GridCoord(-1, -1);
                    }
                    else
                    {
                        Session.SaveMeta();
                    }
                }
                Manager?.SyncGameManager?.SaveOfflineEnergy();
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[OpenWorld64] OnApplicationQuit flush warning: {ex.Message}");
            }
        }

        private void FlushPendingHarvestsSync()
        {
            if (Session == null || _pendingHarvestedNodes.Count == 0) return;
            foreach (var kv in _pendingHarvestedNodes)
            {
                PersistHarvestedNodesForCell(Session, kv.Key, kv.Value);
            }
            _pendingHarvestedNodes.Clear();
        }

        private static void PersistHarvestedNodesForCell(OpenWorldSession session, GridCoord coord, HashSet<int> newlyHarvested)
        {
            if (session == null || newlyHarvested == null || newlyHarvested.Count == 0) return;
            CellBlueprint bp = session.World.GetCell(coord);
            CellSaveEnvelope env = session.Store.LoadOrCreateCell(bp, session.Meta.WorldTimeSec);
            if (env.HarvestedNodeIndices == null) env.HarvestedNodeIndices = new List<int>();
            foreach (int idx in newlyHarvested)
            {
                if (!env.HarvestedNodeIndices.Contains(idx))
                    env.HarvestedNodeIndices.Add(idx);
            }
            env.LastVisitedWorldTimeSec = session.Meta.WorldTimeSec;
            session.Store.SaveCell(env);
        }

        private void SetBattleUiVisibleForMapOverlay(bool visible)
        {
            if (CurrentBattle == null) return;

            if (!visible)
            {
                _disabledBattleCanvases.Clear();
                _disabledBattleCameras.Clear();
                try { CurrentBattle.BattleUiController?.EnableUi(false); } catch { }

                Scene battleScene = CurrentBattle.gameObject.scene;
                if (battleScene.IsValid())
                {
                    GameObject[] roots = battleScene.GetRootGameObjects();
                    for (int r = 0; r < roots.Length; r++)
                    {
                        Canvas[] canvases = roots[r].GetComponentsInChildren<Canvas>(true);
                        for (int i = 0; i < canvases.Length; i++)
                        {
                            if (canvases[i] != null && canvases[i].enabled)
                            {
                                canvases[i].enabled = false;
                                _disabledBattleCanvases.Add(canvases[i]);
                            }
                        }

                        Camera[] cams = roots[r].GetComponentsInChildren<Camera>(true);
                        for (int i = 0; i < cams.Length; i++)
                        {
                            if (cams[i] != null && cams[i].enabled)
                            {
                                cams[i].enabled = false;
                                _disabledBattleCameras.Add(cams[i]);
                            }
                        }
                    }
                }
            }
            else
            {
                for (int i = 0; i < _disabledBattleCameras.Count; i++)
                {
                    if (_disabledBattleCameras[i] != null) _disabledBattleCameras[i].enabled = true;
                }
                _disabledBattleCameras.Clear();

                for (int i = 0; i < _disabledBattleCanvases.Count; i++)
                {
                    if (_disabledBattleCanvases[i] != null) _disabledBattleCanvases[i].enabled = true;
                }
                _disabledBattleCanvases.Clear();

                try
                {
                    if (CurrentBattle.BattleUiController?.Container != null)
                    {
                        var ui = CurrentBattle.BattleUiController.Container;
                        if (ui.MainCanvas != null) ui.MainCanvas.enabled = true;
                        if (ui.HudCanvas != null) ui.HudCanvas.enabled = true;
                    }
                    CurrentBattle.BattleUiController?.EnableUi(true);
                }
                catch { }
            }

            if (CurrentBattle.BattleUiController?.Container == null) return;
            try
            {
                var ui = CurrentBattle.BattleUiController.Container;
                var dpadEither = ui.MainUiController?.TryGetUiItem<DpadController>("dpad_controller");
                if (dpadEither != null && dpadEither.IsRight && dpadEither.AsRight != null)
                {
                    dpadEither.AsRight.SetInteractable(visible);
                    dpadEither.AsRight.SetEnabled(visible);
                }
            }
            catch { }
        }

        private void MonitorLiveBattleUnderMapOverlay()
        {
            if (!IsAdditiveMapOverlayOpen || CurrentBattle?.Character == null) return;
            double curHp = CurrentBattle.Character.Stats["health"].GetAmount();
            if (curHp <= 0.0)
            {
                CloseAdditiveGlobalMapOverlay(skipRestoreBattleUi: false);
                return;
            }
            if (_lastOverlayBattleHp > 0.0 && curHp < _lastOverlayBattleHp - 0.01)
            {
                if (Time.unscaledTime - _lastUnderAttackAlertTime > 1.5f)
                {
                    _lastUnderAttackAlertTime = Time.unscaledTime;
                    ShowNativeNotification($"Вас атакуют! HP: {Mathf.CeilToInt((float)curHp)}", OpenWorldToastKind.Raid);
                    try { Manager?.SoundManager?.PlaySound("sounds_character_damage"); } catch { }
                }
            }
            _lastOverlayBattleHp = curHp;
        }

        public void OnPlayerDiedInBattle(BattleController battle)
        {
            CancelMapChannelAction(null);
            if (IsAdditiveMapOverlayOpen || _additiveMapLoading)
            {
                Debug.Log("[OpenWorld64] Player died while viewing GlobalMap -> closing map overlay immediately!");
                CloseAdditiveGlobalMapOverlay(skipRestoreBattleUi: false);
            }
        }

        public void ToggleMap()
        {
            if (Manager == null || Session == null) return;
            if (IsAdditiveMapOverlayOpen)
            {
                CloseAdditiveGlobalMapOverlay();
                return;
            }
            if (CurrentGlobalMap != null)
            {
                if (!IsMapTravelActive) ReturnFromGlobalMapToActiveCell();
                return;
            }
            if (CurrentBattle != null)
            {
                StartMapChannelAction(DefaultMapOpenChannelSeconds);
            }
        }

        public void SwitchDirectlyToStandaloneGlobalMap()
        {
            if (Manager == null || Session == null) return;
            CancelMapChannelAction(null);
            if (IsAdditiveMapOverlayOpen)
            {
                CloseAdditiveGlobalMapOverlay(skipRestoreBattleUi: true);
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
            adapter.Init(this, gmCtrl, isAdditiveOverlay: false, worldOffsetY: 0f);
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

            // Hydrate live 3D Bot Base chests with the bot's persistent BaseVaultLoot (including stolen player loot!)
            PopulateBotBaseVaultContainers(battle);

            ShowNativeNotification(GetCellDisplayTitleRu(Session.ActiveCell), OpenWorldToastKind.Info);
            OnBattleEnteredExt?.Invoke(battle);

            Debug.Log($"[OpenWorld64] Entered cell {Session.ActiveCell} biome={bp.Biome} danger={bp.Danger} poi={bp.Poi} locId={battle.Location?.Description?.Id}");
        }

        public void OnSeamlessCellWalked(BattleController battle, GridCoord prevCell, GridCoord nextCell, Vector3 nextWorldCenter)
        {
            if (Session == null || battle == null) return;

            // ZERO disk I/O & ZERO full LocationModel serialization on the border-crossing frame!
            Session.EnterCellInMemoryOnly(nextCell);
            ShowNativeNotification(GetCellDisplayTitleRu(nextCell), OpenWorldToastKind.Info);

            // Schedule background/debounced persistence 2.5s after crossing so crossing frame stays < 2ms!
            _deferredVisitedCell = nextCell;
            if (prevCell == OriginBattleCell) _deferredOriginDirty = true;
            _deferredSaveDueTime = Time.unscaledTime + 2.5f;

            // Spawn any live persistent bots residing in nextCell at its actual world center!
            ActiveBotBridge?.SpawnBotsForSeamlessCell(battle, nextCell, nextWorldCenter);
        }

        private void TickDeferredSave()
        {
            if (_deferredSaveDueTime < 0f || Time.unscaledTime < _deferredSaveDueTime) return;
            if (_bgSaveTask != null && !_bgSaveTask.IsCompleted) return;
            _deferredSaveDueTime = -1f;

            if (Session == null) return;
            GridCoord visited = _deferredVisitedCell;
            bool saveOrigin = _deferredOriginDirty;
            _deferredVisitedCell = new GridCoord(-1, -1);
            _deferredOriginDirty = false;
            Dictionary<GridCoord, HashSet<int>> harvestsSnapshot = null;
            if (_pendingHarvestedNodes.Count > 0)
            {
                harvestsSnapshot = new Dictionary<GridCoord, HashSet<int>>(_pendingHarvestedNodes.Count);
                foreach (var kv in _pendingHarvestedNodes)
                    harvestsSnapshot[kv.Key] = new HashSet<int>(kv.Value);
                _pendingHarvestedNodes.Clear();
            }

            // Capture lightweight snapshot strings on main thread ONLY if origin cell was left, then write on background thread!
            string rawLocJson = null;
            string locTplId = null;
            CellBuildingSummary summary = null;
            float? wildRatio = null;
            GridCoord originCoord = OriginBattleCell.IsValid ? OriginBattleCell : Session.ActiveCell;

            if (saveOrigin && CurrentBattle?.Location != null && Manager.Player.GlobalMapMovement.CurrentLevel == 0)
            {
                try
                {
                    summary = ExtractBuildingSummary(CurrentBattle.Location);
                    if (summary.HasRadio) _playerHasRadioCache = true;
                    int totalRes = 0, aliveRes = 0;
                    if (CurrentBattle.Location.ResourceObjects != null)
                    {
                        foreach (ResourceObjectModel ro in CurrentBattle.Location.ResourceObjects)
                        {
                            totalRes++;
                            if (ro.Amount > 0) aliveRes++;
                        }
                    }
                    if (totalRes > 0) wildRatio = (float)aliveRes / totalRes;
                    global::Assets.Core.Any.JsonWriter jw = new global::Assets.Core.Any.JsonWriter(new global::Assets.Core.Any.CustomStringBuilder(65536));
                    CurrentBattle.Location.Serialize(jw);
                    rawLocJson = jw.GetString();
                    locTplId = CurrentBattle.Location.Description?.Id;
                }
                catch (Exception ex)
                {
                    Debug.LogWarning($"[OpenWorld64] Deferred serialize warning: {ex.Message}");
                }
            }

            OpenWorldSession sessionRef = Session;
            _bgSaveTask = Task.Run(() =>
            {
                try
                {
                    if (saveOrigin && !string.IsNullOrEmpty(rawLocJson))
                    {
                        CellBlueprint bp = sessionRef.World.GetCell(originCoord);
                        CellSaveEnvelope env = sessionRef.Store.LoadCell(originCoord.X, originCoord.Y)
                            ?? new CellSaveEnvelope { Gx = originCoord.X, Gy = originCoord.Y };
                        env.LastVisitedWorldTimeSec = sessionRef.Meta.WorldTimeSec;
                        env.BuildingSummary = summary ?? new CellBuildingSummary();
                        env.HasPlayerBuildings = env.BuildingSummary.HasAnyPlayerBuilding || bp.Poi == PoiType.Home;
                        if (wildRatio.HasValue) env.WildResourceRatio = wildRatio.Value;
                        Dictionary<string, object> snap = JsonConvert.DeserializeObject<Dictionary<string, object>>(rawLocJson);
                        if (snap != null)
                        {
                            snap["__ow_tpl"] = locTplId;
                            env.NativeLocationSnapshot = snap;
                        }
                        sessionRef.Store.SaveCell(env);
                        sessionRef.UpdatePlayerBuildingsInCell(originCoord, env.BuildingSummary);
                    }
                    if (visited.IsValid)
                    {
                        sessionRef.PersistCellVisitAndMeta(visited);
                    }
                    if (harvestsSnapshot != null)
                    {
                        foreach (var kv in harvestsSnapshot)
                            PersistHarvestedNodesForCell(sessionRef, kv.Key, kv.Value);
                    }
                }
                catch (Exception ex)
                {
                    Debug.LogWarning($"[OpenWorld64] Background save warning: {ex.Message}");
                }
            });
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
            CancelMapChannelAction(null);
            if (IsAdditiveMapOverlayOpen)
            {
                CloseAdditiveGlobalMapOverlay(skipRestoreBattleUi: true);
            }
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

        public bool StartMapTravel(GridCoord target, OpenWorldTravelMode mode, out string failReasonRu)
        {
            failReasonRu = null;
            if (Session == null || Manager == null)
            {
                failReasonRu = "Открытый мир не инициализирован";
                return false;
            }
            if (target == Session.ActiveCell)
            {
                if (IsAdditiveMapOverlayOpen) CloseAdditiveGlobalMapOverlay();
                else ReturnFromGlobalMapToActiveCell();
                return true;
            }

            TravelCapabilities caps = GetTravelCapabilities();
            FastTravelPlan plan = Session.PlanFastTravel(target, caps);
            if (plan == null || !plan.Reachable)
            {
                failReasonRu = plan?.BlockedReasonRu ?? "Маршрут недоступен";
                ShowNativeNotification(failReasonRu, OpenWorldToastKind.Barrier);
                return false;
            }

            if (mode == OpenWorldTravelMode.Run)
            {
                if (caps.AvailableEnergy < plan.RunEnergyCost)
                {
                    failReasonRu = $"Недостаточно энергии ({caps.AvailableEnergy}/{plan.RunEnergyCost})";
                    ShowNativeNotification(failReasonRu, OpenWorldToastKind.Barrier);
                    return false;
                }
                DeductPlayerEnergy(plan.RunEnergyCost);
            }
            else if (mode == OpenWorldTravelMode.Ride)
            {
                if (!caps.HasChopper)
                {
                    failReasonRu = "Нужен собранный Чоппер";
                    ShowNativeNotification(failReasonRu, OpenWorldToastKind.Barrier);
                    return false;
                }
                if (caps.AvailableFuel < plan.ChopperFuelCost)
                {
                    failReasonRu = $"Недостаточно топлива ({caps.AvailableFuel}/{plan.ChopperFuelCost})";
                    ShowNativeNotification(failReasonRu, OpenWorldToastKind.Barrier);
                    return false;
                }
                DeductChopperFuel(plan.ChopperFuelCost);
            }

            float realDur = mode == OpenWorldTravelMode.Walk
                ? (float)Math.Max(4.0, plan.WalkRealTimeSec)
                : (mode == OpenWorldTravelMode.Ride
                    ? Mathf.Clamp((float)plan.WeightedDistance * 0.35f, 1.0f, 2.0f)
                    : Mathf.Clamp((float)plan.WeightedDistance * 0.50f, 1.2f, 2.6f));
            double simDur = mode == OpenWorldTravelMode.Walk
                ? plan.WalkSimTimeSec
                : (mode == OpenWorldTravelMode.Ride ? plan.ChopperSimTimeSec : plan.RunSimTimeSec);

            Vector3 startWorld = ActiveGlobalMapAdapter != null
                ? ActiveGlobalMapAdapter.CellToWorldOnTerrain(Session.ActiveCell, 0.2f)
                : OpenWorldGlobalMapSceneAdapter.CellToWorld(Session.ActiveCell, 0.2f);

            ActiveMapTravel = new OpenWorldMapTravelState
            {
                Start = Session.ActiveCell,
                Target = target,
                Mode = mode,
                Path = new List<GridCoord>(plan.Path),
                TotalRealSec = realDur,
                RemainingRealSec = realDur,
                SimTimeSec = simDur,
                InitialRunEnergyCost = plan.RunEnergyCost,
                CurrentWorldPos = startWorld,
                LastRevealedCell = Session.ActiveCell,
                Completed = false
            };

            Debug.Log($"[OpenWorld64] StartMapTravel {Session.ActiveCell} -> {target} mode={mode} realDur={realDur:F1}s energy={plan.RunEnergyCost}");

            // If triggered from live additive overlay over Battle.unity, leave Battle cleanly into standalone GlobalMap so the survivor travels on the road!
            if (IsAdditiveMapOverlayOpen && CurrentBattle != null)
            {
                SwitchDirectlyToStandaloneGlobalMap();
            }
            return true;
        }

        public bool TryBoostActiveMapTravel()
        {
            if (ActiveMapTravel == null || ActiveMapTravel.Completed) return false;
            if (ActiveMapTravel.Mode != OpenWorldTravelMode.Walk) return false;

            int cost = ActiveMapTravel.GetRemainingBoostEnergyCost();
            int avail = GetPlayerEnergy();
            if (avail < cost)
            {
                ShowNativeNotification($"Недостаточно энергии ({avail}/{cost})", OpenWorldToastKind.Barrier);
                return false;
            }

            DeductPlayerEnergy(cost);
            ActiveMapTravel.Mode = OpenWorldTravelMode.Run;
            float newRem = Mathf.Clamp(ActiveMapTravel.RemainingRealSec * 0.12f, 0.8f, 1.5f);
            ActiveMapTravel.RemainingRealSec = newRem;
            ShowNativeNotification($"Ускорено (-{cost} энергии)", OpenWorldToastKind.Info);
            Debug.Log($"[OpenWorld64] Boosted walk travel -> {ActiveMapTravel.Target} cost={cost} rem={newRem:F1}s");
            return true;
        }

        public void FinishActiveMapTravel()
        {
            if (ActiveMapTravel == null || ActiveMapTravel.Completed) return;
            ActiveMapTravel.Completed = true;
            GridCoord target = ActiveMapTravel.Target;
            double simDur = ActiveMapTravel.SimTimeSec;
            OpenWorldTravelMode mode = ActiveMapTravel.Mode;

            TravelCapabilities caps = GetTravelCapabilities();
            int playerLevel = GetPlayerLevel();
            Session.CompleteMapTravel(target, simDur, playerLevel, caps.HasChopper, _playerHasRadioCache, caps.HasBoat, caps.HasAtv);
            BindLocationToCell(target);

            ActiveMapTravel = null;
            ShowNativeNotification($"Прибыли: {GetCellDisplayTitleRu(target)}", OpenWorldToastKind.Discovery);
            Debug.Log($"[OpenWorld64] Arrived at {target} via {mode}");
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
            _deferredSaveDueTime = -1f;
            _deferredOriginDirty = false;
            _deferredVisitedCell = new GridCoord(-1, -1);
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

                // If this cell is a persistent Bot Base, sync remaining chest contents back into bot.BaseVaultLoot!
                if (bp.Poi == PoiType.BotBase && !string.IsNullOrEmpty(bp.BotOwnerId))
                {
                    SyncBotBaseVaultFromContainers(battle, bp.BotOwnerId, env);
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
            // Bot Base dynamically matches its live BaseWallTier (enemy_01..04)
            if (bp.Poi == PoiType.BotBase && !string.IsNullOrEmpty(bp.BotOwnerId))
            {
                BotProfile owner = BotSimService.FindBot(Session.Meta, bp.BotOwnerId);
                if (owner != null)
                {
                    WorldGenerator64.GetBotBaseTemplate(owner.BaseWallTier, out string botGmId, out _);
                    if (gmLocs.ContainsKey(botGmId)) return botGmId;
                }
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
            if (bp.Poi == PoiType.BotBase && !string.IsNullOrEmpty(bp.BotOwnerId))
            {
                BotProfile owner = BotSimService.FindBot(Session.Meta, bp.BotOwnerId);
                if (owner != null)
                {
                    WorldGenerator64.GetBotBaseTemplate(owner.BaseWallTier, out _, out string botLocId);
                    if (Manager.References.Locations.TryGetValue(botLocId, out LocationDescription botDesc))
                    {
                        return botDesc;
                    }
                }
            }
            if (!string.IsNullOrEmpty(bp.LocationTemplateId) && Manager.References.Locations.TryGetValue(bp.LocationTemplateId, out LocationDescription tplDesc))
            {
                return tplDesc;
            }
            return mapLocDesc != null && mapLocDesc.Levels.Count > 0 ? mapLocDesc.Levels[0] : null;
        }

        private List<IInventories> CollectLocationLootContainers(LocationModel loc)
        {
            List<IInventories> containers = new List<IInventories>();
            if (loc == null) return containers;
            if (loc.BuilderModel?.Furnitures != null)
            {
                foreach (IFurnitureBuilding f in loc.BuilderModel.Furnitures.Values)
                {
                    if (f is IContainerFurnitureBuilding cfb && cfb.Inventories != null && cfb.Inventories.CellsCount() > 0)
                    {
                        containers.Add(cfb.Inventories);
                    }
                }
            }
            if (loc.LootObjects != null)
            {
                foreach (LootObjectModel lo in loc.LootObjects)
                {
                    if (lo != null && lo.Inventories != null && lo.Inventories.CellsCount() > 0)
                    {
                        containers.Add(lo.Inventories);
                    }
                }
            }
            return containers;
        }

        private void PopulateBotBaseVaultContainers(BattleController battle)
        {
            if (Session == null || battle?.Location == null) return;
            CellBlueprint bp = Session.ActiveBlueprint;
            if (bp.Poi != PoiType.BotBase || string.IsNullOrEmpty(bp.BotOwnerId)) return;

            BotProfile owner = BotSimService.FindBot(Session.Meta, bp.BotOwnerId);
            if (owner == null || owner.BaseVaultLoot == null || owner.BaseVaultLoot.Count == 0) return;

            List<IInventories> containers = CollectLocationLootContainers(battle.Location);
            if (containers.Count == 0) return;

            // Count what is already inside containers so we only inject missing/new vault stacks (never duplicate!)
            Dictionary<string, int> existingCounts = new Dictionary<string, int>(StringComparer.Ordinal);
            for (int c = 0; c < containers.Count; c++)
            {
                foreach (IInventoryStack st in containers[c].Stacks)
                {
                    if (st == null || st.IsEmpty() || string.IsNullOrEmpty(st.Id)) continue;
                    existingCounts.TryGetValue(st.Id, out int cur);
                    existingCounts[st.Id] = cur + st.GetAmount();
                }
            }

            int injected = 0;
            int cursor = 0;
            for (int i = 0; i < owner.BaseVaultLoot.Count; i++)
            {
                BotItemStack vaultItem = owner.BaseVaultLoot[i];
                if (vaultItem == null || vaultItem.Amount <= 0 || string.IsNullOrEmpty(vaultItem.ItemId)) continue;
                if (!Manager.References.InventoryStacks.ContainsKey(vaultItem.ItemId)) continue;

                existingCounts.TryGetValue(vaultItem.ItemId, out int already);
                int toAdd = vaultItem.Amount - already;
                if (toAdd <= 0) continue;

                int remaining = toAdd;
                for (int tries = 0; tries < containers.Count && remaining > 0; tries++)
                {
                    IInventories inv = containers[(cursor + tries) % containers.Count];
                    int chunk = Math.Min(remaining, 20);
                    try
                    {
                        IInventoryStack stack = Manager.References.BuildInventoryStack(
                            vaultItem.ItemId, new Dictionary<string, object> { ["id"] = vaultItem.ItemId, ["amount"] = chunk });
                        if (stack != null && inv.CanPlace(stack))
                        {
                            inv.Add(stack);
                            remaining -= chunk;
                            injected++;
                        }
                    }
                    catch { }
                }
                cursor = (cursor + 1) % containers.Count;
            }

            if (injected > 0)
            {
                Debug.Log($"[OpenWorld64] Hydrated BotBase {owner.DisplayName} ({bp.Coord}) with {injected} vault stacks across {containers.Count} containers");
            }
        }

        private void SyncBotBaseVaultFromContainers(BattleController battle, string botOwnerId, CellSaveEnvelope env)
        {
            if (Session == null || battle?.Location == null || string.IsNullOrEmpty(botOwnerId)) return;
            BotProfile owner = BotSimService.FindBot(Session.Meta, botOwnerId);
            if (owner == null) return;

            List<IInventories> containers = CollectLocationLootContainers(battle.Location);
            if (containers.Count == 0) return;

            List<BotItemStack> remainingVault = new List<BotItemStack>();
            for (int c = 0; c < containers.Count; c++)
            {
                foreach (IInventoryStack st in containers[c].Stacks)
                {
                    if (st == null || st.IsEmpty() || string.IsNullOrEmpty(st.Id)) continue;
                    RaidResolver.AddOrMergeStack(remainingVault, st.Id, st.GetAmount());
                }
            }

            owner.BaseVaultLoot = remainingVault;
            if (env != null)
            {
                env.StoredLoot = new List<BotItemStack>(remainingVault);
            }
            Session.SaveMeta();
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
                Manager.SyncGameManager?.SaveOfflineEnergy();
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

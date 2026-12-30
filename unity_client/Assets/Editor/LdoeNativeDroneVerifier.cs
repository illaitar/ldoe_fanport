using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;

[InitializeOnLoad]
public static class LdoeNativeDroneVerifier
{
    private const string SentinelPath = "/tmp/ldoe_native_drones_verify.flag";
    private const string ArtifactDir = "/Users/nik/.gemini/antigravity/brain/d6d717cb-4834-4892-a4d6-4eeebf6854af";
    private const string ReportPath = ArtifactDir + "/native_drones_verify_report.txt";

    private static bool _active;
    private static int _stage;
    private static double _stageStart;
    private static Stopwatch _sw;
    private static bool _confirmedCust;
    private static bool _switchedFromGlobal;
    private static int _exceptions;
    private static int _errors;
    private static readonly StringBuilder _log = new StringBuilder();

    private static Component _scout;
    private static Component _crab;
    private static object _battle;

    private static readonly List<Vector3> _scoutHullPosSamples = new List<Vector3>();
    private static readonly List<Vector3> _scoutHullEulerSamples = new List<Vector3>();
    private static int _playerHpBeforeCombat;
    private static bool _chkSpawned;
    private static bool _chkFlightJitter;
    private static bool _chkCrabIk;
    private static bool _chkHitAndSquadAlert;
    private static bool _chkDroneDamagedPlayer;
    private static bool _chkScoutCrashDeath;
    private static bool _chkArenaAndAk47;
    private static bool _chkPlayerRealShoot;
    private static bool _chkBuildingNoFly;
    private static bool _capturedMidBurst;
    private static Component _diagAttackCtrl;
    private static int _shootHpBeforeBtn;
    private static int _shootDurBeforeBtn;
    private static int _shootHpAfterBtn;
    private static int _shootDurAfterBtn;
    private static int _shootHpBeforeSpace;
    private static bool _capturedPlayerFiring;

    static LdoeNativeDroneVerifier()
    {
        EditorApplication.update += OnUpdate;
        EditorApplication.playModeStateChanged += OnPlayModeChanged;
    }

    [MenuItem("LDOE/ARC Drones/Verify Native Drones in Base_01 (PlayMode)")]
    public static void RunVerification()
    {
        LdoeNativeDroneAssetBuilder.BuildNativeDronePrefabs();
        File.WriteAllText(SentinelPath, DateTime.UtcNow.ToString("O"));
        EditorSceneManager.OpenScene("Assets/Scenes/Start.unity", OpenSceneMode.Single);
        EditorApplication.isPlaying = true;
    }

    private static void OnPlayModeChanged(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.EnteredPlayMode && File.Exists(SentinelPath))
        {
            _active = true;
            _stage = 0;
            _stageStart = 0;
            _sw = Stopwatch.StartNew();
            _confirmedCust = false;
            _switchedFromGlobal = false;
            _exceptions = 0;
            _errors = 0;
            _scout = null;
            _crab = null;
            _battle = null;
            _scoutHullPosSamples.Clear();
            _scoutHullEulerSamples.Clear();
            _chkSpawned = _chkFlightJitter = _chkCrabIk = _chkHitAndSquadAlert = _chkDroneDamagedPlayer = _chkScoutCrashDeath = _chkArenaAndAk47 = _chkPlayerRealShoot = _chkBuildingNoFly = false;
            _capturedMidBurst = false;
            _capturedPlayerFiring = false;
            _log.Clear();
            Application.logMessageReceived += OnLog;
            _log.AppendLine("=== LDOE NATIVE DRONES IN STARTING LOCATIONS VERIFICATION ===");
        }
        else if (state == PlayModeStateChange.ExitingPlayMode && _active)
        {
            Application.logMessageReceived -= OnLog;
            _active = false;
            if (File.Exists(SentinelPath)) File.Delete(SentinelPath);
        }
    }

    private static void OnLog(string cond, string stack, LogType type)
    {
        if (stack != null && stack.Contains("UnityEditor.Search.SearchDatabase")) return;
        if (type == LogType.Exception) { _exceptions++; _log.AppendLine("[EXC] " + cond); }
        else if (type == LogType.Error) { _errors++; _log.AppendLine("[ERR] " + cond); }
    }

    private static object GetMember(object obj, string name)
    {
        if (obj == null) return null;
        const BindingFlags f = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly;
        for (Type t = obj.GetType(); t != null; t = t.BaseType)
        {
            var p = t.GetProperty(name, f);
            if (p != null) return p.GetValue(obj);
            var fld = t.GetField(name, f);
            if (fld != null) return fld.GetValue(obj);
        }
        return null;
    }

    private static void InvokeHit(object targetModel, int damage, Vector3 srcPos, object attackerModel, int hitSourceVal)
    {
        if (targetModel == null) return;
        Type elemType = Type.GetType("Assets.Core.Models.ElementalDamageRules.BaseElementalAttackDescription, Client");
        object elemInst = elemType?.GetProperty("Instance", BindingFlags.Public | BindingFlags.Static)?.GetValue(null);
        Type hsType = Type.GetType("Assets.Core.Models.Characters.HitSource, Client");
        object hsVal = Enum.ToObject(hsType, hitSourceVal);
        var hitMethod = targetModel.GetType().GetMethods(BindingFlags.Public | BindingFlags.Instance)
            .FirstOrDefault(m => m.Name == "Hit" && m.GetParameters().Length >= 7);
        if (hitMethod == null) return;
        var ps = hitMethod.GetParameters();
        object[] args = new object[ps.Length];
        args[0] = damage;
        args[1] = srcPos;
        args[2] = elemInst;
        args[3] = null;
        args[4] = 0;
        args[5] = attackerModel;
        args[6] = hsVal;
        for (int i = 7; i < ps.Length; i++)
            args[i] = ps[i].HasDefaultValue ? ps[i].DefaultValue : null;
        hitMethod.Invoke(targetModel, args);
    }

    private static void OnUpdate()
    {
        if (!_active || !EditorApplication.isPlaying) return;
        double now = _sw.Elapsed.TotalSeconds;
        if (now > 90.0)
        {
            _log.AppendLine("[TIMEOUT] Aborted after 90s at stage " + _stage);
            Finish(false);
            return;
        }

        Type gmType = Type.GetType("Assets.Core.Manager.GameManager, Client");
        object gm = gmType?.GetField("Instance", BindingFlags.Public | BindingFlags.Static)?.GetValue(null);
        if (gm == null) return;

        if (!_confirmedCust)
        {
            object mdmv = GetMember(GetMember(gm, "ModelView"), "ModalDialogModelView");
            if ((GetMember(mdmv, "CurrentDialogId") as string) == "customization")
            {
                object dCtrl = GetMember(mdmv, "Dialogs");
                if (GetMember(dCtrl, "IsDialogShowing") is bool showing && showing) return;
                _confirmedCust = true;
                object dlg = GetMember(dCtrl, "CurrentDialog");
                dlg?.GetType().GetMethod("OnConfirmButtonClick", BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance)?.Invoke(dlg, null);
                return;
            }
        }

        bool loadCompleted = (bool)(GetMember(gm, "LoadCompleted") ?? false);
        object gsm = GetMember(gm, "GameSceneManager");
        bool gsmLoading = gsm != null && (bool)(GetMember(gsm, "IsLoading") ?? false);
        object curScene = GetMember(gsm, "CurrentScene");
        string curSceneId = GetMember(GetMember(curScene, "View"), "Id") as string;

        if (_stage == 0 && loadCompleted && !gsmLoading && curSceneId == "global_map" && !_switchedFromGlobal)
        {
            _switchedFromGlobal = true;
            gsm.GetType().GetMethod("SwitchLevel")?.Invoke(gsm, new object[] { "battle", null });
            return;
        }

        if (_stage == 0 && loadCompleted && !gsmLoading && curSceneId == "battle")
        {
            _battle = curScene.GetType().GetMethod("GetSceneController")?.Invoke(curScene, null);
            bool working = _battle != null && (bool)(GetMember(_battle, "IsSystemsWorking") ?? false);
            if (working)
            {
                _stage = 1;
                _stageStart = now;
                object loc = GetMember(_battle, "Location");
                string locId = GetMember(loc, "Id") as string;
                _log.AppendLine($"[BOOT] Entered native LDOE Battle location='{locId}' at {now:F2}s");
            }
            return;
        }

        if (_stage == 1 && now - _stageStart >= 1.5)
        {
            Type coordType = Type.GetType("Assets.Core.Game.Battle.ArcDrones.NativeDroneCoordinator, Client");
            var agentsObj = coordType?.GetProperty("ActiveAgents", BindingFlags.Public | BindingFlags.Static)?.GetValue(null) as IEnumerable;
            int cnt = 0;
            if (agentsObj != null)
            {
                foreach (object a in agentsObj)
                {
                    cnt++;
                    string arch = GetMember(a, "Archetype")?.ToString();
                    if (arch == "FlyingScout") _scout = a as Component;
                    else if (arch == "ProceduralCrab") _crab = a as Component;
                }
            }
            bool scoutAi3d = (bool)(GetMember(_scout, "UsingAi3dModel") ?? false);
            bool crabAi3d = (bool)(GetMember(_crab, "UsingAi3dModel") ?? false);
            bool turretAudio = (bool)(GetMember(_scout, "TurretAudioLoaded") ?? false);
            bool hasAk47 = (bool)(coordType?.GetProperty("PlayerHasTestAk47", BindingFlags.Public | BindingFlags.Static)?.GetValue(null) ?? false);

            Type arenaType = Type.GetType("Assets.Core.Game.Battle.ArcDrones.NativeIndustrialTestArena, Client");
            object arenaObj = arenaType?.GetProperty("Active", BindingFlags.Public | BindingFlags.Static)?.GetValue(null);
            bool arenaSpawned = arenaObj != null && (bool)(GetMember(arenaObj, "IsSpawned") ?? false);
            int tallWalls = arenaObj != null ? Convert.ToInt32(GetMember(arenaObj, "TallWallCount") ?? 0) : 0;
            _chkArenaAndAk47 = arenaSpawned && tallWalls >= 2 && hasAk47 && turretAudio;

            _chkSpawned = _scout != null && _crab != null && scoutAi3d && crabAi3d;
            object scoutModel = GetMember(_scout, "Model");
            object crabModel = GetMember(_crab, "Model");
            _log.AppendLine($"[SPAWN] ActiveAgents={cnt} Scout={_scout != null}(AI3D={scoutAi3d},TurretAudio={turretAudio}) Crab={_crab != null}(AI3D={crabAi3d}) ScoutPos={GetMember(scoutModel, "Position")} CrabPos={GetMember(crabModel, "Position")}");
            _log.AppendLine($"[ARENA_AK47] ArenaSpawned={arenaSpawned} TallWalls={tallWalls} PlayerAK47={hasAk47} Ok={_chkArenaAndAk47}");

            if (arenaSpawned)
            {
                Vector3 bldgCenter = (Vector3)(GetMember(arenaObj, "BuildingCenter") ?? Vector3.zero);
                CaptureLookAt(bldgCenter + Vector3.up * 1.2f, new Vector3(18.5f, 17.5f, -18.5f), "native_drone_07_industrial_arena.png");
                CaptureLookAt(bldgCenter + Vector3.up * 1.5f, new Vector3(11.8f, 10.6f, -11.8f), "native_drone_07d_modular_closeup.png");
            }
            object playerObj = GetMember(_battle, "Character");
            if (playerObj != null)
            {
                Vector3 pp = (Vector3)(GetMember(playerObj, "Position") ?? Vector3.zero);
                Vector3 prot = (Vector3)(GetMember(playerObj, "Rotation") ?? Vector3.zero);
                Vector3 pfwd = Quaternion.Euler(0f, prot.y, 0f) * Vector3.forward;
                CaptureLookAt(pp + Vector3.up * 1.1f, pfwd * 3.0f + Vector3.up * 1.8f + Vector3.right * 1.1f, "native_drone_07b_player_ak47.png");
            }

            if (!_chkSpawned || !_chkArenaAndAk47)
            {
                Finish(false);
                return;
            }
            _stage = 2;
            _stageStart = _sw.Elapsed.TotalSeconds;
        }
        else if (_stage == 2)
        {
            object flightAnim = GetMember(_scout, "FlightAnim");
            Transform hullPivot = GetMember(flightAnim, "HullPivot") as Transform;
            if (hullPivot != null)
            {
                _scoutHullPosSamples.Add(hullPivot.localPosition);
                _scoutHullEulerSamples.Add(hullPivot.localEulerAngles);
            }

            if (now - _stageStart >= 2.2 && _scoutHullPosSamples.Count >= 10)
            {
                float posSpan = ComputePositionSpan(_scoutHullPosSamples);
                float rotSpan = ComputeAngleSpan(_scoutHullEulerSamples);
                float avgAlt = _scoutHullPosSamples.Count > 0 ? _scoutHullPosSamples.Average(v => v.y) : 0f;
                object crabRig = GetMember(_crab, "CrabRig");
                int crabSteps = crabRig != null ? Convert.ToInt32(GetMember(crabRig, "TotalStepsTaken") ?? 0) : 0;

                _chkFlightJitter = avgAlt > 1.35f && posSpan > 0.03f && rotSpan > 1.5f;
                _chkCrabIk = crabSteps >= 2;
                _log.AppendLine($"[ANIM] ScoutAvgAlt={avgAlt:F2}m PosJitterSpan={posSpan:F3}m RotJitterSpan={rotSpan:F2}deg JitterOk={_chkFlightJitter} | CrabSteps={crabSteps} IkOk={_chkCrabIk}");

                Vector3 scoutWPos = (Vector3)(GetMember(_scout, "VisualWorldPosition") ?? Vector3.zero);
                Vector3 crabWPos = (Vector3)(GetMember(_crab, "VisualWorldPosition") ?? Vector3.zero);
                CaptureDefaultMainCam("native_drone_00_base01_native_cam.png");
                CaptureLookAt(scoutWPos + Vector3.up * 0.9f, new Vector3(-7.0f, 7.5f, -7.0f), "native_drone_01_base01_scout.png");
                CaptureLookAt(crabWPos + Vector3.up * 0.4f, new Vector3(-6.0f, 6.5f, -6.0f), "native_drone_02_base01_crab.png");

                object player = GetMember(_battle, "Character");
                object scoutModel = GetMember(_scout, "Model");
                // Ensure player has comfortable HP for combat verification without dying mid-test
                try
                {
                    object stats = GetMember(player, "Stats");
                    var idxProp = stats?.GetType().GetProperty("Item");
                    object hpRes = idxProp?.GetValue(stats, new object[] { "health" });
                    hpRes?.GetType().GetMethod("SetAmount")?.Invoke(hpRes, new object[] { 100.0 });
                }
                catch { }
                _playerHpBeforeCombat = Convert.ToInt32(GetMember(player, "Health") ?? 100);

                Vector3 scoutPos = (Vector3)(GetMember(scoutModel, "Position") ?? scoutWPos);
                // Place player at ~4.4m clear LoS from Scout and verify REAL AK-47 shooting via BOTH Attack button AND Spacebar!
                Vector3 engagePos = scoutPos + new Vector3(-1.2f, 0f, -4.0f);
                int obsMask = LayerMask.GetMask("Obstacle");
                Vector3[] candidateOffsets = {
                    new Vector3(-1.2f, 0f, -4.0f),
                    new Vector3( 2.8f, 0f, -3.2f),
                    new Vector3( 0.0f, 0f, -4.2f),
                    new Vector3( 4.0f, 0f,  0.0f)
                };
                for (int ci = 0; ci < candidateOffsets.Length; ci++)
                {
                    Vector3 cand = scoutPos + candidateOffsets[ci];
                    if (!Physics.Linecast(scoutPos + Vector3.up * 1.6f, cand + Vector3.up * 1.15f, obsMask))
                    {
                        engagePos = cand;
                        break;
                    }
                }
                object locCtrl = GetMember(_battle, "LocationController");
                if (locCtrl != null)
                {
                    var gndM = locCtrl.GetType().GetMethod("TryPutOnTheGround", new[] { typeof(Vector3) });
                    if (gndM != null) engagePos = (Vector3)gndM.Invoke(locCtrl, new object[] { engagePos });
                }
                var setPosM = player.GetType().GetMethod("SetPosition", new[] { typeof(Vector3), typeof(bool), typeof(bool), typeof(bool) });
                setPosM?.Invoke(player, new object[] { engagePos, true, true, true });

                _stage = 22;
                _stageStart = now;
            }
        }
        else if (_stage == 22 && now - _stageStart >= 0.45)
        {
            object player = GetMember(_battle, "Character");
            object scoutModel = GetMember(_scout, "Model");
            object crabModel = GetMember(_crab, "Model");
            SetCharacterHp(scoutModel, 40.0);
            SetCharacterHp(crabModel, 40.0);
            _shootHpBeforeBtn = Convert.ToInt32(GetMember(scoutModel, "Health") ?? 0) + Convert.ToInt32(GetMember(crabModel, "Health") ?? 0);
            _shootDurBeforeBtn = Convert.ToInt32(GetMember(GetMember(player, "WeaponStack"), "Durability") ?? -1);
            _diagAttackCtrl = FindAttackController();
            if (_diagAttackCtrl != null)
            {
                var ped = new PointerEventData(EventSystem.current) { pointerId = -1 };
                _diagAttackCtrl.GetType().GetMethod("OnPointerDown", BindingFlags.Public | BindingFlags.Instance)?.Invoke(_diagAttackCtrl, new object[] { ped });
            }
            _stage = 23;
            _stageStart = now;
        }
        else if (_stage == 23)
        {
            double dt = now - _stageStart;
            if (!_capturedPlayerFiring && dt >= 0.14)
            {
                _capturedPlayerFiring = true;
                object player = GetMember(_battle, "Character");
                Vector3 pPos = (Vector3)(GetMember(player, "Position") ?? Vector3.zero);
                Vector3 sPos = (Vector3)(GetMember(_scout, "VisualWorldPosition") ?? pPos);
                Vector3 dLine = pPos - sPos; dLine.y = 0f;
                Vector3 perp = dLine.sqrMagnitude > 0.01f ? new Vector3(-dLine.z, 0f, dLine.x).normalized : Vector3.right;
                CaptureLookAt((pPos + sPos) * 0.5f + Vector3.up * 0.85f, perp * 5.4f + Vector3.up * 8.2f, "native_drone_07c_player_ak47_firing.png");
            }
            if (dt < 0.24) return;

            if (_diagAttackCtrl != null)
            {
                var pedUp = new PointerEventData(EventSystem.current) { pointerId = -1 };
                _diagAttackCtrl.GetType().GetMethod("OnPointerUp", BindingFlags.Public | BindingFlags.Instance)?.Invoke(_diagAttackCtrl, new object[] { pedUp });
            }
            object p2 = GetMember(_battle, "Character");
            object sm2 = GetMember(_scout, "Model");
            object cm2 = GetMember(_crab, "Model");
            _shootHpAfterBtn = Convert.ToInt32(GetMember(sm2, "Health") ?? 0) + Convert.ToInt32(GetMember(cm2, "Health") ?? 0);
            _shootDurAfterBtn = Convert.ToInt32(GetMember(GetMember(p2, "WeaponStack"), "Durability") ?? -1);

            // Restore both drones to 40 HP before testing Spacebar burst so both survive for turret combat & no-fly tests
            SetCharacterHp(sm2, 40.0);
            SetCharacterHp(cm2, 40.0);
            _shootHpBeforeSpace = Convert.ToInt32(GetMember(sm2, "Health") ?? 0) + Convert.ToInt32(GetMember(cm2, "Health") ?? 0);

            // Now press Spacebar input pipeline (InputModel.Battle.Attack)
            object inputCtrl = GetMember(gm, "InputController");
            object inputModel = GetMember(inputCtrl, "InputModel");
            object downSrc = GetMember(GetMember(GetMember(inputModel, "Battle"), "Attack"), "ButtonDownEventSource");
            downSrc?.GetType().GetMethod("CallDefault", BindingFlags.Public | BindingFlags.Instance, null, Type.EmptyTypes, null)?.Invoke(downSrc, null);

            _stage = 24;
            _stageStart = now;
        }
        else if (_stage == 24 && now - _stageStart >= 0.24)
        {
            object inputCtrl = GetMember(gm, "InputController");
            object inputModel = GetMember(inputCtrl, "InputModel");
            object upSrc = GetMember(GetMember(GetMember(inputModel, "Battle"), "Attack"), "ButtonUpEventSource");
            upSrc?.GetType().GetMethod("CallDefault", BindingFlags.Public | BindingFlags.Instance, null, Type.EmptyTypes, null)?.Invoke(upSrc, null);

            object player = GetMember(_battle, "Character");
            object scoutModel = GetMember(_scout, "Model");
            object crabModel = GetMember(_crab, "Model");
            int hpAfterSpace = Convert.ToInt32(GetMember(scoutModel, "Health") ?? 0) + Convert.ToInt32(GetMember(crabModel, "Health") ?? 0);
            int durAfterSpace = Convert.ToInt32(GetMember(GetMember(player, "WeaponStack"), "Durability") ?? -1);

            // Verify Spacebar binding exists on Battle/Attack action & AttackController UI is enabled/visible
            bool spaceBound = false;
            try
            {
                object controls = GetMember(inputCtrl, "Controls");
                object battleMap = GetMember(controls, "Battle");
                object atkAction = GetMember(battleMap, "Attack");
                var bindings = GetMember(atkAction, "bindings") as IEnumerable;
                if (bindings != null)
                {
                    foreach (object b in bindings)
                    {
                        string path = GetMember(b, "path") as string ?? "";
                        if (path.IndexOf("space", StringComparison.OrdinalIgnoreCase) >= 0) { spaceBound = true; break; }
                    }
                }
            }
            catch { }

            bool uiActive = _diagAttackCtrl != null &&
                            (bool)(GetMember(_diagAttackCtrl, "IsEnable") ?? false) &&
                            (bool)(GetMember(_diagAttackCtrl, "IsVisible") ?? false);
            bool btnShotOk = _shootHpAfterBtn < _shootHpBeforeBtn && _shootDurAfterBtn < _shootDurBeforeBtn;
            bool spaceShotOk = hpAfterSpace < _shootHpBeforeSpace && durAfterSpace < _shootDurAfterBtn;
            _chkPlayerRealShoot = uiActive && spaceBound && btnShotOk && spaceShotOk;

            int sHits = Convert.ToInt32(GetMember(_scout, "HitsReceived") ?? 0);
            int cHits = Convert.ToInt32(GetMember(_crab, "HitsReceived") ?? 0);
            int hitsRecv = sHits + cHits;
            string sState = GetMember(_scout, "AiState")?.ToString();
            string cState = GetMember(_crab, "AiState")?.ToString();
            _chkHitAndSquadAlert = hitsRecv >= 2 &&
                                   (sState == "Combat" || sState == "AimTelegraph") &&
                                   cState != "Patrol";

            _log.AppendLine($"[PLAYER_AK47_SHOOT] UIActive={uiActive} SpaceBound={spaceBound} | ButtonBurst: DronesHP {_shootHpBeforeBtn}->{_shootHpAfterBtn}, AkDur {_shootDurBeforeBtn}->{_shootDurAfterBtn} (ok={btnShotOk}) | SpaceBurst: DronesHP {_shootHpBeforeSpace}->{hpAfterSpace}, AkDur {_shootDurAfterBtn}->{durAfterSpace} (ok={spaceShotOk}) | Ok={_chkPlayerRealShoot}");
            _log.AppendLine($"[COMBAT_INIT] RealGunfire Hits={hitsRecv}(S={sHits},C={cHits}) ScoutState={sState} CrabState={cState} Ok={_chkHitAndSquadAlert}");

            SetCharacterHp(player, 100.0);
            _playerHpBeforeCombat = Convert.ToInt32(GetMember(player, "Health") ?? 100);
            _stage = 3;
            _stageStart = now;
        }
        else if (_stage == 3)
        {
            int turretShotsNow = Convert.ToInt32(GetMember(_scout, "TurretShotsFired") ?? 0);
            if (!_capturedMidBurst && turretShotsNow >= 1)
            {
                _capturedMidBurst = true;
                object pMidObj = GetMember(_battle, "Character");
                Vector3 pMid = (Vector3)(GetMember(pMidObj, "Position") ?? Vector3.zero);
                Vector3 sMid = (Vector3)(GetMember(_scout, "VisualWorldPosition") ?? pMid);
                Vector3 lineDir = (pMid - sMid); lineDir.y = 0f;
                Vector3 perp = lineDir.sqrMagnitude > 0.01f ? new Vector3(-lineDir.z, 0f, lineDir.x).normalized : Vector3.right;
                CaptureLookAt((pMid + sMid) * 0.5f + Vector3.up * 0.9f, perp * 5.2f + Vector3.up * 8.5f, "native_drone_08_turret_fire_action.png");
            }
            if (now - _stageStart < 4.5) return;

            object player = GetMember(_battle, "Character");
            int playerHpNow = Convert.ToInt32(GetMember(player, "Health") ?? 100);
            int sAtk = Convert.ToInt32(GetMember(_scout, "AttacksDelivered") ?? 0);
            int cAtk = Convert.ToInt32(GetMember(_crab, "AttacksDelivered") ?? 0);
            int tShots = Convert.ToInt32(GetMember(_scout, "TurretShotsFired") ?? 0);
            _chkDroneDamagedPlayer = (sAtk + cAtk) >= 2 && tShots >= 1 && playerHpNow < _playerHpBeforeCombat;
            _log.AppendLine($"[COMBAT_FIGHT] PlayerHP {_playerHpBeforeCombat}->{playerHpNow} ScoutAtk={sAtk} TurretShots={tShots} CrabAtk={cAtk} Ok={_chkDroneDamagedPlayer}");

            Vector3 pPos = (Vector3)(GetMember(player, "Position") ?? Vector3.zero);
            Vector3 sPos = (Vector3)(GetMember(_scout, "VisualWorldPosition") ?? pPos);
            Vector3 mid = (sPos + pPos) * 0.5f;
            CaptureLookAt(mid + Vector3.up * 0.8f, new Vector3(-8.5f, 9.5f, -8.5f), "native_drone_03_base01_combat.png");

            // Move player INSIDE the Concrete Box Building to verify Roof Cutaway + Flying Drone No-Fly enforcement!
            Type arenaType = Type.GetType("Assets.Core.Game.Battle.ArcDrones.NativeIndustrialTestArena, Client");
            object arenaObj = arenaType?.GetProperty("Active", BindingFlags.Public | BindingFlags.Static)?.GetValue(null);
            if (arenaObj != null)
            {
                Vector3 bCenter = (Vector3)(GetMember(arenaObj, "BuildingCenter") ?? pPos);
                Vector3 insidePos = new Vector3(bCenter.x + 0.6f, bCenter.y, bCenter.z + 0.4f);
                var setPosM = player.GetType().GetMethod("SetPosition", new[] { typeof(Vector3), typeof(bool), typeof(bool), typeof(bool) });
                setPosM?.Invoke(player, new object[] { insidePos, true, true, true });
            }

            _stage = 35;
            _stageStart = now;
        }
        else if (_stage == 35 && now - _stageStart >= 1.8)
        {
            Type arenaType = Type.GetType("Assets.Core.Game.Battle.ArcDrones.NativeIndustrialTestArena, Client");
            object arenaObj = arenaType?.GetProperty("Active", BindingFlags.Public | BindingFlags.Static)?.GetValue(null);
            bool roofHidden = arenaObj != null && (bool)(GetMember(arenaObj, "RoofHidden") ?? false);
            bool playerInside = arenaObj != null && (bool)(GetMember(arenaObj, "IsPlayerInsideBuilding") ?? false);
            int noFlyViolations = Convert.ToInt32(GetMember(_scout, "NoFlyViolations") ?? 99);
            Vector3 scoutPos = (Vector3)(GetMember(GetMember(_scout, "Model"), "Position") ?? Vector3.zero);
            MethodInfo isInNoFly = arenaType?.GetMethod("IsPointInNoFlyZone", BindingFlags.Public | BindingFlags.Static);
            bool scoutInsideBldg = isInNoFly != null && (bool)isInNoFly.Invoke(null, new object[] { scoutPos, 0.0f });
            _chkBuildingNoFly = playerInside && roofHidden && !scoutInsideBldg && noFlyViolations == 0;
            _log.AppendLine($"[BUILDING_SHELTER] PlayerInside={playerInside} RoofHidden={roofHidden} ScoutInside={scoutInsideBldg} NoFlyViolations={noFlyViolations} Ok={_chkBuildingNoFly}");

            if (arenaObj != null)
            {
                Vector3 bCenter = (Vector3)(GetMember(arenaObj, "BuildingCenter") ?? Vector3.zero);
                CaptureLookAt(bCenter + Vector3.up * 0.9f, new Vector3(8.5f, 10.2f, -9.2f), "native_drone_09_building_interior_shelter.png");
            }

            object player = GetMember(_battle, "Character");
            Vector3 pPos = (Vector3)(GetMember(player, "Position") ?? Vector3.zero);
            object scoutModel = GetMember(_scout, "Model");
            InvokeHit(scoutModel, 500, pPos, player, 8);
            object crabModel = GetMember(_crab, "Model");
            InvokeHit(crabModel, 500, pPos, player, 8);
            _stage = 4;
            _stageStart = now;
        }
        else if (_stage == 4 && now - _stageStart >= 0.35)
        {
            Vector3 sMid = (Vector3)(GetMember(_scout, "DebrisCentroid") ?? Vector3.zero);
            CaptureLookAt(sMid, new Vector3(-6.2f, 6.8f, -6.2f), "native_drone_04a_base01_shatter_burst.png");
            _stage = 5;
        }
        else if (_stage == 5)
        {
            bool scoutSettled = (bool)(GetMember(_scout, "DebrisSettled") ?? false);
            bool crabSettled = (bool)(GetMember(_crab, "DebrisSettled") ?? false);
            if (!(scoutSettled && crabSettled) && (now - _stageStart < 4.0)) return;

            object scoutModel = GetMember(_scout, "Model");
            object crabModel = GetMember(_crab, "Model");
            bool isDead = (bool)(GetMember(scoutModel, "IsDead") ?? false);
            bool crabDead = (bool)(GetMember(crabModel, "IsDead") ?? false);
            string sState = GetMember(_scout, "AiState")?.ToString();
            int scoutDebris = Convert.ToInt32(GetMember(_scout, "SpawnedDebrisCount") ?? 0);
            float scoutSpread = Convert.ToSingle(GetMember(_scout, "DebrisSpreadMeters") ?? 0f);
            float scoutMinY = Convert.ToSingle(GetMember(_scout, "DebrisMinY") ?? 0f);
            float scoutMaxY = Convert.ToSingle(GetMember(_scout, "DebrisMaxY") ?? 99f);
            bool scoutLootable = (bool)(GetMember(_scout, "IsLootableCorpse") ?? false);
            int scoutLootItems = Convert.ToInt32(GetMember(_scout, "LootItemCount") ?? 0);
            float scoutWreckDist = Convert.ToSingle(GetMember(_scout, "WreckDistanceToLootSpot") ?? 99f);
            bool scoutBurning = (bool)(GetMember(_scout, "IsCarcassBurning") ?? false);

            int crabDebris = Convert.ToInt32(GetMember(_crab, "SpawnedDebrisCount") ?? 0);
            float crabSpread = Convert.ToSingle(GetMember(_crab, "DebrisSpreadMeters") ?? 0f);
            float crabMinY = Convert.ToSingle(GetMember(_crab, "DebrisMinY") ?? 0f);
            float crabMaxY = Convert.ToSingle(GetMember(_crab, "DebrisMaxY") ?? 99f);
            bool crabLootable = (bool)(GetMember(_crab, "IsLootableCorpse") ?? false);
            int crabLootItems = Convert.ToInt32(GetMember(_crab, "LootItemCount") ?? 0);
            float crabWreckDist = Convert.ToSingle(GetMember(_crab, "WreckDistanceToLootSpot") ?? 99f);
            bool crabBurning = (bool)(GetMember(_crab, "IsCarcassBurning") ?? false);

            Vector3 scoutBase = (Vector3)(GetMember(_scout, "VisualWorldPosition") ?? Vector3.zero);
            Vector3 crabBase = (Vector3)(GetMember(_crab, "VisualWorldPosition") ?? Vector3.zero);
            bool groundedOk = scoutMaxY <= scoutBase.y + 0.35f && crabMaxY <= crabBase.y + 0.35f;
            bool lootAndFireOk = scoutLootable && scoutLootItems >= 1 && scoutWreckDist <= 0.45f && scoutBurning &&
                                 crabLootable && crabLootItems >= 1 && crabWreckDist <= 0.45f && crabBurning;

            _chkScoutCrashDeath = isDead && crabDead && sState == "Dead" &&
                                  scoutDebris >= 4 && scoutSpread >= 1.0f &&
                                  crabDebris >= 7 && crabSpread >= 1.0f &&
                                  groundedOk && lootAndFireOk;
            _log.AppendLine($"[SHATTER] ScoutDead={isDead} CutParts={scoutDebris} Spread={scoutSpread:F2}m Y=[{scoutMinY:F2}..{scoutMaxY:F2}] Lootable={scoutLootable}(Items={scoutLootItems}) WreckDist={scoutWreckDist:F2}m Burn={scoutBurning} | CrabDead={crabDead} CutParts={crabDebris} Spread={crabSpread:F2}m Y=[{crabMinY:F2}..{crabMaxY:F2}] Lootable={crabLootable}(Items={crabLootItems}) WreckDist={crabWreckDist:F2}m Burn={crabBurning} GroundedOk={groundedOk} Ok={_chkScoutCrashDeath}");

            Vector3 sWreck = (Vector3)(GetMember(_scout, "WreckCarcassPosition") ?? Vector3.zero);
            Vector3 cWreck = (Vector3)(GetMember(_crab, "WreckCarcassPosition") ?? Vector3.zero);
            CaptureLookAt(sWreck + Vector3.up * 0.2f, new Vector3(-5.8f, 6.8f, -5.8f), "native_drone_04_base01_crashed.png");
            CaptureLookAt(cWreck + Vector3.up * 0.2f, new Vector3(-6.0f, 7.0f, -6.0f), "native_drone_05_base01_crab_shattered.png");
            CaptureLookAt(sWreck + Vector3.up * 0.25f, new Vector3(-3.0f, 3.6f, -3.0f), "native_drone_06_base01_scout_wreck_closeup.png");

            bool allPass = _exceptions == 0 && _errors == 0 &&
                           _chkSpawned && _chkArenaAndAk47 && _chkPlayerRealShoot && _chkFlightJitter && _chkCrabIk &&
                           _chkHitAndSquadAlert && _chkDroneDamagedPlayer && _chkBuildingNoFly && _chkScoutCrashDeath;
            Finish(allPass);
        }
    }

    private static void SetCharacterHp(object charModel, double hp)
    {
        try
        {
            object stats = GetMember(charModel, "Stats");
            object hpRes = stats?.GetType().GetProperty("Item")?.GetValue(stats, new object[] { "health" });
            hpRes?.GetType().GetMethod("SetAmount")?.Invoke(hpRes, new object[] { hp });
        }
        catch { }
    }

    private static Component FindAttackController()
    {
        var all = UnityEngine.Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        for (int i = 0; i < all.Length; i++)
        {
            if (all[i] != null && all[i].GetType().Name == "AttackController")
                return all[i];
        }
        return null;
    }

    private static float ComputePositionSpan(List<Vector3> pts)
    {
        if (pts.Count < 2) return 0f;
        Vector3 min = pts[0], max = pts[0];
        for (int i = 1; i < pts.Count; i++) { min = Vector3.Min(min, pts[i]); max = Vector3.Max(max, pts[i]); }
        return (max - min).magnitude;
    }

    private static float ComputeAngleSpan(List<Vector3> eulers)
    {
        if (eulers.Count < 2) return 0f;
        float minX = 999f, maxX = -999f, minZ = 999f, maxZ = -999f;
        for (int i = 0; i < eulers.Count; i++)
        {
            float x = Mathf.DeltaAngle(0f, eulers[i].x);
            float z = Mathf.DeltaAngle(0f, eulers[i].z);
            if (x < minX) minX = x; if (x > maxX) maxX = x;
            if (z < minZ) minZ = z; if (z > maxZ) maxZ = z;
        }
        return (maxX - minX) + (maxZ - minZ);
    }

    private static void CaptureDefaultMainCam(string fileName)
    {
        object camSys = GetMember(_battle, "CameraSystemController");
        Camera cam = (GetMember(camSys, "LocationCamera") as Camera) ?? Camera.main;
        if (cam == null) return;
        var prevRt = cam.targetTexture;
        var rt = new RenderTexture(1280, 720, 24, RenderTextureFormat.ARGB32);
        cam.targetTexture = rt;
        cam.Render();
        RenderTexture.active = rt;
        var tex = new Texture2D(1280, 720, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
        tex.Apply();
        cam.targetTexture = prevRt;
        RenderTexture.active = null;
        rt.Release();
        UnityEngine.Object.DestroyImmediate(rt);
        File.WriteAllBytes(Path.Combine(ArtifactDir, fileName), tex.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(tex);
    }

    private static void CaptureLookAt(Vector3 focus, Vector3 offset, string fileName)
    {
        object camSys = GetMember(_battle, "CameraSystemController");
        Camera cam = (GetMember(camSys, "LocationCamera") as Camera) ?? Camera.main;
        if (cam == null) return;
        Vector3 prevPos = cam.transform.position;
        Quaternion prevRot = cam.transform.rotation;
        var prevRt = cam.targetTexture;

        var rt = new RenderTexture(1280, 720, 24, RenderTextureFormat.ARGB32);
        cam.transform.position = focus + offset;
        cam.transform.LookAt(focus);
        cam.targetTexture = rt;
        cam.Render();
        RenderTexture.active = rt;
        var tex = new Texture2D(1280, 720, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
        tex.Apply();

        cam.targetTexture = prevRt;
        cam.transform.position = prevPos;
        cam.transform.rotation = prevRot;
        RenderTexture.active = null;
        rt.Release();
        UnityEngine.Object.DestroyImmediate(rt);
        File.WriteAllBytes(Path.Combine(ArtifactDir, fileName), tex.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(tex);
    }

    private static void Finish(bool allPass)
    {
        _log.AppendLine();
        _log.AppendLine($"SUMMARY: {(allPass ? "ALL_PASS" : "FAILED")}");
        _log.AppendLine($"Exceptions={_exceptions} Errors={_errors}");
        _log.AppendLine($"Spawned={_chkSpawned} ArenaAndAK47={_chkArenaAndAk47} PlayerRealShoot={_chkPlayerRealShoot} FlightJitter={_chkFlightJitter} CrabIK={_chkCrabIk} HitAndSquadAlert={_chkHitAndSquadAlert} DroneDamagedPlayer={_chkDroneDamagedPlayer} BuildingNoFly={_chkBuildingNoFly} ScoutCrashDeath={_chkScoutCrashDeath}");
        File.WriteAllText(ReportPath, _log.ToString());
        if (File.Exists(SentinelPath)) File.Delete(SentinelPath);
        _active = false;
        Application.logMessageReceived -= OnLog;
        int exitCode = allPass ? 0 : 1;
        EditorApplication.delayCall += () => EditorApplication.Exit(exitCode);
    }
}

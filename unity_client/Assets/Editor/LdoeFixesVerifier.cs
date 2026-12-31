using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

[InitializeOnLoad]
public static class LdoeFixesVerifier
{
    private const string SentinelPath = "/tmp/ldoe_fixes_verify.flag";
    private const string ReportPath = "/Users/nik/.gemini/antigravity/brain/d6d717cb-4834-4892-a4d6-4eeebf6854af/ios_fixes_verify_report.txt";
    private const string ShotDir = "/Users/nik/.gemini/antigravity/brain/d6d717cb-4834-4892-a4d6-4eeebf6854af";

    private static bool _active;
    private static double _startTime;
    private static double _stageTime;
    private static int _stage;
    private static bool _confirmedCustomization;
    private static readonly StringBuilder _log = new StringBuilder();
    private static int _exceptionCount;
    private static int _errorCount;

    private static object _bot1;
    private static Vector3 _bot1StartPos;
    private static double _playerStartHp;
    private static double _playerMinHp;
    private static float _bot1MaxMove;
    private static float _bot1MinDistToPlayer = 999f;

    private static object _bot2;
    private static Vector3 _bot2StartPos;
    private static float _bot2MaxMove;
    private static string _bot2LastNode = "";

    private static int _fogSampleIdx;
    private static readonly double[] FogSampleTimes = { 0.25, 0.45, 0.70, 0.95, 1.20 };
    private static Texture _firstMaskTex;
    private static Texture _firstUndistortTex;
    private static bool _fogTexPersistent = true;
    private static int _fogMinBluePixels = int.MaxValue;
    private static int _fogMaxBluePixels;
    private static int _fogMinRedPixels = int.MaxValue;

    private static bool _bunkerTested;
    private static bool _bunkerEntered;
    private static string _bunkerTargetId = "";
    private static string _bunkerLoadedLevel = "";
    private static string _coopLocationsFound = "";
    private static bool _bunkerEnteringFlagAfter = true;

    private static bool _dogPropsChecked;
    private static int _puppiesSkinCount = -1;
    private static int _dogsSkinCount = -1;
    private static bool _dogPropsValidRefs;

    private static bool _farmTested;
    private static bool _farmEntered;
    private static string _farmLoadedLevel = "";
    private static int _farmPuppyCount;
    private static int _farmExceptionsBefore;
    private static int _farmErrorsBefore;
    private static int _farmExceptionsDuring;
    private static int _farmErrorsDuring;

    private static bool _builderRoofDone;
    private static bool _builderRoofRunning;
    private static bool _builderPass;
    private static string _builderDetails = "";
    private static bool _roofPass;
    private static string _roofDetails = "";
    private static bool _enteringHomeFromMap;

    static LdoeFixesVerifier()
    {
        EditorApplication.update += OnEditorUpdate;
        EditorApplication.playModeStateChanged += OnPlayModeChanged;
    }

    [MenuItem("LDOE/Verify iOS Fixes (Fog + Bot AI + FileLogger)")]
    public static void StartVerify()
    {
        Environment.SetEnvironmentVariable("LDOE_FILE_LOG", "1");
        File.WriteAllText(SentinelPath, DateTime.UtcNow.ToString("O"));
        EditorSceneManager.OpenScene("Assets/Scenes/Start.unity", OpenSceneMode.Single);
        EditorApplication.isPlaying = true;
    }

    private static void OnPlayModeChanged(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.EnteredPlayMode && File.Exists(SentinelPath))
        {
            _active = true;
            _startTime = EditorApplication.timeSinceStartup;
            _stageTime = -1;
            _stage = 0;
            _botsDone = false;
            _fogDone = false;
            _confirmedCustomization = false;
            _exceptionCount = 0;
            _errorCount = 0;
            _bot1 = null;
            _bot2 = null;
            _bot1MaxMove = 0f;
            _bot1MinDistToPlayer = 999f;
            _bot2MaxMove = 0f;
            _bot2LastNode = "";
            _fogSampleIdx = 0;
            _firstMaskTex = null;
            _firstUndistortTex = null;
            _fogTexPersistent = true;
            _fogMinBluePixels = int.MaxValue;
            _fogMaxBluePixels = 0;
            _fogMinRedPixels = int.MaxValue;
            _bunkerTested = false;
            _bunkerEntered = false;
            _bunkerTargetId = "";
            _bunkerLoadedLevel = "";
            _coopLocationsFound = "";
            _bunkerEnteringFlagAfter = true;
            _dogPropsChecked = false;
            _puppiesSkinCount = -1;
            _dogsSkinCount = -1;
            _dogPropsValidRefs = false;
            _farmTested = false;
            _farmEntered = false;
            _farmLoadedLevel = "";
            _farmPuppyCount = 0;
            _farmExceptionsBefore = 0;
            _farmErrorsBefore = 0;
            _farmExceptionsDuring = 0;
            _farmErrorsDuring = 0;
            _builderRoofDone = false;
            _builderRoofRunning = false;
            _builderPass = false;
            _builderDetails = "";
            _roofPass = false;
            _roofDetails = "";
            _enteringHomeFromMap = false;
            _log.Clear();
            Application.logMessageReceived += OnLog;
            _log.AppendLine("[FixesVerifier] Entered PlayMode");
        }
        else if (state == PlayModeStateChange.ExitingPlayMode && _active)
        {
            Application.logMessageReceived -= OnLog;
            _active = false;
            WriteReportAndExit();
        }
    }

    private static void OnLog(string condition, string stackTrace, LogType type)
    {
        if (type == LogType.Exception)
        {
            if (stackTrace != null && stackTrace.Contains("UnityEditor.Search.SearchDatabase")) return;
            _exceptionCount++;
            _log.AppendLine("[EXC] " + condition);
            if (!string.IsNullOrEmpty(stackTrace))
            {
                int nl = stackTrace.IndexOf('\n');
                _log.AppendLine("  " + (nl >= 0 ? stackTrace.Substring(0, nl) : stackTrace));
            }
        }
        else if (type == LogType.Error)
        {
            _errorCount++;
            _log.AppendLine("[ERR] " + condition);
        }
    }

    private static object GetMember(object obj, string name)
    {
        if (obj == null) return null;
        Type t = obj.GetType();
        while (t != null)
        {
            PropertyInfo p = t.GetProperty(name, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly);
            if (p != null) return p.GetValue(obj);
            FieldInfo f = t.GetField(name, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly);
            if (f != null) return f.GetValue(obj);
            t = t.BaseType;
        }
        return null;
    }

    private static double GetHealth(object character)
    {
        object stats = GetMember(character, "Stats");
        if (stats == null) return -1;
        PropertyInfo idx = stats.GetType().GetProperty("Item", new[] { typeof(string) });
        object health = idx?.GetValue(stats, new object[] { "health" });
        if (health == null) return -1;
        MethodInfo ga = health.GetType().GetMethod("GetAmount", BindingFlags.Public | BindingFlags.Instance);
        return ga != null ? Convert.ToDouble(ga.Invoke(health, null)) : -1;
    }

    private static bool _botsDone;
    private static bool _fogDone;

    private static void OnEditorUpdate()
    {
        if (!_active || !EditorApplication.isPlaying) return;
        double elapsed = EditorApplication.timeSinceStartup - _startTime;
        if (elapsed > 150.0)
        {
            _log.AppendLine("[TIMEOUT] Aborting at 150s");
            EditorApplication.isPlaying = false;
            return;
        }

        Type gmType = Type.GetType("Assets.Core.Manager.GameManager, Client");
        object gm = gmType?.GetField("Instance", BindingFlags.Public | BindingFlags.Static)?.GetValue(null);
        if (gm == null) return;

        if (!_confirmedCustomization)
        {
            object mdmv = GetMember(GetMember(gm, "ModelView"), "ModalDialogModelView");
            if ((GetMember(mdmv, "CurrentDialogId") as string) == "customization")
            {
                object dCtrl = GetMember(mdmv, "Dialogs");
                object showing = GetMember(dCtrl, "IsDialogShowing");
                if (showing is bool b && b) return;
                _confirmedCustomization = true;
                object dlg = GetMember(dCtrl, "CurrentDialog");
                dlg?.GetType().GetMethod("OnConfirmButtonClick", BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance)?.Invoke(dlg, null);
            }
        }

        if (_builderRoofRunning) return;

        bool loadCompleted = (bool)(GetMember(gm, "LoadCompleted") ?? false);
        object gsm = GetMember(gm, "GameSceneManager");
        bool gsmLoading = gsm != null && (bool)(GetMember(gsm, "IsLoading") ?? false);
        object curScene = GetMember(gsm, "CurrentScene");
        string curSceneId = GetMember(GetMember(curScene, "View"), "Id") as string;

        if (!loadCompleted || gsmLoading || string.IsNullOrEmpty(curSceneId)) return;

        if (_stage == 0)
        {
            Type flType = Type.GetType("Assets.Core.Any.RuntimeFileLogger, Client");
            string logPath = flType?.GetProperty("LogFilePath", BindingFlags.Public | BindingFlags.Static)?.GetValue(null) as string;
            _log.AppendLine($"[STAGE 0] Ready on scene='{curSceneId}' at {elapsed:F1}s | FileLoggerPath={logPath}");
            if (curSceneId == "battle")
            {
                CheckSurvivorGeneratorContainer(gm);
                object curLoc = GetMember(GetMember(gm, "LocationsManager"), "Current");
                bool isHome = (bool)(GetMember(GetMember(curLoc, "Description"), "IsHomeBuilder") ?? false);
                if (isHome && !_builderRoofDone)
                {
                    _stage = 10;
                    _stageTime = elapsed;
                    _builderRoofRunning = true;
                    (gm as MonoBehaviour).StartCoroutine(RunHomeBuilderAndRoofCoroutine(gm));
                }
                else if (!_botsDone)
                {
                    _stage = 1;
                    _stageTime = elapsed;
                    SpawnTestBots(gm);
                }
                else
                {
                    SwitchToGlobalMap(gsm, elapsed);
                }
            }
            else if (curSceneId == "global_map")
            {
                AdvanceFromGlobalMap(gm, gsm, elapsed);
            }
        }
        else if (_stage == 10)
        {
            if (!_builderRoofRunning && _builderRoofDone)
            {
                if (!_botsDone)
                {
                    _stage = 1;
                    _stageTime = elapsed;
                    SpawnTestBots(gm);
                }
                else
                {
                    AdvanceNextAfterBattle(gsm, elapsed);
                }
            }
        }
        else if (_stage == 1)
        {
            TrackTestBots(gm);
            if (elapsed - _stageTime >= 4.0)
            {
                object pChar = GetMember(GetMember(gm, "Player"), "Character");
                double hpNow = GetHealth(pChar);
                double hpLost = _playerStartHp - _playerMinHp;
                object bot2Tp = GetMember(_bot2, "TargetPlayer");
                _log.AppendLine($"[BOT1 player_bot_easy_1] moved={_bot1MaxMove:F2}m minDist={_bot1MinDistToPlayer:F2}m playerStartHp={_playerStartHp:F0} playerMinHp={_playerMinHp:F0} hpLost={hpLost:F0} hpNow={hpNow:F0}");
                _log.AppendLine($"[BOT2 bot_gather_agr_clever] moved={_bot2MaxMove:F2}m lastNode={_bot2LastNode} targetPlayer={bot2Tp}");
                _botsDone = true;
                AdvanceNextAfterBattle(gsm, elapsed);
            }
        }
        else if (_stage == 2 && curSceneId == "global_map")
        {
            if (elapsed - _stageTime >= 0.4)
            {
                AdvanceFromGlobalMap(gm, gsm, elapsed);
            }
        }
        else if (_stage == 3)
        {
            double dt = elapsed - _stageTime;
            if (_fogSampleIdx < FogSampleTimes.Length && dt >= FogSampleTimes[_fogSampleIdx])
            {
                SampleFogTextures(_fogSampleIdx, dt);
                if (_fogSampleIdx == 0) CaptureGlobalMapShot("ios_fix_verify_fog_t1.png");
                if (_fogSampleIdx == 3) CaptureGlobalMapShot("ios_fix_verify_fog_t2.png");
                _fogSampleIdx++;
            }
            if (_fogSampleIdx >= FogSampleTimes.Length)
            {
                _fogDone = true;
                AdvanceFromGlobalMap(gm, gsm, elapsed);
            }
        }
        else if (_stage == 6)
        {
            if (curSceneId == "battle")
            {
                CheckSurvivorGeneratorContainer(gm);
                object curLoc = GetMember(GetMember(gm, "LocationsManager"), "Current");
                string locId = GetMember(GetMember(curLoc, "Description"), "Id") as string
                    ?? GetMember(curLoc, "Id") as string
                    ?? "";
                _bunkerLoadedLevel = locId;
                _bunkerEntered = !string.IsNullOrEmpty(locId);
                _log.AppendLine($"[BUNKER_ENTER] Loaded battle scene! level='{_bunkerLoadedLevel}' at {elapsed:F1}s");
                AdvanceNextAfterBattle(gsm, elapsed);
            }
            else if (elapsed - _stageTime > 12.0)
            {
                _log.AppendLine($"[BUNKER_ENTER] FAILED: still on scene='{curSceneId}' after 12s");
                _stage = 4;
                EditorApplication.isPlaying = false;
            }
        }
        else if (_stage == 7)
        {
            if (curSceneId == "battle")
            {
                if (_stageTime > 0 && elapsed - _stageTime < 1.0 && !_farmEntered)
                {
                    // Wait 1.0s after battle load for characters/puppies to spawn completely
                }
                if (!_farmEntered)
                {
                    CheckSurvivorGeneratorContainer(gm);
                    object curLoc = GetMember(GetMember(gm, "LocationsManager"), "Current");
                    string locId = GetMember(GetMember(curLoc, "Description"), "Id") as string
                        ?? GetMember(curLoc, "Id") as string
                        ?? "";
                    _farmLoadedLevel = locId;
                    _farmEntered = !string.IsNullOrEmpty(locId);
                    _stageTime = elapsed;
                    _log.AppendLine($"[FARM_01] Battle loaded level='{_farmLoadedLevel}' at {elapsed:F1}s, waiting 1.5s for character spawns...");
                }
                else if (elapsed - _stageTime >= 1.5)
                {
                    Type puppyType = Type.GetType("Assets.Core.Game.Battle.Character.PuppyController, Client");
                    if (puppyType != null)
                    {
                        _farmPuppyCount = UnityEngine.Object.FindObjectsByType(puppyType, FindObjectsSortMode.None).Length;
                    }
                    _farmExceptionsDuring = _exceptionCount - _farmExceptionsBefore;
                    _farmErrorsDuring = _errorCount - _farmErrorsBefore;
                    _log.AppendLine($"[FARM_01] Settled: level='{_farmLoadedLevel}' puppies={_farmPuppyCount} excDuring={_farmExceptionsDuring} errDuring={_farmErrorsDuring}");
                    AdvanceNextAfterBattle(gsm, elapsed);
                }
            }
            else if (elapsed - _stageTime > 20.0)
            {
                _farmExceptionsDuring = _exceptionCount - _farmExceptionsBefore;
                _farmErrorsDuring = _errorCount - _farmErrorsBefore;
                _log.AppendLine($"[FARM_01] FAILED: still on scene='{curSceneId}' after 20s");
                _stage = 4;
                EditorApplication.isPlaying = false;
            }
        }
        else if (_stage == 8)
        {
            if (curSceneId == "battle")
            {
                CheckSurvivorGeneratorContainer(gm);
                _stage = 10;
                _stageTime = elapsed;
                _builderRoofRunning = true;
                (gm as MonoBehaviour).StartCoroutine(RunHomeBuilderAndRoofCoroutine(gm));
            }
            else if (elapsed - _stageTime > 15.0)
            {
                _log.AppendLine($"[HOME_ENTER] FAILED: still on scene='{curSceneId}' after 15s");
                _stage = 4;
                EditorApplication.isPlaying = false;
            }
        }
    }

    private static void SwitchToGlobalMap(object gsm, double elapsed)
    {
        _stage = 2;
        _stageTime = elapsed;
        gsm.GetType().GetMethod("SwitchLevel", BindingFlags.Public | BindingFlags.Instance)?.Invoke(gsm, new object[] { "global_map", null });
    }

    private static void AdvanceNextAfterBattle(object gsm, double elapsed)
    {
        if (!_fogDone || !_bunkerTested || !_farmTested || !_builderRoofDone || !_botsDone)
        {
            SwitchToGlobalMap(gsm, elapsed);
        }
        else
        {
            _stage = 4;
            EditorApplication.isPlaying = false;
        }
    }

    private static void AdvanceFromGlobalMap(object gm, object gsm, double elapsed)
    {
        if (!_fogDone)
        {
            _stage = 3;
            _stageTime = elapsed;
            PositionCameraOverFogDarkZone();
            _log.AppendLine($"[STAGE 3] GlobalMap ready at {elapsed:F1}s, positioned over FogOfWarDarkZoneSwamp");
        }
        else if (!_bunkerTested)
        {
            _stage = 6;
            _stageTime = elapsed;
            TriggerBunkerAlfaEnter(gm);
        }
        else if (!_farmTested)
        {
            _stage = 7;
            _stageTime = elapsed;
            TriggerFarmEnter(gm);
        }
        else if (!_builderRoofDone || !_botsDone)
        {
            _stage = 8;
            _stageTime = elapsed;
            TriggerHomeEnter(gm);
        }
        else
        {
            _stage = 4;
            EditorApplication.isPlaying = false;
        }
    }

    private static void CheckSurvivorGeneratorContainer(object gm)
    {
        if (_dogPropsChecked) return;
        object curScene = GetMember(GetMember(gm, "GameSceneManager"), "CurrentScene");
        object sceneCtrl = GetMember(curScene, "SceneController");
        object charGen = GetMember(sceneCtrl, "CharacterGeneration");
        object container = GetMember(charGen, "GenerationContainer");
        if (container == null) return;

        IList puppies = GetMember(container, "PuppiesSkinMaterialProperties") as IList;
        IList dogs = GetMember(container, "DogsSkinMaterialProperties") as IList;
        _puppiesSkinCount = puppies != null ? puppies.Count : -1;
        _dogsSkinCount = dogs != null ? dogs.Count : -1;
        bool valid = _puppiesSkinCount == 14 && _dogsSkinCount == 14;
        if (valid)
        {
            for (int i = 0; i < 14; i++)
            {
                object p0 = puppies[i];
                object d0 = dogs[i];
                object pTex = GetMember(p0, "DogTextureAddressable");
                object pMask = GetMember(p0, "MaskTextureAddressable");
                object dTex = GetMember(d0, "DogTextureAddressable");
                object dMask = GetMember(d0, "MaskTextureAddressable");
                if (pTex == null || pMask == null || dTex == null || dMask == null)
                {
                    valid = false;
                    break;
                }
            }
        }
        _dogPropsValidRefs = valid;
        _dogPropsChecked = true;
        _log.AppendLine($"[DOG_PROPS] PuppiesSkinMaterialProperties={_puppiesSkinCount} DogsSkinMaterialProperties={_dogsSkinCount} validRefs={_dogPropsValidRefs}");
    }

    private static void TriggerFarmEnter(object gm)
    {
        _farmTested = true;
        _farmExceptionsBefore = _exceptionCount;
        _farmErrorsBefore = _errorCount;
        object movement = GetMember(GetMember(gm, "Player"), "GlobalMapMovement");
        object gmDesc = GetMember(movement, "GlobalMapDescription");
        object locsObj = GetMember(gmDesc, "Locations");
        object farmDesc = null;
        if (locsObj is IDictionary dict)
        {
            if (dict.Contains("Farm_01"))
            {
                farmDesc = dict["Farm_01"];
            }
            else
            {
                foreach (DictionaryEntry kv in dict)
                {
                    string id = kv.Key as string ?? "";
                    if (id.IndexOf("Farm", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        farmDesc = kv.Value;
                        break;
                    }
                }
            }
        }

        if (farmDesc == null)
        {
            _log.AppendLine("[FARM_01] Location 'Farm_01' not found in GlobalMapDescription.Locations");
            return;
        }

        SetGlobalMapLocationAndEnter(movement, farmDesc, "Farm_01");
    }

    private static void TriggerHomeEnter(object gm)
    {
        if (_enteringHomeFromMap) return;
        _enteringHomeFromMap = true;
        object movement = GetMember(GetMember(gm, "Player"), "GlobalMapMovement");
        object locsObj = GetMember(GetMember(movement, "GlobalMapDescription"), "Locations");
        string homeId = GetMember(movement, "HomeLocationId") as string ?? "Base_01";
        object homeDesc = (locsObj as IDictionary)?[homeId];
        if (homeDesc == null)
        {
            _log.AppendLine($"[HOME_ENTER] Home location '{homeId}' not found");
            return;
        }
        SetGlobalMapLocationAndEnter(movement, homeDesc, homeId);
    }

    private static void SetGlobalMapLocationAndEnter(object movement, object locDesc, string label)
    {
        MethodInfo setLoc = null;
        foreach (MethodInfo m in movement.GetType().GetMethods(BindingFlags.Public | BindingFlags.Instance))
        {
            if (m.Name == "SetLocation")
            {
                ParameterInfo[] ps = m.GetParameters();
                if (ps.Length == 3 && ps[1].ParameterType == typeof(int))
                {
                    setLoc = m;
                    break;
                }
            }
        }
        setLoc?.Invoke(movement, new object[] { locDesc, 0, string.Empty });

        Type gmcType = Type.GetType("Assets.Core.Game.GlobalMap.GlobalMapController, Client");
        UnityEngine.Object gmc = gmcType != null ? UnityEngine.Object.FindFirstObjectByType(gmcType) : null;
        if (gmc == null)
        {
            _log.AppendLine($"[{label}] GlobalMapController not found");
            return;
        }
        MethodInfo onEnter = gmcType.GetMethod("OnEnterLocation", BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance);
        _log.AppendLine($"[{label}] Invoking GlobalMapController.OnEnterLocation()");
        onEnter?.Invoke(gmc, null);
    }

    private static IEnumerator RunHomeBuilderAndRoofCoroutine(object gm)
    {
        yield return new WaitForSeconds(0.4f);
        CheckSurvivorGeneratorContainer(gm);

        var bDetails = new StringBuilder();
        var rDetails = new StringBuilder();
        bool builderOk = true;
        bool roofOk = true;

        Type bcType = Type.GetType("Assets.Core.Game.Battle.BattleController, Client");
        MonoBehaviour bc = UnityEngine.Object.FindFirstObjectByType(bcType) as MonoBehaviour;
        object bCtrl = GetMember(bc, "BuilderController");
        object bUi = GetMember(bc, "BattleUiController");
        object bUiCont = GetMember(bUi, "Container");
        object builderUi = GetMember(bUiCont, "BuilderUiController");
        object builderUiCont = GetMember(builderUi, "Container");
        Button closeBtn = GetMember(builderUiCont, "CloseButton") as Button;
        GameObject rootGo = GetMember(builderUiCont, "RootGo") as GameObject;
        IList tabCtrls = GetMember(builderUi, "_tabControllers") as IList;

        object fGrid = GetMember(bCtrl, "BuilderGridFurniture");
        object wGrid = GetMember(bCtrl, "BuilderGridWall");
        object fnGrid = GetMember(bCtrl, "BuilderGridFoundation");
        IDictionary fDict = GetMember(fGrid, "Grid") as IDictionary;
        IDictionary wDict = GetMember(wGrid, "Grid") as IDictionary;
        IDictionary fnDict = GetMember(fnGrid, "Grid") as IDictionary;

        object locModel = GetMember(bCtrl, "LocationModel");
        object bModel = GetMember(locModel, "BuilderModel");
        object player = GetMember(gm, "Player");
        object pChar = GetMember(bc, "Character");
        object refs = GetMember(gm, "References");
        object uiSel = GetMember(GetMember(bc, "BattleUiModelView"), "UiSelection");
        PropertyInfo uiItemProp = uiSel.GetType().GetProperty("Item");
        object uiBuilder = uiItemProp.PropertyType.GetField("Builder", BindingFlags.Public | BindingFlags.Static)?.GetValue(null);
        object uiMain = uiItemProp.PropertyType.GetField("Main", BindingFlags.Public | BindingFlags.Static)?.GetValue(null);
        object inputSm = GetMember(GetMember(GetMember(gm, "InputController"), "InputModel"), "StateMachine");
        int smStackBefore = (GetMember(inputSm, "_statesStack") as ICollection)?.Count ?? -1;

        Vector3 origPlayerPos = (Vector3)GetMember(pChar, "Position");
        IDictionary charsMap = GetMember(bc, "Characters") as IDictionary;
        object playerCtrl = charsMap != null && charsMap.Contains(pChar) ? charsMap[pChar] : null;
        Transform playerTransform = GetMember(playerCtrl, "CachedTransform") as Transform;

        // Find a clean 2x2 area of unlocked/enabled cells for our test room
        int rx = 10, rz = 10;
        MethodInfo isDisabledM = bModel.GetType().GetMethod("IsCellDisabled", new[] { typeof(int), typeof(int) });
        MethodInfo isLockedM = bModel.GetType().GetMethod("IsCellLocked", new[] { typeof(int), typeof(int) });
        for (int tx = 6; tx <= 14; tx++)
        {
            bool found = false;
            for (int tz = 6; tz <= 14; tz++)
            {
                bool ok = true;
                for (int dx = 0; dx <= 1 && ok; dx++)
                {
                    for (int dz = 0; dz <= 1 && ok; dz++)
                    {
                        int cx = tx + dx, cz = tz + dz;
                        bool dis = isDisabledM != null && (bool)isDisabledM.Invoke(bModel, new object[] { cx, cz });
                        bool lck = isLockedM != null && (bool)isLockedM.Invoke(bModel, new object[] { cx, cz });
                        if (dis || lck || fnDict.Contains((cx, cz)) || fDict.Contains((cx, cz)))
                        {
                            ok = false;
                        }
                    }
                }
                if (ok)
                {
                    rx = tx;
                    rz = tz;
                    found = true;
                    break;
                }
            }
            if (found) break;
        }

        // Build 2x2 foundations at (rx..rx+1, rz..rz+1), 4 walls around (rx, rz), and chest at (rx, rz)
        object fDesc = null;
        if (GetMember(refs, "BuilderFoundaments") is IDictionary fd)
            foreach (DictionaryEntry kv in fd) { fDesc = kv.Value; break; }
        object wDesc = null;
        if (GetMember(refs, "BuilderWalls") is IDictionary wd)
            foreach (DictionaryEntry kv in wd) { wDesc = kv.Value; break; }
        object cDesc = (GetMember(refs, "BuilderFurnitures") as IDictionary)?["furniture_chest_4"];

        MethodInfo buildFoundM = bModel.GetType().GetMethod("BuildGradeFoundation");
        MethodInfo buildFurnM = bModel.GetType().GetMethod("BuildFurniture");
        for (int dx = 0; dx <= 1; dx++)
        {
            for (int dz = 0; dz <= 1; dz++)
            {
                if (!fnDict.Contains((rx + dx, rz + dz)))
                {
                    buildFoundM.Invoke(bModel, new object[] { player, rx + dx, rz + dz, fDesc, 0, true, true });
                }
            }
        }
        yield return new WaitForSeconds(0.15f);

        // Place 4 enclosing walls around cell (rx, rz) using FoundationToWallCoords + Walls.AddItem + OnWallBuilt(ignoreBuildPrice=true)
        MethodInfo f2wM = bModel.GetType().GetMethod("FoundationToWallCoords");
        object wallsColl = GetMember(bModel, "Walls");
        MethodInfo addWallItemM = wallsColl.GetType().GetMethod("AddItem", new[] { typeof(string), wDesc.GetType().GetInterfaces()[0], typeof(int), typeof(bool) });
        if (addWallItemM == null)
        {
            foreach (MethodInfo m in wallsColl.GetType().GetMethods(BindingFlags.Public | BindingFlags.Instance))
            {
                if (m.Name == "AddItem" && m.GetParameters().Length == 4)
                {
                    addWallItemM = m;
                    break;
                }
            }
        }
        MethodInfo onWallBuiltM = bModel.GetType().GetMethod("OnWallBuilt", BindingFlags.NonPublic | BindingFlags.Instance);
        var wallCoordsList = new List<(int, int)>();
        for (int side = 0; side < 4; side++)
        {
            var wc = ((int, int))f2wM.Invoke(bModel, new object[] { rx, rz, side });
            wallCoordsList.Add(wc);
            if (!wDict.Contains(wc) && addWallItemM != null && onWallBuiltM != null)
            {
                string guid = "verify_wall_" + side + "_" + Guid.NewGuid().ToString("N").Substring(0, 6);
                string idx = addWallItemM.Invoke(wallsColl, new object[] { guid, wDesc, 0, false }) as string;
                PropertyInfo idxProp = wallsColl.GetType().GetProperty("Item", new[] { typeof(string) });
                object wallModel = idxProp.GetValue(wallsColl, new object[] { idx });
                wallModel.GetType().GetMethod("SetPosition", new[] { typeof(int), typeof(int) })?.Invoke(wallModel, new object[] { wc.Item1, wc.Item2 });
                onWallBuiltM.Invoke(bModel, new object[] { player, wc.Item1, wc.Item2, true, wallModel, idx, true });
            }
        }

        if (!fDict.Contains((rx, rz)))
        {
            buildFurnM.Invoke(bModel, new object[] { player, locModel, rx, rz, 0, cDesc, true, true });
        }
        if (!fDict.Contains((rx + 1, rz)))
        {
            buildFurnM.Invoke(bModel, new object[] { player, locModel, rx + 1, rz, 0, cDesc, true, true });
        }

        // Wait for BuilderRoofChecker job to complete
        bCtrl.GetType().GetMethod("UpdateWall", BindingFlags.Public | BindingFlags.Instance)?.Invoke(bCtrl, null);
        for (int w = 0; w < 60; w++)
        {
            yield return null;
            bool req = (bool)(GetMember(bCtrl, "_updateRoofRequest") ?? false);
            bool proc = (bool)(GetMember(bCtrl, "_updateRoofProcess") ?? false);
            IDictionary roofMap = GetMember(bCtrl, "_roof") as IDictionary;
            if (!req && !proc && roofMap != null && roofMap.Count > 0) break;
        }
        yield return new WaitForSeconds(0.15f);

        // ============================================================
        // TEST (d): Roof behavior (home initial hidden + 4-walled room auto-hide inside / restore outside)
        // ============================================================
        IDictionary roofDict = GetMember(bCtrl, "_roof") as IDictionary;
        (int, int) roomRoofKey = (rx * 2 + 1, rz * 2 + 1);
        bool roofTileExists = roofDict != null && roofDict.Contains(roomRoofKey);
        bool homeInitRoofOff = !(bool)GetMember(bCtrl, "IsRootShow") && !(bool)GetMember(bCtrl, "IsRoofVisuallyEnabled");

        Type coordsType = Type.GetType("Assets.Core.Game.Battle.Builder.BuilderCellCoords, Client");
        MethodInfo getCellPosM = fGrid.GetType().GetMethod("GetGridCellPosition");
        Vector3 insidePos = (Vector3)getCellPosM.Invoke(fGrid, new object[] { Activator.CreateInstance(coordsType, new object[] { rx, rz }) });
        Vector3 outsidePos = (Vector3)getCellPosM.Invoke(fGrid, new object[] { Activator.CreateInstance(coordsType, new object[] { Math.Max(1, rx - 2), Math.Max(1, rz - 2) }) });

        void MovePlayer(Vector3 pos)
        {
            if (playerTransform != null) playerTransform.position = pos;
            pChar.GetType().GetMethod("SetPosition", new[] { typeof(Vector3), typeof(bool), typeof(bool), typeof(bool) })?.Invoke(pChar, new object[] { pos, true, false, true });
        }

        bool IsChestRendererEnabled((int, int) key)
        {
            if (!fDict.Contains(key)) return false;
            object cont = GetMember(fDict[key], "Container");
            IList rends = GetMember(cont, "Renderers") as IList;
            return rends != null && rends.Count > 0 && rends[0] is Renderer r && r.enabled;
        }

        MovePlayer(outsidePos);
        yield return null;
        MethodInfo showRoofM = bCtrl.GetType().GetMethod("ShowRoof", BindingFlags.Public | BindingFlags.Instance);
        showRoofM.Invoke(bCtrl, new object[] { true });
        yield return null;
        yield return null;
        bool roofOnOutside = (bool)GetMember(bCtrl, "IsRoofVisuallyEnabled");
        bool chestHiddenOutside = !IsChestRendererEnabled((rx, rz));

        MovePlayer(insidePos);
        yield return null;
        yield return null;
        bool underRoofInside = (bool)bCtrl.GetType().GetMethod("IsPositionUnderRoof", BindingFlags.Public | BindingFlags.Instance).Invoke(bCtrl, new object[] { insidePos });
        bool roofHiddenInside = !(bool)GetMember(bCtrl, "IsRoofVisuallyEnabled");
        bool chestVisibleInside = IsChestRendererEnabled((rx, rz));

        MovePlayer(outsidePos);
        yield return null;
        yield return null;
        bool roofRestoredOutside = (bool)GetMember(bCtrl, "IsRoofVisuallyEnabled");
        bool chestHiddenAgainOutside = !IsChestRendererEnabled((rx, rz));

        showRoofM.Invoke(bCtrl, new object[] { false });
        yield return null;
        bool homeRestoredOff = !(bool)GetMember(bCtrl, "IsRoofVisuallyEnabled") && IsChestRendererEnabled((rx, rz));
        MovePlayer(origPlayerPos);

        roofOk = roofTileExists && homeInitRoofOff && roofOnOutside && chestHiddenOutside
            && underRoofInside && roofHiddenInside && chestVisibleInside
            && roofRestoredOutside && chestHiddenAgainOutside && homeRestoredOff;
        rDetails.Append($"tile={roofTileExists} homeInitOff={homeInitRoofOff} outOn={roofOnOutside} outChestHid={chestHiddenOutside} inUnder={underRoofInside} inHid={roofHiddenInside} inChestVis={chestVisibleInside} outRest={roofRestoredOutside} outChestHid2={chestHiddenAgainOutside} homeOff={homeRestoredOff}");
        _roofPass = roofOk;
        _roofDetails = rDetails.ToString();
        _log.AppendLine($"[ROOF_VERIFY] pass={_roofPass} | {_roofDetails}");

        // ============================================================
        // TEST (c): Builder Mode enter/exit + move/rotate chest + upgrade wall/floor + 0 transparent/invisible chests + CloseButton responsive
        // ============================================================
        uiItemProp.SetValue(uiSel, uiBuilder);
        bCtrl.GetType().GetMethod("ChangeBuilderMode")?.Invoke(bCtrl, new object[] { true });
        yield return new WaitForSeconds(0.15f);

        bool enteredMode = (bool)GetMember(bCtrl, "BuilderMode");
        bool closeBtnReady = closeBtn != null && closeBtn.gameObject.activeInHierarchy && closeBtn.interactable;

        // Verify Tab 0 actually made chests transparent (so our exit check proves restoration!)
        int transparentInTab0 = CountTransparentOrInvisibleChests(fDict, out _);

        // Switch to Tab 1 (furniture), select chest (rx, rz), test RotateBuilding WITHOUT draft (Bug #1D)
        if (tabCtrls != null && tabCtrls.Count > 1)
        {
            (GetMember(GetMember(tabCtrls[1], "Container"), "Button") as Button)?.onClick.Invoke();
            yield return null;
        }
        object chestCoords = Activator.CreateInstance(coordsType, new object[] { rx, rz });
        bCtrl.GetType().GetField("_selectCoords", BindingFlags.NonPublic | BindingFlags.Instance)?.SetValue(bCtrl, chestCoords);
        bCtrl.GetType().GetMethod("SelectStructure", BindingFlags.NonPublic | BindingFlags.Instance)?.Invoke(bCtrl, new object[] { chestCoords, fGrid });
        yield return null;

        object chestBeforeRot = fDict[(rx, rz)];
        int rotBefore = (int)GetMember(GetMember(chestBeforeRot, "Container"), "RotationIndex");
        bCtrl.GetType().GetMethod("RotateBuilding", BindingFlags.Public | BindingFlags.Instance)?.Invoke(bCtrl, null);
        yield return null;
        int rotAfter = (int)GetMember(GetMember(chestBeforeRot, "Container"), "RotationIndex");
        bool rotateNoDraftOk = rotAfter != rotBefore;

        // Test Move + Rotate chest (Bug #1A: CompleteMoving must call SetVisible(true))
        bCtrl.GetType().GetMethod("PrepareMoving", BindingFlags.Public | BindingFlags.Instance)?.Invoke(bCtrl, null);
        yield return null;
        bCtrl.GetType().GetMethod("RotateBuilding", BindingFlags.Public | BindingFlags.Instance)?.Invoke(bCtrl, null);
        object destCoords = Activator.CreateInstance(coordsType, new object[] { rx, rz + 1 });
        bCtrl.GetType().GetMethod("MoveDraft", BindingFlags.NonPublic | BindingFlags.Instance)?.Invoke(bCtrl, new object[] { destCoords });
        yield return null;
        bCtrl.GetType().GetMethod("CompleteMoving", BindingFlags.Public | BindingFlags.Instance)?.Invoke(bCtrl, null);
        yield return null;
        bool movedExists = fDict.Contains((rx, rz + 1));
        GameObject movedGo = movedExists ? GetMember(GetMember(fDict[(rx, rz + 1)], "Container"), "GameObject") as GameObject : null;
        bool movedVisible = movedGo != null && movedGo.activeSelf;

        // Switch back to Tab 0 so chests become transparent right before upgrade & exit
        if (tabCtrls != null && tabCtrls.Count > 0)
        {
            (GetMember(GetMember(tabCtrls[0], "Container"), "Button") as Button)?.onClick.Invoke();
            yield return null;
        }

        // Test UpgradeBuilding on floor (rx, rz) and wall wallCoordsList[0] (Bug #1B)
        object floorCtrlBefore = fnDict[(rx, rz)];
        object floorModel = GetMember(floorCtrlBefore, "Building");
        floorModel.GetType().GetMethod("SetGrade", BindingFlags.Public | BindingFlags.Instance)?.Invoke(floorModel, new object[] { 1 });
        bCtrl.GetType().GetMethod("UpgradeBuilding", BindingFlags.Public | BindingFlags.Instance)?.Invoke(bCtrl, new object[] { floorCtrlBefore });
        yield return null;
        object floorCtrlAfter = fnDict.Contains((rx, rz)) ? fnDict[(rx, rz)] : null;
        bool floorUpgradedOk = floorCtrlAfter != null && !ReferenceEquals(floorCtrlAfter, floorCtrlBefore);

        (int, int) firstWall = wallCoordsList[0];
        object wallCtrlBefore = wDict[firstWall];
        object wallModelObj = GetMember(wallCtrlBefore, "Building");
        wallModelObj.GetType().GetMethod("SetGrade", BindingFlags.Public | BindingFlags.Instance)?.Invoke(wallModelObj, new object[] { 1 });
        bCtrl.GetType().GetMethod("UpgradeBuilding", BindingFlags.Public | BindingFlags.Instance)?.Invoke(bCtrl, new object[] { wallCtrlBefore });
        yield return null;
        object wallCtrlAfter = wDict.Contains(firstWall) ? wDict[firstWall] : null;
        bool wallUpgradedOk = wallCtrlAfter != null && !ReferenceEquals(wallCtrlAfter, wallCtrlBefore);

        // Exit via CloseButton (verify no re-entrant double-pop and 0 transparent/invisible chests!)
        closeBtn.onClick.Invoke();
        yield return new WaitForSeconds(0.25f);

        bool exitedMode = !(bool)GetMember(bCtrl, "BuilderMode") && !rootGo.activeSelf && Equals(uiItemProp.GetValue(uiSel), uiMain);
        bool noDraftAfterExit = !(bool)GetMember(bCtrl, "HasDraft");
        int smStackAfter1 = (GetMember(inputSm, "_statesStack") as ICollection)?.Count ?? -1;
        bool smStackBalanced = smStackAfter1 == smStackBefore;
        int badChestsAfterExit = CountTransparentOrInvisibleChests(fDict, out string chestDiag);

        // Second enter/exit cycle to verify CloseButton stays responsive
        uiItemProp.SetValue(uiSel, uiBuilder);
        bCtrl.GetType().GetMethod("ChangeBuilderMode")?.Invoke(bCtrl, new object[] { true });
        yield return new WaitForSeconds(0.15f);
        bool entered2 = (bool)GetMember(bCtrl, "BuilderMode") && closeBtn.gameObject.activeInHierarchy && closeBtn.interactable;
        closeBtn.onClick.Invoke();
        yield return new WaitForSeconds(0.2f);
        bool exited2 = !(bool)GetMember(bCtrl, "BuilderMode") && !rootGo.activeSelf;
        int badChestsAfterExit2 = CountTransparentOrInvisibleChests(fDict, out _);
        int smStackAfter2 = (GetMember(inputSm, "_statesStack") as ICollection)?.Count ?? -1;

        builderOk = enteredMode && closeBtnReady && transparentInTab0 > 0
            && rotateNoDraftOk && movedExists && movedVisible
            && floorUpgradedOk && wallUpgradedOk
            && exitedMode && noDraftAfterExit && smStackBalanced
            && badChestsAfterExit == 0 && entered2 && exited2 && badChestsAfterExit2 == 0 && smStackAfter2 == smStackBefore;

        bDetails.Append($"enter={enteredMode} closeBtn={closeBtnReady} tab0Trans={transparentInTab0} rotNoDraft={rotateNoDraftOk}({rotBefore}->{rotAfter}) moveVis={movedExists}/{movedVisible} upgFloor={floorUpgradedOk} upgWall={wallUpgradedOk} exit={exitedMode} noDraft={noDraftAfterExit} smStack={smStackBefore}->{smStackAfter1}->{smStackAfter2} badChests={badChestsAfterExit}/{badChestsAfterExit2} cyc2={entered2}/{exited2}");
        if (!string.IsNullOrEmpty(chestDiag)) bDetails.Append(" diag=" + chestDiag);
        _builderPass = builderOk;
        _builderDetails = bDetails.ToString();
        _log.AppendLine($"[BUILDER_VERIFY] pass={_builderPass} | {_builderDetails}");

        _builderRoofDone = true;
        _builderRoofRunning = false;
    }

    private static int CountTransparentOrInvisibleChests(IDictionary fDict, out string diag)
    {
        int bad = 0;
        var sb = new StringBuilder();
        foreach (DictionaryEntry kv in fDict)
        {
            object ctrl = kv.Value;
            object cont = GetMember(ctrl, "Container");
            GameObject go = GetMember(cont, "GameObject") as GameObject;
            Material defMat = GetMember(cont, "DefaultMaterial") as Material;
            GameObject scheme = GetMember(cont, "SchemeObject") as GameObject;
            IList rends = GetMember(cont, "Renderers") as IList;
            bool isBad = go == null || !go.activeSelf || (scheme != null && scheme.activeSelf);
            if (!isBad && rends != null)
            {
                foreach (object ro in rends)
                {
                    if (ro is Renderer r)
                    {
                        if (!r.gameObject.activeSelf || !r.enabled || (defMat != null && r.sharedMaterial != defMat))
                        {
                            isBad = true;
                            break;
                        }
                    }
                }
            }
            if (isBad)
            {
                bad++;
                string goState = go != null ? go.activeSelf.ToString() : "null";
                string schemeState = scheme != null ? scheme.activeSelf.ToString() : "null";
                sb.Append($"{kv.Key}(go={goState},scheme={schemeState}) ");
            }
        }
        diag = sb.ToString().Trim();
        return bad;
    }

    private static void SpawnTestBots(object gm)
    {
        object loc = GetMember(GetMember(gm, "LocationsManager"), "Current");
        object player = GetMember(gm, "Player");
        object pChar = GetMember(player, "Character");
        Vector3 pPos = (Vector3)GetMember(pChar, "Position");
        _playerStartHp = GetHealth(pChar);
        _playerMinHp = _playerStartHp;

        object chars = GetMember(loc, "Characters");
        MethodInfo addAvatar = null;
        foreach (MethodInfo m in chars.GetType().GetMethods(BindingFlags.Public | BindingFlags.Instance))
        {
            if (m.Name == "AddAvatar" && m.GetParameters().Length >= 5)
            {
                addAvatar = m;
                break;
            }
        }
        if (addAvatar == null)
        {
            _log.AppendLine("[SPAWN] AddAvatar method not found");
            return;
        }

        object InvokeAddAvatar(string avatarId, Vector3 pos)
        {
            ParameterInfo[] ps = addAvatar.GetParameters();
            object[] args = new object[ps.Length];
            args[0] = avatarId;
            args[1] = pos;
            args[2] = loc;
            args[3] = player;
            args[4] = 0f;
            for (int i = 5; i < ps.Length; i++)
            {
                args[i] = ps[i].HasDefaultValue ? ps[i].DefaultValue : null;
            }
            return addAvatar.Invoke(chars, args);
        }

        void HitFromPlayer(object bot)
        {
            foreach (MethodInfo m in bot.GetType().GetMethods(BindingFlags.Public | BindingFlags.Instance))
            {
                if (m.Name == "Hit" && m.GetParameters().Length >= 8)
                {
                    ParameterInfo[] ps = m.GetParameters();
                    object[] args = new object[ps.Length];
                    args[0] = 5;
                    args[1] = pPos;
                    args[2] = null;
                    args[3] = null;
                    args[4] = 0;
                    args[5] = pChar;
                    args[6] = Enum.ToObject(ps[6].ParameterType, 1);
                    args[7] = false;
                    for (int i = 8; i < ps.Length; i++) args[i] = ps[i].HasDefaultValue ? ps[i].DefaultValue : null;
                    m.Invoke(bot, args);
                    break;
                }
            }
        }

        Vector3 spawn1 = pPos + new Vector3(5.5f, 0f, 0f);
        if (NavMesh.SamplePosition(spawn1, out NavMeshHit hit1, 6f, NavMesh.AllAreas)) spawn1 = hit1.position;
        _bot1 = InvokeAddAvatar("player_bot_easy_1", spawn1);
        _bot1.GetType().GetMethod("InitPosition")?.Invoke(_bot1, null);
        _bot1StartPos = (Vector3)GetMember(_bot1, "Position");
        HitFromPlayer(_bot1);

        Vector3 spawn2 = pPos + new Vector3(-5.5f, 0f, 0f);
        if (NavMesh.SamplePosition(spawn2, out NavMeshHit hit2, 6f, NavMesh.AllAreas)) spawn2 = hit2.position;
        _bot2 = InvokeAddAvatar("bot_new", spawn2);
        _bot2.GetType().GetMethod("SetBehaviour")?.Invoke(_bot2, new object[] { "bot_gather_agr_clever" });
        _bot2.GetType().GetMethod("InitPosition")?.Invoke(_bot2, null);
        _bot2StartPos = (Vector3)GetMember(_bot2, "Position");
        HitFromPlayer(_bot2);

        _log.AppendLine($"[SPAWN] player={pPos} bot1={_bot1StartPos} bot2={_bot2StartPos}");
    }

    private static void TrackTestBots(object gm)
    {
        object pChar = GetMember(GetMember(gm, "Player"), "Character");
        Vector3 pPos = (Vector3)GetMember(pChar, "Position");
        double hp = GetHealth(pChar);
        if (hp > 0 && hp < _playerMinHp) _playerMinHp = hp;

        if (_bot1 != null)
        {
            Vector3 b1Pos = (Vector3)GetMember(_bot1, "Position");
            float m = Vector3.Distance(b1Pos, _bot1StartPos);
            if (m > _bot1MaxMove) _bot1MaxMove = m;
            float d = Vector3.Distance(b1Pos, pPos);
            if (d < _bot1MinDistToPlayer) _bot1MinDistToPlayer = d;
        }
        if (_bot2 != null)
        {
            Vector3 b2Pos = (Vector3)GetMember(_bot2, "Position");
            float m = Vector3.Distance(b2Pos, _bot2StartPos);
            if (m > _bot2MaxMove) _bot2MaxMove = m;
            object beh = GetMember(_bot2, "Behaviour");
            string cn = GetMember(beh, "CurrentNode") as string;
            if (string.IsNullOrEmpty(cn))
            {
                object inner = GetMember(beh, "Behaviour");
                cn = GetMember(inner, "CurrentNode") as string;
            }
            if (!string.IsNullOrEmpty(cn)) _bot2LastNode = cn;
        }
    }

    private static void PositionCameraOverFogDarkZone()
    {
        GameObject swamp = GameObject.Find("FogOfWarDarkZoneSwamp");
        GameObject camSys = GameObject.Find("SceneCameraSystem");
        if (swamp != null && camSys != null)
        {
            MonoBehaviour drag = camSys.GetComponent("CameraDrag") as MonoBehaviour;
            if (drag != null) drag.enabled = false;
            Renderer r = swamp.GetComponent<Renderer>();
            Vector3 target = r != null ? r.bounds.center : swamp.transform.position;
            camSys.transform.position = new Vector3(target.x + 12f, camSys.transform.position.y, target.z);
            _log.AppendLine($"[FOG_CAM] Moved SceneCameraSystem to {camSys.transform.position} (swamp={target})");
        }
        Camera cam = GameObject.Find("SceneCamera")?.GetComponent<Camera>();
        if (cam != null)
        {
            RenderTexture warm = new RenderTexture(1280, 720, 24);
            RenderTexture prev = cam.targetTexture;
            cam.targetTexture = warm;
            cam.Render();
            cam.targetTexture = prev;
            UnityEngine.Object.DestroyImmediate(warm);
        }
    }

    private static void SampleFogTextures(int idx, double dt)
    {
        Camera cam = GameObject.Find("SceneCamera")?.GetComponent<Camera>();
        if (cam != null)
        {
            RenderTexture rt = new RenderTexture(1280, 720, 24);
            RenderTexture prev = cam.targetTexture;
            cam.targetTexture = rt;
            cam.Render();
            cam.targetTexture = prev;
            UnityEngine.Object.DestroyImmediate(rt);
        }
        Texture mask = Shader.GetGlobalTexture("_GlobalMapMask");
        Texture undistort = Shader.GetGlobalTexture("_GlobalMapMaskUndistort");
        if (_firstMaskTex == null) _firstMaskTex = mask;
        if (_firstUndistortTex == null) _firstUndistortTex = undistort;
        if (mask != _firstMaskTex || undistort != _firstUndistortTex) _fogTexPersistent = false;

        int bluePx = CountChannelPixels(undistort as RenderTexture, 2);
        int redPx = CountChannelPixels(mask as RenderTexture, 0);
        int greenPx = CountChannelPixels(mask as RenderTexture, 1);
        if (bluePx < _fogMinBluePixels) _fogMinBluePixels = bluePx;
        if (bluePx > _fogMaxBluePixels) _fogMaxBluePixels = bluePx;
        if (redPx < _fogMinRedPixels) _fogMinRedPixels = redPx;

        _log.AppendLine($"[FOG_SAMPLE {idx} t={dt:F2}s] mask={(mask != null ? mask.name : "null")}({(mask is RenderTexture m && m.IsCreated())}) undist={(undistort != null ? undistort.name : "null")}({(undistort is RenderTexture u && u.IsCreated())}) redPx={redPx} greenPx={greenPx} bluePx={bluePx}");
    }

    private static int CountChannelPixels(RenderTexture rt, int channel)
    {
        if (rt == null || !rt.IsCreated()) return -1;
        RenderTexture prev = RenderTexture.active;
        RenderTexture.active = rt;
        Texture2D tex = new Texture2D(rt.width, rt.height, TextureFormat.RGBA32, false);
        tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
        tex.Apply();
        RenderTexture.active = prev;
        Color32[] pixels = tex.GetPixels32();
        UnityEngine.Object.DestroyImmediate(tex);
        int count = 0;
        for (int i = 0; i < pixels.Length; i++)
        {
            byte v = channel == 0 ? pixels[i].r : (channel == 1 ? pixels[i].g : pixels[i].b);
            if (v > 20) count++;
        }
        return count;
    }

    private static void CaptureGlobalMapShot(string fileName)
    {
        Camera cam = GameObject.Find("SceneCamera")?.GetComponent<Camera>();
        if (cam == null) return;
        RenderTexture rt = new RenderTexture(1280, 720, 24);
        RenderTexture prevT = cam.targetTexture;
        RenderTexture prevA = RenderTexture.active;
        cam.targetTexture = rt;
        cam.Render();
        RenderTexture.active = rt;
        Texture2D tex = new Texture2D(1280, 720, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
        tex.Apply();
        cam.targetTexture = prevT;
        RenderTexture.active = prevA;
        UnityEngine.Object.DestroyImmediate(rt);
        File.WriteAllBytes(Path.Combine(ShotDir, fileName), tex.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(tex);
    }

    private static void TriggerBunkerAlfaEnter(object gm)
    {
        _bunkerTested = true;
        object movement = GetMember(GetMember(gm, "Player"), "GlobalMapMovement");
        object gmDesc = GetMember(movement, "GlobalMapDescription");
        object locsObj = GetMember(gmDesc, "Locations");
        var coopIds = new System.Collections.Generic.List<string>();
        object bunkerDesc = null;
        if (locsObj is System.Collections.IDictionary dict)
        {
            foreach (System.Collections.DictionaryEntry kv in dict)
            {
                string id = kv.Key as string ?? "";
                object desc = kv.Value;
                object adapter = GetMember(desc, "ServerLocationAdapter");
                if (adapter != null && adapter.GetType().Name.Contains("Coop"))
                {
                    coopIds.Add(id);
                    bool isBunkerAlfa = id == "Shelter_01_8"
                        || (id.IndexOf("bunker", StringComparison.OrdinalIgnoreCase) >= 0 && id.IndexOf("bravo", StringComparison.OrdinalIgnoreCase) < 0);
                    if (bunkerDesc == null || isBunkerAlfa)
                    {
                        bunkerDesc = desc;
                        _bunkerTargetId = id;
                    }
                }
            }
        }
        _coopLocationsFound = string.Join(",", coopIds);
        _log.AppendLine($"[COOP_LOCS] count={coopIds.Count} ids=[{_coopLocationsFound}] target='{_bunkerTargetId}'");
        if (bunkerDesc == null)
        {
            _log.AppendLine("[BUNKER_ENTER] No coop-adapter location found");
            return;
        }

        MethodInfo setLoc = null;
        foreach (MethodInfo m in movement.GetType().GetMethods(BindingFlags.Public | BindingFlags.Instance))
        {
            if (m.Name == "SetLocation")
            {
                ParameterInfo[] ps = m.GetParameters();
                if (ps.Length == 3 && ps[1].ParameterType == typeof(int))
                {
                    setLoc = m;
                    break;
                }
            }
        }
        setLoc?.Invoke(movement, new object[] { bunkerDesc, 0, string.Empty });

        Type gmcType = Type.GetType("Assets.Core.Game.GlobalMap.GlobalMapController, Client");
        UnityEngine.Object gmc = gmcType != null ? UnityEngine.Object.FindFirstObjectByType(gmcType) : null;
        if (gmc == null)
        {
            _log.AppendLine("[BUNKER_ENTER] GlobalMapController not found");
            return;
        }
        object pmv = GetMember(gmc, "_playerModelView");
        MethodInfo onEnter = gmcType.GetMethod("OnEnterLocation", BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance);
        _log.AppendLine($"[BUNKER_ENTER] Invoking GlobalMapController.OnEnterLocation() for '{_bunkerTargetId}'");
        onEnter?.Invoke(gmc, null);
        _bunkerEnteringFlagAfter = pmv != null && (bool)(GetMember(pmv, "IsEnteringLocation") ?? true);
        _log.AppendLine($"[BUNKER_ENTER] Post-invoke IsEnteringLocation={_bunkerEnteringFlagAfter}");
    }

    private static void WriteReportAndExit()
    {
        if (File.Exists(SentinelPath)) File.Delete(SentinelPath);
        Type flType = Type.GetType("Assets.Core.Any.RuntimeFileLogger, Client");
        flType?.GetMethod("Flush", BindingFlags.Public | BindingFlags.Static)?.Invoke(null, null);
        string logFile = flType?.GetProperty("LogFilePath", BindingFlags.Public | BindingFlags.Static)?.GetValue(null) as string;
        bool logOk = !string.IsNullOrEmpty(logFile) && File.Exists(logFile) && new FileInfo(logFile).Length > 200;

        double hpLost = _playerStartHp - _playerMinHp;
        bool bot1Pass = _bot1MaxMove > 2.0f && hpLost > 0.0;
        bool bot2Pass = _bot2MaxMove > 1.5f;
        bool fogPass = _fogDone && _fogTexPersistent && _fogMinBluePixels > 50 && _fogMinRedPixels > 50;
        bool bunkerPass = _bunkerTested && _bunkerEntered && !_bunkerEnteringFlagAfter;
        bool dogPropsPass = _dogPropsChecked && _puppiesSkinCount == 14 && _dogsSkinCount == 14 && _dogPropsValidRefs;
        bool farmPass = _farmTested && _farmEntered && _farmExceptionsDuring == 0 && _farmErrorsDuring == 0;
        bool builderPass = _builderRoofDone && _builderPass;
        bool roofPass = _builderRoofDone && _roofPass;
        bool builderLogOk = false;
        if (logOk)
        {
            using (var fs = new FileStream(logFile, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (var sr = new StreamReader(fs))
            {
                builderLogOk = sr.ReadToEnd().Contains("[BUILDER]");
            }
        }
        bool allPass = _exceptionCount == 0 && _errorCount == 0
            && bot1Pass && bot2Pass && fogPass && bunkerPass
            && dogPropsPass && farmPass && builderPass && roofPass && builderLogOk;

        _log.AppendLine("============================================================");
        _log.AppendLine($"SUMMARY: {(allPass ? "ALL_PASS" : "FAILED")}");
        _log.AppendLine($"  Exceptions={_exceptionCount} Errors={_errorCount}");
        _log.AppendLine($"  DogProps(SurvivorGeneratorContainer): pass={dogPropsPass} puppies={_puppiesSkinCount} dogs={_dogsSkinCount} validRefs={_dogPropsValidRefs}");
        _log.AppendLine($"  Farm01Load: pass={farmPass} loaded={_farmLoadedLevel} puppies={_farmPuppyCount} excDuring={_farmExceptionsDuring} errDuring={_farmErrorsDuring}");
        _log.AppendLine($"  BuilderMode: pass={builderPass} {_builderDetails}");
        _log.AppendLine($"  RoofAutoHide: pass={roofPass} {_roofDetails}");
        _log.AppendLine($"  Bot1(AttackPlayerBehaviour): pass={bot1Pass} moved={_bot1MaxMove:F2}m minDist={_bot1MinDistToPlayer:F2}m hpLost={hpLost:F0}");
        _log.AppendLine($"  Bot2(StateMachine): pass={bot2Pass} moved={_bot2MaxMove:F2}m node={_bot2LastNode}");
        _log.AppendLine($"  FogOfWar: pass={fogPass} persistent={_fogTexPersistent} bluePx=[{_fogMinBluePixels}..{_fogMaxBluePixels}] minRedPx={_fogMinRedPixels}");
        _log.AppendLine($"  BunkerEnter(CoopAdapter): pass={bunkerPass} target={_bunkerTargetId} loaded={_bunkerLoadedLevel} enteringFlagAfter={_bunkerEnteringFlagAfter} coopLocs=[{_coopLocationsFound}]");
        _log.AppendLine($"  FileLogger: pass={builderLogOk} path={logFile} bytes={(logOk ? new FileInfo(logFile).Length : 0)} hasBuilderLogs={builderLogOk}");
        File.WriteAllText(ReportPath, _log.ToString());
        Debug.Log("[FixesVerifier] " + (allPass ? "ALL_PASS" : "FAILED"));
        EditorApplication.Exit(allPass ? 0 : 1);
    }
}

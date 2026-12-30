using System;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;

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
        PropertyInfo p = t.GetProperty(name, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
        if (p != null) return p.GetValue(obj);
        FieldInfo f = t.GetField(name, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
        return f?.GetValue(obj);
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
        if (elapsed > 90.0)
        {
            _log.AppendLine("[TIMEOUT] Aborting at 90s");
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
            if (curSceneId == "battle" && !_botsDone)
            {
                _stage = 1;
                _stageTime = elapsed;
                SpawnTestBots(gm);
            }
            else if (curSceneId == "global_map" && !_fogDone)
            {
                _stage = 3;
                _stageTime = elapsed;
                PositionCameraOverFogDarkZone();
                _log.AppendLine($"[STAGE 3] GlobalMap ready at {elapsed:F1}s, positioned over FogOfWarDarkZoneSwamp");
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
                if (_fogDone)
                {
                    _stage = 4;
                    EditorApplication.isPlaying = false;
                }
                else
                {
                    _stage = 2;
                    _stageTime = elapsed;
                    gsm.GetType().GetMethod("SwitchLevel", BindingFlags.Public | BindingFlags.Instance)?.Invoke(gsm, new object[] { "global_map", null });
                }
            }
        }
        else if (_stage == 2 && curSceneId == "global_map")
        {
            _stage = 3;
            _stageTime = elapsed;
            PositionCameraOverFogDarkZone();
            _log.AppendLine($"[STAGE 3] GlobalMap ready at {elapsed:F1}s, positioned over FogOfWarDarkZoneSwamp");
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
                if (!_bunkerTested)
                {
                    _stage = 6;
                    _stageTime = elapsed;
                    TriggerBunkerAlfaEnter(gm);
                }
                else if (_botsDone)
                {
                    _stage = 4;
                    EditorApplication.isPlaying = false;
                }
                else
                {
                    _stage = 5;
                    _stageTime = elapsed;
                    gsm.GetType().GetMethod("SwitchLevel", BindingFlags.Public | BindingFlags.Instance)?.Invoke(gsm, new object[] { "battle", null });
                }
            }
        }
        else if (_stage == 6)
        {
            if (curSceneId == "battle")
            {
                object curLoc = GetMember(GetMember(gm, "LocationsManager"), "Current");
                string locId = GetMember(GetMember(curLoc, "Description"), "Id") as string
                    ?? GetMember(curLoc, "Id") as string
                    ?? "";
                _bunkerLoadedLevel = locId;
                _bunkerEntered = !string.IsNullOrEmpty(locId);
                _log.AppendLine($"[BUNKER_ENTER] Loaded battle scene! level='{_bunkerLoadedLevel}' at {elapsed:F1}s");
                if (!_botsDone)
                {
                    _stage = 1;
                    _stageTime = elapsed;
                    SpawnTestBots(gm);
                }
                else
                {
                    _stage = 4;
                    EditorApplication.isPlaying = false;
                }
            }
            else if (elapsed - _stageTime > 12.0)
            {
                _log.AppendLine($"[BUNKER_ENTER] FAILED: still on scene='{curSceneId}' after 12s");
                _stage = 4;
                EditorApplication.isPlaying = false;
            }
        }
        else if (_stage == 5 && curSceneId == "battle")
        {
            _stage = 1;
            _stageTime = elapsed;
            SpawnTestBots(gm);
        }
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
        bool fogPass = _fogTexPersistent && _fogMinBluePixels > 50 && _fogMinRedPixels > 50;
        bool bunkerPass = _bunkerTested && _bunkerEntered && !_bunkerEnteringFlagAfter;
        bool allPass = _exceptionCount == 0 && _errorCount == 0 && bot1Pass && bot2Pass && fogPass && bunkerPass && logOk;

        _log.AppendLine("============================================================");
        _log.AppendLine($"SUMMARY: {(allPass ? "ALL_PASS" : "FAILED")}");
        _log.AppendLine($"  Exceptions={_exceptionCount} Errors={_errorCount}");
        _log.AppendLine($"  Bot1(AttackPlayerBehaviour): pass={bot1Pass} moved={_bot1MaxMove:F2}m minDist={_bot1MinDistToPlayer:F2}m hpLost={hpLost:F0}");
        _log.AppendLine($"  Bot2(StateMachine): pass={bot2Pass} moved={_bot2MaxMove:F2}m node={_bot2LastNode}");
        _log.AppendLine($"  FogOfWar: pass={fogPass} persistent={_fogTexPersistent} bluePx=[{_fogMinBluePixels}..{_fogMaxBluePixels}] minRedPx={_fogMinRedPixels}");
        _log.AppendLine($"  BunkerEnter(CoopAdapter): pass={bunkerPass} target={_bunkerTargetId} loaded={_bunkerLoadedLevel} enteringFlagAfter={_bunkerEnteringFlagAfter} coopLocs=[{_coopLocationsFound}]");
        _log.AppendLine($"  FileLogger: pass={logOk} path={logFile} bytes={(logOk ? new FileInfo(logFile).Length : 0)}");
        File.WriteAllText(ReportPath, _log.ToString());
        Debug.Log("[FixesVerifier] " + (allPass ? "ALL_PASS" : "FAILED"));
        EditorApplication.Exit(allPass ? 0 : 1);
    }
}

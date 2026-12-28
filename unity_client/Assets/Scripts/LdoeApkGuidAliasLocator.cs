using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.ResourceManagement.ResourceLocations;

public sealed class LdoeApkGuidAliasLocator : IResourceLocator
{
    private static LdoeApkGuidAliasLocator _instance;
    private readonly Dictionary<string, string> _guidToAddress;
    private bool _inLocate;

    public string LocatorId => "LdoeApkGuidAliasLocator";
    public IEnumerable<object> Keys => _guidToAddress.Keys;
#if !ENABLE_JSON_CATALOG
    public IEnumerable<IResourceLocation> AllLocations => Array.Empty<IResourceLocation>();
#endif

    private LdoeApkGuidAliasLocator(Dictionary<string, string> map)
    {
        _guidToAddress = map;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        EnsureRegistered();
        var initOp = Addressables.InitializeAsync();
        initOp.Completed += _ => EnsureRegistered();
        TryAttachDiagShotRunner();
    }

    private static void TryAttachDiagShotRunner()
    {
        string[] args = Environment.GetCommandLineArgs();
        for (int i = 0; i < args.Length - 1; i++)
        {
            if (args[i] == "-ldoe-diag-shot" || args[i] == "-ldoe-diag-e2e" || args[i] == "-ldoe-diag-gameplay")
            {
                GameObject go = new GameObject("_LdoeDiagShotRunner");
                UnityEngine.Object.DontDestroyOnLoad(go);
                LdoeDiagShotRunner runner = go.AddComponent<LdoeDiagShotRunner>();
                runner.Prefix = args[i + 1];
                runner.FullE2E = args[i] == "-ldoe-diag-e2e";
                runner.GameplayDiag = args[i] == "-ldoe-diag-gameplay";
                break;
            }
        }
    }

    public static void EnsureRegistered()
    {
        if (_instance == null)
        {
            TextAsset asset = Resources.Load<TextAsset>("apk_guid_aliases");
            if (asset == null)
            {
                return;
            }

            Dictionary<string, string> map = new Dictionary<string, string>(25000, StringComparer.OrdinalIgnoreCase);
            using (StringReader reader = new StringReader(asset.text))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    int tab = line.IndexOf('\t');
                    if (tab > 0 && tab + 1 < line.Length)
                    {
                        string guid = line.Substring(0, tab);
                        string addr = line.Substring(tab + 1);
                        if (!map.ContainsKey(guid))
                        {
                            map[guid] = addr;
                        }
                    }
                }
            }

            _instance = new LdoeApkGuidAliasLocator(map);
        }

        foreach (IResourceLocator loc in Addressables.ResourceLocators)
        {
            if (ReferenceEquals(loc, _instance))
            {
                return;
            }
        }

        Addressables.AddResourceLocator(_instance);
    }

    public bool Locate(object key, Type type, out IList<IResourceLocation> locations)
    {
        locations = null;
        if (_inLocate || !(key is string keyStr) || keyStr.Length < 32)
        {
            return false;
        }

        string lookupGuid = keyStr;
        string subSuffix = null;
        int bracket = keyStr.IndexOf('[');
        if (bracket == 32)
        {
            lookupGuid = keyStr.Substring(0, 32);
            subSuffix = keyStr.Substring(32);
        }
        else if (keyStr.Length != 32)
        {
            return false;
        }

        if (!_guidToAddress.TryGetValue(lookupGuid, out string targetAddress))
        {
            return false;
        }

        string mappedKey = subSuffix != null ? targetAddress + subSuffix : targetAddress;
        _inLocate = true;
        try
        {
            foreach (IResourceLocator locator in Addressables.ResourceLocators)
            {
                if (ReferenceEquals(locator, this))
                {
                    continue;
                }

                if (locator.Locate(mappedKey, type, out locations) && locations != null && locations.Count > 0)
                {
                    return true;
                }
            }
        }
        finally
        {
            _inLocate = false;
        }

        return false;
    }
}

public sealed class LdoeDiagShotRunner : MonoBehaviour
{
    public string Prefix;
    public bool FullE2E;
    public bool GameplayDiag;
    private readonly List<float> _frameTimes = new List<float>(256);
    private int _gc0Start;
    private long _memStart;
    private int _step;
    private float _start;
    private float _stepTime;
    private bool _confirmedCust;
    private int _exceptions;
    private int _errors;

    private void Awake()
    {
        _start = Time.realtimeSinceStartup;
        Application.logMessageReceived += OnLog;
    }

    private void OnDestroy()
    {
        Application.logMessageReceived -= OnLog;
    }

    private void OnLog(string cond, string stack, LogType type)
    {
        if (type == LogType.Exception)
        {
            _exceptions++;
            Debug.Log("[E2E_EX] " + cond);
        }
        else if (type == LogType.Error)
        {
            _errors++;
            Debug.Log("[E2E_ERR] " + cond);
        }
    }

    private static object GetMember(object obj, string name)
    {
        if (obj == null) return null;
        var flags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.DeclaredOnly;
        for (Type t = obj.GetType(); t != null; t = t.BaseType)
        {
            var p = t.GetProperty(name, flags);
            if (p != null) return p.GetValue(obj);
            var f = t.GetField(name, flags);
            if (f != null) return f.GetValue(obj);
        }
        return null;
    }

    private static void ShowDialog(object gm, string dialogId)
    {
        object dmv = GetMember(GetMember(gm, "ModelView"), "DialogsModel");
        Type dpType = Type.GetType("Assets.Core.Manager.ModelViews.DialogParams, Client");
        object dp = Activator.CreateInstance(dpType, new object[] { dialogId, null });
        dmv.GetType().GetMethod("ShowDialogAsync")?.Invoke(dmv, new object[] { dp, false });
    }

    private static void ShowOverlay(object gm, string dialogId)
    {
        object dmv = GetMember(GetMember(gm, "ModelView"), "DialogsModel");
        Type dpType = Type.GetType("Assets.Core.Manager.ModelViews.DialogParams, Client");
        object dp = Activator.CreateInstance(dpType, new object[] { dialogId, null });
        dmv.GetType().GetMethod("ShowOverlayDialog")?.Invoke(dmv, new object[] { dp });
    }

    private static void HideDialogs(object gm)
    {
        object dmv = GetMember(GetMember(gm, "ModelView"), "DialogsModel");
        dmv?.GetType().GetMethod("HideDialog")?.Invoke(dmv, null);
        dmv?.GetType().GetMethod("HideAllOverlayDialogs")?.Invoke(dmv, new object[] { true });
    }

    private void Shot(string suffix)
    {
        string path = Prefix + "_" + suffix + ".png";
        ScreenCapture.CaptureScreenshot(path);
        Debug.Log("[LdoeDiagShot] Captured " + suffix + " at " + (Time.realtimeSinceStartup - _start).ToString("F1") + "s");
    }

    private void Update()
    {
        float t = Time.realtimeSinceStartup - _start;
        if (!FullE2E && !GameplayDiag)
        {
            if (_step == 0 && t >= 2.5f) { _step = 1; Shot("01_loading"); }
            else if (_step == 1 && t >= 19.0f) { _step = 2; Shot("02_main"); }
            else if (_step == 2 && t >= 27.0f) { _step = 3; Shot("03_late"); }
            return;
        }

        if (GameplayDiag)
        {
            RunGameplayDiag(t);
            return;
        }

        if (_step == 0 && t >= 2.5f)
        {
            _step = 1;
            Shot("01_loading");
        }

        Type gmType = Type.GetType("Assets.Core.Manager.GameManager, Client");
        object gm = gmType?.GetField("Instance", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static)?.GetValue(null);
        if (gm == null) return;

        if (!_confirmedCust)
        {
            object mdmv = GetMember(GetMember(gm, "ModelView"), "ModalDialogModelView");
            string mdId = GetMember(mdmv, "CurrentDialogId") as string;
            if (mdId == "customization")
            {
                object dCtrl = GetMember(mdmv, "Dialogs");
                object isShowing = GetMember(dCtrl, "IsDialogShowing");
                if (isShowing is bool b && !b)
                {
                    if (_step < 2)
                    {
                        _step = 2;
                        _stepTime = t;
                        Shot("02_customization");
                    }
                    else if (t - _stepTime >= 1.2f)
                    {
                        _confirmedCust = true;
                        object curDlg = GetMember(dCtrl, "CurrentDialog");
                        var flags = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance;
                        curDlg?.GetType().GetMethod("OnConfirmButtonClick", flags)?.Invoke(curDlg, null);
                        Debug.Log("[E2E] Confirmed CustomizationDialog at " + t.ToString("F1") + "s");
                    }
                }
            }
        }

        object gsm = GetMember(gm, "GameSceneManager");
        bool loading = gsm != null && (bool)(GetMember(gsm, "IsLoading") ?? false);
        object curScene = GetMember(gsm, "CurrentScene");
        string sceneId = GetMember(GetMember(curScene, "View"), "Id") as string;

        if (_step <= 2 && sceneId == "battle" && !loading)
        {
            _step = 3;
            _stepTime = t;
            Debug.Log("[E2E] Base_01 ready at " + t.ToString("F1") + "s");
        }
        else if (_step == 3 && t - _stepTime >= 2.5f)
        {
            _step = 31;
            _stepTime = t;
            Shot("03_base01_hud");
        }
        else if (_step == 31 && t - _stepTime >= 0.3f)
        {
            _step = 4;
            _stepTime = t;
            ShowDialog(gm, "stats");
        }
        else if (_step == 4 && t - _stepTime >= 1.8f)
        {
            _step = 41;
            _stepTime = t;
            Shot("04_inventory");
        }
        else if (_step == 41 && t - _stepTime >= 0.3f)
        {
            _step = 5;
            _stepTime = t;
            HideDialogs(gm);
            ShowDialog(gm, "craft");
        }
        else if (_step == 5 && t - _stepTime >= 1.8f)
        {
            _step = 51;
            _stepTime = t;
            Shot("05_craft");
        }
        else if (_step == 51 && t - _stepTime >= 0.3f)
        {
            _step = 6;
            _stepTime = t;
            HideDialogs(gm);
            ShowOverlay(gm, "new_trophy_road_dialog");
        }
        else if (_step == 6 && t - _stepTime >= 2.2f)
        {
            _step = 61;
            _stepTime = t;
            Shot("06_survivor_path");
        }
        else if (_step == 61 && t - _stepTime >= 0.3f)
        {
            _step = 7;
            _stepTime = t;
            HideDialogs(gm);
            ShowDialog(gm, "acts_and_bunkers_dialog");
        }
        else if (_step == 7 && t - _stepTime >= 2.0f)
        {
            _step = 71;
            _stepTime = t;
            Shot("07_acts_bunkers");
        }
        else if (_step == 71 && t - _stepTime >= 0.3f)
        {
            _step = 8;
            _stepTime = t;
            HideDialogs(gm);
            gsm.GetType().GetMethod("SwitchLevel")?.Invoke(gsm, new object[] { "global_map", null });
            Debug.Log("[E2E] Switching to global_map at " + t.ToString("F1") + "s");
        }
        else if (_step == 8 && sceneId == "global_map" && !loading && t - _stepTime >= 4.0f)
        {
            _step = 81;
            _stepTime = t;
            Shot("08_globalmap");
        }
        else if (_step == 81 && t - _stepTime >= 0.3f)
        {
            _step = 9;
            _stepTime = t;
            object gmCtrl = curScene.GetType().GetMethod("GetSceneController")?.Invoke(curScene, null);
            gmCtrl?.GetType().GetMethod("TrySelectLocation")?.Invoke(gmCtrl, new object[] { "home" });
            Debug.Log("[E2E] Selected 'home' on GlobalMap at " + t.ToString("F1") + "s");
        }
        else if (_step == 9 && t - _stepTime >= 2.0f)
        {
            _step = 91;
            _stepTime = t;
            Shot("09_globalmap_goto");
        }
        else if (_step == 91 && t - _stepTime >= 0.3f)
        {
            _step = 10;
            _stepTime = t;
            gsm.GetType().GetMethod("SwitchLevel")?.Invoke(gsm, new object[] { "battle", null });
            Debug.Log("[E2E] Returning to battle at " + t.ToString("F1") + "s");
        }
        else if (_step == 10 && sceneId == "battle" && !loading && t - _stepTime >= 4.0f)
        {
            _step = 11;
            _stepTime = t;
            Shot("10_base01_returned");
            Debug.Log($"[E2E_DONE] Complete at {t:F1}s! exceptions={_exceptions}, errors={_errors}");
        }
        else if (_step == 11 && t - _stepTime >= 1.0f)
        {
            _step = 12;
            Application.Quit(0);
        }
    }

    private bool _capturedLoading;

    private void RunGameplayDiag(float t)
    {
        if (!_capturedLoading && _step == 0 && t >= 4.0f)
        {
            _capturedLoading = true;
            Shot("gdiag_loading");
        }

        Type gmType = Type.GetType("Assets.Core.Manager.GameManager, Client");
        object gm = gmType?.GetField("Instance", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static)?.GetValue(null);
        if (gm == null) return;

        if (!_confirmedCust)
        {
            object mdmv = GetMember(GetMember(gm, "ModelView"), "ModalDialogModelView");
            string mdId = GetMember(mdmv, "CurrentDialogId") as string;
            if (mdId == "customization")
            {
                object dCtrl = GetMember(mdmv, "Dialogs");
                object isShowing = GetMember(dCtrl, "IsDialogShowing");
                if (isShowing is bool b && !b)
                {
                    _confirmedCust = true;
                    object curDlg = GetMember(dCtrl, "CurrentDialog");
                    var flags = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance;
                    curDlg?.GetType().GetMethod("OnConfirmButtonClick", flags)?.Invoke(curDlg, null);
                    Debug.Log("[GDIAG] Confirmed CustomizationDialog at " + t.ToString("F1") + "s");
                }
            }
        }

        object gsm = GetMember(gm, "GameSceneManager");
        bool loading = gsm != null && (bool)(GetMember(gsm, "IsLoading") ?? false);
        object curScene = GetMember(gsm, "CurrentScene");
        string sceneId = GetMember(GetMember(curScene, "View"), "Id") as string;

        if (_step == 0 && sceneId == "battle" && !loading)
        {
            _step = 1;
            _stepTime = t;
            Debug.Log($"[GDIAG] Base_01 ready at {t:F1}s | targetFPS={Application.targetFrameRate} vSync={QualitySettings.vSyncCount} qual={QualitySettings.GetQualityLevel()}({QualitySettings.names[QualitySettings.GetQualityLevel()]}) screen={Screen.width}x{Screen.height} dpi={Screen.dpi}");
        }
        else if (_step == 1 && t - _stepTime >= 9.5f)
        {
            _step = 2;
            _stepTime = t;
            _frameTimes.Clear();
            _gc0Start = GC.CollectionCount(0);
            _memStart = GC.GetTotalMemory(false);
            foreach (Camera cam in Camera.allCameras)
            {
                Debug.Log($"[GDIAG_CAM_STEADY] {cam.name} enabled={cam.enabled} {cam.pixelWidth}x{cam.pixelHeight} depth={cam.depth} target={cam.targetTexture}");
            }
        }
        else if (_step == 2)
        {
            _frameTimes.Add(Time.unscaledDeltaTime * 1000f);
            if (t - _stepTime >= 3.0f)
            {
                _step = 3;
                _stepTime = t;
                _frameTimes.Sort();
                float sum = 0f;
                for (int i = 0; i < _frameTimes.Count; i++) sum += _frameTimes[i];
                float avg = _frameTimes.Count > 0 ? sum / _frameTimes.Count : 0f;
                float p50 = _frameTimes.Count > 0 ? _frameTimes[_frameTimes.Count / 2] : 0f;
                float p95 = _frameTimes.Count > 0 ? _frameTimes[(int)(_frameTimes.Count * 0.95f)] : 0f;
                float max = _frameTimes.Count > 0 ? _frameTimes[_frameTimes.Count - 1] : 0f;
                int gc0 = GC.CollectionCount(0) - _gc0Start;
                long memKb = (GC.GetTotalMemory(false) - _memStart) / 1024;
                Debug.Log($"[GDIAG_PERF] frames={_frameTimes.Count} fps={(avg > 0 ? 1000f / avg : 0):F1} avg={avg:F2}ms p50={p50:F2}ms p95={p95:F2}ms max={max:F2}ms gc0={gc0} memDeltaKB={memKb} targetFPS={Application.targetFrameRate} screen={Screen.width}x{Screen.height}");

                object sc = curScene.GetType().GetMethod("GetSceneController")?.Invoke(curScene, null);
                object player = GetMember(gm, "Player");
                object ch = GetMember(player, "Character");
                string activeStates = DumpActiveStates(ch);
                var prefsType = Type.GetType("Utils.LdoePlayerPrefs, Utils");
                object savedFps = prefsType?.GetMethod("GetInt", new[] { typeof(string), typeof(int) })?.Invoke(null, new object[] { "fps", -99 });
                Debug.Log($"[GDIAG_CHAR] activeStates=[{activeStates}] weapon={GetMember(GetMember(ch, "Weapon"), "Id")} isWeaponAct={GetMember(ch, "IsWeaponActivated")} enemyTarget={GetMember(GetMember(ch, "EnemyTarget"), "Item")} prefFps={savedFps}");

                var atkCtrlType = Type.GetType("Assets.Core.Game.Battle.Gui.MainUI.Buttons.AttackController, Client");
                var atkCtrl = UnityEngine.Object.FindFirstObjectByType(atkCtrlType);
                if (atkCtrl != null)
                {
                    object enList = GetMember(atkCtrl, "EnableStatusListener");
                    Debug.Log($"[GDIAG_ATK_EMPTY] IsEnable={GetMember(atkCtrl, "IsEnable")} enList.Enabled={GetMember(enList, "Enabled")} nextAtkBefore={GetMember(ch, "NextAttackTs")}");
                    var flags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
                    atkCtrl.GetType().GetMethod("OnPointerDown", flags)?.Invoke(atkCtrl, new object[] { null });
                }
            }
        }
        else if (_step == 3 && t - _stepTime >= 0.8f)
        {
            _step = 4;
            _stepTime = t;
            object sc = curScene.GetType().GetMethod("GetSceneController")?.Invoke(curScene, null);
            object ch = GetMember(GetMember(gm, "Player"), "Character");
            Debug.Log($"[GDIAG_ATK_EMPTY_AFTER] nextAtkAfter={GetMember(ch, "NextAttackTs")} activeStates=[{DumpActiveStates(ch)}]");
            var atkCtrlType = Type.GetType("Assets.Core.Game.Battle.Gui.MainUI.Buttons.AttackController, Client");
            var atkCtrl = UnityEngine.Object.FindFirstObjectByType(atkCtrlType);
            var flags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
            atkCtrl?.GetType().GetMethod("OnPointerUp", flags)?.Invoke(atkCtrl, new object[] { null });

            // Log all characters on Base_01 and pick a targetable live enemy (prefer weak_zombie_event_tutorial or any non-hidden zombie/deer)
            object loc = GetMember(sc, "Location");
            var chars = GetMember(loc, "Characters") as System.Collections.IEnumerable;
            object zombie = null;
            if (chars != null)
            {
                foreach (object c in chars)
                {
                    if (c == ch) continue;
                    string avId = GetMember(GetMember(c, "AvatarDescription"), "Id") as string;
                    bool isDead = (bool)(GetMember(c, "IsDead") ?? true);
                    string st = DumpActiveStates(c);
                    Vector3 cp = (Vector3)GetMember(c, "Position");
                    Debug.Log($"[GDIAG_LOC_CHAR] id={avId} dead={isDead} pos={cp} hp={GetStatValue(c, "health")} states=[{st}]");
                    if (!isDead && avId != null && avId != "dissolve_observer" && !st.Contains("hidden"))
                    {
                        if (zombie == null || avId.Contains("zombie"))
                        {
                            zombie = c;
                        }
                    }
                }
            }
            if (zombie != null)
            {
                _diagZombie = zombie;
                Vector3 zPos = (Vector3)GetMember(zombie, "Position");
                Vector3 targetPos = zPos + new Vector3(0.75f, 0f, 0f);
                var setPos = ch.GetType().GetMethod("SetPosition", new[] { typeof(Vector3), typeof(bool), typeof(bool), typeof(bool) });
                setPos?.Invoke(ch, new object[] { targetPos, true, true, true });
                object charsMap = GetMember(sc, "Characters");
                object battleChar = charsMap?.GetType().GetProperty("Item")?.GetValue(charsMap, new object[] { ch });
                Component comp = battleChar as Component;
                if (comp != null)
                {
                    var agent = comp.GetComponent<UnityEngine.AI.NavMeshAgent>();
                    if (agent != null && agent.enabled) agent.Warp(targetPos);
                    comp.transform.position = targetPos;
                }
                object hpStat = GetStatValue(zombie, "health");
                Debug.Log($"[GDIAG_ZOMBIE_SETUP] zombie={GetMember(GetMember(zombie, "AvatarDescription"), "Id")} zPos={zPos} playerPos={GetMember(ch, "Position")} hpBefore={hpStat}");
            }
            else
            {
                Debug.Log("[GDIAG_ZOMBIE_SETUP] NO LIVE ZOMBIE FOUND!");
            }
        }
        else if (_step == 4 && t - _stepTime >= 0.8f)
        {
            _step = 5;
            _stepTime = t;
            object ch = GetMember(GetMember(gm, "Player"), "Character");
            object enemyTarget = GetMember(GetMember(ch, "EnemyTarget"), "Item");
            Debug.Log($"[GDIAG_ZOMBIE_ATK] enemyTarget={enemyTarget} curTarget={GetMember(GetMember(ch, "CurrentTarget"), "Item")} hpBeforeHit={GetStatValue(_diagZombie, "health")}");
            var atkCtrlType = Type.GetType("Assets.Core.Game.Battle.Gui.MainUI.Buttons.AttackController, Client");
            var atkCtrl = UnityEngine.Object.FindFirstObjectByType(atkCtrlType);
            var flags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
            atkCtrl?.GetType().GetMethod("OnPointerDown", flags)?.Invoke(atkCtrl, new object[] { null });
        }
        else if (_step == 5 && t - _stepTime >= 1.2f)
        {
            _step = 6;
            _stepTime = t;
            var atkCtrlType = Type.GetType("Assets.Core.Game.Battle.Gui.MainUI.Buttons.AttackController, Client");
            var atkCtrl = UnityEngine.Object.FindFirstObjectByType(atkCtrlType);
            var flags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
            atkCtrl?.GetType().GetMethod("OnPointerUp", flags)?.Invoke(atkCtrl, new object[] { null });
            Debug.Log($"[GDIAG_ZOMBIE_AFTER] hpAfterHit={GetStatValue(_diagZombie, "health")} isDead={GetMember(_diagZombie, "IsDead")}");
            Shot("gdiag_combat");
        }
        else if (_step == 6 && t - _stepTime >= 0.4f)
        {
            _step = 7;
            _stepTime = t;
            object sc = curScene.GetType().GetMethod("GetSceneController")?.Invoke(curScene, null);
            object uiCtrl = GetMember(sc, "InventoryUiController");
            uiCtrl?.GetType().GetMethod("HideWithBackpack", Type.EmptyTypes)?.Invoke(uiCtrl, null);
            ShowDialog(gm, "stats");
        }
        else if (_step == 7 && t - _stepTime >= 1.2f)
        {
            _step = 8;
            _stepTime = t;
            object sc = curScene.GetType().GetMethod("GetSceneController")?.Invoke(curScene, null);
            object uiCtrl = GetMember(sc, "InventoryUiController");
            object container = GetMember(uiCtrl, "Container");
            object bp = GetMember(container, "BackpackSlotsController");
            GameObject bpRoot = GetMember(GetMember(bp, "Container"), "Root") as GameObject;
            Debug.Log($"[GDIAG_INV] After HideWithBackpack -> StatsDialog: BackpackRoot.activeSelf={bpRoot?.activeSelf} activeInHierarchy={bpRoot?.activeInHierarchy}");
            Shot("gdiag_inv_after_hide");
        }
        else if (_step == 8 && t - _stepTime >= 0.4f)
        {
            _step = 9;
            _stepTime = t;
            ShowDialog(gm, "character_effects");
        }
        else if (_step == 9 && t - _stepTime >= 1.2f)
        {
            _step = 10;
            _stepTime = t;
            Shot("gdiag_perks");
            HideDialogs(gm);
            ShowOverlay(gm, "new_trophy_road_dialog");
        }
        else if (_step == 10 && t - _stepTime >= 2.0f)
        {
            _step = 11;
            _stepTime = t;
            // Inspect live NewTrophyRoadDialogContainer via UIDocument root
            var docs = UnityEngine.Object.FindObjectsByType<UnityEngine.UIElements.UIDocument>(FindObjectsSortMode.None);
            foreach (var doc in docs)
            {
                if (doc == null || doc.rootVisualElement == null) continue;
                var trType = Type.GetType("Assets.Core.Game.Dialogs.NewTrophyRoadDialogContainer, Client");
                if (trType == null) continue;
                foreach (var ve in UnityEngine.UIElements.UQueryExtensions.Query<UnityEngine.UIElements.VisualElement>(doc.rootVisualElement).ToList())
                {
                    if (trType.IsInstanceOfType(ve))
                    {
                        object tabs = GetMember(ve, "Tabs");
                        object band = GetMember(ve, "ContentBand");
                        object vp = GetMember(ve, "ContentViewport");
                        object tabTpl = GetMember(ve, "TabTemplate");
                        object chTpl = GetMember(ve, "ChapterTemplate");
                        var tabsVe = tabs as UnityEngine.UIElements.VisualElement;
                        var bandVe = band as UnityEngine.UIElements.VisualElement;
                        var vpSv = vp as UnityEngine.UIElements.ScrollView;
                        Debug.Log($"[GDIAG_TROPHY] found! tabTpl={(tabTpl != null)} chTpl={(chTpl != null)} tabsKids={tabsVe?.childCount} tabsLayout={tabsVe?.layout} tabsDisp={tabsVe?.resolvedStyle.display} tabsOp={tabsVe?.resolvedStyle.opacity} bandLayout={bandVe?.layout} vpLayout={vpSv?.contentViewport.layout} vpKids={vpSv?.contentContainer.childCount} selfLayout={ve.layout} sheets={ve.styleSheets.count}");
                        if (tabsVe != null)
                        {
                            for (int ti = 0; ti < tabsVe.childCount; ti++)
                            {
                                var tk = tabsVe[ti];
                                var lbl = UnityEngine.UIElements.UQueryExtensions.Q<UnityEngine.UIElements.Label>(tk, "tab-text");
                                var fa = lbl?.resolvedStyle.unityFontDefinition.fontAsset;
                                var at = fa?.atlasTexture as Texture2D;
                                Debug.Log($"[GDIAG_TROPHY_TAB] [{ti}] type={tk.GetType().Name} layout={tk.layout} world={tk.worldBound} disp={tk.resolvedStyle.display} vis={tk.resolvedStyle.visibility} op={tk.resolvedStyle.opacity} bg={tk.resolvedStyle.backgroundImage} text='{lbl?.text}' font={fa?.name} atlasFmt={(at != null ? at.format.ToString() : "null")} lblLayout={lbl?.layout} classes={string.Join(",", tk.GetClasses())}");
                            }
                        }
                        if (vpSv != null)
                        {
                            for (int ci = 0; ci < vpSv.contentContainer.childCount; ci++)
                            {
                                var ck = vpSv.contentContainer[ci];
                                Debug.Log($"[GDIAG_TROPHY_CH] [{ci}] type={ck.GetType().Name} name={ck.name} layout={ck.layout} world={ck.worldBound} disp={ck.resolvedStyle.display} op={ck.resolvedStyle.opacity} kids={ck.childCount}");
                            }
                        }
                    }
                }
            }
            Shot("gdiag_trophy_road");
        }
        else if (_step == 11 && t - _stepTime >= 0.4f)
        {
            _step = 12;
            _stepTime = t;
            HideDialogs(gm);
            ShowOverlay(gm, "daily_login");
        }
        else if (_step == 12 && t - _stepTime >= 1.5f)
        {
            _step = 13;
            _stepTime = t;
            Shot("gdiag_daily_login");
        }
        else if (_step == 13 && t - _stepTime >= 0.3f)
        {
            _step = 14;
            Debug.Log($"[GDIAG_DONE] exceptions={_exceptions} errors={_errors}");
            Application.Quit(0);
        }
    }

    private object _diagZombie;

    private static string DumpActiveStates(object ch)
    {
        if (ch == null) return "";
        object statesObj = GetMember(ch, "States");
        object statesDict = GetMember(statesObj, "_states") ?? statesObj;
        string activeStates = "";
        if (statesDict is System.Collections.IEnumerable stEnum)
        {
            foreach (object kv in stEnum)
            {
                object k = GetMember(kv, "Key");
                object v = GetMember(kv, "Value");
                object act = GetMember(v, "Activated");
                if (act is bool ab && ab) activeStates += k + ",";
            }
        }
        return activeStates;
    }

    private static object GetStatValue(object ch, string statId)
    {
        if (ch == null) return null;
        object stats = GetMember(ch, "Stats");
        if (stats == null) return null;
        var indexer = stats.GetType().GetProperty("Item");
        object res = indexer?.GetValue(stats, new object[] { statId });
        return res?.GetType().GetMethod("GetAmount")?.Invoke(res, null);
    }

    private static void DumpActions(string tag, object entityActions)
    {
        if (entityActions == null) return;
        object list = GetMember(entityActions, "_actions") ?? GetMember(entityActions, "_activeActions") ?? GetMember(entityActions, "Actions");
        if (list is System.Collections.IEnumerable en)
        {
            string s = "";
            foreach (object a in en) s += (a?.GetType().Name ?? "null") + ",";
            Debug.Log($"[GDIAG_{tag}] [{s}]");
        }
    }
}

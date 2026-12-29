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
            if (args[i] == "-ldoe-diag-shot" || args[i] == "-ldoe-diag-e2e" || args[i] == "-ldoe-diag-gameplay" || args[i] == "-ldoe-diag-tree" || args[i] == "-ldoe-diag-openworld")
            {
                GameObject go = new GameObject("_LdoeDiagShotRunner");
                UnityEngine.Object.DontDestroyOnLoad(go);
                LdoeDiagShotRunner runner = go.AddComponent<LdoeDiagShotRunner>();
                runner.Prefix = args[i + 1];
                runner.FullE2E = args[i] == "-ldoe-diag-e2e";
                runner.GameplayDiag = args[i] == "-ldoe-diag-gameplay";
                runner.TreeDiag = args[i] == "-ldoe-diag-tree";
                runner.OpenWorldDiag = args[i] == "-ldoe-diag-openworld";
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
    public bool TreeDiag;
    public bool OpenWorldDiag;
    private object _owBattleBeforeWalk;
    private object _diagTree;
    private int _lastTreeAmt = -1;
    private float _treeDoneTime = -1f;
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
        if (!FullE2E && !GameplayDiag && !TreeDiag && !OpenWorldDiag)
        {
            if (_step == 0 && t >= 2.5f) { _step = 1; Shot("01_loading"); }
            else if (_step == 1 && t >= 19.0f) { _step = 2; Shot("02_main"); }
            else if (_step == 2 && t >= 27.0f) { _step = 3; Shot("03_late"); }
            return;
        }

        if (OpenWorldDiag)
        {
            RunOpenWorldDiag(t);
            return;
        }

        if (TreeDiag)
        {
            RunTreeDiag(t);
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
            // Complete chapter 1 part 1 in diagnostic mode so "ЗАБРАТЬ ВСЁ (2)" is enabled for real end-to-end claim + Inbox verification
            try
            {
                object tr = GetMember(GetMember(gm, "Player"), "TrophyRoad");
                var chapters = GetMember(tr, "AllChapters") as System.Collections.IEnumerable;
                if (chapters != null)
                {
                    bool completedOne = false;
                    foreach (object ch in chapters)
                    {
                        var parts = GetMember(ch, "Parts") as System.Collections.IEnumerable;
                        if (parts != null)
                        {
                            foreach (object kv in parts)
                            {
                                object part = GetMember(kv, "Value");
                                bool done = (bool)(GetMember(part, "Completed") ?? false);
                                if (!done)
                                {
                                    part?.GetType().GetMethod("Complete")?.Invoke(part, null);
                                    Debug.Log($"[GDIAG_CLAIM_SETUP] Completed chapter part for claim test: {GetMember(kv, "Key")}");
                                    completedOne = true;
                                    break;
                                }
                            }
                        }
                        if (completedOne) break;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"[GDIAG_CLAIM_SETUP] failed: {ex}");
            }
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
            // Click Claim All button (ЗАБРАТЬ ВСЁ) via real UI button / controller if enabled
            var flagsTr = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
            foreach (var doc in docs)
            {
                if (doc == null || doc.rootVisualElement == null) continue;
                var trType = Type.GetType("Assets.Core.Game.Dialogs.NewTrophyRoadDialogContainer, Client");
                if (trType == null) continue;
                foreach (var ve in UnityEngine.UIElements.UQueryExtensions.Query<UnityEngine.UIElements.VisualElement>(doc.rootVisualElement).ToList())
                {
                    if (!trType.IsInstanceOfType(ve)) continue;
                    var btn = GetMember(ve, "ClaimAllButton") as UnityEngine.UIElements.Button;
                    var amt = GetMember(ve, "ClaimAllAmount") as UnityEngine.UIElements.Label;
                    Debug.Log($"[GDIAG_CLAIM] ClaimAllButton found={(btn != null)} enabled={btn?.enabledSelf} amount='{amt?.text}'");
                    if (btn != null && btn.enabledSelf)
                    {
                        using (var evt = UnityEngine.UIElements.NavigationSubmitEvent.GetPooled())
                        {
                            evt.target = btn;
                            btn.SendEvent(evt);
                        }
                        var qTypeCheck = Type.GetType("Assets.Core.Game.Dialogs.TrophyRoad.GetRewardsQueueDialogController, Client");
                        var qCtrlCheck = qTypeCheck != null ? UnityEngine.Object.FindFirstObjectByType(qTypeCheck) : null;
                        bool qNowShown = qCtrlCheck != null && (bool)(GetMember(qCtrlCheck, "IsShow") ?? false);
                        if (!qNowShown)
                        {
                            var ctrlType = Type.GetType("Assets.Core.Game.Dialogs.NewTrophyRoadDialogController, Client");
                            var ctrl = ctrlType != null ? UnityEngine.Object.FindFirstObjectByType(ctrlType) : null;
                            var btns = ctrl != null ? GetMember(ctrl, "_buttons") : null;
                            btns?.GetType().GetMethod("OnClaimAllClicked", flagsTr)?.Invoke(btns, null);
                        }
                    }
                    else
                    {
                        // Also test opening inbox_dialog directly if no unclaimed trophy road rewards on fresh save
                        Debug.Log("[GDIAG_CLAIM] ClaimAll disabled on this save; will still test inbox_dialog");
                    }
                }
            }
        }
        else if (_step == 11 && t - _stepTime >= 2.0f)
        {
            _step = 12;
            _stepTime = t;
            var qType = Type.GetType("Assets.Core.Game.Dialogs.TrophyRoad.GetRewardsQueueDialogController, Client");
            var qCtrl = qType != null ? UnityEngine.Object.FindFirstObjectByType(qType) : null;
            bool qShown = qCtrl != null && (bool)(GetMember(qCtrl, "IsShow") ?? false);
            var bpTitle = qCtrl != null ? GetMember(qCtrl, "_blueprintsTitle") as GameObject : null;
            var cmTitle = qCtrl != null ? GetMember(qCtrl, "_commonTitle") as GameObject : null;
            var inboxBtn = qCtrl != null ? GetMember(qCtrl, "_inboxButton") as UnityEngine.UI.Button : null;
            var cellsObj = qCtrl != null ? GetMember(qCtrl, "_rewardsCellsControllers") as System.Collections.IEnumerable : null;
            int activeCells = 0;
            if (cellsObj != null)
            {
                foreach (object c in cellsObj)
                {
                    if ((bool)(GetMember(c, "_isInited") ?? false))
                    {
                        activeCells++;
                        object cont = GetMember(c, "Container");
                        var icon = cont != null ? GetMember(cont, "Icon") as UnityEngine.UI.Image : null;
                        var cntObj = cont != null ? GetMember(cont, "Count") : null;
                        string cntTxt = cntObj != null ? GetMember(cntObj, "text") as string : null;
                        object cntAlpha = cntObj != null ? GetMember(cntObj, "alpha") : null;
                        Debug.Log($"[GDIAG_REWARDS_CELL] #{activeCells} sprite={icon?.sprite?.name} iconColor={icon?.color} iconRect={icon?.rectTransform.rect} iconActive={icon?.gameObject.activeInHierarchy} count='{cntTxt}' countAlpha={cntAlpha}");
                    }
                }
            }
            Debug.Log($"[GDIAG_REWARDS_QUEUE] shown={qShown} activeCells={activeCells} bpTitle={bpTitle?.activeSelf} cmTitle={cmTitle?.activeSelf} inboxBtnInteractable={inboxBtn?.interactable}");
            if (qShown)
            {
                Shot("gdiag_claim_rewards");
            }
        }
        else if (_step == 12 && t - _stepTime >= 0.4f)
        {
            _step = 13;
            _stepTime = t;
            var qType = Type.GetType("Assets.Core.Game.Dialogs.TrophyRoad.GetRewardsQueueDialogController, Client");
            var qCtrl = qType != null ? UnityEngine.Object.FindFirstObjectByType(qType) : null;
            bool qShown = qCtrl != null && (bool)(GetMember(qCtrl, "IsShow") ?? false);
            var inboxBtn = qCtrl != null ? GetMember(qCtrl, "_inboxButton") as UnityEngine.UI.Button : null;
            if (qShown && inboxBtn != null)
            {
                inboxBtn.onClick.Invoke();
            }
            else
            {
                HideDialogs(gm);
                ShowDialog(gm, "inbox_dialog");
            }
        }
        else if (_step == 13 && t - _stepTime >= 2.0f)
        {
            _step = 14;
            _stepTime = t;
            var qType = Type.GetType("Assets.Core.Game.Dialogs.TrophyRoad.GetRewardsQueueDialogController, Client");
            var qCtrl = qType != null ? UnityEngine.Object.FindFirstObjectByType(qType) : null;
            bool qShown = qCtrl != null && (bool)(GetMember(qCtrl, "IsShow") ?? false);
            var inbType = Type.GetType("Assets.Core.Game.Dialogs.Inbox.InboxDialog, Client");
            var inbCtrl = inbType != null ? UnityEngine.Object.FindFirstObjectByType(inbType) : null;
            bool inbShown = inbCtrl != null && (bool)(GetMember(inbCtrl, "IsShow") ?? false);
            object inbCont = inbCtrl != null ? GetMember(inbCtrl, "Container") : null;
            object scroll = inbCont != null ? GetMember(inbCont, "InfinityScroll") : null;
            var itemsList = scroll != null ? GetMember(scroll, "ItemsList") as System.Collections.ICollection : null;
            var col = inbCtrl != null ? GetMember(inbCtrl, "_inboxItemsCollection") as System.Collections.ICollection : null;
            Debug.Log($"[GDIAG_INBOX] rewardsQueueStillShown={qShown} inboxShown={inbShown} totalInboxItems={col?.Count} scrollCells={itemsList?.Count}");
            if (itemsList != null)
            {
                int idx = 0;
                foreach (object cell in itemsList)
                {
                    if (idx++ >= 4) break;
                    object cont = GetMember(cell, "Container");
                    var icon = cont != null ? GetMember(cont, "Icon") as UnityEngine.UI.Image : null;
                    var nameLbl = cont != null ? GetMember(cont, "NameLabel") : null;
                    var amtLbl = cont != null ? GetMember(cont, "AmountLabel") : null;
                    Debug.Log($"[GDIAG_INBOX_CELL] #{idx} sprite={icon?.sprite?.name} color={icon?.color} mat={icon?.material?.name} name='{GetMember(nameLbl, "text")}' amt='{GetMember(amtLbl, "text")}'");
                }
            }
            Shot("gdiag_inbox");
        }
        else if (_step == 14 && t - _stepTime >= 0.4f)
        {
            _step = 15;
            _stepTime = t;
            var inbType = Type.GetType("Assets.Core.Game.Dialogs.Inbox.InboxDialog, Client");
            var inbCtrl = inbType != null ? UnityEngine.Object.FindFirstObjectByType(inbType) : null;
            object inbCont = inbCtrl != null ? GetMember(inbCtrl, "Container") : null;
            var closeBtn = inbCont != null ? GetMember(inbCont, "CloseButton") as UnityEngine.UI.Button : null;
            closeBtn?.onClick?.Invoke();
        }
        else if (_step == 15 && t - _stepTime >= 0.8f)
        {
            _step = 16;
            _stepTime = t;
            var inbType = Type.GetType("Assets.Core.Game.Dialogs.Inbox.InboxDialog, Client");
            var inbCtrl = inbType != null ? UnityEngine.Object.FindFirstObjectByType(inbType) : null;
            bool inbShown = inbCtrl != null && (bool)(GetMember(inbCtrl, "IsShow") ?? false);
            Debug.Log($"[GDIAG_INBOX_AFTER_CLOSE] inboxShown={inbShown}");
            HideDialogs(gm);
            ShowDialog(gm, "settings");
        }
        else if (_step == 16 && t - _stepTime >= 1.5f)
        {
            _step = 17;
            _stepTime = t;
            var setType = Type.GetType("Assets.Core.Game.Dialogs.SettingsDialog, Client");
            var setCtrl = setType != null ? UnityEngine.Object.FindFirstObjectByType(setType) : null;
            bool setShown = setCtrl != null && (bool)(GetMember(setCtrl, "IsShow") ?? false);
            object setCont = setCtrl != null ? GetMember(setCtrl, "Container") : null;
            var cancelBtn = setCont != null ? GetMember(setCont, "CancelButton") as UnityEngine.UI.Button : null;
            Debug.Log($"[GDIAG_SETTINGS] shown={setShown} cancelBtnFound={(cancelBtn != null)} interactable={cancelBtn?.interactable}");
            Shot("gdiag_settings");
        }
        else if (_step == 17 && t - _stepTime >= 0.4f)
        {
            _step = 18;
            _stepTime = t;
            var setType = Type.GetType("Assets.Core.Game.Dialogs.SettingsDialog, Client");
            var setCtrl = setType != null ? UnityEngine.Object.FindFirstObjectByType(setType) : null;
            object setCont = setCtrl != null ? GetMember(setCtrl, "Container") : null;
            var cancelBtn = setCont != null ? GetMember(setCont, "CancelButton") as UnityEngine.UI.Button : null;
            cancelBtn?.onClick?.Invoke();
        }
        else if (_step == 18 && t - _stepTime >= 0.8f)
        {
            _step = 19;
            _stepTime = t;
            var setType = Type.GetType("Assets.Core.Game.Dialogs.SettingsDialog, Client");
            var setCtrl = setType != null ? UnityEngine.Object.FindFirstObjectByType(setType) : null;
            bool setShown = setCtrl != null && (bool)(GetMember(setCtrl, "IsShow") ?? false);
            object setCont = setCtrl != null ? GetMember(setCtrl, "Container") : null;
            var rootGo = setCont != null ? GetMember(setCont, "Root") as GameObject : null;
            Debug.Log($"[GDIAG_SETTINGS_AFTER_CLOSE] shown={setShown} rootActive={rootGo?.activeInHierarchy}");
            ShowOverlay(gm, "daily_login");
        }
        else if (_step == 19 && t - _stepTime >= 1.5f)
        {
            _step = 20;
            _stepTime = t;
            Shot("gdiag_daily_login");
        }
        else if (_step == 20 && t - _stepTime >= 0.3f)
        {
            _step = 21;
            Debug.Log($"[GDIAG_DONE] exceptions={_exceptions} errors={_errors}");
            Application.Quit(0);
        }
    }

    private object _diagZombie;
    private int _choppedTrees;

    private void RunTreeDiag(float t)
    {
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
                    var fl = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance;
                    curDlg?.GetType().GetMethod("OnConfirmButtonClick", fl)?.Invoke(curDlg, null);
                    Debug.Log("[TDIAG] Confirmed CustomizationDialog at " + t.ToString("F1") + "s");
                }
            }
        }

        object gsm = GetMember(gm, "GameSceneManager");
        bool loading = gsm != null && (bool)(GetMember(gsm, "IsLoading") ?? false);
        object curScene = GetMember(gsm, "CurrentScene");
        string sceneId = GetMember(GetMember(curScene, "View"), "Id") as string;
        if (loading) return;

        if (sceneId == "global_map" && _step == 10)
        {
            if (t - _stepTime >= 2.5f)
            {
                _step = 11;
                Shot("legacy_global_map");
                var dlBtn = UnityEngine.Object.FindFirstObjectByType(Type.GetType("Assets.Core.Game.Dialogs.OverlayDialogs.DailyLogin.DialogButton.DailyLoginButtonController, Client")) as Component;
                var trBtn = UnityEngine.Object.FindFirstObjectByType(Type.GetType("Assets.Core.Game.Dialogs.TrophyRoad.TrophyRoadButton, Client")) as Component;
                var fogT1 = GameObject.Find("FogOfWarTier1");
                var nbGo = GameObject.Find("NewBase");
                object dmv = GetMember(GetMember(gm, "ModelView"), "DialogsModel");
                Debug.Log($"[TDIAG_GLOBAL_MAP] anyDlg={GetMember(dmv, "IsAnyDialogOpened")} curOverlay='{GetMember(dmv, "CurrentOverlayDialogId")}' trBtn={trBtn?.gameObject.activeInHierarchy} dailyBtn={dlBtn?.gameObject.activeInHierarchy} fogT1={(fogT1 != null ? fogT1.transform.localScale.ToString() : "null")} newBase={(nbGo != null && nbGo.activeInHierarchy)}");
                Debug.Log($"[TDIAG_DONE] exceptions={_exceptions} errors={_errors}");
                Application.Quit(0);
            }
            return;
        }
        if (sceneId != "battle") return;

        object sc = curScene.GetType().GetMethod("GetSceneController")?.Invoke(curScene, null);
        object player = GetMember(gm, "Player");
        object ch = GetMember(player, "Character");
        object loc = GetMember(sc, "Location");
        var flags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;

        if (_step == 0)
        {
            _step = 1;
            _stepTime = t;
            DumpTreeFullState("BOOT", gm, ch, loc);
            DumpQuestsAndResources(player, loc);
        }
        else if (_step == 1)
        {
            string st = DumpActiveStates(ch);
            if (st.Contains("default,") || t - _stepTime >= 5.0f)
            {
                _step = 15;
                _stepTime = t;
                DumpTreeFullState("LEGACY_READY", gm, ch, loc);
                DumpLegacyVerification(gm, player, loc);
                Shot("legacy_home_clean");
            }
        }
        else if (_step == 15 && t - _stepTime >= 0.4f)
        {
            _step = 2;
            _stepTime = t;
            // Find a live pine_tree furthest from zombies so combat doesn't interrupt chopping
            _diagTree = FindNearestPineTree(loc, ch);
            if (_diagTree != null)
            {
                bool hasTool = (bool)(ch.GetType().GetMethod("CheckTool", flags)?.Invoke(ch, new object[] { _diagTree }) ?? false);
                if (!hasTool)
                {
                    GiveItemToPlayer(gm, player, "hatchet", 1);
                    hasTool = (bool)(ch.GetType().GetMethod("CheckTool", flags)?.Invoke(ch, new object[] { _diagTree }) ?? false);
                }
                Vector3 tp = (Vector3)GetMember(_diagTree, "Position");
                _lastTreeAmt = (int)(GetMember(_diagTree, "Amount") ?? 0);
                Vector3 standPos = tp + new Vector3(0.8f, 0f, 0f);
                var setPos = ch.GetType().GetMethod("SetPosition", new[] { typeof(Vector3), typeof(bool), typeof(bool), typeof(bool) });
                setPos?.Invoke(ch, new object[] { standPos, true, true, true });
                object charsMap = GetMember(sc, "Characters");
                object battleChar = charsMap?.GetType().GetProperty("Item")?.GetValue(charsMap, new object[] { ch });
                Component comp = battleChar as Component;
                if (comp != null)
                {
                    var agent = comp.GetComponent<UnityEngine.AI.NavMeshAgent>();
                    if (agent != null && agent.enabled) agent.Warp(standPos);
                    comp.transform.position = standPos;
                }
                Debug.Log($"[TDIAG_TREE_FOUND] id={GetMember(_diagTree, "Id")} locObjId={GetMember(_diagTree, "LocationObjectId")} pos={tp} amt={_lastTreeAmt} playerMovedTo={standPos} hasTool={hasTool}");
                Shot("tree_before");
            }
            else
            {
                Debug.Log("[TDIAG_TREE_FOUND] NO LIVE PINE_TREE!");
                _step = 99;
            }
        }
        else if (_step == 2 && t - _stepTime >= 1.0f)
        {
            _step = 3;
            _stepTime = t;
            _treeDoneTime = 0f;
            _lastChopTickTime = t;
            var useCtrlType = Type.GetType("Assets.Core.Game.Battle.Gui.MainUI.Buttons.UseController, Client");
            var useCtrls = UnityEngine.Object.FindObjectsByType(useCtrlType, FindObjectsSortMode.None);
            object battleUseCtrl = null;
            foreach (var uc in useCtrls)
            {
                if (((Component)uc).gameObject.activeInHierarchy) { battleUseCtrl = uc; break; }
            }
            Debug.Log($"[TDIAG_PRESS_USE] useCtrl={(battleUseCtrl != null)} useTarget={GetMember(GetMember(ch, "UseTarget"), "Item")} states=[{DumpActiveStates(ch)}]");
            if (battleUseCtrl != null)
            {
                battleUseCtrl.GetType().GetMethod("OnPointerDown", flags)?.Invoke(battleUseCtrl, new object[] { null });
            }
            else
            {
                _diagTree.GetType().GetMethod("CallUse", flags)?.Invoke(_diagTree, new object[] { ch });
            }
        }
        else if (_step == 3)
        {
            int amt = (int)(GetMember(_diagTree, "Amount") ?? 0);
            if (amt != _lastTreeAmt)
            {
                _lastTreeAmt = amt;
                _lastChopTickTime = t;
                Debug.Log($"[TDIAG_CHOP_TICK] t={t:F2}s treeAmt={amt} states=[{DumpActiveStates(ch)}]");
                DumpActions("TDIAG_CHOP_ACTIONS", GetMember(loc, "Actions"));
                if (amt == 0)
                {
                    _treeDoneTime = t;
                    _choppedTrees++;
                    Shot("tree_fell_" + _choppedTrees);
                }
            }
            string st = DumpActiveStates(ch);
            if (amt > 0 && st.Contains("default,") && t - _lastChopTickTime >= 1.2f)
            {
                _lastChopTickTime = t;
                _diagTree.GetType().GetMethod("CallUse", flags)?.Invoke(_diagTree, new object[] { ch });
            }
            if ((amt == 0 && t - _treeDoneTime >= 2.0f) || (t - _stepTime >= 15.0f))
            {
                _step = 4;
                _stepTime = t;
                var useCtrlType = Type.GetType("Assets.Core.Game.Battle.Gui.MainUI.Buttons.UseController, Client");
                var useCtrls = UnityEngine.Object.FindObjectsByType(useCtrlType, FindObjectsSortMode.None);
                foreach (var uc in useCtrls)
                {
                    if (((Component)uc).gameObject.activeInHierarchy)
                        uc.GetType().GetMethod("OnPointerUp", flags)?.Invoke(uc, new object[] { null });
                }
                DumpTreeFullState("AFTER_TREE_FELL", gm, ch, loc);
                Shot("tree_after");
            }
        }
        else if (_step == 4 && t - _stepTime >= 1.5f)
        {
            _step = 5;
            _stepTime = t;
            Vector3 posBeforeMove = (Vector3)GetMember(ch, "Position");
            var setDpad = ch.GetType().GetMethod("SetDpadSpeed", new[] { typeof(float) });
            var setRot = ch.GetType().GetMethod("SetRotation", new[] { typeof(Vector3), typeof(bool) });
            setRot?.Invoke(ch, new object[] { new Vector3(1f, 0f, 0f), false });
            setDpad?.Invoke(ch, new object[] { 1.0f });
            Debug.Log($"[TDIAG_MOVE_TEST_START] posBefore={posBeforeMove} states=[{DumpActiveStates(ch)}]");
        }
        else if (_step == 5 && t - _stepTime >= 1.0f)
        {
            _step = 6;
            _stepTime = t;
            var clearDpad = ch.GetType().GetMethod("ClearDpadSpeed", flags);
            clearDpad?.Invoke(ch, null);
            Vector3 posAfterMove = (Vector3)GetMember(ch, "Position");
            Debug.Log($"[TDIAG_MOVE_TEST_END] posAfter={posAfterMove} states=[{DumpActiveStates(ch)}]");
            DumpTreeFullState("AFTER_TREE_SETTLED", gm, ch, loc);
            ShowDialog(gm, "craft");
        }
        else if (_step == 6 && t - _stepTime >= 1.8f)
        {
            _step = 65;
            _stepTime = t;
            Shot("legacy_craft");
        }
        else if (_step == 65 && t - _stepTime >= 0.4f)
        {
            _step = 7;
            _stepTime = t;
            HideDialogs(gm);
            var bldCtrl = GetMember(sc, "BuilderController");
            bldCtrl?.GetType().GetMethod("ChangeBuilderMode", flags)?.Invoke(bldCtrl, new object[] { true });
        }
        else if (_step == 7 && t - _stepTime >= 1.2f)
        {
            _step = 75;
            _stepTime = t;
            Shot("legacy_builder");
        }
        else if (_step == 75 && t - _stepTime >= 0.4f)
        {
            _step = 8;
            _stepTime = t;
            var bldCtrl = GetMember(sc, "BuilderController");
            bldCtrl?.GetType().GetMethod("ChangeBuilderMode", flags)?.Invoke(bldCtrl, new object[] { false });
            ShowDialog(gm, "settings");
        }
        else if (_step == 8 && t - _stepTime >= 1.0f)
        {
            _step = 9;
            _stepTime = t;
            var setType = Type.GetType("Assets.Core.Game.Dialogs.SettingsDialog, Client");
            var setCtrl = setType != null ? UnityEngine.Object.FindFirstObjectByType(setType) : null;
            object setCont = setCtrl != null ? GetMember(setCtrl, "Container") : null;
            var cancelBtn = setCont != null ? GetMember(setCont, "CancelButton") as UnityEngine.UI.Button : null;
            cancelBtn?.onClick?.Invoke();
        }
        else if (_step == 9 && t - _stepTime >= 0.8f)
        {
            _step = 10;
            _stepTime = t;
            var setType = Type.GetType("Assets.Core.Game.Dialogs.SettingsDialog, Client");
            var setCtrl = setType != null ? UnityEngine.Object.FindFirstObjectByType(setType) : null;
            bool setShown = setCtrl != null && (bool)(GetMember(setCtrl, "IsShow") ?? false);
            Debug.Log($"[TDIAG_SETTINGS_AFTER_CLOSE] shown={setShown}");
            // Leave home to Global Map via real BattleController.LeaveLocation() path!
            object gmm = GetMember(player, "GlobalMapMovement");
            gmm?.GetType().GetMethod("SetToGlobalMap", flags)?.Invoke(gmm, null);
            var leaveLocMethod = sc?.GetType().GetMethod("LeaveLocation", flags);
            if (leaveLocMethod != null)
            {
                leaveLocMethod.Invoke(sc, null);
                Debug.Log("[TDIAG_EXIT_GLOBAL] Invoked BattleController.LeaveLocation()");
            }
            else
            {
                var sw = gsm?.GetType().GetMethod("SwitchLevel", flags);
                sw?.Invoke(gsm, new object[] { "global_map", null });
                Debug.Log("[TDIAG_EXIT_GLOBAL] Invoked GameSceneManager.SwitchLevel(global_map)");
            }
        }
        else if (_step == 10 && t - _stepTime >= 20.0f)
        {
            _step = 99;
            Debug.LogWarning("[TDIAG_EXIT_GLOBAL] Timeout waiting for global_map scene");
        }
        else if (_step == 99)
        {
            _step = 100;
            Debug.Log($"[TDIAG_DONE] exceptions={_exceptions} errors={_errors}");
            Application.Quit(0);
        }
    }

    private float _lastChopTickTime;
    private object _owTargetCell;
    private int _owEnergyBefore;
    private object _owSpawnedBotAi;
    private object _owBattleBeforeMap;

    private void RunOpenWorldDiag(float t)
    {
        Type gmType = Type.GetType("Assets.Core.Manager.GameManager, Client");
        object gm = gmType?.GetField("Instance", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static)?.GetValue(null);
        if (gm == null) return;

        var flags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
        var sflags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static;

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
                    // Test character rename to "Death" via real SyncRenameDialog before confirming CustomizationDialog!
                    object mdMgr = GetMember(gm, "ModalDialogsManager");
                    object renameDlg = GetMember(mdMgr, "SyncRenameDialog");
                    if (_step == 0 && renameDlg != null)
                    {
                        _step = -3;
                        _stepTime = t;
                        renameDlg.GetType().GetMethod("Show", flags)?.Invoke(renameDlg, null);
                    }
                    else if (_step == -3 && t - _stepTime >= 0.6f)
                    {
                        _step = -2;
                        _stepTime = t;
                        object inp = GetMember(renameDlg, "_inputField");
                        inp?.GetType().GetProperty("text", flags)?.SetValue(inp, "Death");
                        renameDlg.GetType().GetMethod("OnNameChanged", flags)?.Invoke(renameDlg, new object[] { "Death" });
                        bool checkOk = (bool)(GetMember(renameDlg, "CheckName") ?? false);
                        Debug.Log($"[OWDIAG_RENAME] typed='Death' CheckName={checkOk}");
                        Shot("ow_00_rename_death");
                    }
                    else if (_step == -2 && t - _stepTime >= 0.5f)
                    {
                        _step = -1;
                        _stepTime = t;
                        renameDlg.GetType().GetMethod("OnConfirmButtonClick", flags)?.Invoke(renameDlg, null);
                        object player = GetMember(gm, "Player");
                        Debug.Log($"[OWDIAG_RENAME_CONFIRMED] Player.Name='{GetMember(player, "Name")}'");
                    }
                    else if (_step == -1 && t - _stepTime >= 0.5f)
                    {
                        _step = 0;
                        _confirmedCust = true;
                        object curDlg = GetMember(dCtrl, "CurrentDialog");
                        curDlg?.GetType().GetMethod("OnConfirmButtonClick", flags)?.Invoke(curDlg, null);
                        Debug.Log("[OWDIAG] Confirmed CustomizationDialog at " + t.ToString("F1") + "s");
                    }
                }
            }
        }

        object gsm = GetMember(gm, "GameSceneManager");
        bool loading = gsm != null && (bool)(GetMember(gsm, "IsLoading") ?? false);
        object curScene = GetMember(gsm, "CurrentScene");
        string sceneId = GetMember(GetMember(curScene, "View"), "Id") as string;
        if (loading || !_confirmedCust) return;

        Type rtType = Type.GetType("Assets.Core.Game.OpenWorld.OpenWorldRuntime, Client");
        object rt = rtType?.GetProperty("Instance", sflags)?.GetValue(null);
        object session = GetMember(rt, "Session");
        if (rt == null || session == null) return;

        object curBattle = GetMember(rt, "CurrentBattle");
        object mapAdapter = GetMember(rt, "ActiveGlobalMapAdapter");
        Type botBridgeType = Type.GetType("Assets.Core.Game.OpenWorld.OpenWorldBotBridge, Client");
        object botBridge = (rt as Component)?.GetComponent(botBridgeType);
        Type streamerType = Type.GetType("Assets.Core.Game.OpenWorld.OpenWorldSeamlessStreamer, Client");
        object streamer = (rt as Component)?.GetComponent(streamerType);
        Type coordType = Type.GetType("Client.Core.OpenWorld.GridCoord, Client");

        // Steps 50..62 test: Additive live-Battle GlobalMap (radius-1 + fixed player icon + live damage alert) -> zero-reload close -> Walk + SpeedUp animated travel!
        bool isAdditiveOpen = (bool)(GetMember(rt, "IsAdditiveMapOverlayOpen") ?? false);
        if (_step >= 50 && _step <= 62)
        {
            if (_step == 50)
            {
                if (!isAdditiveOpen || mapAdapter == null) return;
                _step = 51;
                _stepTime = t;
                object home = GetMember(GetMember(session, "World"), "HomeCell");
                mapAdapter.GetType().GetMethod("CenterOnCell", flags)?.Invoke(mapAdapter, new object[] { home });
                mapAdapter.GetType().GetMethod("SetZoomForDiagnostics", flags)?.Invoke(mapAdapter, new object[] { 46f });
                Debug.Log($"[OWDIAG_ADDITIVE_MAP] Additive GlobalMap open over LIVE Battle! curBattleAlive={(curBattle != null)}");
            }
            else if (_step == 51 && t - _stepTime >= 1.0f)
            {
                _step = 52;
                _stepTime = t;
                Shot("ow_03_additive_map_radius1_icon");
                DumpGlobalMapDebug("SHOT03_ADDITIVE", mapAdapter, session);
                // Verify player icon RectTransform is near screen center (NOT jammed in corner!)
                object gmCtrlObj = GetMember(rt, "CurrentGlobalMap");
                object pPoint = GetMember(GetMember(gmCtrlObj, "Container"), "PlayerPoint");
                if (pPoint is Component ppComp)
                {
                    Debug.Log($"[OWDIAG_PLAYER_ICON] active={ppComp.gameObject.activeInHierarchy} screenPos={ppComp.transform.position}");
                }
                // Prove Battle.unity is LIVE underneath: deal 3 HP damage to player while viewing map!
                if (curBattle != null)
                {
                    object ch = GetMember(curBattle, "Character");
                    object hpStat = GetMember(ch, "Stats")?.GetType().GetProperty("Item")?.GetValue(GetMember(ch, "Stats"), new object[] { "health" });
                    double hpBefore = (double)(hpStat?.GetType().GetMethod("GetAmount", flags)?.Invoke(hpStat, null) ?? 100.0);
                    hpStat?.GetType().GetMethod("SetAmount", flags)?.Invoke(hpStat, new object[] { hpBefore - 3.0 });
                    Debug.Log($"[OWDIAG_LIVE_BATTLE_UNDER_MAP] Applied 3 dmg while viewing map: {hpBefore:F0} -> {hpBefore - 3.0:F0}");
                }
            }
            else if (_step == 52 && t - _stepTime >= 0.7f)
            {
                _step = 53;
                _stepTime = t;
                // Close additive overlay -> verify ZERO reload (exact same BattleController instance!)
                rtType.GetMethod("CloseAdditiveGlobalMapOverlay", flags)?.Invoke(rt, new object[] { false });
            }
            else if (_step == 53 && t - _stepTime >= 0.8f)
            {
                _step = 54;
                _stepTime = t;
                bool sameBattle = ReferenceEquals(_owBattleBeforeMap, curBattle);
                bool stillOpen = (bool)(GetMember(rt, "IsAdditiveMapOverlayOpen") ?? false);
                Debug.Log($"[OWDIAG_ADDITIVE_CLOSED] sameBattleNoReload={sameBattle} overlayOpen={stillOpen}");
                // Re-open additive overlay to test wide zoom, native GoToLocationDialog, and free Walk -> SpeedUp!
                rtType.GetMethod("OpenAdditiveGlobalMapOverlay", flags)?.Invoke(rt, null);
            }
            else if (_step == 54)
            {
                if (!isAdditiveOpen || mapAdapter == null) return;
                _step = 55;
                _stepTime = t;
                // Scout local frontier + verify multi-biome, winding roads, and Variant 4 watercolor vignette
                object world = GetMember(session, "World");
                object meta = GetMember(session, "Meta");
                byte[] fog = GetMember(meta, "Fog") as byte[];
                object home = GetMember(world, "HomeCell");
                int hx = (int)GetMember(home, "X");
                int hy = (int)GetMember(home, "Y");
                if (fog != null)
                {
                    for (int dy = -5; dy <= 5; dy++)
                    {
                        for (int dx = -5; dx <= 5; dx++)
                        {
                            int gx = hx + dx, gy = hy + dy;
                            if (gx >= 0 && gx < 64 && gy >= 0 && gy < 64 && (dx * dx + dy * dy <= 28))
                            {
                                int idx = gy * 64 + gx;
                                if (fog[idx] < 2) fog[idx] = 2;
                            }
                        }
                    }
                }
                Type adType = mapAdapter.GetType();
                adType.GetMethod("RefreshFogAndProps", flags)?.Invoke(mapAdapter, null);
                adType.GetMethod("SetZoomForDiagnostics", flags)?.Invoke(mapAdapter, new object[] { 78f });
                adType.GetMethod("CenterOnCell", flags)?.Invoke(mapAdapter, new object[] { home });
            }
            else if (_step == 55 && t - _stepTime >= 1.0f)
            {
                _step = 56;
                _stepTime = t;
                Shot("ow_04_map_wide_zoom");
                DumpGlobalMapDebug("SHOT04_WIDE", mapAdapter, session);
                mapAdapter.GetType().GetMethod("SelectCellForDiagnostics", flags)?.Invoke(mapAdapter, new object[] { _owTargetCell, true });
                Debug.Log($"[OWDIAG_MAP1TO1] Opened native GoToLocationDialog for {_owTargetCell}");
            }
            else if (_step == 56 && t - _stepTime >= 1.1f)
            {
                _step = 57;
                _stepTime = t;
                Shot("ow_04b_native_goto_dialog");
            }
            else if (_step == 57 && t - _stepTime >= 0.4f)
            {
                _step = 58;
                _stepTime = t;
                object capsBefore = rtType.GetMethod("GetTravelCapabilities", flags)?.Invoke(rt, null);
                _owEnergyBefore = (int)(GetMember(capsBefore, "AvailableEnergy") ?? -1);
                Type modeType = Type.GetType("Client.Core.OpenWorld.OpenWorldTravelMode, Client");
                object walkMode = Enum.Parse(modeType, "Walk");
                object[] stArgs = new object[] { _owTargetCell, walkMode, null };
                bool ok = (bool)(rtType.GetMethod("StartMapTravel", flags)?.Invoke(rt, stArgs) ?? false);
                Debug.Log($"[OWDIAG_WALK_START] target={_owTargetCell} ok={ok} fail='{stArgs[2]}' energyBefore={_owEnergyBefore}");
            }
            else if (_step == 58)
            {
                // Wait for standalone GlobalMap.unity to load and animate Walk!
                if (sceneId != "global_map" || mapAdapter == null) return;
                if (t - _stepTime < 2.2f) return;
                _step = 59;
                _stepTime = t;
                object capsMid = rtType.GetMethod("GetTravelCapabilities", flags)?.Invoke(rt, null);
                int energyDuringWalk = (int)(GetMember(capsMid, "AvailableEnergy") ?? -1);
                bool travelActive = (bool)(GetMember(rt, "IsMapTravelActive") ?? false);
                Debug.Log($"[OWDIAG_WALK_LIVE] travelActive={travelActive} energyFreeCheck={_owEnergyBefore}->{energyDuringWalk}");
                Shot("ow_04c_walk_travel_and_speedup");
                // Click native SpeedUp boost!
                bool boosted = (bool)(rtType.GetMethod("TryBoostActiveMapTravel", flags)?.Invoke(rt, null) ?? false);
                Debug.Log($"[OWDIAG_WALK_SPEEDUP] boosted={boosted}");
            }
            else if (_step == 59)
            {
                if (sceneId != "global_map") return;
                bool travelActive = (bool)(GetMember(rt, "IsMapTravelActive") ?? false);
                if (travelActive && t - _stepTime < 8.0f) return;
                _step = 9;
                _stepTime = t;
                Debug.Log($"[OWDIAG_MAP_ARRIVED] activeCell={GetMember(session, "ActiveCell")} entering cell...");
                rtType.GetMethod("ReturnFromGlobalMapToActiveCell", flags)?.Invoke(rt, null);
            }
            return;
        }

        if (sceneId != "battle" || curBattle == null) return;

        if (_step == 0)
        {
            _step = 1;
            _stepTime = t;
            Debug.Log("[OWDIAG] Entered battle with OpenWorldRuntime active at " + t.ToString("F1") + "s");
        }
        else if (_step == 1 && t - _stepTime >= 2.8f)
        {
            _step = 2;
            _stepTime = t;
            object world = GetMember(session, "World");
            object meta = GetMember(session, "Meta");
            object caps = rtType.GetMethod("GetTravelCapabilities", flags)?.Invoke(rt, null);
            int energy = (int)(GetMember(caps, "AvailableEnergy") ?? -1);
            int neighbors = (int)(GetMember(streamer, "ActiveNeighborCount") ?? -1);
            float navMs = (float)(GetMember(streamer, "LastAsyncNavMeshMs") ?? -1f);
            int visited = (int)(session.GetType().GetMethod("CountVisitedCells", flags)?.Invoke(session, null) ?? -1);
            var botsList = GetMember(meta, "Bots") as System.Collections.ICollection;
            object player = GetMember(gm, "Player");
            Debug.Log($"[OWDIAG_BOOT] playerName='{GetMember(player, "Name")}' seed={GetMember(world, "Seed")} home={GetMember(world, "HomeCell")} active={GetMember(session, "ActiveCell")} visited={visited} bots={botsList?.Count} energy={energy} neighbors={neighbors} navMs={navMs:F1}");
            Shot("ow_01_home_hud");
        }
        else if (_step == 2 && t - _stepTime >= 0.6f)
        {
            _step = 3;
            _stepTime = t;
            // Trigger native CB Radio broadcast (uses LDOE's REAL notify_hud, zero homemade modal!)
            rtType.GetMethod("TriggerNativeRadioBroadcast", flags)?.Invoke(rt, null);
            object meta = GetMember(session, "Meta");
            object world = GetMember(session, "World");
            Type radioSvc = Type.GetType("Client.Core.OpenWorld.RadioBearingService, Client");
            string code = radioSvc?.GetMethod("GetDailyBunkerCode", sflags)?.Invoke(null, new object[] { GetMember(world, "Seed"), GetMember(meta, "WorldTimeSec") }) as string;
            var bearings = GetMember(meta, "RadioBearings") as System.Collections.ICollection;
            var events = GetMember(meta, "ActiveEvents") as System.Collections.ICollection;
            Debug.Log($"[OWDIAG_RADIO] code={code} bearings={bearings?.Count} events={events?.Count}");
        }
        else if (_step == 3 && t - _stepTime >= 0.8f)
        {
            _step = 4;
            _stepTime = t;
            Shot("ow_02_native_radio_notify");
        }
        else if (_step == 4 && t - _stepTime >= 0.5f)
        {
            _step = 41;
            _stepTime = t;
            object home = GetMember(GetMember(session, "World"), "HomeCell");
            int hx = (int)GetMember(home, "X");
            int hy = (int)GetMember(home, "Y");
            _owTargetCell = Activator.CreateInstance(coordType, new object[] { hx + 1, hy });
            _owBattleBeforeMap = curBattle;
            // Start 5s native white progress bar action (`loot_progress_bar`) above survivor!
            rtType.GetMethod("StartMapChannelAction", flags)?.Invoke(rt, new object[] { 5.0f });
        }
        else if (_step == 41 && t - _stepTime >= 1.4f)
        {
            _step = 42;
            _stepTime = t;
            bool chActive = (bool)(GetMember(rt, "IsMapChanneling") ?? false);
            float chProg = (float)(GetMember(rt, "MapChannelProgress") ?? 0f);
            Debug.Log($"[OWDIAG_CHANNEL_BAR] active={chActive} progress={chProg:F2}");
            Shot("ow_02b_map_channel_bar");
            // Deal 2 HP damage to verify damage IMMEDIATELY interrupts the 5s channel bar!
            object ch = GetMember(curBattle, "Character");
            object hpStat = GetMember(ch, "Stats")?.GetType().GetProperty("Item")?.GetValue(GetMember(ch, "Stats"), new object[] { "health" });
            double hpBefore = (double)(hpStat?.GetType().GetMethod("GetAmount", flags)?.Invoke(hpStat, null) ?? 100.0);
            hpStat?.GetType().GetMethod("SetAmount", flags)?.Invoke(hpStat, new object[] { hpBefore - 2.0 });
        }
        else if (_step == 42 && t - _stepTime >= 0.35f)
        {
            _step = 50;
            _stepTime = t;
            bool interrupted = !(bool)(GetMember(rt, "IsMapChanneling") ?? true);
            Debug.Log($"[OWDIAG_CHANNEL_INTERRUPT] interruptedByDamage={interrupted}");
            // Keep any nearby wild zombie in home from interrupting the diagnostic 0.9s map-open channel!
            try
            {
                object ch = GetMember(curBattle, "Character");
                Vector3 pPos = (Vector3)GetMember(ch, "Position");
                object loc = GetMember(curBattle, "Location");
                var chars = GetMember(loc, "Characters") as System.Collections.IEnumerable;
                if (chars != null)
                {
                    foreach (object c in chars)
                    {
                        if (c == ch) continue;
                        Vector3 cp = (Vector3)GetMember(c, "Position");
                        if ((cp - pPos).sqrMagnitude < 400f)
                        {
                            object stats = GetMember(c, "Stats");
                            object zHp = stats?.GetType().GetProperty("Item")?.GetValue(stats, new object[] { "health" });
                            zHp?.GetType().GetMethod("SetAmount", flags)?.Invoke(zHp, new object[] { 0.0 });
                        }
                    }
                }
            }
            catch { }
            // Now start a 0.9s channel in diag so it completes and opens GlobalMap additively over live Battle!
            rtType.GetMethod("StartMapChannelAction", flags)?.Invoke(rt, new object[] { 0.9f });
        }
        else if (_step == 9 && t - _stepTime >= 3.2f)
        {
            object activeCell = GetMember(session, "ActiveCell");
            if (!Equals(activeCell, _owTargetCell) && t - _stepTime < 12.0f) return;

            _step = 10;
            _stepTime = t;
            object capsAfter = rtType.GetMethod("GetTravelCapabilities", flags)?.Invoke(rt, null);
            int energyAfter = (int)(GetMember(capsAfter, "AvailableEnergy") ?? -1);
            int neighbors = (int)(GetMember(streamer, "ActiveNeighborCount") ?? -1);
            float navMs = (float)(GetMember(streamer, "LastAsyncNavMeshMs") ?? -1f);
            bool isHomeOutpost = (bool)(GetMember(curBattle, "IsHome") ?? false);
            int tx = (int)GetMember(_owTargetCell, "X");
            int ty = (int)GetMember(_owTargetCell, "Y");
            string cellPath = Path.Combine(Application.persistentDataPath, "openworld_64", "cells", $"c_{tx:D2}_{ty:D2}.json");
            object home = GetMember(GetMember(session, "World"), "HomeCell");
            string homePath = Path.Combine(Application.persistentDataPath, "openworld_64", "cells", $"c_{(int)GetMember(home, "X"):D2}_{(int)GetMember(home, "Y"):D2}.json");
            var bldBtnType = Type.GetType("Assets.Core.Game.Battle.Gui.MainUI.Buttons.BuilderButtonContoller, Client");
            var bldBtn = bldBtnType != null ? UnityEngine.Object.FindFirstObjectByType(bldBtnType) as Component : null;
            bool bldBtnActive = bldBtn != null && bldBtn.gameObject.activeInHierarchy;
            Debug.Log($"[OWDIAG_FAST_TRAVEL_DONE] activeCell={activeCell} energy={_owEnergyBefore}->{energyAfter} isHomeOutpost={isHomeOutpost} builderBtnActive={bldBtnActive} homeCellSaved={File.Exists(homePath)} targetCellSaved={File.Exists(cellPath)} neighbors={neighbors} navMs={navMs:F1}");
            Shot("ow_05_wild_cell_after_ft");
        }
        else if (_step == 10 && t - _stepTime >= 0.6f)
        {
            _step = 11;
            _stepTime = t;
            // M3: Force-spawn a persistent named BotProfile in this wild cell to test live rendering + utility tactical AI
            object meta = GetMember(session, "Meta");
            var bots = GetMember(meta, "Bots") as System.Collections.IList;
            if (bots != null && bots.Count > 0 && botBridge != null)
            {
                object bot = bots[0];
                botBridgeType.GetMethod("ForceSpawnBotForDiagnostics", flags)?.Invoke(botBridge, new object[] { curBattle, bot, false });
                Debug.Log($"[OWDIAG_BOT_SPAWN_REQ] bot={GetMember(bot, "DisplayName")} archetype={GetMember(bot, "Archetype")} weapon={GetMember(bot, "WeaponId")}");
            }
        }
        else if (_step == 11 && t - _stepTime >= 2.2f)
        {
            _step = 12;
            _stepTime = t;
            var ctrls = GetMember(botBridge, "ActiveBotControllers") as System.Collections.IList;
            if (ctrls != null && ctrls.Count > 0)
            {
                _owSpawnedBotAi = ctrls[0];
                object botModel = GetMember(_owSpawnedBotAi, "_botModel");
                object prof = GetMember(_owSpawnedBotAi, "Profile");
                Vector3 botPos = (Vector3)GetMember(botModel, "Position");
                // Position player cleanly 2.6m away so live bot + HUD + world are framed right in the center!
                object playerCh = GetMember(curBattle, "Character");
                Vector3 nearPos = botPos + new Vector3(2.4f, 0f, -1.8f);
                playerCh?.GetType().GetMethod("SetPosition", new[] { typeof(Vector3), typeof(bool), typeof(bool), typeof(bool) })
                    ?.Invoke(playerCh, new object[] { nearPos, true, true, true });
                object charsMap = GetMember(curBattle, "Characters");
                object pCtrl = charsMap?.GetType().GetProperty("Item")?.GetValue(charsMap, new object[] { playerCh });
                if (pCtrl is Component pc)
                {
                    var ag = pc.GetComponent<UnityEngine.AI.NavMeshAgent>();
                    if (ag != null && ag.enabled) ag.Warp(nearPos);
                    pc.transform.position = nearPos;
                }
                Debug.Log($"[OWDIAG_BOT_LIVE] name={GetMember(prof, "DisplayName")} state={GetMember(_owSpawnedBotAi, "State")} botPos={botPos} hp={GetStatValue(botModel, "health")}");
            }
            else
            {
                Debug.LogWarning("[OWDIAG_BOT_LIVE] No active bot controller attached!");
            }
        }
        else if (_step == 12 && t - _stepTime >= 0.7f)
        {
            _step = 13;
            _stepTime = t;
            Shot("ow_06_live_bot_encounter");

            // Trigger TakeCoverAndHeal (<55% HP) on the live bot AI
            if (_owSpawnedBotAi != null)
            {
                object botModel = GetMember(_owSpawnedBotAi, "_botModel");
                object prof = GetMember(_owSpawnedBotAi, "Profile");
                float maxHp = (float)(GetMember(prof, "MaxHp") ?? 100f);
                object stats = GetMember(botModel, "Stats");
                object hpStat = stats?.GetType().GetProperty("Item")?.GetValue(stats, new object[] { "health" });
                hpStat?.GetType().GetMethod("SetAmount", flags)?.Invoke(hpStat, new object[] { (double)(maxHp * 0.45f) });
            }
        }
        else if (_step == 13 && t - _stepTime >= 0.8f)
        {
            _step = 14;
            _stepTime = t;
            if (_owSpawnedBotAi != null)
            {
                Debug.Log($"[OWDIAG_BOT_STATE_MIDHP] state={GetMember(_owSpawnedBotAi, "State")}");
                object botModel = GetMember(_owSpawnedBotAi, "_botModel");
                object prof = GetMember(_owSpawnedBotAi, "Profile");
                float maxHp = (float)(GetMember(prof, "MaxHp") ?? 100f);
                object stats = GetMember(botModel, "Stats");
                object hpStat = stats?.GetType().GetProperty("Item")?.GetValue(stats, new object[] { "health" });
                hpStat?.GetType().GetMethod("SetAmount", flags)?.Invoke(hpStat, new object[] { (double)(maxHp * 0.15f) });
            }
        }
        else if (_step == 14 && t - _stepTime >= 0.8f)
        {
            _step = 15;
            _stepTime = t;
            if (_owSpawnedBotAi != null)
            {
                Debug.Log($"[OWDIAG_BOT_STATE_LOWHP] state={GetMember(_owSpawnedBotAi, "State")}");
            }

            // M4: Test TRUE continuous single-scene walking across a cell border using REAL SingleDpadProducer!
            // Zero scene reload, zero flicker, zero animation loop!
            object prevCell = GetMember(session, "ActiveCell");
            _owBattleBeforeWalk = curBattle;
            float cellSpanX = (float)(GetMember(streamer, "CellSpanX") ?? 80f);
            Vector3 startEdgePos = new Vector3(cellSpanX * 0.5f - 5.5f, 0f, 0f);
            object playerCh = GetMember(curBattle, "Character");
            playerCh?.GetType().GetMethod("SetPosition", new[] { typeof(Vector3), typeof(bool), typeof(bool), typeof(bool) })
                ?.Invoke(playerCh, new object[] { startEdgePos, true, true, true });
            object charsMap = GetMember(curBattle, "Characters");
            object pCtrl = charsMap?.GetType().GetProperty("Item")?.GetValue(charsMap, new object[] { playerCh });
            if (pCtrl is Component pc) pc.transform.position = startEdgePos;

            object mainUi = GetMember(GetMember(GetMember(curBattle, "BattleUiController"), "Container"), "MainUiController");
            object dpadProd = GetMember(mainUi, "_singleDpadProducer");
            dpadProd?.GetType().GetMethod("Add", flags)?.Invoke(dpadProd, new object[] { new Vector2(0.7071f, 0.7071f), 1.0f });
            Debug.Log($"[OWDIAG_SEAMLESS_WALK_START] from={prevCell} startPos={startEdgePos} cellSpanX={cellSpanX:F1} hasProducer={(dpadProd != null)}");
        }
        else if (_step == 15)
        {
            object mainUi = GetMember(GetMember(GetMember(curBattle, "BattleUiController"), "Container"), "MainUiController");
            object dpadProd = GetMember(mainUi, "_singleDpadProducer");
            dpadProd?.GetType().GetMethod("Add", flags)?.Invoke(dpadProd, new object[] { new Vector2(0.7071f, 0.7071f), 1.0f });
            if (t - _stepTime >= 1.5f)
            {
                _step = 155;
                _stepTime = t;
                Vector3 midPos = (Vector3)GetMember(GetMember(curBattle, "Character"), "Position");
                Debug.Log($"[OWDIAG_SEAMLESS_WALK_MID] activeCell={GetMember(session, "ActiveCell")} pos={midPos} sameBattle={ReferenceEquals(_owBattleBeforeWalk, curBattle)}");
                Shot("ow_07a_mid_crossing");
            }
        }
        else if (_step == 155)
        {
            object mainUi = GetMember(GetMember(GetMember(curBattle, "BattleUiController"), "Container"), "MainUiController");
            object dpadProd = GetMember(mainUi, "_singleDpadProducer");
            if (t - _stepTime < 2.4f)
            {
                dpadProd?.GetType().GetMethod("Add", flags)?.Invoke(dpadProd, new object[] { new Vector2(0.7071f, 0.7071f), 1.0f });
                return;
            }
            // Stop walking cleanly via real SingleDpadProducer.Stop()!
            dpadProd?.GetType().GetMethod("Stop", flags)?.Invoke(dpadProd, null);

            _step = 16;
            _stepTime = t;
            object afterCell = GetMember(session, "ActiveCell");
            int shiftCnt = (int)(GetMember(streamer, "SeamlessInPlaceShifts") ?? 0);
            int neighbors = (int)(GetMember(streamer, "ActiveNeighborCount") ?? -1);
            float navMs = (float)(GetMember(streamer, "LastAsyncNavMeshMs") ?? -1f);
            object playerCh = GetMember(curBattle, "Character");
            Vector3 finalPos = (Vector3)GetMember(playerCh, "Position");
            bool sameBattle = ReferenceEquals(_owBattleBeforeWalk, curBattle);
            string activeStates = DumpActiveStates(playerCh);
            Debug.Log($"[OWDIAG_SEAMLESS_WALK_DONE] sameBattleScene={sameBattle} activeCell={afterCell} pos={finalPos} crossings={shiftCnt} states=[{activeStates}] neighbors={neighbors} navMs={navMs:F1}");

            // Verify Watchtower East City barrier gating (blocked -> unlocked)
            Type pfType = Type.GetType("Client.Core.OpenWorld.GridPathfinder, Client");
            Type genType = Type.GetType("Client.Core.OpenWorld.WorldGenerator64, Client");
            object world = GetMember(session, "World");
            object meta = GetMember(session, "Meta");
            object caps = rtType.GetMethod("GetTravelCapabilities", flags)?.Invoke(rt, null);
            object eastCity = Activator.CreateInstance(coordType, new object[] { 52, 33 });
            object[] chk1 = new object[] { world, meta, eastCity, caps, null };
            bool beforeUnlock = (bool)(pfType?.GetMethod("CanEnterCell", sflags)?.Invoke(null, chk1) ?? true);
            string passEastId = genType?.GetField("PassEastId", sflags)?.GetValue(null) as string;
            session.GetType().GetMethod("UnlockWatchtowerPass", flags)?.Invoke(session, new object[] { passEastId });
            object[] chk2 = new object[] { world, meta, eastCity, caps, null };
            bool afterUnlock = (bool)(pfType?.GetMethod("CanEnterCell", sflags)?.Invoke(null, chk2) ?? false);
            Debug.Log($"[OWDIAG_BARRIER_CHECK] eastCityBefore={beforeUnlock} reason='{chk1[4]}' eastCityAfterUnlock={afterUnlock} neighbors={neighbors} navMs={navMs:F1}");

            Shot("ow_07_seamless_border_cell");
        }
        else if (_step == 16 && t - _stepTime >= 0.8f)
        {
            _step = 17;
            Debug.Log($"[OWDIAG_DONE] exceptions={_exceptions} errors={_errors}");
            Application.Quit(0);
        }
    }

    private static void DumpGlobalMapDebug(string tag, object mapAdapter, object session)
    {
        bool kw = Shader.IsKeywordEnabled("FOGMASKDISABLED");
        var fowType = Type.GetType("MapFogOfWar, Client");
        var fow = fowType != null ? UnityEngine.Object.FindFirstObjectByType(fowType) as Behaviour : null;
        int l2Count = 0;
        string l2Other = "";
        string nearObjs = "";
        var allR = UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None);
        Vector3 homeW = Vector3.zero;
        if (mapAdapter != null)
        {
            object home = GetMember(GetMember(session, "World"), "HomeCell");
            var m = mapAdapter.GetType().GetMethod("CellToWorld", new[] { home.GetType(), typeof(float) });
            if (m != null) homeW = (Vector3)m.Invoke(mapAdapter, new[] { home, 0f });
        }
        for (int i = 0; i < allR.Length; i++)
        {
            Renderer r = allR[i];
            if (r == null || !r.enabled || !r.gameObject.activeInHierarchy) continue;
            if (r.gameObject.layer == 2)
            {
                l2Count++;
                if (!r.gameObject.name.StartsWith("FogClear_")) l2Other += $"{r.gameObject.name}({r.bounds.size}),";
            }
            else if (Vector3.Distance(r.bounds.center, homeW) < 25f
                && !r.gameObject.name.StartsWith("TerrainBiome")
                && !r.gameObject.name.StartsWith("OW")
                && r.gameObject.name != "Paper"
                && r.gameObject.name != "Clouds"
                && !r.gameObject.name.StartsWith("Cell_"))
            {
                Transform t = r.transform;
                string p = t.name;
                while (t.parent != null) { t = t.parent; p = t.name + "/" + p; }
                nearObjs += $"{p}@{r.bounds.center}|";
            }
        }
        string fogPx = "null";
        if (fow != null)
        {
            var rt = GetMember(fow, "_fogTexture") as RenderTexture;
            if (rt != null)
            {
                var prev = RenderTexture.active;
                RenderTexture.active = rt;
                var tex = new Texture2D(rt.width, rt.height, TextureFormat.RGBA32, false);
                tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
                tex.Apply();
                RenderTexture.active = prev;
                Color cCorner = tex.GetPixel(4, 4);
                Color cCenter = tex.GetPixel(rt.width / 2, rt.height / 2);
                Color cRight = tex.GetPixel(rt.width - 5, rt.height / 2);
                fogPx = $"{rt.width}x{rt.height} corner={cCorner} center={cCenter} right={cRight}";
                UnityEngine.Object.Destroy(tex);
            }
        }
        Debug.Log($"[OWDIAG_MAPDBG_{tag}] FOGMASKDISABLED={kw} fowEnabled={fow?.enabled} fogRT=[{fogPx}] l2Count={l2Count} l2Other=[{l2Other}] nearHome=[{nearObjs}]");
    }

    private static void DumpLegacyVerification(object gm, object player, object loc)
    {
        var flags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
        object refs = GetMember(gm, "References");
        object tr = GetMember(player, "TrophyRoad");
        var allChapters = tr != null ? GetMember(tr, "AllChapters") as System.Collections.IEnumerable : null;
        int chCnt = 0;
        if (allChapters != null) foreach (var _ in allChapters) chCnt++;

        object bld = GetMember(loc, "BuilderModel");
        object furns = bld != null ? GetMember(bld, "Furnitures") : null;
        object fnds = bld != null ? GetMember(bld, "Foundations") : null;
        object walls = bld != null ? GetMember(bld, "Walls") : null;
        object furnCnt = furns != null ? GetMember(furns, "Count") : null;
        object fndCnt = fnds != null ? GetMember(fnds, "Count") : null;
        object wallCnt = walls != null ? GetMember(walls, "Count") : null;

        object reses = GetMember(player, "Researches");
        var rIdx = reses?.GetType().GetProperty("Item");
        object rHatchet = rIdx?.GetValue(reses, new object[] { "research_001" });
        object rRadio = rIdx?.GetValue(reses, new object[] { "research_buildingsite_radiotable" });
        object rChopper = rIdx?.GetValue(reses, new object[] { "research_buildingsite_chopper" });
        string hatchetState = rHatchet?.GetType().GetMethod("GetRecipeState", flags)?.Invoke(rHatchet, new object[] { player })?.ToString();
        string radioState = rRadio?.GetType().GetMethod("GetRecipeState", flags)?.Invoke(rRadio, new object[] { player })?.ToString();
        string chopperState = rChopper?.GetType().GetMethod("GetRecipeState", flags)?.Invoke(rChopper, new object[] { player })?.ToString();
        string chopperReason = GetMember(rChopper, "Description")?.GetType().GetMethod("GetReasonDescriptionLocalized", flags)?.Invoke(GetMember(rChopper, "Description"), new object[] { player }) as string;

        object wbs = GetMember(refs, "Workbenches");
        object sawmill = wbs?.GetType().GetProperty("Item")?.GetValue(wbs, new object[] { "workbench_sawmill" });
        var smRecs = GetMember(sawmill, "Recipes") as System.Collections.IDictionary;
        object plankTime = smRecs != null && smRecs.Contains("resource_plank_1") ? smRecs["resource_plank_1"] : null;

        var trBtn = UnityEngine.Object.FindFirstObjectByType(Type.GetType("Assets.Core.Game.Dialogs.TrophyRoad.TrophyRoadButton, Client")) as Component;
        var dlBtn = UnityEngine.Object.FindFirstObjectByType(Type.GetType("Assets.Core.Game.Dialogs.OverlayDialogs.DailyLogin.DialogButton.DailyLoginButtonController, Client")) as Component;
        var stBtn = UnityEngine.Object.FindFirstObjectByType(Type.GetType("Assets.Core.Game.Battle.Gui.MainUI.Buttons.StoreButton.StoreButtonController, Client")) as Component;
        var sbBtn = UnityEngine.Object.FindFirstObjectByType(Type.GetType("Assets.Core.Game.Battle.Gui.MainUI.Buttons.SwitchBaseButtonController, Client")) as Component;

        // Check GlobalMap Bunker Alpha & Farm & Trees_01_1 requirements at Level 1!
        object gmaps = GetMember(refs, "GlobalMaps");
        object gm0 = gmaps?.GetType().GetProperty("Item")?.GetValue(gmaps, new object[] { "0" });
        var gmLocs = GetMember(gm0, "Locations") as System.Collections.IDictionary;
        string gmCheck = "";
        foreach (string lid in new[] { "Trees_01_1", "Stones_01_5", "Farm_01", "Motel", "Tower_town", "Shelter_01_8", "Port" })
        {
            if (gmLocs != null && gmLocs.Contains(lid))
            {
                object ld = gmLocs[lid];
                var reqs = GetMember(ld, "Requirements") as System.Collections.IDictionary;
                bool ok = true;
                if (reqs != null)
                {
                    foreach (System.Collections.DictionaryEntry de in reqs)
                    {
                        var chk = de.Value?.GetType().GetMethod("Check", new[] { Type.GetType("Assets.Core.Models.Entity.IEntity, Client"), Type.GetType("Assets.Core.Models.Arguments.IArguments, Client") });
                        if (chk != null && !(bool)chk.Invoke(de.Value, new object[] { player, null })) ok = false;
                    }
                }
                gmCheck += $"{lid}={ok},";
            }
        }

        double plankVal = 0;
        if (plankTime != null)
        {
            var gen = plankTime.GetType().GetMethod("Generate", flags);
            if (gen != null)
            {
                var p = gen.GetParameters();
                object[] pArgs = new object[p.Length];
                if (p.Length >= 1) pArgs[0] = player;
                plankVal = Convert.ToDouble(gen.Invoke(plankTime, pArgs));
            }
        }

        Debug.Log($"[TDIAG_LEGACY] trChapters={chCnt} trBtnActive={trBtn?.gameObject.activeInHierarchy} dailyBtnActive={dlBtn?.gameObject.activeInHierarchy} storeBtnActive={stBtn?.gameObject.activeInHierarchy} switchBaseActive={sbBtn?.gameObject.activeInHierarchy} homeFoundaments={fndCnt} homeWalls={wallCnt} homeFurnitures={furnCnt} hatchet={hatchetState} radio={radioState} chopper={chopperState} chopperReason='{chopperReason}' plankTimeSec={plankVal:F0} gmOpen=[{gmCheck}]");
    }

    private static object FindNearestPineTree(object loc, object ch)
    {
        var zombiePositions = new List<Vector3>();
        object chars = GetMember(loc, "Characters");
        if (chars is System.Collections.IEnumerable chEnum)
        {
            foreach (object c in chEnum)
            {
                object val = GetMember(c, "Value") ?? c;
                if (val == ch) continue;
                object posObj = GetMember(val, "Position");
                if (posObj is Vector3 zp) zombiePositions.Add(zp);
            }
        }
        var resObjs = GetMember(loc, "ResourceObjects") as System.Collections.IEnumerable;
        object bestTree = null;
        float bestScore = float.MaxValue;
        Vector3 pPos = (Vector3)GetMember(ch, "Position");
        if (resObjs != null)
        {
            foreach (object ro in resObjs)
            {
                string id = GetMember(ro, "Id") as string;
                string locId = GetMember(ro, "LocationObjectId") as string;
                int amt = (int)(GetMember(ro, "Amount") ?? 0);
                if (amt > 0 && ((id != null && id.Contains("pine_tree")) || (locId != null && locId.Contains("pine_tree"))))
                {
                    Vector3 rp = (Vector3)GetMember(ro, "Position");
                    float minZDist = 999f;
                    foreach (var zp in zombiePositions)
                    {
                        float zd = Vector3.Distance(rp, zp);
                        if (zd < minZDist) minZDist = zd;
                    }
                    float score = Vector3.Distance(pPos, rp) + (minZDist < 12f ? 1000f : 0f);
                    if (score < bestScore) { bestScore = score; bestTree = ro; }
                }
            }
        }
        return bestTree;
    }

    private static void GiveItemToPlayer(object gm, object player, string itemId, int amount)
    {
        try
        {
            var flags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
            object refs = GetMember(gm, "References");
            var initNode = new Dictionary<string, object> { ["id"] = itemId, ["amount"] = amount };
            var buildStack = refs?.GetType().GetMethod("BuildInventoryStack", flags);
            object stack = buildStack?.Invoke(refs, new object[] { itemId, initNode });
            object ch = GetMember(player, "Character");
            object invs = GetMember(ch, "Inventories");
            Type stackIface = Type.GetType("Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack, Client");
            var addMethod = invs?.GetType().GetMethod("Add", new[] { stackIface });
            addMethod?.Invoke(invs, new object[] { stack });
            Debug.Log($"[TDIAG] Gave player {amount}x {itemId} (stack={stack != null}, invs={invs != null}, addMethod={addMethod != null})");
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"[TDIAG] GiveItemToPlayer failed: {ex.InnerException?.GetType().Name}: {ex.InnerException?.Message ?? ex.Message}");
        }
    }

    private static void DumpQuestsAndResources(object player, object loc)
    {
        var counts = new Dictionary<string, int>();
        var resObjs = GetMember(loc, "ResourceObjects") as System.Collections.IEnumerable;
        if (resObjs != null)
        {
            foreach (object ro in resObjs)
            {
                string key = $"{GetMember(ro, "Id")}/{GetMember(ro, "LocationObjectId")}";
                int amt = (int)(GetMember(ro, "Amount") ?? 0);
                if (amt > 0)
                {
                    counts.TryGetValue(key, out int c);
                    counts[key] = c + 1;
                }
            }
        }
        string rSummary = "";
        foreach (var kv in counts) rSummary += $"{kv.Key}={kv.Value},";
        Debug.Log($"[TDIAG_RESOURCES] {rSummary}");

        object quests = GetMember(player, "QuestsNew");
        object active = GetMember(quests, "ActiveQuests") ?? GetMember(quests, "_activeQuests");
        string qSummary = "";
        if (active is System.Collections.IEnumerable qEnum)
        {
            foreach (object q in qEnum)
            {
                object val = GetMember(q, "Value") ?? q;
                string qid = GetMember(val, "Id") as string ?? GetMember(GetMember(val, "Description"), "Id") as string ?? val?.ToString();
                qSummary += qid + ",";
            }
        }
        Debug.Log($"[TDIAG_QUESTS] [{qSummary}]");
    }

    private static void DumpTreeFullState(string tag, object gm, object ch, object loc)
    {
        object ic = GetMember(gm, "InputController");
        object im = GetMember(ic, "InputModel");
        object sm = GetMember(im, "StateMachine");
        object blocker = GetMember(ic, "_inputBlocker");
        object dmv = GetMember(GetMember(gm, "ModelView"), "DialogsModel");
        object player = GetMember(gm, "Player");
        Debug.Log($"[TDIAG_{tag}] states=[{DumpActiveStates(ch)}] pos={GetMember(ch, "Position")} useTarget={GetMember(GetMember(ch, "UseTarget"), "Item")} inputState={GetMember(sm, "State")} manualCursor={GetMember(sm, "ManualCursor")} blocked={GetMember(blocker, "_isBlocked")} anyDlg={GetMember(dmv, "IsAnyDialogOpened")} curDlg='{GetMember(dmv, "CurrentDialogId")}' curOverlay='{GetMember(dmv, "CurrentOverlayDialogId")}' overlayCnt={GetMember(dmv, "OpenedOverlayDialogsCount")} blockDpad={GetMember(dmv, "BlockDpad")} lvl={GetMember(player, "Level")}");
        DumpActions("TDIAG_" + tag + "_ACTS", GetMember(loc, "Actions"));
    }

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

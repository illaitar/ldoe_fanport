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
            if (args[i] == "-ldoe-diag-shot" || args[i] == "-ldoe-diag-e2e")
            {
                GameObject go = new GameObject("_LdoeDiagShotRunner");
                UnityEngine.Object.DontDestroyOnLoad(go);
                LdoeDiagShotRunner runner = go.AddComponent<LdoeDiagShotRunner>();
                runner.Prefix = args[i + 1];
                runner.FullE2E = args[i] == "-ldoe-diag-e2e";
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
        Type t = obj.GetType();
        var flags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
        var p = t.GetProperty(name, flags);
        if (p != null) return p.GetValue(obj);
        var f = t.GetField(name, flags);
        if (f != null) return f.GetValue(obj);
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
        if (!FullE2E)
        {
            if (_step == 0 && t >= 2.5f) { _step = 1; Shot("01_loading"); }
            else if (_step == 1 && t >= 19.0f) { _step = 2; Shot("02_main"); }
            else if (_step == 2 && t >= 27.0f) { _step = 3; Shot("03_late"); }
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
}

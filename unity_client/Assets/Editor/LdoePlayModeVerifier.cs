using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class LdoePlayModeVerifier
{
    private const string SentinelPath = "/tmp/ldoe_playmode_run.flag";
    private const string ReportPath = "/tmp/ldoe_playmode_report.txt";
    private const string ScreenshotDir = "/tmp/ldoe_playmode_shots";

    private static bool _active;
    private static double _startTime;
    private static double _stageTime;
    private static double _lastTraceTime;
    private static double _firstExceptionTime;
    private static int _stage;
    private static bool _confirmedCustomization;
    private static readonly StringBuilder _log = new StringBuilder();
    private static readonly Dictionary<string, int> _uniqueExceptions = new Dictionary<string, int>();
    private static readonly Dictionary<string, int> _uniqueErrors = new Dictionary<string, int>();
    private static int _exceptionCount;
    private static int _errorCount;

    static LdoePlayModeVerifier()
    {
        EditorApplication.update += OnEditorUpdate;
        EditorApplication.playModeStateChanged += OnPlayModeChanged;
    }

    [MenuItem("LDOE/Run Automated PlayMode Boot Check")]
    public static void StartAutomatedBootCheck()
    {
        File.WriteAllText(SentinelPath, DateTime.UtcNow.ToString("O"));
        Directory.CreateDirectory(ScreenshotDir);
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
            _lastTraceTime = -10;
            _firstExceptionTime = -1;
            _stage = 0;
            _confirmedCustomization = false;
            _exceptionCount = 0;
            _errorCount = 0;
            _log.Clear();
            _uniqueExceptions.Clear();
            _uniqueErrors.Clear();
            Application.logMessageReceived += OnLog;
            _log.AppendLine("[PlayModeVerifier] Entered PlayMode on Start.unity");
        }
        else if (state == PlayModeStateChange.ExitingPlayMode && _active)
        {
            Application.logMessageReceived -= OnLog;
            _active = false;
            FinishReport();
        }
    }

    private static void OnLog(string condition, string stackTrace, LogType type)
    {
        if (type == LogType.Exception)
        {
            if (stackTrace != null && stackTrace.Contains("UnityEditor.Search.SearchDatabase"))
            {
                return;
            }

            _exceptionCount++;
            if (_firstExceptionTime < 0)
            {
                _firstExceptionTime = EditorApplication.timeSinceStartup;
            }
            string firstFrame = "";
            if (!string.IsNullOrEmpty(stackTrace))
            {
                int nl = stackTrace.IndexOf('\n');
                firstFrame = nl >= 0 ? stackTrace.Substring(0, nl) : stackTrace;
            }
            string key = condition + " | " + firstFrame;
            if (!_uniqueExceptions.TryGetValue(key, out int count))
            {
                _uniqueExceptions[key] = 1;
                _log.AppendLine("[EXCEPTION] " + condition);
                _log.AppendLine(stackTrace);
            }
            else
            {
                _uniqueExceptions[key] = count + 1;
            }
        }
        else if (type == LogType.Error)
        {
            _errorCount++;
            if (!_uniqueErrors.TryGetValue(condition, out int count))
            {
                _uniqueErrors[condition] = 1;
                _log.AppendLine("[ERROR] " + condition);
            }
            else
            {
                _uniqueErrors[condition] = count + 1;
            }
        }
    }

    private static object GetMember(object obj, string name)
    {
        if (obj == null) return null;
        const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
        for (Type t = obj.GetType(); t != null; t = t.BaseType)
        {
            PropertyInfo p = t.GetProperty(name, flags);
            if (p != null) return p.GetValue(obj);
            FieldInfo f = t.GetField(name, flags);
            if (f != null) return f.GetValue(obj);
        }
        return null;
    }

    private static string GetLoadedScenesSummary()
    {
        List<string> names = new List<string>();
        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            Scene s = SceneManager.GetSceneAt(i);
            names.Add($"{s.name}({(s.isLoaded ? "loaded" : "loading")})");
        }
        return string.Join(",", names);
    }

    private static string DescribeBootState(object gm)
    {
        if (gm == null) return "gm=null";
        object mv = GetMember(gm, "ModelView");
        object mdmv = GetMember(mv, "ModalDialogModelView");
        object dmv = GetMember(mv, "DialogsModel");
        object mdId = GetMember(mdmv, "CurrentDialogId");
        object dlgId = GetMember(dmv, "CurrentDialogId");
        object ovId = GetMember(dmv, "CurrentOverlayDialogId");
        object gsm = GetMember(gm, "GameSceneManager");
        object gsmLoading = GetMember(gsm, "IsLoading");
        object curScene = GetMember(gsm, "CurrentScene");
        object curSceneId = GetMember(GetMember(curScene, "View"), "Id");
        return $"modal='{mdId}', dlg='{dlgId}', ov='{ovId}', scene='{curSceneId}', gsmLoad={gsmLoading}, scenes=[{GetLoadedScenesSummary()}]";
    }

    private static void InspectBattleVisualState(object gm)
    {
        try
        {
            _log.AppendLine($"[VISUAL_DIAG] QualityLevel={QualitySettings.GetQualityLevel()} ({QualitySettings.names[QualitySettings.GetQualityLevel()]}), Fog={RenderSettings.fog}, AmbientSky={RenderSettings.ambientSkyColor}, GlobalFogColor={Shader.GetGlobalColor("_FogColor")}, FarFogPower={Shader.GetGlobalFloat("_FarFogPower")}");
            foreach (Camera c in UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsSortMode.None))
            {
                if (!c.gameObject.activeInHierarchy) continue;
                var uacd = c.GetComponent("UniversalAdditionalCameraData");
                string camType = uacd != null ? (GetMember(uacd, "renderType")?.ToString() ?? "?") : "NO_UACD";
                _log.AppendLine($"  [CAM] '{c.name}' enabled={c.enabled} depth={c.depth} clear={c.clearFlags} bg={c.backgroundColor} rt={(c.targetTexture != null ? c.targetTexture.name : "null")} uacd={camType} cullingMask=0x{c.cullingMask:X}");
            }
            foreach (UnityEngine.UI.Graphic g in UnityEngine.Object.FindObjectsByType<UnityEngine.UI.Graphic>(FindObjectsSortMode.None))
            {
                if (!g.enabled || !g.gameObject.activeInHierarchy) continue;
                RectTransform rt = g.rectTransform;
                if (rt == null || g.canvas == null) continue;
                Rect r = rt.rect;
                Rect cr = g.canvas.rootCanvas.GetComponent<RectTransform>().rect;
                if (r.width >= cr.width * 0.7f && r.height >= cr.height * 0.7f)
                {
                    float effAlpha = g.color.a * g.canvasRenderer.GetAlpha();
                    CanvasGroup[] cgs = g.GetComponentsInParent<CanvasGroup>(false);
                    foreach (CanvasGroup cg in cgs) effAlpha *= cg.alpha;
                    if (effAlpha > 0.02f)
                    {
                        string matName = g.material != null ? g.material.name : "null";
                        string shName = g.material != null && g.material.shader != null ? g.material.shader.name : "null";
                        _log.AppendLine($"  [FS_GRAPHIC] '{g.gameObject.name}' parent='{g.transform.parent?.name}' canvas='{g.canvas.rootCanvas.name}' mode={g.canvas.rootCanvas.renderMode} col={g.color} effAlpha={effAlpha:F2} mat='{matName}' shader='{shName}'");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            _log.AppendLine($"[VISUAL_DIAG] error: {ex.Message}");
        }
    }

    private static void CaptureNamedCameraPng(string camName, string fileName)
    {
        try
        {
            Camera found = null;
            foreach (Camera c in UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsSortMode.None))
            {
                if (c.gameObject.activeInHierarchy && c.name == camName) { found = c; break; }
            }
            if (found == null) { _log.AppendLine($"[CAM_SHOT] '{camName}' not found"); return; }
            int w = 1280, h = 720;
            RenderTexture rt = new RenderTexture(w, h, 24);
            RenderTexture prevT = found.targetTexture;
            RenderTexture prevA = RenderTexture.active;
            found.targetTexture = rt;
            found.Render();
            RenderTexture.active = rt;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            tex.Apply();
            found.targetTexture = prevT;
            RenderTexture.active = prevA;
            UnityEngine.Object.DestroyImmediate(rt);
            byte[] png = tex.EncodeToPNG();
            UnityEngine.Object.DestroyImmediate(tex);
            string fullPath = Path.Combine(ScreenshotDir, fileName);
            File.WriteAllBytes(fullPath, png);
            _log.AppendLine($"[CAM_SHOT] Saved {fullPath} via '{camName}' ({png.Length} bytes)");
        }
        catch (Exception ex)
        {
            _log.AppendLine($"[CAM_SHOT] Failed '{camName}': {ex.Message}");
        }
    }

    private static void InspectRenderersNearPlayer(object gm)
    {
        try
        {
            object player = GetMember(gm, "Player");
            object ch = GetMember(player, "Character");
            Vector3 pPos = (Vector3)(GetMember(ch, "Position") ?? Vector3.zero);
            _log.AppendLine($"[INSPECT] Player.Character.Position={pPos}");
            Renderer[] all = UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None);
            foreach (Renderer r in all)
            {
                if (!r.enabled || !r.gameObject.activeInHierarchy) continue;
                float d = Vector3.Distance(r.transform.position, pPos);
                if (d <= 4.5f)
                {
                    string matName = r.sharedMaterial != null ? r.sharedMaterial.name : "null";
                    string shaderName = r.sharedMaterial != null && r.sharedMaterial.shader != null ? r.sharedMaterial.shader.name : "null";
                    string texName = (r.sharedMaterial != null && r.sharedMaterial.HasProperty("_MainTex") && r.sharedMaterial.mainTexture != null) ? r.sharedMaterial.mainTexture.name : "null";
                    string layerName = LayerMask.LayerToName(r.gameObject.layer);
                    _log.AppendLine($"  [NEAR {d:F2}m] go='{r.gameObject.name}' parent='{r.transform.parent?.name}' layer='{layerName}' mat='{matName}' shader='{shaderName}' tex='{texName}'");
                }
            }
        }
        catch (Exception ex)
        {
            _log.AppendLine($"[INSPECT] error: {ex.Message}");
        }
    }

    private static void InspectDialogLayout(string label, object dialogObj)
    {
        try
        {
            Component comp = dialogObj as Component;
            if (comp == null)
            {
                _log.AppendLine($"[UI_LAYOUT {label}] dialogObj is null");
                return;
            }
            RectTransform rt = comp.GetComponent<RectTransform>();
            Canvas parentCanvas = comp.GetComponentInParent<Canvas>();
            Canvas rootCanvas = parentCanvas != null ? parentCanvas.rootCanvas : null;
            UnityEngine.UI.CanvasScaler scaler = rootCanvas != null ? rootCanvas.GetComponent<UnityEngine.UI.CanvasScaler>() : null;
            Vector3[] corners = new Vector3[4];
            if (rt != null) rt.GetWorldCorners(corners);
            _log.AppendLine(
                $"[UI_LAYOUT {label}] screen={Screen.width}x{Screen.height} " +
                $"go='{comp.gameObject.name}' parent='{comp.transform.parent?.name}' " +
                $"rootCanvas='{rootCanvas?.name}' mode={rootCanvas?.renderMode} pixelRect={rootCanvas?.pixelRect} scaleFactor={rootCanvas?.scaleFactor:F3} " +
                $"scalerMode={scaler?.uiScaleMode} refRes={scaler?.referenceResolution} match={scaler?.matchWidthOrHeight:F2} " +
                $"localPos={rt?.localPosition} localScale={rt?.localScale} anchoredPos={rt?.anchoredPosition} sizeDelta={rt?.sizeDelta} rect={rt?.rect} " +
                $"worldCorners=[BL={corners[0]}, TR={corners[2]}]");
        }
        catch (Exception ex)
        {
            _log.AppendLine($"[UI_LAYOUT {label}] error: {ex.Message}");
        }
    }

    private static void CaptureUiCanvasPng(string fileName, Canvas targetCanvas)
    {
        if (targetCanvas == null)
        {
            _log.AppendLine($"[UI_SHOT] null canvas for {fileName}");
            return;
        }
        RenderMode prevMode = targetCanvas.renderMode;
        Camera prevCam = targetCanvas.worldCamera;
        float prevPlane = targetCanvas.planeDistance;
        GameObject camGo = new GameObject("_TempUiShotCam");
        try
        {
            Camera cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.08f, 0.09f, 0.1f, 1f);
            cam.orthographic = true;
            cam.cullingMask = 1 << targetCanvas.gameObject.layer;
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 500f;
            cam.transform.position = new Vector3(0, 0, -100);
            int w = 1280, h = 720;
            RenderTexture rt = new RenderTexture(w, h, 24);
            cam.targetTexture = rt;
            targetCanvas.renderMode = RenderMode.ScreenSpaceCamera;
            targetCanvas.worldCamera = cam;
            targetCanvas.planeDistance = 100f;
            Canvas.ForceUpdateCanvases();
            cam.Render();
            RenderTexture prevActive = RenderTexture.active;
            RenderTexture.active = rt;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            tex.Apply();
            RenderTexture.active = prevActive;
            cam.targetTexture = null;
            UnityEngine.Object.DestroyImmediate(rt);
            byte[] png = tex.EncodeToPNG();
            UnityEngine.Object.DestroyImmediate(tex);
            string fullPath = Path.Combine(ScreenshotDir, fileName);
            File.WriteAllBytes(fullPath, png);
            _log.AppendLine($"[UI_SHOT] Saved {fullPath} from canvas='{targetCanvas.name}' ({png.Length} bytes)");
        }
        catch (Exception ex)
        {
            _log.AppendLine($"[UI_SHOT] Failed {fileName}: {ex.Message}");
        }
        finally
        {
            targetCanvas.renderMode = prevMode;
            targetCanvas.worldCamera = prevCam;
            targetCanvas.planeDistance = prevPlane;
            Canvas.ForceUpdateCanvases();
            UnityEngine.Object.DestroyImmediate(camGo);
        }
    }

    private static void CaptureMain3DCameraPng(string fileName)
    {
        try
        {
            Camera best = null;
            Camera[] all = UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsSortMode.None);
            foreach (Camera c in all)
            {
                if (!c.enabled || !c.gameObject.activeInHierarchy) continue;
                if (c.targetTexture != null) continue;
                if (c.name.IndexOf("MiniMap", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                if (c.name.IndexOf("Clouds", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                if (c.name.IndexOf("UI", StringComparison.OrdinalIgnoreCase) >= 0 && best != null) continue;
                if (best == null || (c.name.IndexOf("GameCamera", StringComparison.OrdinalIgnoreCase) >= 0) || (c.name.IndexOf("Main", StringComparison.OrdinalIgnoreCase) >= 0) || (!c.orthographic && best.orthographic))
                {
                    best = c;
                }
            }
            if (best == null)
            {
                _log.AppendLine($"[SHOT] No 3D camera found for {fileName}");
                return;
            }
            int w = 1280, h = 720;
            RenderTexture rt = new RenderTexture(w, h, 24);
            RenderTexture prevTarget = best.targetTexture;
            RenderTexture prevActive = RenderTexture.active;
            best.targetTexture = rt;
            best.Render();
            RenderTexture.active = rt;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            tex.Apply();
            best.targetTexture = prevTarget;
            RenderTexture.active = prevActive;
            UnityEngine.Object.DestroyImmediate(rt);
            byte[] png = tex.EncodeToPNG();
            UnityEngine.Object.DestroyImmediate(tex);
            string fullPath = Path.Combine(ScreenshotDir, fileName);
            File.WriteAllBytes(fullPath, png);
            _log.AppendLine($"[SHOT] Saved {fullPath} via cam='{best.name}' ({png.Length} bytes)");
        }
        catch (Exception ex)
        {
            _log.AppendLine($"[SHOT] Failed {fileName}: {ex.Message}");
        }
    }

    private static void ShowDialog(object gm, string dialogId)
    {
        object mv = GetMember(gm, "ModelView");
        object dmv = GetMember(mv, "DialogsModel");
        Type dpType = Type.GetType("Assets.Core.Manager.ModelViews.DialogParams, Client");
        object dp = Activator.CreateInstance(dpType, new object[] { dialogId, null });
        MethodInfo showMethod = dmv.GetType().GetMethod("ShowDialogAsync", BindingFlags.Public | BindingFlags.Instance);
        showMethod.Invoke(dmv, new object[] { dp, false });
    }

    private static void ShowOverlayDialog(object gm, string dialogId)
    {
        object mv = GetMember(gm, "ModelView");
        object dmv = GetMember(mv, "DialogsModel");
        Type dpType = Type.GetType("Assets.Core.Manager.ModelViews.DialogParams, Client");
        object dp = Activator.CreateInstance(dpType, new object[] { dialogId, null });
        MethodInfo showMethod = dmv.GetType().GetMethod("ShowOverlayDialog", BindingFlags.Public | BindingFlags.Instance);
        showMethod.Invoke(dmv, new object[] { dp });
    }

    private static void HideAllDialogs(object gm)
    {
        object mv = GetMember(gm, "ModelView");
        object dmv = GetMember(mv, "DialogsModel");
        dmv.GetType().GetMethod("HideDialog", BindingFlags.Public | BindingFlags.Instance)?.Invoke(dmv, null);
        dmv.GetType().GetMethod("HideAllOverlayDialogs", BindingFlags.Public | BindingFlags.Instance)?.Invoke(dmv, new object[] { true });
    }

    private static void OnEditorUpdate()
    {
        if (!_active || !EditorApplication.isPlaying)
        {
            return;
        }

        double elapsed = EditorApplication.timeSinceStartup - _startTime;
        Type gmType = Type.GetType("Assets.Core.Manager.GameManager, Client");
        object gm = gmType?.GetField("Instance", BindingFlags.Public | BindingFlags.Static)?.GetValue(null);
        bool loadCompleted = gm != null && (bool)(GetMember(gm, "LoadCompleted") ?? false);
        object gsm = GetMember(gm, "GameSceneManager");
        bool gsmLoading = gsm != null && (bool)(GetMember(gsm, "IsLoading") ?? false);
        object curScene = GetMember(gsm, "CurrentScene");
        string curSceneId = GetMember(GetMember(curScene, "View"), "Id") as string;

        if (elapsed - _lastTraceTime >= 2.0)
        {
            _lastTraceTime = elapsed;
            _log.AppendLine($"[TRACE {elapsed:F1}s] {DescribeBootState(gm)}");
        }

        if (!_confirmedCustomization && gm != null)
        {
            object mv = GetMember(gm, "ModelView");
            object mdmv = GetMember(mv, "ModalDialogModelView");
            string mdId = GetMember(mdmv, "CurrentDialogId") as string;
            if (mdId == "customization")
            {
                object dialogsCtrl = GetMember(mdmv, "Dialogs");
                object isShowing = GetMember(dialogsCtrl, "IsDialogShowing");
                if (isShowing is bool b && b) return;
                _confirmedCustomization = true;
                object curDialog = GetMember(dialogsCtrl, "CurrentDialog");
                InspectDialogLayout("CustomizationDialog", curDialog);
                if (curDialog is Component cComp)
                {
                    Canvas cRoot = cComp.GetComponentInParent<Canvas>()?.rootCanvas;
                    CaptureUiCanvasPng("00_customization_ui.png", cRoot);
                }
                MethodInfo confirmClick = curDialog?.GetType().GetMethod("OnConfirmButtonClick", BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance);
                _log.AppendLine($"[AUTO {elapsed:F1}s] Clicking Confirm on CustomizationDialog");
                confirmClick?.Invoke(curDialog, null);
            }
        }

        if (_stage == 0 && loadCompleted)
        {
            _stage = 1;
            _log.AppendLine($"[STAGE 1] GameManager.LoadCompleted=true at {elapsed:F1}s");
        }

        if (_stage == 1 && curSceneId == "battle" && !gsmLoading)
        {
            _stage = 2;
            _stageTime = elapsed;
            object locMgr = GetMember(gm, "LocationsManager");
            object curLoc = GetMember(locMgr, "Current");
            object player = GetMember(gm, "Player");
            _log.AppendLine($"[STAGE 2] Base_01 READY at {elapsed:F1}s! Location={GetMember(curLoc, "Id")}, Player={GetMember(player, "Name")}");
            QualitySettings.SetQualityLevel(3, true);
            InspectBattleVisualState(gm);
            InspectRenderersNearPlayer(gm);
            CaptureMain3DCameraPng("01_base01_3d.png");
            CaptureNamedCameraPng("UICamera", "01_base01_uicam.png");
            CaptureNamedCameraPng("UIHudCamera", "01_base01_uihudcam.png");
        }

        if (_stage == 2 && elapsed - _stageTime >= 3.0)
        {
            _stage = 3;
            _stageTime = elapsed;
            CaptureMain3DCameraPng("01b_base01_after3s.png");
            _log.AppendLine($"[STAGE 3] Opening 'stats' (Inventory) dialog at {elapsed:F1}s");
            ShowDialog(gm, "stats");
        }

        if (_stage == 3 && elapsed - _stageTime >= 1.5)
        {
            object dmv = GetMember(GetMember(gm, "ModelView"), "DialogsModel");
            _log.AppendLine($"[STAGE 3b] Inventory ('stats') check: CurrentDialogId='{GetMember(dmv, "CurrentDialogId")}'");
            object dCtrl = GetMember(dmv, "Dialogs");
            object curDlg = GetMember(dCtrl, "CurrentDialog");
            InspectDialogLayout("StatsDialog", curDlg);
            if (curDlg is Component sComp)
            {
                CaptureUiCanvasPng("05_stats_ui.png", sComp.GetComponentInParent<Canvas>()?.rootCanvas);
            }
            HideAllDialogs(gm);
            _stage = 4;
            _stageTime = elapsed;
            _log.AppendLine($"[STAGE 4] Opening 'craft' dialog at {elapsed:F1}s");
            ShowDialog(gm, "craft");
        }

        if (_stage == 4 && elapsed - _stageTime >= 1.5)
        {
            object dmv = GetMember(GetMember(gm, "ModelView"), "DialogsModel");
            _log.AppendLine($"[STAGE 4b] Craft check: CurrentDialogId='{GetMember(dmv, "CurrentDialogId")}'");
            object dCtrl = GetMember(dmv, "Dialogs");
            object curDlg = GetMember(dCtrl, "CurrentDialog");
            InspectDialogLayout("CraftDialog", curDlg);
            if (curDlg is Component crComp)
            {
                CaptureUiCanvasPng("06_craft_ui.png", crComp.GetComponentInParent<Canvas>()?.rootCanvas);
            }
            HideAllDialogs(gm);
            _stage = 5;
            _stageTime = elapsed;
            _log.AppendLine($"[STAGE 5] Opening 'new_trophy_road_dialog' (Survivor's Path) at {elapsed:F1}s");
            ShowOverlayDialog(gm, "new_trophy_road_dialog");
        }

        if (_stage == 5 && elapsed - _stageTime >= 1.5)
        {
            object dmv = GetMember(GetMember(gm, "ModelView"), "DialogsModel");
            _log.AppendLine($"[STAGE 5b] Survivor's Path check: OpenedOverlayCount={GetMember(dmv, "OpenedOverlayDialogsCount")}, IsOpen={dmv.GetType().GetMethod("IsDialogOpen")?.Invoke(dmv, new object[] { "new_trophy_road_dialog" })}");
            HideAllDialogs(gm);
            _stage = 6;
            _stageTime = elapsed;
            _log.AppendLine($"[STAGE 6] Opening 'acts_and_bunkers_dialog' at {elapsed:F1}s");
            ShowDialog(gm, "acts_and_bunkers_dialog");
        }

        if (_stage == 6 && elapsed - _stageTime >= 1.5)
        {
            object dmv = GetMember(GetMember(gm, "ModelView"), "DialogsModel");
            _log.AppendLine($"[STAGE 6b] ActsDialog check: CurrentDialogId='{GetMember(dmv, "CurrentDialogId")}'");
            HideAllDialogs(gm);
            _stage = 7;
            _stageTime = elapsed;
            _log.AppendLine($"[STAGE 7] Switching to GlobalMap ('global_map') at {elapsed:F1}s");
            MethodInfo switchLevel = gsm.GetType().GetMethod("SwitchLevel", BindingFlags.Public | BindingFlags.Instance);
            switchLevel.Invoke(gsm, new object[] { "global_map", null });
        }

        if (_stage == 7 && curSceneId == "global_map" && !gsmLoading)
        {
            _stage = 8;
            _stageTime = elapsed;
            object syncModels = GetMember(GetMember(gm, "SyncGameManager"), "Models");
            object userEnt = GetMember(GetMember(syncModels, "UserEntities"), "UserEntity");
            object energy = GetMember(GetMember(userEnt, "Energy"), "Value");
            object coins = GetMember(GetMember(userEnt, "Coins"), "Value");
            _log.AppendLine($"[STAGE 8] GlobalMap READY at {elapsed:F1}s! Energy={energy}, Coins={coins}, Scenes=[{GetLoadedScenesSummary()}]");
            CaptureMain3DCameraPng("02_globalmap_3d.png");
            object gmCtrl = curScene.GetType().GetMethod("GetSceneController", BindingFlags.Public | BindingFlags.Instance)?.Invoke(curScene, null);
            MethodInfo trySelect = gmCtrl?.GetType().GetMethod("TrySelectLocation", BindingFlags.Public | BindingFlags.Instance);
            object selected = trySelect?.Invoke(gmCtrl, new object[] { "home" });
            _log.AppendLine($"[STAGE 8b] TrySelectLocation('home') -> {selected}");
        }

        if (_stage == 8 && elapsed - _stageTime >= 2.5)
        {
            _stage = 9;
            _stageTime = elapsed;
            CaptureMain3DCameraPng("03_globalmap_selected.png");
            _log.AppendLine($"[STAGE 9] Returning from GlobalMap -> Battle ('battle') at {elapsed:F1}s");
            MethodInfo switchLevel = gsm.GetType().GetMethod("SwitchLevel", BindingFlags.Public | BindingFlags.Instance);
            switchLevel.Invoke(gsm, new object[] { "battle", null });
        }

        if (_stage == 9 && curSceneId == "battle" && !gsmLoading)
        {
            _stage = 10;
            _stageTime = elapsed;
            _log.AppendLine($"[STAGE 10] Returned to Base_01 cleanly at {elapsed:F1}s! Scenes=[{GetLoadedScenesSummary()}]");
            CaptureMain3DCameraPng("04_base01_returned.png");
        }

        if ((_stage == 10 && elapsed - _stageTime >= 2.0)
            || (_firstExceptionTime > 0 && EditorApplication.timeSinceStartup - _firstExceptionTime >= 3.0)
            || elapsed >= 120.0)
        {
            if (_stage < 10)
            {
                _log.AppendLine($"[TIMEOUT {elapsed:F1}s] stage={_stage} | {DescribeBootState(gm)}");
            }
            else
            {
                _log.AppendLine($"[ALL STAGES PASSED] Full round-trip Base_01 -> Dialogs -> GlobalMap -> Base_01 complete at {elapsed:F1}s!");
            }
            EditorApplication.isPlaying = false;
        }
    }

    private static void FinishReport()
    {
        _log.AppendLine($"[SUMMARY] total_exceptions={_exceptionCount} (unique={_uniqueExceptions.Count}), total_errors={_errorCount} (unique={_uniqueErrors.Count})");
        foreach (var kv in _uniqueExceptions)
        {
            _log.AppendLine($"  EX x{kv.Value}: {kv.Key}");
        }
        foreach (var kv in _uniqueErrors)
        {
            _log.AppendLine($"  ERR x{kv.Value}: {kv.Key}");
        }
        File.WriteAllText(ReportPath, _log.ToString());
        if (File.Exists(SentinelPath))
        {
            File.Delete(SentinelPath);
        }
        Debug.Log("[PlayModeVerifier] Wrote report to " + ReportPath);
        if (Application.isBatchMode)
        {
            EditorApplication.Exit(_exceptionCount > 0 ? 1 : 0);
        }
    }
}

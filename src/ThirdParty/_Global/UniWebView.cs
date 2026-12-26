// PORTED_CLASS: UniWebView
#pragma warning disable 0067
using System;
using System.Collections.Generic;
using UnityEngine;

public class UniWebView : MonoBehaviour
{
    // PORTED_RVA: 0x954cbec
    // PORTED_RVA: 0x954ccf8
    // PORTED_RVA: 0x954cd0c
    // PORTED_RVA: 0x954cd34
    public delegate void PageStartedDelegate(UniWebView webView, string url);

    // PORTED_RVA: 0x954cd40
    // PORTED_RVA: 0x954ce4c
    // PORTED_RVA: 0x954ce60
    // PORTED_RVA: 0x954ced0
    public delegate void PageFinishedDelegate(UniWebView webView, int statusCode, string url);

    // PORTED_RVA: 0x954cedc
    // PORTED_RVA: 0x954cfe8
    // PORTED_RVA: 0x954cffc
    // PORTED_RVA: 0x954d06c
    public delegate void PageErrorReceivedDelegate(UniWebView webView, int errorCode, string errorMessage);

    // PORTED_RVA: 0x954d078
    // PORTED_RVA: 0x954d184
    // PORTED_RVA: 0x954d1b8
    // PORTED_RVA: 0x954d24c
    public delegate void MessageReceivedDelegate(UniWebView webView, UniWebViewMessage message);

    // PORTED_RVA: 0x954d258
    // PORTED_RVA: 0x954d360
    // PORTED_RVA: 0x954d374
    // PORTED_RVA: 0x954d394
    public delegate bool ShouldCloseDelegate(UniWebView webView);

    // PORTED_RVA: 0x954d3bc
    // PORTED_RVA: 0x954d4c8
    // PORTED_RVA: 0x954d4dc
    // PORTED_RVA: 0x954d53c
    public delegate void KeyCodeReceivedDelegate(UniWebView webView, int keyCode);

    // PORTED_RVA: 0x954d548
    // PORTED_RVA: 0x954d654
    // PORTED_RVA: 0x954d668
    // PORTED_RVA: 0x954d6fc
    public delegate void OrientationChangedDelegate(UniWebView webView, ScreenOrientation orientation);

    // PORTED_RVA: 0x954d708
    // PORTED_RVA: 0x954d810
    // PORTED_RVA: 0x954d824
    // PORTED_RVA: 0x954d844
    public delegate void OnWebContentProcessTerminatedDelegate(UniWebView webView);

    // PORTED_RVA: 0x954d850
    // PORTED_RVA: 0x954d95c
    // PORTED_RVA: 0x954d970
    // PORTED_RVA: 0x954da04
    public delegate void OreintationChangedDelegate(UniWebView webView, ScreenOrientation orientation);

    private string id = Guid.NewGuid().ToString();
    private UniWebViewNativeListener listener;
    private bool isPortrait;

    [SerializeField]
    private string urlOnStart;

    [SerializeField]
    private bool showOnStart;

    private Dictionary<string, Action> actions = new Dictionary<string, Action>();
    private Dictionary<string, Action<UniWebViewNativeResultPayload>> payloadActions = new Dictionary<string, Action<UniWebViewNativeResultPayload>>();

    [SerializeField]
    private bool fullScreen;

    [SerializeField]
    private Rect frame;

    [SerializeField]
    private RectTransform referenceRectTransform;

    [SerializeField]
    private bool useToolbar;

    [SerializeField]
    private UniWebViewToolbarPosition toolbarPosition;

    private bool started;
    private Color backgroundColor = Color.white;

    // PORTED_RVA: 0x9548bc0
    // PORTED_RVA: 0x9548c5c
    public event PageStartedDelegate OnPageStarted;

    // PORTED_RVA: 0x9548cf8
    // PORTED_RVA: 0x9548d94
    public event PageFinishedDelegate OnPageFinished;

    // PORTED_RVA: 0x9548e30
    // PORTED_RVA: 0x9548ecc
    public event PageErrorReceivedDelegate OnPageErrorReceived;

    // PORTED_RVA: 0x9548f68
    // PORTED_RVA: 0x9549004
    public event MessageReceivedDelegate OnMessageReceived;

    // PORTED_RVA: 0x95490a0
    // PORTED_RVA: 0x954913c
    public event ShouldCloseDelegate OnShouldClose;

    // PORTED_RVA: 0x95491d8
    // PORTED_RVA: 0x9549274
    public event KeyCodeReceivedDelegate OnKeyCodeReceived;

    // PORTED_RVA: 0x9549310
    // PORTED_RVA: 0x95493ac
    public event OrientationChangedDelegate OnOrientationChanged;

    // PORTED_RVA: 0x9549448
    // PORTED_RVA: 0x95494e4
    public event OnWebContentProcessTerminatedDelegate OnWebContentProcessTerminated;

    // PORTED_RVA: 0x954c998
    // PORTED_RVA: 0x954ca34
    public event OrientationChangedDelegate OnOreintationChanged;

    public Rect Frame
    {
        // PORTED_RVA: 0x9549580
        get
        {
            return frame;
        }
        // PORTED_RVA: 0x954958c
        set
        {
            frame = value;
            UpdateFrame();
        }
    }

    public RectTransform ReferenceRectTransform
    {
        // PORTED_RVA: 0x954968c
        get
        {
            return referenceRectTransform;
        }
        // PORTED_RVA: 0x9549694
        set
        {
            referenceRectTransform = value;
            UpdateFrame();
        }
    }

    public string Url
    {
        // PORTED_RVA: 0x95496b0
        get
        {
            return UniWebViewInterface.GetUrl(listener.Name);
        }
    }

    public bool CanGoBack
    {
        // PORTED_RVA: 0x954a4c4
        get
        {
            return UniWebViewInterface.CanGoBack(listener.Name);
        }
    }

    public bool CanGoForward
    {
        // PORTED_RVA: 0x954a534
        get
        {
            return UniWebViewInterface.CanGoForward(listener.Name);
        }
    }

    public Color BackgroundColor
    {
        // PORTED_RVA: 0x954b28c
        get
        {
            return backgroundColor;
        }
        // PORTED_RVA: 0x954b298
        set
        {
            backgroundColor = value;
            UniWebViewInterface.SetBackgroundColor(listener.Name, value.r, value.g, value.b, value.a);
        }
    }

    public float Alpha
    {
        // PORTED_RVA: 0x954b33c
        get
        {
            return UniWebViewInterface.GetWebViewAlpha(listener.Name);
        }
        // PORTED_RVA: 0x954b3a8
        set
        {
            UniWebViewInterface.SetWebViewAlpha(listener.Name, value);
        }
    }

    // PORTED_RVA: 0x9549598
    public void UpdateFrame()
    {
        Rect rect = NextFrameRect();
        UniWebViewInterface.SetFrame(listener.Name, (int)rect.x, (int)rect.y, (int)rect.width, (int)rect.height);
    }

    // PORTED_RVA: 0x954973c
    private Rect NextFrameRect()
    {
        if (referenceRectTransform == null)
        {
            UniWebViewLogger.Instance.Info("Using Frame setting to determine web view frame.");
            return frame;
        }
        UniWebViewLogger.Instance.Info("Using reference RectTransform to determine web view frame.");
        Vector3[] array = new Vector3[4];
        referenceRectTransform.GetWorldCorners(array);
        Vector3 vector = array[0];
        Vector3 vector2 = array[1];
        Vector3 vector3 = array[2];
        Vector3 vector4 = array[3];
        Canvas componentInParent = referenceRectTransform.GetComponentInParent<Canvas>();
        if (componentInParent == null)
        {
            return frame;
        }
        switch (componentInParent.renderMode)
        {
            case RenderMode.ScreenSpaceCamera:
            case RenderMode.WorldSpace:
            {
                Camera worldCamera = componentInParent.worldCamera;
                if (worldCamera == null)
                {
                    UniWebViewLogger.Instance.Critical("You need a render camera \r\n                        or event camera to use RectTransform to determine correct \r\n                        frame for UniWebView.");
                    UniWebViewLogger.Instance.Info("No camera found. Fall back to ScreenSpaceOverlay mode.");
                }
                else
                {
                    vector = worldCamera.WorldToScreenPoint(vector);
                    vector2 = worldCamera.WorldToScreenPoint(vector2);
                    vector3 = worldCamera.WorldToScreenPoint(vector3);
                    vector4 = worldCamera.WorldToScreenPoint(vector4);
                }
                break;
            }
        }
        float x = vector2.x;
        float y = (float)Screen.height - vector2.y;
        float width = vector4.x - vector2.x;
        float height = vector2.y - vector4.y;
        return new Rect(x, y, width, height);
    }

    // PORTED_RVA: 0x9549ae4
    private void Awake()
    {
        GameObject gameObject = new GameObject(id);
        listener = gameObject.AddComponent<UniWebViewNativeListener>();
        gameObject.transform.parent = base.transform;
        listener.webView = this;
        UniWebViewNativeListener.AddListener(listener);
        Rect rect = ((!fullScreen) ? NextFrameRect() : new Rect(0f, 0f, Screen.width, Screen.height));
        UniWebViewInterface.Init(listener.Name, (int)rect.x, (int)rect.y, (int)rect.width, (int)rect.height);
        isPortrait = Screen.height >= Screen.width;
    }

    // PORTED_RVA: 0x9549dc4
    private void Start()
    {
        if (showOnStart)
        {
            Show();
        }
        if (!string.IsNullOrEmpty(urlOnStart))
        {
            Load(urlOnStart);
        }
        started = true;
        if (referenceRectTransform != null)
        {
            UpdateFrame();
        }
    }

    // PORTED_RVA: 0x954a02c
    private void Update()
    {
        bool flag = Screen.height >= Screen.width;
        if (isPortrait != flag)
        {
            isPortrait = flag;
            if (this.OnOrientationChanged != null)
            {
                this.OnOrientationChanged(this, isPortrait ? ScreenOrientation.Portrait : ScreenOrientation.LandscapeLeft);
            }
            if (referenceRectTransform != null)
            {
                UpdateFrame();
            }
        }
    }

    // PORTED_RVA: 0x954a0f8
    private void OnEnable()
    {
        if (started)
        {
            UniWebViewInterface.ShowWebViewDialog(listener.Name, true);
            Show();
        }
    }

    // PORTED_RVA: 0x954a198
    private void OnDisable()
    {
        if (started)
        {
            Hide();
            UniWebViewInterface.ShowWebViewDialog(listener.Name, false);
        }
    }

    // PORTED_RVA: 0x9549fb4
    public void Load(string url, bool skipEncoding = false, string readAccessURL = null)
    {
        UniWebViewInterface.Load(listener.Name, url, skipEncoding, readAccessURL);
    }

    // PORTED_RVA: 0x954a364
    public void LoadHTMLString(string htmlString, string baseUrl, bool skipEncoding = false)
    {
        UniWebViewInterface.LoadHTMLString(listener.Name, htmlString, baseUrl, skipEncoding);
    }

    // PORTED_RVA: 0x954a3ec
    public void Reload()
    {
        UniWebViewInterface.Reload(listener.Name);
    }

    // PORTED_RVA: 0x954a458
    public void Stop()
    {
        UniWebViewInterface.Stop(listener.Name);
    }

    // PORTED_RVA: 0x954a5a4
    public void GoBack()
    {
        UniWebViewInterface.GoBack(listener.Name);
    }

    // PORTED_RVA: 0x954a610
    public void GoForward()
    {
        UniWebViewInterface.GoForward(listener.Name);
    }

    // PORTED_RVA: 0x954a67c
    public void SetOpenLinksInExternalBrowser(bool flag)
    {
        UniWebViewInterface.SetOpenLinksInExternalBrowser(listener.Name, flag);
    }

    // PORTED_RVA: 0x9549e88
    public bool Show(bool fade = false, UniWebViewTransitionEdge edge = UniWebViewTransitionEdge.None, float duration = 0.4f, Action completionHandler = null)
    {
        string text = Guid.NewGuid().ToString();
        bool flag = UniWebViewInterface.Show(listener.Name, fade, (int)edge, duration, text);
        if (flag && completionHandler != null)
        {
            if (fade || edge != UniWebViewTransitionEdge.None)
            {
                actions.Add(text, completionHandler);
            }
            else
            {
                completionHandler();
            }
        }
        return flag;
    }

    // PORTED_RVA: 0x954a238
    public bool Hide(bool fade = false, UniWebViewTransitionEdge edge = UniWebViewTransitionEdge.None, float duration = 0.4f, Action completionHandler = null)
    {
        string text = Guid.NewGuid().ToString();
        bool flag = UniWebViewInterface.Hide(listener.Name, fade, (int)edge, duration, text);
        if (flag && completionHandler != null)
        {
            if (fade || edge != UniWebViewTransitionEdge.None)
            {
                actions.Add(text, completionHandler);
            }
            else
            {
                completionHandler();
            }
        }
        return flag;
    }

    // PORTED_RVA: 0x954a6f4
    public bool AnimateTo(Rect frame, float duration, float delay = 0f, Action completionHandler = null)
    {
        string text = Guid.NewGuid().ToString();
        bool flag = UniWebViewInterface.AnimateTo(listener.Name, (int)frame.x, (int)frame.y, (int)frame.width, (int)frame.height, duration, delay, text);
        if (flag)
        {
            this.frame = frame;
            if (completionHandler != null)
            {
                actions.Add(text, completionHandler);
            }
        }
        return flag;
    }

    // PORTED_RVA: 0x954a87c
    public void AddJavaScript(string jsString, Action<UniWebViewNativeResultPayload> completionHandler = null)
    {
        string text = Guid.NewGuid().ToString();
        UniWebViewInterface.AddJavaScript(listener.Name, jsString, text);
        if (completionHandler != null)
        {
            payloadActions.Add(text, completionHandler);
        }
    }

    // PORTED_RVA: 0x954a960
    public void EvaluateJavaScript(string jsString, Action<UniWebViewNativeResultPayload> completionHandler = null)
    {
        string text = Guid.NewGuid().ToString();
        UniWebViewInterface.EvaluateJavaScript(listener.Name, jsString, text);
        if (completionHandler != null)
        {
            payloadActions.Add(text, completionHandler);
        }
    }

    // PORTED_RVA: 0x954aa44
    public void AddUrlScheme(string scheme)
    {
        if (scheme == null)
        {
            UniWebViewLogger.Instance.Critical("The scheme should not be null.");
        }
        else if (scheme.Contains("://"))
        {
            UniWebViewLogger.Instance.Critical("The scheme should not include invalid characters '://'");
        }
        else
        {
            UniWebViewInterface.AddUrlScheme(listener.Name, scheme);
        }
    }

    // PORTED_RVA: 0x954ab34
    public void RemoveUrlScheme(string scheme)
    {
        if (scheme == null)
        {
            UniWebViewLogger.Instance.Critical("The scheme should not be null.");
        }
        else if (scheme.Contains("://"))
        {
            UniWebViewLogger.Instance.Critical("The scheme should not include invalid characters '://'");
        }
        else
        {
            UniWebViewInterface.RemoveUrlScheme(listener.Name, scheme);
        }
    }

    // PORTED_RVA: 0x954ac24
    public void AddSslExceptionDomain(string domain)
    {
        if (domain == null)
        {
            UniWebViewLogger.Instance.Critical("The domain should not be null.");
        }
        else if (domain.Contains("://"))
        {
            UniWebViewLogger.Instance.Critical("The domain should not include invalid characters '://'");
        }
        else
        {
            UniWebViewInterface.AddSslExceptionDomain(listener.Name, domain);
        }
    }

    // PORTED_RVA: 0x954ad14
    public void RemoveSslExceptionDomain(string domain)
    {
        if (domain == null)
        {
            UniWebViewLogger.Instance.Critical("The domain should not be null.");
        }
        else if (domain.Contains("://"))
        {
            UniWebViewLogger.Instance.Critical("The domain should not include invalid characters '://'");
        }
        else
        {
            UniWebViewInterface.RemoveSslExceptionDomain(listener.Name, domain);
        }
    }

    // PORTED_RVA: 0x954ae04
    public void SetHeaderField(string key, string value)
    {
        if (key == null)
        {
            UniWebViewLogger.Instance.Critical("Header key should not be null.");
        }
        else
        {
            UniWebViewInterface.SetHeaderField(listener.Name, key, value);
        }
    }

    // PORTED_RVA: 0x954aec0
    public void SetUserAgent(string agent)
    {
        UniWebViewInterface.SetUserAgent(listener.Name, agent);
    }

    // PORTED_RVA: 0x954af34
    public string GetUserAgent()
    {
        return UniWebViewInterface.GetUserAgent(listener.Name);
    }

    // PORTED_RVA: 0x954afa0
    public static void SetAllowAutoPlay(bool flag)
    {
        UniWebViewInterface.SetAllowAutoPlay(flag);
    }

    // PORTED_RVA: 0x954aff4
    public static void SetAllowInlinePlay(bool flag)
    {
    }

    // PORTED_RVA: 0x954aff8
    public static void SetJavaScriptEnabled(bool enabled)
    {
        UniWebViewInterface.SetJavaScriptEnabled(enabled);
    }

    // PORTED_RVA: 0x954b04c
    public static void SetAllowJavaScriptOpenWindow(bool flag)
    {
        UniWebViewInterface.SetAllowJavaScriptOpenWindow(flag);
    }

    // PORTED_RVA: 0x954b0a0
    public void CleanCache()
    {
        UniWebViewInterface.CleanCache(listener.Name);
    }

    // PORTED_RVA: 0x954b10c
    public static void ClearCookies()
    {
        UniWebViewInterface.ClearCookies();
    }

    // PORTED_RVA: 0x954b158
    public static void SetCookie(string url, string cookie, bool skipEncoding = false)
    {
        UniWebViewInterface.SetCookie(url, cookie, skipEncoding);
    }

    // PORTED_RVA: 0x954b1c0
    public static string GetCookie(string url, string key, bool skipEncoding = false)
    {
        return UniWebViewInterface.GetCookie(url, key, skipEncoding);
    }

    // PORTED_RVA: 0x954b228
    public static void ClearHttpAuthUsernamePassword(string host, string realm)
    {
        UniWebViewInterface.ClearHttpAuthUsernamePassword(host, realm);
    }

    // PORTED_RVA: 0x954b424
    public void SetShowSpinnerWhileLoading(bool flag)
    {
        UniWebViewInterface.SetShowSpinnerWhileLoading(listener.Name, flag);
    }

    // PORTED_RVA: 0x954b498
    public void SetSpinnerText(string text)
    {
        UniWebViewInterface.SetSpinnerText(listener.Name, text);
    }

    // PORTED_RVA: 0x954b50c
    public void SetHorizontalScrollBarEnabled(bool enabled)
    {
        UniWebViewInterface.SetHorizontalScrollBarEnabled(listener.Name, enabled);
    }

    // PORTED_RVA: 0x954b580
    public void SetVerticalScrollBarEnabled(bool enabled)
    {
        UniWebViewInterface.SetVerticalScrollBarEnabled(listener.Name, enabled);
    }

    // PORTED_RVA: 0x954b5f4
    public void SetBouncesEnabled(bool enabled)
    {
        UniWebViewInterface.SetBouncesEnabled(listener.Name, enabled);
    }

    // PORTED_RVA: 0x954b668
    public void SetZoomEnabled(bool enabled)
    {
        UniWebViewInterface.SetZoomEnabled(listener.Name, enabled);
    }

    // PORTED_RVA: 0x954b6dc
    public void AddPermissionTrustDomain(string domain)
    {
        UniWebViewInterface.AddPermissionTrustDomain(listener.Name, domain);
    }

    // PORTED_RVA: 0x954b750
    public void RemovePermissionTrustDomain(string domain)
    {
        UniWebViewInterface.RemovePermissionTrustDomain(listener.Name, domain);
    }

    // PORTED_RVA: 0x954b7c4
    public void SetBackButtonEnabled(bool enabled)
    {
        UniWebViewInterface.SetBackButtonEnabled(listener.Name, enabled);
    }

    // PORTED_RVA: 0x954b838
    public void SetUseWideViewPort(bool flag)
    {
        UniWebViewInterface.SetUseWideViewPort(listener.Name, flag);
    }

    // PORTED_RVA: 0x954b8ac
    public void SetLoadWithOverviewMode(bool flag)
    {
        UniWebViewInterface.SetLoadWithOverviewMode(listener.Name, flag);
    }

    // PORTED_RVA: 0x954b920
    public void SetImmersiveModeEnabled(bool enabled)
    {
        UniWebViewInterface.SetImmersiveModeEnabled(listener.Name, enabled);
    }

    // PORTED_RVA: 0x954a6f0
    public void SetShowToolbar(bool show, bool animated = false, bool onTop = true, bool adjustInset = false)
    {
    }

    // PORTED_RVA: 0x954b994
    public void SetToolbarDoneButtonText(string text)
    {
    }

    // PORTED_RVA: 0x954b998
    public static void SetWebContentsDebuggingEnabled(bool enabled)
    {
        UniWebViewInterface.SetWebContentsDebuggingEnabled(enabled);
    }

    // PORTED_RVA: 0x954b9ec
    public void SetWindowUserResizeEnabled(bool enabled)
    {
    }

    // PORTED_RVA: 0x954b9f0
    // PORTED_RVA: 0x954bad4
    // PORTED_RVA: 0x954da10
    public void GetHTMLContent(Action<string> handler)
    {
        EvaluateJavaScript("document.documentElement.outerHTML", delegate(UniWebViewNativeResultPayload payload)
        {
            if (handler != null)
            {
                handler(payload.data);
            }
        });
    }

    // PORTED_RVA: 0x954badc
    public void SetAllowFileAccessFromFileURLs(bool flag)
    {
    }

    // PORTED_RVA: 0x954bae0
    public void Print()
    {
        UniWebViewInterface.Print(listener.Name);
    }

    // PORTED_RVA: 0x954bb50
    private void OnDestroy()
    {
        UniWebViewNativeListener.RemoveListener(listener.Name);
        UniWebViewInterface.Destroy(listener.Name);
        UnityEngine.Object.Destroy(listener.gameObject);
    }

    // PORTED_RVA: 0x954bcc4
    private void OnApplicationPause(bool pause)
    {
        UniWebViewInterface.ShowWebViewDialog(listener.Name, !pause);
    }

    // PORTED_RVA: 0x954bd3c
    internal void InternalOnShowTransitionFinished(string identifier)
    {
        if (actions.TryGetValue(identifier, out var value))
        {
            value();
            actions.Remove(identifier);
        }
    }

    // PORTED_RVA: 0x954bdec
    internal void InternalOnHideTransitionFinished(string identifier)
    {
        if (actions.TryGetValue(identifier, out var value))
        {
            value();
            actions.Remove(identifier);
        }
    }

    // PORTED_RVA: 0x954be9c
    internal void InternalOnAnimateToFinished(string identifier)
    {
        if (actions.TryGetValue(identifier, out var value))
        {
            value();
            actions.Remove(identifier);
        }
    }

    // PORTED_RVA: 0x954bf4c
    internal void InternalOnAddJavaScriptFinished(UniWebViewNativeResultPayload payload)
    {
        if (payloadActions.TryGetValue(payload.identifier, out var value))
        {
            value(payload);
            payloadActions.Remove(payload.identifier);
        }
    }

    // PORTED_RVA: 0x954c008
    internal void InternalOnEvalJavaScriptFinished(UniWebViewNativeResultPayload payload)
    {
        if (payloadActions.TryGetValue(payload.identifier, out var value))
        {
            value(payload);
            payloadActions.Remove(payload.identifier);
        }
    }

    // PORTED_RVA: 0x954c0c4
    internal void InternalOnPageFinished(UniWebViewNativeResultPayload payload)
    {
        if (this.OnPageFinished != null)
        {
            int result = -1;
            if (int.TryParse(payload.resultCode, out result))
            {
                this.OnPageFinished(this, result, payload.data);
            }
            else
            {
                UniWebViewLogger.Instance.Critical("Invalid status code received: " + payload.resultCode);
            }
        }
    }

    // PORTED_RVA: 0x954c198
    internal void InternalOnPageStarted(string url)
    {
        if (this.OnPageStarted != null)
        {
            this.OnPageStarted(this, url);
        }
    }

    // PORTED_RVA: 0x954c1c0
    internal void InternalOnPageErrorReceived(UniWebViewNativeResultPayload payload)
    {
        if (this.OnPageErrorReceived != null)
        {
            int result = -1;
            if (int.TryParse(payload.resultCode, out result))
            {
                this.OnPageErrorReceived(this, result, payload.data);
            }
            else
            {
                UniWebViewLogger.Instance.Critical("Invalid error code received: " + payload.resultCode);
            }
        }
    }

    // PORTED_RVA: 0x954c294
    internal void InternalOnMessageReceived(string result)
    {
        UniWebViewMessage message = new UniWebViewMessage(result);
        if (this.OnMessageReceived != null)
        {
            this.OnMessageReceived(this, message);
        }
    }

    // PORTED_RVA: 0x954c8cc
    internal void InternalOnWebViewKeyDown(int keyCode)
    {
        if (this.OnKeyCodeReceived != null)
        {
            this.OnKeyCodeReceived(this, keyCode);
        }
    }

    // PORTED_RVA: 0x954c8f4
    internal void InternalOnShouldClose()
    {
        if (this.OnShouldClose != null)
        {
            if (this.OnShouldClose(this))
            {
                UnityEngine.Object.Destroy(this);
            }
        }
        else
        {
            UnityEngine.Object.Destroy(this);
        }
    }

    // PORTED_RVA: 0x954c978
    internal void InternalWebContentProcessDidTerminate()
    {
        if (this.OnWebContentProcessTerminated != null)
        {
            this.OnWebContentProcessTerminated(this);
        }
    }

    // PORTED_RVA: 0x954cad0
    public UniWebView()
    {
    }
}

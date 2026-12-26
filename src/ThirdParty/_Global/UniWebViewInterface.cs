// PORTED_CLASS: UniWebViewInterface
using System;
using UnityEngine;

public class UniWebViewInterface
{
    private static readonly AndroidJavaClass plugin;
    private static bool correctPlatform;

    // PORTED_RVA: 0x9543bc0
    static UniWebViewInterface()
    {
        correctPlatform = Application.platform == RuntimePlatform.Android;
        new GameObject("UniWebViewAndroidStaticListener").AddComponent<UniWebViewAndroidStaticListener>();
        plugin = new AndroidJavaClass("com.onevcat.uniwebview.UniWebViewInterface");
        CheckPlatform();
        plugin.CallStatic("prepare");
    }

    // PORTED_RVA: 0x9543e4c
    public static void SetLogLevel(int level)
    {
        CheckPlatform();
        plugin.CallStatic("setLogLevel", level);
    }

    // PORTED_RVA: 0x9543f68
    public static void Init(string name, int x, int y, int width, int height)
    {
        CheckPlatform();
        plugin.CallStatic("init", name, x, y, width, height);
    }

    // PORTED_RVA: 0x95441b0
    public static void Destroy(string name)
    {
        CheckPlatform();
        plugin.CallStatic("destroy", name);
    }

    // PORTED_RVA: 0x95442a4
    public static void Load(string name, string url, bool skipEncoding, string readAccessURL)
    {
        CheckPlatform();
        plugin.CallStatic("load", name, url);
    }

    // PORTED_RVA: 0x95443d8
    public static void LoadHTMLString(string name, string html, string baseUrl, bool skipEncoding)
    {
        CheckPlatform();
        plugin.CallStatic("loadHTMLString", name, html, baseUrl);
    }

    // PORTED_RVA: 0x9544544
    public static void Reload(string name)
    {
        CheckPlatform();
        plugin.CallStatic("reload", name);
    }

    // PORTED_RVA: 0x9544638
    public static void Stop(string name)
    {
        CheckPlatform();
        plugin.CallStatic("stop", name);
    }

    // PORTED_RVA: 0x954472c
    public static string GetUrl(string name)
    {
        CheckPlatform();
        return plugin.CallStatic<string>("getUrl", name);
    }

    // PORTED_RVA: 0x9544834
    public static void SetFrame(string name, int x, int y, int width, int height)
    {
        CheckPlatform();
        plugin.CallStatic("setFrame", name, x, y, width, height);
    }

    // PORTED_RVA: 0x9544a7c
    public static void SetPosition(string name, int x, int y)
    {
        CheckPlatform();
        plugin.CallStatic("setPosition", name, x, y);
    }

    // PORTED_RVA: 0x9544c24
    public static void SetSize(string name, int width, int height)
    {
        CheckPlatform();
        plugin.CallStatic("setSize", name, width, height);
    }

    // PORTED_RVA: 0x9544dcc
    public static bool Show(string name, bool fade, int edge, float duration, string identifier)
    {
        CheckPlatform();
        return plugin.CallStatic<bool>("show", name, fade, edge, duration, identifier);
    }

    // PORTED_RVA: 0x9545024
    public static bool Hide(string name, bool fade, int edge, float duration, string identifier)
    {
        CheckPlatform();
        return plugin.CallStatic<bool>("hide", name, fade, edge, duration, identifier);
    }

    // PORTED_RVA: 0x954527c
    public static bool AnimateTo(string name, int x, int y, int width, int height, float duration, float delay, string identifier)
    {
        CheckPlatform();
        return plugin.CallStatic<bool>("animateTo", name, x, y, width, height, duration, delay, identifier);
    }

    // PORTED_RVA: 0x95455bc
    public static void AddJavaScript(string name, string jsString, string identifier)
    {
        CheckPlatform();
        plugin.CallStatic("addJavaScript", name, jsString, identifier);
    }

    // PORTED_RVA: 0x9545728
    public static void EvaluateJavaScript(string name, string jsString, string identifier)
    {
        CheckPlatform();
        plugin.CallStatic("evaluateJavaScript", name, jsString, identifier);
    }

    // PORTED_RVA: 0x9545894
    public static void AddUrlScheme(string name, string scheme)
    {
        CheckPlatform();
        plugin.CallStatic("addUrlScheme", name, scheme);
    }

    // PORTED_RVA: 0x95459c8
    public static void RemoveUrlScheme(string name, string scheme)
    {
        CheckPlatform();
        plugin.CallStatic("removeUrlScheme", name, scheme);
    }

    // PORTED_RVA: 0x9545afc
    public static void AddSslExceptionDomain(string name, string domain)
    {
        CheckPlatform();
        plugin.CallStatic("addSslExceptionDomain", name, domain);
    }

    // PORTED_RVA: 0x9545c30
    public static void RemoveSslExceptionDomain(string name, string domain)
    {
        CheckPlatform();
        plugin.CallStatic("removeSslExceptionDomain", name, domain);
    }

    // PORTED_RVA: 0x9545d64
    public static void AddPermissionTrustDomain(string name, string domain)
    {
        CheckPlatform();
        plugin.CallStatic("addPermissionTrustDomain", name, domain);
    }

    // PORTED_RVA: 0x9545e98
    public static void RemovePermissionTrustDomain(string name, string domain)
    {
        CheckPlatform();
        plugin.CallStatic("removePermissionTrustDomain", name, domain);
    }

    // PORTED_RVA: 0x9545fcc
    public static void SetHeaderField(string name, string key, string value)
    {
        CheckPlatform();
        plugin.CallStatic("setHeaderField", name, key, value);
    }

    // PORTED_RVA: 0x9546138
    public static void SetUserAgent(string name, string userAgent)
    {
        CheckPlatform();
        plugin.CallStatic("setUserAgent", name, userAgent);
    }

    // PORTED_RVA: 0x954626c
    public static string GetUserAgent(string name)
    {
        CheckPlatform();
        return plugin.CallStatic<string>("getUserAgent", name);
    }

    // PORTED_RVA: 0x9546374
    public static void SetAllowAutoPlay(bool flag)
    {
        CheckPlatform();
        plugin.CallStatic("setAllowAutoPlay", flag);
    }

    // PORTED_RVA: 0x9546494
    public static void SetAllowJavaScriptOpenWindow(bool flag)
    {
        CheckPlatform();
        plugin.CallStatic("setAllowJavaScriptOpenWindow", flag);
    }

    // PORTED_RVA: 0x95465b4
    public static void SetJavaScriptEnabled(bool enabled)
    {
        CheckPlatform();
        plugin.CallStatic("setJavaScriptEnabled", enabled);
    }

    // PORTED_RVA: 0x95466d4
    public static void CleanCache(string name)
    {
        CheckPlatform();
        plugin.CallStatic("cleanCache", name);
    }

    // PORTED_RVA: 0x95467c8
    public static void ClearCookies()
    {
        CheckPlatform();
        plugin.CallStatic("clearCookies");
    }

    // PORTED_RVA: 0x95468b8
    public static void SetCookie(string url, string cookie, bool skipEncoding)
    {
        CheckPlatform();
        plugin.CallStatic("setCookie", url, cookie);
    }

    // PORTED_RVA: 0x95469ec
    public static string GetCookie(string url, string key, bool skipEncoding)
    {
        CheckPlatform();
        return plugin.CallStatic<string>("getCookie", url, key);
    }

    // PORTED_RVA: 0x9546b34
    public static void ClearHttpAuthUsernamePassword(string host, string realm)
    {
        CheckPlatform();
        plugin.CallStatic("clearHttpAuthUsernamePassword", host, realm);
    }

    // PORTED_RVA: 0x9546c68
    public static void SetBackgroundColor(string name, float r, float g, float b, float a)
    {
        CheckPlatform();
        plugin.CallStatic("setBackgroundColor", name, r, g, b, a);
    }

    // PORTED_RVA: 0x9546eb8
    public static void SetWebViewAlpha(string name, float alpha)
    {
        CheckPlatform();
        plugin.CallStatic("setWebViewAlpha", name, alpha);
    }

    // PORTED_RVA: 0x954700c
    public static float GetWebViewAlpha(string name)
    {
        CheckPlatform();
        return plugin.CallStatic<float>("getWebViewAlpha", name);
    }

    // PORTED_RVA: 0x9547114
    public static void SetShowSpinnerWhileLoading(string name, bool show)
    {
        CheckPlatform();
        plugin.CallStatic("setShowSpinnerWhileLoading", name, show);
    }

    // PORTED_RVA: 0x954726c
    public static void SetSpinnerText(string name, string text)
    {
        CheckPlatform();
        plugin.CallStatic("setSpinnerText", name, text);
    }

    // PORTED_RVA: 0x95473a0
    public static bool CanGoBack(string name)
    {
        CheckPlatform();
        return plugin.CallStatic<bool>("canGoBack", name);
    }

    // PORTED_RVA: 0x95474a8
    public static bool CanGoForward(string name)
    {
        CheckPlatform();
        return plugin.CallStatic<bool>("canGoForward", name);
    }

    // PORTED_RVA: 0x95475b0
    public static void GoBack(string name)
    {
        CheckPlatform();
        plugin.CallStatic("goBack", name);
    }

    // PORTED_RVA: 0x95476a4
    public static void GoForward(string name)
    {
        CheckPlatform();
        plugin.CallStatic("goForward", name);
    }

    // PORTED_RVA: 0x9547798
    public static void SetOpenLinksInExternalBrowser(string name, bool flag)
    {
        CheckPlatform();
        plugin.CallStatic("setOpenLinksInExternalBrowser", name, flag);
    }

    // PORTED_RVA: 0x95478f0
    public static void SetHorizontalScrollBarEnabled(string name, bool enabled)
    {
        CheckPlatform();
        plugin.CallStatic("setHorizontalScrollBarEnabled", name, enabled);
    }

    // PORTED_RVA: 0x9547a48
    public static void SetVerticalScrollBarEnabled(string name, bool enabled)
    {
        CheckPlatform();
        plugin.CallStatic("setVerticalScrollBarEnabled", name, enabled);
    }

    // PORTED_RVA: 0x9547ba0
    public static void SetBouncesEnabled(string name, bool enabled)
    {
        CheckPlatform();
        plugin.CallStatic("setBouncesEnabled", name, enabled);
    }

    // PORTED_RVA: 0x9547cf8
    public static void SetZoomEnabled(string name, bool enabled)
    {
        CheckPlatform();
        plugin.CallStatic("setZoomEnabled", name, enabled);
    }

    // PORTED_RVA: 0x9547e50
    public static void SetBackButtonEnabled(string name, bool enabled)
    {
        CheckPlatform();
        plugin.CallStatic("setBackButtonEnabled", name, enabled);
    }

    // PORTED_RVA: 0x9547fa8
    public static void SetUseWideViewPort(string name, bool use)
    {
        CheckPlatform();
        plugin.CallStatic("setUseWideViewPort", name, use);
    }

    // PORTED_RVA: 0x9548100
    public static void SetLoadWithOverviewMode(string name, bool overview)
    {
        CheckPlatform();
        plugin.CallStatic("setLoadWithOverviewMode", name, overview);
    }

    // PORTED_RVA: 0x9548258
    public static void SetImmersiveModeEnabled(string name, bool enabled)
    {
        CheckPlatform();
        plugin.CallStatic("setImmersiveModeEnabled", name, enabled);
    }

    // PORTED_RVA: 0x95483b0
    public static void SetWebContentsDebuggingEnabled(bool enabled)
    {
        CheckPlatform();
        plugin.CallStatic("setWebContentsDebuggingEnabled", enabled);
    }

    // PORTED_RVA: 0x95484d0
    public static void ShowWebViewDialog(string name, bool show)
    {
        CheckPlatform();
        plugin.CallStatic("showWebViewDialog", name, show);
    }

    // PORTED_RVA: 0x9548628
    public static void Print(string name)
    {
        CheckPlatform();
        plugin.CallStatic("print", name);
    }

    // PORTED_RVA: 0x9543da8
    public static void CheckPlatform()
    {
        if (!correctPlatform)
        {
            throw new InvalidOperationException("Method can only be performed on Android.");
        }
    }

    // PORTED_RVA: 0x954871c
    public UniWebViewInterface()
    {
    }
}

// PORTED_CLASS: UniWebViewNativeListener
using System.Collections.Generic;
using UnityEngine;

public class UniWebViewNativeListener : MonoBehaviour
{
    // PORTED_RVA: 0x954e53c
    private static Dictionary<string, UniWebViewNativeListener> listeners = new Dictionary<string, UniWebViewNativeListener>();

    [HideInInspector]
    public UniWebView webView;

    public string Name
    {
        // PORTED_RVA: 0x954971c
        get
        {
            return base.gameObject.name;
        }
    }

    // PORTED_RVA: 0x9549d30
    public static void AddListener(UniWebViewNativeListener target)
    {
        listeners.Add(target.Name, target);
    }

    // PORTED_RVA: 0x954bc44
    public static void RemoveListener(string name)
    {
        listeners.Remove(name);
    }

    // PORTED_RVA: 0x9548b18
    public static UniWebViewNativeListener GetListener(string name)
    {
        UniWebViewNativeListener value = null;
        if (listeners.TryGetValue(name, out value))
        {
            return value;
        }
        return null;
    }

    // PORTED_RVA: 0x954ddb0
    public void PageStarted(string url)
    {
        UniWebViewLogger.Instance.Info("Page Started Event. Url: " + url);
        webView.InternalOnPageStarted(url);
    }

    // PORTED_RVA: 0x954de60
    public void PageFinished(string result)
    {
        UniWebViewLogger.Instance.Info("Page Finished Event. Url: " + result);
        UniWebViewNativeResultPayload payload = JsonUtility.FromJson<UniWebViewNativeResultPayload>(result);
        webView.InternalOnPageFinished(payload);
    }

    // PORTED_RVA: 0x954df10
    public void PageErrorReceived(string result)
    {
        UniWebViewLogger.Instance.Info("Page Error Received Event. Result: " + result);
        UniWebViewNativeResultPayload payload = JsonUtility.FromJson<UniWebViewNativeResultPayload>(result);
        webView.InternalOnPageErrorReceived(payload);
    }

    // PORTED_RVA: 0x954dfc0
    public void ShowTransitionFinished(string identifer)
    {
        UniWebViewLogger.Instance.Info("Show Transition Finished Event. Identifier: " + identifer);
        webView.InternalOnShowTransitionFinished(identifer);
    }

    // PORTED_RVA: 0x954e04c
    public void HideTransitionFinished(string identifer)
    {
        UniWebViewLogger.Instance.Info("Hide Transition Finished Event. Identifier: " + identifer);
        webView.InternalOnHideTransitionFinished(identifer);
    }

    // PORTED_RVA: 0x954e0d8
    public void AnimateToFinished(string identifer)
    {
        UniWebViewLogger.Instance.Info("Animate To Finished Event. Identifier: " + identifer);
        webView.InternalOnAnimateToFinished(identifer);
    }

    // PORTED_RVA: 0x954e164
    public void AddJavaScriptFinished(string result)
    {
        UniWebViewLogger.Instance.Info("Add JavaScript Finished Event. Result: " + result);
        UniWebViewNativeResultPayload payload = JsonUtility.FromJson<UniWebViewNativeResultPayload>(result);
        webView.InternalOnAddJavaScriptFinished(payload);
    }

    // PORTED_RVA: 0x954e214
    public void EvalJavaScriptFinished(string result)
    {
        UniWebViewLogger.Instance.Info("Eval JavaScript Finished Event. Result: " + result);
        UniWebViewNativeResultPayload payload = JsonUtility.FromJson<UniWebViewNativeResultPayload>(result);
        webView.InternalOnEvalJavaScriptFinished(payload);
    }

    // PORTED_RVA: 0x954e2c4
    public void MessageReceived(string result)
    {
        UniWebViewLogger.Instance.Info("Message Received Event. Result: " + result);
        webView.InternalOnMessageReceived(result);
    }

    // PORTED_RVA: 0x954e350
    public void WebViewKeyDown(string keyCode)
    {
        UniWebViewLogger.Instance.Info("Web View Key Down: " + keyCode);
        if (int.TryParse(keyCode, out var result))
        {
            webView.InternalOnWebViewKeyDown(result);
        }
        else
        {
            UniWebViewLogger.Instance.Critical("Failed in converting key code: " + keyCode);
        }
    }

    // PORTED_RVA: 0x954e454
    public void WebViewDone(string param)
    {
        UniWebViewLogger.Instance.Info("Web View Done Event.");
        webView.InternalOnShouldClose();
    }

    // PORTED_RVA: 0x954e4b4
    public void WebContentProcessDidTerminate(string param)
    {
        UniWebViewLogger.Instance.Info("Web Content Process Terminate Event.");
        webView.InternalWebContentProcessDidTerminate();
    }

    // PORTED_RVA: 0x954e534
    public UniWebViewNativeListener()
    {
    }
}

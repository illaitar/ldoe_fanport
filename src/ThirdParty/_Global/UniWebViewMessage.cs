// PORTED_CLASS: UniWebViewMessage
using System;
using System.Collections.Generic;
using UnityEngine.Networking;

public struct UniWebViewMessage
{
    // PORTED_RVA: 0x954dd70
    // PORTED_RVA: 0x954dd78
    public string RawMessage { get; private set; }

    // PORTED_RVA: 0x954dd80
    // PORTED_RVA: 0x954dd88
    public string Scheme { get; private set; }

    // PORTED_RVA: 0x954dd90
    // PORTED_RVA: 0x954dd98
    public string Path { get; private set; }

    // PORTED_RVA: 0x954dda0
    // PORTED_RVA: 0x954dda8
    public Dictionary<string, string> Args { get; private set; }

    // PORTED_RVA: 0x954c2e4
    public UniWebViewMessage(string rawMessage)
    {
        this = default(UniWebViewMessage);
        UniWebViewLogger.Instance.Debug("Try to parse raw message: " + rawMessage);
        RawMessage = UnityWebRequest.UnEscapeURL(rawMessage);
        string[] array = rawMessage.Split(new string[1] { "://" }, StringSplitOptions.None);
        if (array.Length == 1)
        {
            UniWebViewLogger.Instance.Critical("Bad url scheme. Can not be parsed to UniWebViewMessage: " + rawMessage);
            return;
        }
        Scheme = array[0];
        UniWebViewLogger.Instance.Debug("Get scheme: " + Scheme);
        string text = "";
        for (int i = 1; i < array.Length; i++)
        {
            text += array[i];
        }
        UniWebViewLogger.Instance.Verbose("Build path and args string: " + text);
        string[] array2 = text.Split("?"[0]);
        Path = UnityWebRequest.UnEscapeURL(array2[0].TrimEnd('/'));
        Args = new Dictionary<string, string>();
        if (array2.Length <= 1)
        {
            return;
        }
        string[] array3 = array2[1].Split("&"[0]);
        for (int j = 0; j < array3.Length; j++)
        {
            string[] array4 = array3[j].Split("="[0]);
            if (array4.Length > 1)
            {
                string key = UnityWebRequest.UnEscapeURL(array4[0]);
                if (Args.ContainsKey(key))
                {
                    string text2 = Args[key];
                    Args[key] = text2 + "," + UnityWebRequest.UnEscapeURL(array4[1]);
                }
                else
                {
                    Args[key] = UnityWebRequest.UnEscapeURL(array4[1]);
                }
                UniWebViewLogger.Instance.Debug("Get arg, key: " + key + " value: " + Args[key]);
            }
        }
    }
}

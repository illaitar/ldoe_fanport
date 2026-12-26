// PORTED_CLASS: UniWebViewHelper
using System.IO;
using UnityEngine;

public class UniWebViewHelper
{
    // PORTED_RVA: 0x954da3c
    public static string StreamingAssetURLForPath(string path)
    {
        return Path.Combine("file:///android_asset/", path);
    }

    // PORTED_RVA: 0x954daac
    public static string PersistentDataURLForPath(string path)
    {
        return Path.Combine("file://" + Application.persistentDataPath, path);
    }

    // PORTED_RVA: 0x954db64
    public UniWebViewHelper()
    {
    }
}

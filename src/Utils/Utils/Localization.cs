// PORTED_CLASS: Utils.Localization
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Utils
{
    public static class Localization
    {
        private static string _deviceLanguageCached;

        // PORTED_RVA: 0x9e6fff0
        public static string DetectDeviceLanguage(bool force = false)
        {
            if (string.IsNullOrEmpty(_deviceLanguageCached) || force)
            {
                if (global::UnityEngine.Application.platform == global::UnityEngine.RuntimePlatform.Android)
                {
                    global::UnityEngine.AndroidJavaClass localeClass = new global::UnityEngine.AndroidJavaClass("java/util/Locale");
                    global::UnityEngine.AndroidJavaObject defaultLocale = localeClass.CallStatic<global::UnityEngine.AndroidJavaObject>("getDefault");
                    string localeName = defaultLocale.Call<string>("toString");
                    if (!string.IsNullOrEmpty(localeName))
                    {
                        _deviceLanguageCached = global::I2.Loc.GoogleLanguages.GetLanguageName(localeName.Replace('_', '-'), true, true);
                        if (!string.IsNullOrEmpty(_deviceLanguageCached))
                        {
                            return _deviceLanguageCached;
                        }
                    }
                }

                _deviceLanguageCached = global::UnityEngine.Application.systemLanguage.ToString();
                if (_deviceLanguageCached == "ChineseSimplified")
                {
                    _deviceLanguageCached = "Chinese";
                }
                if (_deviceLanguageCached == "ChineseTraditional")
                {
                    _deviceLanguageCached = "Chinese_HK";
                }
            }
            return _deviceLanguageCached;
        }

        // PORTED_RVA: 0x9e7045c
        [global::UnityEngine.RuntimeInitializeOnLoadMethod(global::UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _deviceLanguageCached = null;
        }
    }
}

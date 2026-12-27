// PORTED_CLASS: Utils.Runtime.CheatsChecker
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Utils.Runtime
{
    public class CheatsChecker
    {
        public static bool SignatureResult;
        public static string ActivityResult;
        public static bool SuResult;
        public static bool CheaterAppsInstalled;

        // PORTED_RVA: 0x9e78c7c
        public static bool IsCheater
        {
            get => !SignatureResult;
        }

        // PORTED_RVA: 0x9e79c7c
        static CheatsChecker()
        {
            SignatureResult = true;
            ActivityResult = "";
            SuResult = false;
            CheaterAppsInstalled = false;
        }

        // PORTED_RVA: 0x9e78cdc
        public static void FullCheck()
        {
            SignatureResult = CheckSignature();
            ActivityResult = CheckActivity();
            SuResult = CheckRooted();
            CheaterAppsInstalled = CheckCheaterAppInstalled();
        }

        // PORTED_RVA: 0x9e78d80
        public static bool CheckSignature()
        {
            try
            {
                using (global::UnityEngine.AndroidJavaClass unityPlayer = new global::UnityEngine.AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                {
                    global::UnityEngine.AndroidJavaObject currentActivity = unityPlayer.GetStatic<global::UnityEngine.AndroidJavaObject>("currentActivity");
                    global::UnityEngine.AndroidJavaClass cheaterChecker = new global::UnityEngine.AndroidJavaClass("com.kefirgames.cheaterchecker.CheaterChecker");
                    string[] signatures = cheaterChecker.CallStatic<string[]>("getSignatures", currentActivity);
                    bool valid = false;
                    for (int i = 0; i < signatures.Length; i++)
                    {
                        string signature = signatures[i];
                        if (signature.Length > 0)
                        {
                            valid |= signature.ToLower().Equals("0809610b34e143abc785d5f9fbebc4a41d45e3fece9b23c64d14a98018c3c09e", global::System.StringComparison.OrdinalIgnoreCase);
                        }
                    }
                    return valid;
                }
            }
            catch (global::System.Exception)
            {
                return true;
            }
        }

        // PORTED_RVA: 0x9e79178
        public static string CheckActivity()
        {
            try
            {
                using (global::UnityEngine.AndroidJavaClass unityPlayer = new global::UnityEngine.AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                {
                    global::UnityEngine.AndroidJavaObject currentActivity = unityPlayer.GetStatic<global::UnityEngine.AndroidJavaObject>("currentActivity");
                    global::UnityEngine.AndroidJavaClass cheaterChecker = new global::UnityEngine.AndroidJavaClass("com.kefirgames.cheaterchecker.CheaterChecker");
                    return cheaterChecker.CallStatic<string>("GetActivities", currentActivity);
                }
            }
            catch (global::System.Exception)
            {
                return "";
            }
        }

        // PORTED_RVA: 0x9e794c0
        public static bool CheckRooted()
        {
            try
            {
                using (global::UnityEngine.AndroidJavaClass unityPlayer = new global::UnityEngine.AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                {
                    global::UnityEngine.AndroidJavaObject currentActivity = unityPlayer.GetStatic<global::UnityEngine.AndroidJavaObject>("currentActivity");
                    global::UnityEngine.AndroidJavaClass cheaterChecker = new global::UnityEngine.AndroidJavaClass("com.kefirgames.cheaterchecker.CheaterChecker");
                    return cheaterChecker.CallStatic<bool>("CheckRooted", currentActivity, null, null);
                }
            }
            catch (global::System.Exception)
            {
                return false;
            }
        }

        // PORTED_RVA: 0x9e797fc
        public static bool CheckCheaterAppInstalled()
        {
            try
            {
                using (global::UnityEngine.AndroidJavaClass unityPlayer = new global::UnityEngine.AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                {
                    global::UnityEngine.AndroidJavaObject currentActivity = unityPlayer.GetStatic<global::UnityEngine.AndroidJavaObject>("currentActivity");
                    global::UnityEngine.AndroidJavaClass cheaterChecker = new global::UnityEngine.AndroidJavaClass("com.kefirgames.cheaterchecker.CheaterChecker");
                    string result = cheaterChecker.CallStatic<string>("IsCheaterAppInstalled", currentActivity, new string[] { "org.cheatengine.cegui" });
                    return result.Length > 0;
                }
            }
            catch (global::System.Exception)
            {
                return false;
            }
        }

        // PORTED_RVA: 0x9e79bec
        [global::UnityEngine.RuntimeInitializeOnLoadMethod(global::UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            SignatureResult = true;
            ActivityResult = "";
            SuResult = false;
            CheaterAppsInstalled = false;
        }

        // PORTED_RVA: 0x9e79c74
        public CheatsChecker()
        {
        }
    }
}

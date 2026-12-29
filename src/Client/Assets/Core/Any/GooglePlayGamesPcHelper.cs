// PORTED_CLASS: Assets.Core.Any.GooglePlayGamesPcHelper
using System;
using UnityEngine;

namespace Assets.Core.Any
{
    public static class GooglePlayGamesPcHelper
    {
        private const string PcFeature = "com.google.android.play.feature.HPE_EXPERIENCE";

        // PORTED_RVA: 0x531d4f4
        public static bool IsGooglePlayGamesPc()
        {
            if (Application.platform != RuntimePlatform.Android)
            {
                return false;
            }
            try
            {
                using (AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (AndroidJavaObject currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
                using (AndroidJavaObject packageManager = currentActivity.Call<AndroidJavaObject>("getPackageManager", Array.Empty<object>()))
                {
                    return packageManager.Call<bool>("hasSystemFeature", new object[] { PcFeature });
                }
            }
            catch (AndroidJavaException)
            {
                return false;
            }
        }
    }
}

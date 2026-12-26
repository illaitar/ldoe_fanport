// PORTED_CLASS: Assets.ThirdParty.NativeUtils.AndroidNativeUtils
using UnityEngine;

namespace Assets.ThirdParty.NativeUtils
{
    public class AndroidNativeUtils
    {
        private static bool _isGooglePlayServicesAvailable;
        private static bool _isVerifiedServices;

        // PORTED_RVA: 0x9593090
        public static bool IsGooglePlayServicesAvailable
        {
            get
            {
                if (!_isVerifiedServices)
                {
                    CheckGoogleServices();
                }

                return _isGooglePlayServicesAvailable;
            }
        }

        // PORTED_RVA: 0x95930ec
        public static void CheckGoogleServices()
        {
            _isVerifiedServices = true;
            if (Application.platform != RuntimePlatform.Android)
            {
                _isGooglePlayServicesAvailable = false;
                return;
            }

            AndroidJavaObject currentActivity = GetCurrentActivity();
            AndroidJavaClass baseUtils = new AndroidJavaClass("com.kefir.utils.BaseUtils");
            _isGooglePlayServicesAvailable = baseUtils.CallStatic<bool>("isGooglePlayServicesAvailable", currentActivity);
        }

        // PORTED_RVA: 0x9593248
        private static AndroidJavaObject GetCurrentActivity()
        {
            using (AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            {
                return unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
            }
        }

        // PORTED_RVA: 0x95933e0
        public AndroidNativeUtils()
        {
        }
    }
}

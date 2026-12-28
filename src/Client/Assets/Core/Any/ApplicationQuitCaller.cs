// PORTED_CLASS: Assets.Core.Any.ApplicationQuitCaller
using System;
using UnityEngine;

namespace Assets.Core.Any
{
    public static class ApplicationQuitCaller
    {
        private static AndroidJavaClass _androidJavaClass;

        // PORTED_RVA: 0x53169c0
        public static void SoftQuit()
        {
            if (Application.platform != RuntimePlatform.Android)
            {
                Application.Quit();
                return;
            }

            if (_androidJavaClass == null)
            {
                _androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            }

            using (AndroidJavaObject currentActivity = _androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity"))
            {
                currentActivity.Call("finishAndRemoveTask", Array.Empty<object>());
            }
        }

        // PORTED_RVA: 0x5316c2c
        public static void HardQuit()
        {
            Application.Quit();
        }
    }
}

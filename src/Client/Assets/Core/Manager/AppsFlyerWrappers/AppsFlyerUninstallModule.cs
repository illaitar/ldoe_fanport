// PORTED_CLASS: Assets.Core.Manager.AppsFlyerWrappers.AppsFlyerUninstallModule
namespace Assets.Core.Manager.AppsFlyerWrappers
{
    public static class AppsFlyerUninstallModule
    {
        private static global::AppsFlyerSDK.IAppsFlyerAndroidBridge _androidBridge;
        private static string _fcmToken;

        // PORTED_RVA: 0x58bffe8
        public static void Init(global::AppsFlyerSDK.IAppsFlyerNativeBridge appsFlyerInstance)
        {
            _androidBridge = appsFlyerInstance as global::AppsFlyerSDK.IAppsFlyerAndroidBridge;
            if (!string.IsNullOrEmpty(_fcmToken) && _androidBridge != null)
            {
                _androidBridge.updateServerUninstallToken(_fcmToken);
            }
        }

        // PORTED_RVA: 0x58c0cfc
        public static void UpdateFcmToken(string token)
        {
            if (string.IsNullOrEmpty(token))
            {
                return;
            }

            _fcmToken = token;
            _androidBridge?.updateServerUninstallToken(token);
        }

        // PORTED_RVA: 0x58bf994
        public static void Dispose()
        {
            _androidBridge = null;
            _fcmToken = null;
        }

        // PORTED_RVA: 0x58c0de8
        [global::UnityEngine.RuntimeInitializeOnLoadMethod(global::UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _androidBridge = null;
            _fcmToken = null;
        }
    }
}

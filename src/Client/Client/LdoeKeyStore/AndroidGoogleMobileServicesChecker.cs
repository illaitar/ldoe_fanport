// PORTED_CLASS: Client.LdoeKeyStore.AndroidGoogleMobileServicesChecker
namespace Client.LdoeKeyStore
{
    public class AndroidGoogleMobileServicesChecker : global::Client.LdoeKeyStore.IAndroidGoogleMobileServicesChecker
    {
        private readonly global::Assets.Core.Any.IStorePlatformProvider _storePlatformProvider;
        private const int _connectionResultSuccess = 0;

        // PORTED_RVA: 0x4eb05fc
        public AndroidGoogleMobileServicesChecker(global::Assets.Core.Any.IStorePlatformProvider storePlatformProvider)
        {
            _storePlatformProvider = storePlatformProvider;
        }

        // PORTED_RVA: 0x4eb062c
        public bool IsGooglePlayServicesAvailable()
        {
            if (!_storePlatformProvider.IsAnyAndroid())
            {
                return false;
            }

            try
            {
                using (global::UnityEngine.AndroidJavaClass unityPlayer = new global::UnityEngine.AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (global::UnityEngine.AndroidJavaObject currentActivity = unityPlayer.GetStatic<global::UnityEngine.AndroidJavaObject>("currentActivity"))
                using (global::UnityEngine.AndroidJavaClass gmsClass = new global::UnityEngine.AndroidJavaClass("com.google.android.gms.common.GoogleApiAvailability"))
                using (global::UnityEngine.AndroidJavaObject gmsInstance = gmsClass.CallStatic<global::UnityEngine.AndroidJavaObject>("getInstance", global::System.Array.Empty<object>()))
                {
                    return gmsInstance.Call<int>("isGooglePlayServicesAvailable", new object[] { currentActivity }) == _connectionResultSuccess;
                }
            }
            catch (global::UnityEngine.AndroidJavaException ex) when (IsClassMissing(ex))
            {
                return false;
            }
            catch (global::System.Exception ex)
            {
                global::Assets.Core.Manager.CrashlyticsManager.LogException(
                    new global::Assets.Core.Exceptions.FirstCustomException("[IsGooglePlayServicesAvailable] unexpected exception: " + ex.ToString(), ex.StackTrace));
                return false;
            }
        }

        // PORTED_RVA: 0x4eb0e2c
        private static bool IsClassMissing(global::UnityEngine.AndroidJavaException ex)
        {
            string message = ex.ToString();
            if (!message.Contains("ClassNotFoundException")
                && !message.Contains("NoClassDefFoundError")
                && !message.Contains("NoSuchMethodError")
                && !message.Contains("LinkageError"))
            {
                return message.Contains("UnsatisfiedLinkError");
            }

            return true;
        }
    }
}

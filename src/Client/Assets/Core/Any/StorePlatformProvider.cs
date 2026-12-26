// PORTED_CLASS: Assets.Core.Any.StorePlatformProvider
using UnityEngine;

namespace Assets.Core.Any
{
    public class StorePlatformProvider : IStorePlatformProvider
    {
        private static IStorePlatformProvider _instance;

        public static IStorePlatformProvider Instance
        {
            // PORTED_RVA: 0x532b398
            get
            {
                if (_instance == null)
                {
                    _instance = new StorePlatformProvider();
                }

                return _instance;
            }
        }

        // PORTED_RVA: 0x532b428
        public bool IsGoogleAndroid()
        {
            return Platform.CurrentEnvironment == Platform.Environment.Runtime
                && Platform.CurrentMobile == Platform.Mobile.Android
                && Platform.CurrentAndroid == Platform.Android.Google;
        }

        // PORTED_RVA: 0x532b4cc
        public bool IsAnyAndroid()
        {
            return Platform.CurrentEnvironment == Platform.Environment.Runtime
                && Platform.CurrentMobile == Platform.Mobile.Android;
        }

        // PORTED_RVA: 0x532b550
        public bool IsIos()
        {
            return Platform.CurrentEnvironment == Platform.Environment.Runtime
                && Platform.CurrentMobile == Platform.Mobile.Ios;
        }

        // PORTED_RVA: 0x532b5d4
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _instance = null;
        }

        // PORTED_RVA: 0x532b420
        public StorePlatformProvider()
        {
        }
    }
}

// PORTED_CLASS: Client.Auth.Storage.UidAuth.GpgsCloudUidAuthStoreFactory
using Assets.Core.Any;
using Client.LdoeKeyStore;

namespace Client.Auth.Storage.UidAuth
{
    public static class GpgsCloudUidAuthStoreFactory
    {
        // PORTED_RVA: 0x5359b2c
        public static IUidAuthStore Create(IUidAuthCloudAnalytics analytics)
        {
            if (new AndroidGoogleMobileServicesChecker(StorePlatformProvider.Instance).IsGooglePlayServicesAvailable())
            {
                return new GpgsCloudUidAuthStore(analytics, true);
            }

            return EmptyUidAuthStore.Instance;
        }
    }
}

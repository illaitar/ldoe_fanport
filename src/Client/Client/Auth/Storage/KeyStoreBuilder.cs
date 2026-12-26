// PORTED_CLASS: Client.Auth.Storage.KeyStoreBuilder
using System;
using System.Diagnostics;
using Assets.Core.Any;
using Assets.Core.Exceptions;
using Assets.Core.Extensions;
using Assets.Core.Helpers;
using Assets.Core.Manager;
using Client.Auth.Storage.UidAuth;
using Client.LdoeKeyStore;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Core.Maybe;
using Framework.Core.Unit;
using Unity.TokenStorage.Core;
using Unity.TokenStorage.GoogleAndroid;
using Unity.TokenStorage.Standalone;

namespace Client.Auth.Storage
{
    public static class KeyStoreBuilder
    {
        private const string ProbeKey = "storage_probe";

        // PORTED_RVA: 0x5355c1c
        private static readonly TimeSpan ProbeTimeout = TimeSpan.FromSeconds(5.0);

        private static readonly string[] BlockStoreUnavailableMarkers =
        {
            "statusCode=API_UNAVAILABLE",
            "statusCode=INTERNAL_ERROR",
            "statusCode=SERVICE_MISSING",
            "statusCode=SERVICE_INVALID",
            "statusCode=SERVICE_DISABLED",
            "statusCode=SERVICE_VERSION_UPDATE_REQUIRED",
            "UnsupportedApiCallException",
            "40002:"
        };

        // PORTED_RVA: 0x53557b0
        // PORTED_RVA: 0x5355e6c
        public static async IAwaiter<IKeyStoreWrapper> BuildKeyStoreWrapper(IUidAuthAnalytics analytics)
        {
            if (UiTestSettingsContainer.KeyStore != null)
            {
                return UiTestSettingsContainer.KeyStore;
            }

            return await BuildPlatformKeyStoreWrapper(analytics);
        }

        // PORTED_RVA: 0x5355878
        // PORTED_RVA: 0x535630c
        public static async IAwaiter<IKeyStoreWrapper> BuildPlatformKeyStoreWrapper(IUidAuthAnalytics analytics)
        {
            IStorePlatformProvider platform = StorePlatformProvider.Instance;
            AndroidGoogleMobileServicesChecker gmsChecker = new AndroidGoogleMobileServicesChecker(platform);
            IDataStorage storage = await SelectStorage(platform, gmsChecker, analytics);
            return new KeyStoreWrapper(platform, storage);
        }

        // PORTED_RVA: 0x5355944
        // PORTED_RVA: 0x53567a8
        public static async IAwaiter<IDataStorage> ProbeBlockStore(
            IDataStorage blockStore,
            IDataStorage fallback,
            IUidAuthAnalytics analytics)
        {
            IEither<Unit, IEither<string, IMaybe<string>>> timed =
                await blockStore.Get(ProbeKey).WithTimeoutWhileResponsive(ProbeTimeout);
            if (timed.IsLeft)
            {
                analytics.NotifyBackendSelected("blockstore", "android_gms");
                return blockStore;
            }

            IEither<string, IMaybe<string>> result = timed.AsRight;
            if (result.IsLeft && IsBlockStoreUnavailable(result.AsLeft))
            {
                CrashlyticsManager.LogException(new FirstCustomException(
                    "[KeyStore] Block Store unavailable, fallback to FileSystemStorage: " + result.AsLeft,
                    new StackTrace().ToString()));
                analytics.NotifyBackendSelected("filesystem", "blockstore_api_unavailable");
                return fallback;
            }

            analytics.NotifyBackendSelected("blockstore", "android_gms");
            return blockStore;
        }

        // PORTED_RVA: 0x5355a40
        private static bool IsBlockStoreUnavailable(string error)
        {
            if (error == null)
            {
                return false;
            }

            return Array.Exists(BlockStoreUnavailableMarkers, error.Contains);
        }

        // PORTED_RVA: 0x5355b20
        // PORTED_RVA: 0x5357200
        private static async IAwaiter<IDataStorage> SelectStorage(
            IStorePlatformProvider platform,
            IAndroidGoogleMobileServicesChecker googleMobileServicesChecker,
            IUidAuthAnalytics analytics)
        {
            if (!platform.IsAnyAndroid())
            {
                analytics.NotifyBackendSelected("filesystem", "standalone");
                return new FileSystemStorage();
            }

            if (!googleMobileServicesChecker.IsGooglePlayServicesAvailable())
            {
                analytics.NotifyBackendSelected("filesystem", "android_no_gms");
                return new FileSystemStorage();
            }

            try
            {
                GoogleAndroidBlockStorage blockStore = new GoogleAndroidBlockStorage();
                return await ProbeBlockStore(blockStore, new FileSystemStorage(), analytics);
            }
            catch (Exception ex)
            {
                CrashlyticsManager.LogException(new FirstCustomException(
                    "[KeyStore] fail to create GoogleAndroidBlockStorage, fallback to FileSystemStorage, ex=" + ex.ToString(),
                    ex.StackTrace));
                analytics.NotifyBackendSelected("filesystem", "gms_create_failed");
                return new FileSystemStorage();
            }
        }
    }
}

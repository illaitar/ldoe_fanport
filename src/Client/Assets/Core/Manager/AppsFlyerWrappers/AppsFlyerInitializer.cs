// PORTED_CLASS: Assets.Core.Manager.AppsFlyerWrappers.AppsFlyerInitializer
namespace Assets.Core.Manager.AppsFlyerWrappers
{
    public static class AppsFlyerInitializer
    {
        // PORTED_RVA: 0x58bf660
        // PORTED_RVA: 0x58bf6a8
        public static global::AppsFlyerSDK.IAppsFlyerNativeBridge AppsFlyerInstance { get; private set; }

        // PORTED_RVA: 0x58bf700
        // PORTED_RVA: 0x58c0380
        public static async void Init(string userId, global::Assets.Core.Manager.AppsFlyerWrappers.AppsFlyerAdditionalData additionalData, global::Assets.Core.Manager.AppsFlyerTrackerCallbacks trackerCallbacks, global::Assets.Core.Manager.AppsFlyerPurchaseValidationCallbacks purchaseValidationCallbacks, global::Assets.LdoeCMP.ICMPController cmpController)
        {
            AppsFlyerInstance = InitSdk(userId, additionalData, trackerCallbacks) ?? new global::Assets.Core.Manager.AppsFlyerWrappers.EmptyAppsFlyerNativeBridge();
            await cmpController.InitialConsentStatusAwaiter;
            StartSdk();
            InitModules(additionalData, purchaseValidationCallbacks);
        }

        // PORTED_RVA: 0x58bf80c
        private static void AttachToEditor()
        {
            global::UnityEngine.Application.quitting += Dispose;
        }

        // PORTED_RVA: 0x58bf8ac
        public static void Dispose()
        {
            global::UnityEngine.Application.quitting -= Dispose;
            global::Assets.Core.Manager.AppsFlyerWrappers.AppsFlyerUninstallModule.Dispose();
            AppsFlyerInstance = null;
        }

        // PORTED_RVA: 0x58bf9fc
        private static global::AppsFlyerSDK.IAppsFlyerNativeBridge InitSdk(string userId, global::Assets.Core.Manager.AppsFlyerWrappers.AppsFlyerAdditionalData appsFlyerAdditionalData, global::Assets.Core.Manager.AppsFlyerTrackerCallbacks trackerCallbacks)
        {
            string appId = global::Assets.Core.Any.Platform.CurrentMobile switch
            {
                global::Assets.Core.Any.Platform.Mobile.Android => "zombie.survival.craft.z",
                global::Assets.Core.Any.Platform.Mobile.Ios => "1241932094",
                _ => string.Empty
            };

            if (string.IsNullOrEmpty(appId))
            {
                return null;
            }

            global::AppsFlyerSDK.AppsFlyer.initSDK("T33DPcj2kr5skTDJbDn4F", appId, trackerCallbacks);
            if (global::Assets.Core.Any.Platform.CurrentBuild == global::Assets.Core.Any.Platform.Build.Develop)
            {
                global::AppsFlyerSDK.AppsFlyer.setIsDebug(true);
            }

            SetCustomStore();
            global::AppsFlyerSDK.AppsFlyer.setHost("", "appsflyersdk.com");
            global::AppsFlyerSDK.AppsFlyer.setCustomerUserId(userId);
            UpdateAppsFlyerAdditionalData(appsFlyerAdditionalData);
            global::AppsFlyerSDK.AppsFlyer.enableTCFDataCollection(true);
            global::AppsFlyerSDK.AppsFlyer.setCollectOaid(true);
            global::AppsFlyerSDK.AppsFlyer.setCurrentDeviceLanguage(GetDeviceLanguageCode());
            return global::AppsFlyerSDK.AppsFlyer.instance;
        }

        // PORTED_RVA: 0x58bfe74
        private static string GetDeviceLanguageCode()
        {
            string language = global::Utils.Localization.DetectDeviceLanguage(false);
            if (language == "Chinese_HK")
            {
                language = "Chinese/Hong Kong";
            }

            return global::I2.Loc.GoogleLanguages.GetLanguageCode(language, false);
        }

        // PORTED_RVA: 0x58bfcac
        public static void UpdateAppsFlyerAdditionalData(global::Assets.Core.Manager.AppsFlyerWrappers.AppsFlyerAdditionalData appsFlyerAdditionalData)
        {
            global::System.Collections.Generic.Dictionary<string, string> additionalData = new global::System.Collections.Generic.Dictionary<string, string>
            {
                { "devtodev_id", appsFlyerAdditionalData.DevToDevId },
                { "user_level", appsFlyerAdditionalData.UserLevel },
                { "app_instance_id", appsFlyerAdditionalData.AppInstanceId }
            };

            if (!string.IsNullOrEmpty(appsFlyerAdditionalData.KefirId))
            {
                additionalData["kefir_id"] = appsFlyerAdditionalData.KefirId;
            }

            if (!string.IsNullOrEmpty(appsFlyerAdditionalData.DeepLink))
            {
                additionalData["deeplink"] = appsFlyerAdditionalData.DeepLink;
            }

            global::AppsFlyerSDK.AppsFlyer.setAdditionalData(additionalData);
            global::Assets.Core.Manager.AppsFlyerWrappers.AppsFlyerPurchaseConnectorModule.UpdateAdditionalData(appsFlyerAdditionalData);
        }

        // PORTED_RVA: 0x58bfbf4
        private static void SetCustomStore()
        {
            switch (global::Assets.Core.Any.Platform.CurrentAndroid)
            {
                case global::Assets.Core.Any.Platform.Android.Samsung:
                case global::Assets.Core.Any.Platform.Android.Huawei:
                case global::Assets.Core.Any.Platform.Android.RuStore:
                case global::Assets.Core.Any.Platform.Android.AppBazar:
                case global::Assets.Core.Any.Platform.Android.Catappult:
                case global::Assets.Core.Any.Platform.Android.Xiaomi:
                case global::Assets.Core.Any.Platform.Android.Kefir:
                    global::AppsFlyerSDK.AppsFlyer.setOutOfStore(global::Assets.Core.Any.Platform.CurrentName);
                    break;
            }
        }

        // PORTED_RVA: 0x58bff8c
        private static void InitModules(global::Assets.Core.Manager.AppsFlyerWrappers.AppsFlyerAdditionalData appsFlyerAdditionalData, global::Assets.Core.Manager.AppsFlyerPurchaseValidationCallbacks purchaseValidationCallbacks)
        {
            global::Assets.Core.Manager.AppsFlyerWrappers.AppsFlyerUninstallModule.Init(AppsFlyerInstance);
            global::Assets.Core.Manager.AppsFlyerWrappers.AppsFlyerPurchaseConnectorModule.Init(purchaseValidationCallbacks, appsFlyerAdditionalData);
        }

        // PORTED_RVA: 0x58c02e4
        private static void StartSdk()
        {
            global::AppsFlyerSDK.AppsFlyer.startSDK();
        }

        // PORTED_RVA: 0x58c0334
        [global::UnityEngine.RuntimeInitializeOnLoadMethod(global::UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            AppsFlyerInstance = null;
        }
    }
}

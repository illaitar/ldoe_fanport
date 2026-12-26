// PORTED_CLASS: Assets.Core.Manager.AppsFlyerWrappers.AppsFlyerPurchaseConnectorModule
namespace Assets.Core.Manager.AppsFlyerWrappers
{
    public static class AppsFlyerPurchaseConnectorModule
    {
        private static global::Assets.Core.Manager.AppsFlyerWrappers.AppsFlyerPurchaseConnectorDataSource _dataSource;

        // PORTED_RVA: 0x58c0110
        public static void Init(global::Assets.Core.Manager.AppsFlyerPurchaseValidationCallbacks purchaseValidationCallbacks, global::Assets.Core.Manager.AppsFlyerWrappers.AppsFlyerAdditionalData additionalData)
        {
            global::AppsFlyerSDK.AppsFlyerPurchaseConnector.init(purchaseValidationCallbacks, global::AppsFlyerSDK.Store.GOOGLE);
            if (global::Assets.Core.Any.Platform.CurrentBuild == global::Assets.Core.Any.Platform.Build.Develop)
            {
                global::AppsFlyerSDK.AppsFlyerPurchaseConnector.setIsSandbox(true);
            }

            _dataSource = new global::Assets.Core.Manager.AppsFlyerWrappers.AppsFlyerPurchaseConnectorDataSource(additionalData);
            global::AppsFlyerSDK.AppsFlyerPurchaseConnector.setStoreKitVersion(global::AppsFlyerSDK.StoreKitVersion.SK2);
            global::AppsFlyerSDK.AppsFlyerPurchaseConnector.setAutoLogPurchaseRevenue(new global::AppsFlyerSDK.AppsFlyerAutoLogPurchaseRevenueOptions[]
            {
                global::AppsFlyerSDK.AppsFlyerAutoLogPurchaseRevenueOptions.AppsFlyerAutoLogPurchaseRevenueOptionsAutoRenewableSubscriptions,
                global::AppsFlyerSDK.AppsFlyerAutoLogPurchaseRevenueOptions.AppsFlyerAutoLogPurchaseRevenueOptionsInAppPurchases
            });
            global::AppsFlyerSDK.AppsFlyerPurchaseConnector.setPurchaseRevenueValidationListeners(true);
            global::AppsFlyerSDK.AppsFlyerPurchaseConnector.setPurchaseRevenueDataSource(_dataSource);
            global::AppsFlyerSDK.AppsFlyerPurchaseConnector.setPurchaseRevenueDataSourceStoreKit2(_dataSource);
            global::AppsFlyerSDK.AppsFlyerPurchaseConnector.build();
            global::AppsFlyerSDK.AppsFlyerPurchaseConnector.startObservingTransactions();
        }

        // PORTED_RVA: 0x58bff28
        public static void UpdateAdditionalData(global::Assets.Core.Manager.AppsFlyerWrappers.AppsFlyerAdditionalData additionalData)
        {
            _dataSource?.Update(additionalData);
        }

        // PORTED_RVA: 0x58bf370
        public static void AddCustomData(global::System.Collections.Generic.Dictionary<string, string> eventData)
        {
            _dataSource?.AddCustomData(eventData);
        }

        // PORTED_RVA: 0x58c0ca8
        [global::UnityEngine.RuntimeInitializeOnLoadMethod(global::UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _dataSource = null;
        }
    }
}

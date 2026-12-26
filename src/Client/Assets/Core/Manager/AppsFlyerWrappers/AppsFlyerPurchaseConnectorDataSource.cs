// PORTED_CLASS: Assets.Core.Manager.AppsFlyerWrappers.AppsFlyerPurchaseConnectorDataSource
namespace Assets.Core.Manager.AppsFlyerWrappers
{
    public sealed class AppsFlyerPurchaseConnectorDataSource : global::AppsFlyerSDK.IAppsFlyerPurchaseRevenueDataSource, global::AppsFlyerSDK.IAppsFlyerPurchaseRevenueDataSourceStoreKit2
    {
        private global::Assets.Core.Manager.AppsFlyerWrappers.AppsFlyerAdditionalData _additionalData;

        // PORTED_RVA: 0x58c0894
        public AppsFlyerPurchaseConnectorDataSource(global::Assets.Core.Manager.AppsFlyerWrappers.AppsFlyerAdditionalData additionalData)
        {
            _additionalData = additionalData;
        }

        // PORTED_RVA: 0x58c08c4
        public void Update(global::Assets.Core.Manager.AppsFlyerWrappers.AppsFlyerAdditionalData additionalData)
        {
            _additionalData = additionalData;
        }

        // PORTED_RVA: 0x58c08cc
        public global::System.Collections.Generic.Dictionary<string, object> PurchaseRevenueAdditionalParametersForProducts(global::System.Collections.Generic.HashSet<object> products, global::System.Collections.Generic.HashSet<object> transactions)
        {
            return BuildCustomData(_additionalData);
        }

        // PORTED_RVA: 0x58c0a78
        public global::System.Collections.Generic.Dictionary<string, object> PurchaseRevenueAdditionalParametersStoreKit2ForProducts(global::System.Collections.Generic.HashSet<object> products, global::System.Collections.Generic.HashSet<object> transactions)
        {
            return BuildCustomData(_additionalData);
        }

        // PORTED_RVA: 0x58c08d4
        public static global::System.Collections.Generic.Dictionary<string, object> BuildCustomData(global::Assets.Core.Manager.AppsFlyerWrappers.AppsFlyerAdditionalData additionalData)
        {
            global::System.Collections.Generic.Dictionary<string, object> customData = new global::System.Collections.Generic.Dictionary<string, object>();
            if (additionalData == null)
            {
                return customData;
            }

            customData["devtodev_id"] = additionalData.DevToDevId ?? string.Empty;
            customData["user_level"] = additionalData.UserLevel ?? string.Empty;
            customData["app_instance_id"] = additionalData.AppInstanceId ?? string.Empty;
            AddOptional(customData, "kefir_id", additionalData.KefirId);
            AddOptional(customData, "deeplink", additionalData.DeepLink);
            return customData;
        }

        // PORTED_RVA: 0x58c0b08
        public void AddCustomData(global::System.Collections.Generic.Dictionary<string, string> eventData)
        {
            AddCustomData(eventData, _additionalData);
        }

        // PORTED_RVA: 0x58c0b18
        public static void AddCustomData(global::System.Collections.Generic.Dictionary<string, string> eventData, global::Assets.Core.Manager.AppsFlyerWrappers.AppsFlyerAdditionalData additionalData)
        {
            if (eventData == null)
            {
                return;
            }

            foreach (global::System.Collections.Generic.KeyValuePair<string, object> pair in BuildCustomData(additionalData))
            {
                eventData[pair.Key] = pair.Value.ToString();
            }
        }

        // PORTED_RVA: 0x58c0a80
        private static void AddOptional(global::System.Collections.Generic.Dictionary<string, object> customData, string key, string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                customData[key] = value;
            }
        }
    }
}

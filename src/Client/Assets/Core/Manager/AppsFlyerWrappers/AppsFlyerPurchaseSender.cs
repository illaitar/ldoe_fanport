// PORTED_CLASS: Assets.Core.Manager.AppsFlyerWrappers.AppsFlyerPurchaseSender
namespace Assets.Core.Manager.AppsFlyerWrappers
{
    public static class AppsFlyerPurchaseSender
    {
        // PORTED_RVA: 0x58bef44
        public static void SendPurchase(global::Assets.Core.Manager.Payments.Products.IPurchasedProduct purchasedProduct, string productShopAction)
        {
            global::System.Collections.Generic.Dictionary<string, string> purchaseData = GetPurchaseData(purchasedProduct, productShopAction);
            if (global::Assets.Core.Any.Platform.CurrentBuild == global::Assets.Core.Any.Platform.Build.Develop)
            {
                return;
            }

            switch (global::Assets.Core.Any.Platform.CurrentAndroid)
            {
                case global::Assets.Core.Any.Platform.Android.Samsung:
                case global::Assets.Core.Any.Platform.Android.Huawei:
                case global::Assets.Core.Any.Platform.Android.RuStore:
                case global::Assets.Core.Any.Platform.Android.AppBazar:
                case global::Assets.Core.Any.Platform.Android.Catappult:
                case global::Assets.Core.Any.Platform.Android.Xiaomi:
                    global::Assets.Core.Manager.AppsFlyerWrappers.AppsFlyerInitializer.AppsFlyerInstance.sendEvent("af_purchase", purchaseData, false, global::AppsFlyerSDK.AppsFlyer.CallBackObjectName);
                    break;
            }
        }

        // PORTED_RVA: 0x58bf1bc
        public static void SendOpsPurchase(global::Assets.Core.Manager.Payments.Products.IPurchasedProduct purchasedProduct, string productShopAction)
        {
            global::System.Collections.Generic.Dictionary<string, string> purchaseData = GetPurchaseData(purchasedProduct, productShopAction);
            if (global::Assets.Core.Any.Platform.CurrentBuild != global::Assets.Core.Any.Platform.Build.Develop && global::Assets.Core.Any.Platform.CurrentDevice == global::Assets.Core.Any.Platform.Device.Mobile)
            {
                global::Assets.Core.Manager.AppsFlyerWrappers.AppsFlyerInitializer.AppsFlyerInstance.sendEvent("af_purchase", purchaseData, false, global::AppsFlyerSDK.AppsFlyer.CallBackObjectName);
            }
        }

        // PORTED_RVA: 0x58bf104
        private static global::System.Collections.Generic.Dictionary<string, string> GetPurchaseData(global::Assets.Core.Manager.Payments.Products.IPurchasedProduct purchasedProduct, string productShopAction)
        {
            global::System.Collections.Generic.Dictionary<string, string> data = purchasedProduct.GetAppsFlyerData(productShopAction);
            global::Assets.Core.Manager.AppsFlyerWrappers.AppsFlyerPurchaseConnectorModule.AddCustomData(data);
            return data;
        }
    }
}

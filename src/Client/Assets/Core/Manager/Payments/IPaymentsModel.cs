// PORTED_CLASS: Assets.Core.Manager.Payments.IPaymentsModel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Manager.Payments
{
    public interface IPaymentsModel
    {
        event global::System.Action<string> OnTransactionPurchased;
        event global::System.Action IsInitializedEvent;
        (global::System.Collections.Generic.List<global::Assets.Core.Manager.Payments.Products.IPurchasedProduct> Pending, global::System.Collections.Generic.List<global::Assets.Core.Manager.Payments.Products.IPurchasedProduct> Deferred, global::System.Collections.Generic.List<global::UnityEngine.Purchasing.FailedOrder> Failed) OrdersInProcess { get; }
        (global::System.Collections.Generic.List<global::Assets.Core.Manager.Payments.Products.IPurchasedProduct> Pending, global::System.Collections.Generic.List<global::Assets.Core.Manager.Payments.Products.IPurchasedProduct> Deferred, global::System.Collections.Generic.List<global::UnityEngine.Purchasing.FailedOrder> Failed) OrdersToProcess { get; }
        bool IsAlternativeStoreAvailable { get; }
        bool IsConnected { get; set; }
        bool IsInitialized { get; }
        bool IsPaying { get; set; }
        global::Assets.Core.Manager.Payments.Products.PurchasedProductsCollection PurchasedProductsCollection { get; }
        void Attach();
        void Detach();
        void SetIsInitialized(bool value, bool triggerEvent);
        void SetStoreCurrency(string value);
        bool IsAlternativeStoreCurrencyDefined();
        bool IsRubStoreCurrency();
        global::UnityEngine.Purchasing.Product GetProduct(global::UnityEngine.Purchasing.ICart cart);
        global::UnityEngine.Purchasing.Product GetProduct(string productId);
        double GetItemPrice(string id);
        string GetItemPriceCurrencyCode(string id);
        string GetStoreCurrencyCode();
        void OnOpsPurchasePending(global::UnityEngine.Purchasing.PendingOrder order);
        void StartProcessingOrders();
        void FinishProcessingOrders();
        global::Assets.Core.Manager.Payments.PurchaseFlowData GetPurchaseFlowData();
        void RegisterPurchaseFlowData(global::Assets.Core.Manager.Payments.PurchaseFlowData purchaseFlowData);
        void FinishPurchaseFlow();
        void CallTransactionPurchased(string shopActionId);
        void OnError(string reason, string message, string subLabel = "", bool logException = false, bool trackAnalytics = true);
        void OnPurchaseSuccessFinish();
        void AnalyticsLog(string action, string label, string productId, int value = 1);
        void AnalyticsLogError(string label, string productId);
        void CrashlyticsLogError(string message, string stackTrace = default);
    }
}

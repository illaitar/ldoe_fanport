// PORTED_CLASS: Assets.Core.Manager.Payments.Model
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Assets.Core.Exceptions;
using Assets.Core.Manager.Payments.Products;
using UnityEngine.Purchasing;

namespace Assets.Core.Manager.Payments
{
    public class Model : IPaymentsModel
    {
        private readonly IContext _context;
        private string _storeCurrency;
        private PurchaseFlowData _purchaseFlowData;

        // PORTED_RVA: 0x5800344
        // PORTED_RVA: 0x58003f4
        public event Action<string> OnTransactionPurchased;

        // PORTED_RVA: 0x58004a4
        // PORTED_RVA: 0x5800540
        public event Action IsInitializedEvent;

        // PORTED_RVA: 0x58005dc
        public bool IsAlternativeStoreAvailable { get; }

        // PORTED_RVA: 0x58005e4
        // PORTED_RVA: 0x58005ec
        public bool IsConnected { get; set; }

        // PORTED_RVA: 0x58005f4
        // PORTED_RVA: 0x58005fc
        public bool IsInitialized { get; private set; }

        // PORTED_RVA: 0x5800604
        // PORTED_RVA: 0x580060c
        public bool IsPaying { get; set; }

        // PORTED_RVA: 0x5800614
        public (List<IPurchasedProduct> Pending, List<IPurchasedProduct> Deferred, List<FailedOrder> Failed) OrdersToProcess { get; }

        // PORTED_RVA: 0x5800628
        public (List<IPurchasedProduct> Pending, List<IPurchasedProduct> Deferred, List<FailedOrder> Failed) OrdersInProcess { get; }

        // PORTED_RVA: 0x580063c
        public PurchasedProductsCollection PurchasedProductsCollection { get; }

        // PORTED_RVA: 0x57fa7ec
        public Model(IContext context)
        {
            _context = context;
            IsAlternativeStoreAvailable = CalculateIfAlternativeStoreAvailable();
            OrdersToProcess = (new List<IPurchasedProduct>(5), new List<IPurchasedProduct>(5), new List<FailedOrder>(5));
            OrdersInProcess = (new List<IPurchasedProduct>(5), new List<IPurchasedProduct>(5), new List<FailedOrder>(5));
            PurchasedProductsCollection = new PurchasedProductsCollection();
            IsConnected = true;
        }

        // PORTED_RVA: 0x580064c
        public void Attach()
        {
            _context.StoreSettings.StoreController.OnPurchasesFetched += OnPurchasesFetched;
            _context.StoreSettings.StoreController.OnPurchasesFetchFailed += OnPurchasesFetchFailed;
            _context.StoreSettings.StoreController.OnPurchaseDeferred += OnPurchaseDeferred;
            _context.StoreSettings.StoreController.OnPurchasePending += OnPurchasePending;
            _context.StoreSettings.StoreController.OnPurchaseConfirmed += OnPurchaseConfirmed;
            _context.StoreSettings.StoreController.OnPurchaseFailed += OnPurchaseFailed;
        }

        // PORTED_RVA: 0x5800b2c
        public void Detach()
        {
            _context.StoreSettings.StoreController.OnPurchasesFetched -= OnPurchasesFetched;
            _context.StoreSettings.StoreController.OnPurchasesFetchFailed -= OnPurchasesFetchFailed;
            _context.StoreSettings.StoreController.OnPurchaseDeferred -= OnPurchaseDeferred;
            _context.StoreSettings.StoreController.OnPurchasePending -= OnPurchasePending;
            _context.StoreSettings.StoreController.OnPurchaseConfirmed -= OnPurchaseConfirmed;
            _context.StoreSettings.StoreController.OnPurchaseFailed -= OnPurchaseFailed;
        }

        // PORTED_RVA: 0x580100c
        public void SetIsInitialized(bool value, bool triggerEvent)
        {
            IsInitialized = value;
            if (triggerEvent)
            {
                IsInitializedEvent?.Invoke();
            }
        }

        // PORTED_RVA: 0x5800644
        private bool CalculateIfAlternativeStoreAvailable()
        {
            return true;
        }

        // PORTED_RVA: 0x5801030
        public void SetStoreCurrency(string value)
        {
            _storeCurrency = value;
        }

        // PORTED_RVA: 0x5801038
        public bool IsAlternativeStoreCurrencyDefined()
        {
            return !string.IsNullOrEmpty(_storeCurrency);
        }

        // PORTED_RVA: 0x5801058
        public bool IsRubStoreCurrency()
        {
            return _storeCurrency.ToLower() == "rub";
        }

        // PORTED_RVA: 0x58010b4
        public Product GetProduct(ICart cart)
        {
            return cart.Items().First().Product;
        }

        // PORTED_RVA: 0x5801178
        public Product GetProduct(string productId)
        {
            Product product = _context.StoreSettings.StoreController.GetProductById(productId);
            if (product == null)
            {
                CrashlyticsLogError("GetProduct: product not found in cache, productId=" + productId);
            }
            return product;
        }

        // PORTED_RVA: 0x580137c
        public double GetItemPrice(string id)
        {
            Product product = GetProduct(id);
            if (product == null)
            {
                return 0.0;
            }
            return (double)product.metadata.localizedPrice;
        }

        // PORTED_RVA: 0x580140c
        public string GetItemPriceCurrencyCode(string id)
        {
            Product product = GetProduct(id);
            if (product == null)
            {
                return string.Empty;
            }
            return product.metadata.isoCurrencyCode;
        }

        // PORTED_RVA: 0x5801448
        // PORTED_RVA: 0x58039f8
        public string GetStoreCurrencyCode()
        {
            Product product = _context.StoreSettings.StoreController.GetProducts().FirstOrDefault(p => !string.IsNullOrEmpty(p.metadata?.isoCurrencyCode));
            if (product == null)
            {
                return string.Empty;
            }
            return product.metadata.isoCurrencyCode;
        }

        // PORTED_RVA: 0x5801608
        private bool IsOrderAlreadyQueued(string orderId)
        {
            foreach (IPurchasedProduct product in OrdersToProcess.Pending)
            {
                if (product.OrderId == orderId)
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x58017d4
        private void OnPurchasesFetched(Orders orders)
        {
            foreach (PendingOrder pendingOrder in orders.PendingOrders)
            {
                IPurchasedProduct product = _context.StoreSettings.PurchasedProductFactory(pendingOrder);
                PurchasedProductsCollection.RegisterPurchasedProduct(product);
                if (!IsOrderAlreadyQueued(product.OrderId))
                {
                    OrdersToProcess.Pending.Add(product);
                }
            }
            foreach (DeferredOrder deferredOrder in orders.DeferredOrders)
            {
                IPurchasedProduct product = _context.StoreSettings.PurchasedProductFactory(deferredOrder);
                PurchasedProductsCollection.RegisterPurchasedProduct(product);
                OrdersToProcess.Deferred.Add(product);
            }
        }

        // PORTED_RVA: 0x5801fdc
        private void OnPurchasesFetchFailed(PurchasesFetchFailureDescription response)
        {
            string label;
            string detail;
            if (!LdoeIapMessage.TryDecode(response.message, out label, out detail))
            {
                label = string.Format("fetch_purchases_{0}", response.failureReason);
            }
            if (detail == null)
            {
                detail = response.message;
            }
            AnalyticsLogError(label, string.Empty);
            CrashlyticsLogError(string.Format("OnPurchasesFetchFailed, label={0}, detail={1}, reason={2}", label, detail, response.failureReason));
        }

        // PORTED_RVA: 0x5802250
        private void OnPurchasePending(PendingOrder order)
        {
            if (_context.CheatConditionsProvider.ShouldFailAtProcessPurchase)
            {
                return;
            }
            IPurchasedProduct product = _context.StoreSettings.PurchasedProductFactory(order);
            if (_context.CheatConditionsProvider.ShouldConsiderPurchasesPending)
            {
                OrdersToProcess.Deferred.Add(product);
            }
            else if (!IsOrderAlreadyQueued(product.OrderId))
            {
                OrdersToProcess.Pending.Add(product);
            }
            PurchasedProductsCollection.RegisterPurchasedProduct(product);
        }

        // PORTED_RVA: 0x5802530
        private void OnPurchaseDeferred(DeferredOrder order)
        {
            AnalyticsLog("purchase", "deferred", GetProductId(order), 1);
            IPurchasedProduct product = _context.StoreSettings.PurchasedProductFactory(order);
            OrdersToProcess.Deferred.Add(product);
            PurchasedProductsCollection.RegisterPurchasedProduct(product);
        }

        // PORTED_RVA: 0x5802918
        private void OnPurchaseFailed(FailedOrder order)
        {
            string productId = GetProductId(order);
            string errorLabel = order is TypedErrorFailedOrder typed
                ? typed.ErrorSource + "_" + typed.ErrorCode
                : "purchase_" + order.FailureReason;
            AnalyticsLogError(errorLabel, productId);
            OrdersToProcess.Failed.Add(order);
        }

        // PORTED_RVA: 0x5802abc
        public void OnOpsPurchasePending(PendingOrder order)
        {
            OPSPurchasedProduct product = new OPSPurchasedProduct(order);
            if (!IsOrderAlreadyQueued(product.OrderId))
            {
                OrdersToProcess.Pending.Add(product);
            }
            PurchasedProductsCollection.RegisterPurchasedProduct(product);
        }

        // PORTED_RVA: 0x5802bc0
        private void OnPurchaseConfirmed(Order order)
        {
            string productId = GetProductId(order);
            if (order is TypedErrorFailedOrder typed)
            {
                AnalyticsLogError(typed.ErrorSource + "_" + typed.ErrorCode, productId);
                return;
            }
            if (order is FailedOrder failed)
            {
                AnalyticsLogError("confirmed_" + failed.FailureReason, productId);
                return;
            }
            if (!(order is ConfirmedOrder confirmed))
            {
                AnalyticsLogError("confirmed_unexpected_" + order.GetType().Name, productId);
                return;
            }
            AnalyticsLog("confirmed", "ok", productId, 1);
            _ = confirmed.Info.TransactionID;
            ValueTuple<bool, IPurchasedProduct> unconsumed = _context.Model.PurchasedProductsCollection.HasUnconsumedOrder(productId);
            if (unconsumed.Item1)
            {
                unconsumed.Item2.Consume();
            }
        }

        // PORTED_RVA: 0x5802ff4
        public void StartProcessingOrders()
        {
            OrdersInProcess.Pending.Clear();
            OrdersInProcess.Deferred.Clear();
            OrdersInProcess.Failed.Clear();
            OrdersInProcess.Pending.AddRange(OrdersToProcess.Pending);
            OrdersInProcess.Deferred.AddRange(OrdersToProcess.Deferred);
            OrdersInProcess.Failed.AddRange(OrdersToProcess.Failed);
            OrdersToProcess.Pending.Clear();
            OrdersToProcess.Deferred.Clear();
            OrdersToProcess.Failed.Clear();
        }

        // PORTED_RVA: 0x58031b0
        public void FinishProcessingOrders()
        {
            OrdersInProcess.Pending.Clear();
            OrdersInProcess.Deferred.Clear();
            OrdersInProcess.Failed.Clear();
        }

        // PORTED_RVA: 0x5803284
        public PurchaseFlowData GetPurchaseFlowData()
        {
            return _purchaseFlowData;
        }

        // PORTED_RVA: 0x580328c
        public void RegisterPurchaseFlowData(PurchaseFlowData purchaseFlowData)
        {
            _purchaseFlowData = purchaseFlowData;
        }

        // PORTED_RVA: 0x5803294
        public void FinishPurchaseFlow()
        {
            _purchaseFlowData = null;
        }

        // PORTED_RVA: 0x58032a0
        public void CallTransactionPurchased(string shopActionId)
        {
            OnTransactionPurchased?.Invoke(shopActionId);
        }

        // PORTED_RVA: 0x58032bc
        public void OnError(string reason, string message, string subLabel = "", bool logException = false, bool trackAnalytics = true)
        {
            _context.GetPaymentSessionModel().Finish();
            if (trackAnalytics)
            {
                _context.StoreAnalytics.LogError(reason, subLabel);
            }
            string errorText = "OnError, reason: " + reason + ", message: " + message + ", subLabel: " + subLabel;
            if (logException)
            {
                CrashlyticsLogError(errorText);
            }
            StopPaymentAndHideActionInProgressDialog(message);
            FinishPurchaseFlow();
        }

        // PORTED_RVA: 0x580361c
        public void OnPurchaseSuccessFinish()
        {
            _context.GetPaymentSessionModel().Finish();
            FinishPaymentAndHideActionInProgressDialog();
            FinishPurchaseFlow();
        }

        // PORTED_RVA: 0x5803700
        private void FinishPaymentAndHideActionInProgressDialog()
        {
            IsPaying = false;
            _purchaseFlowData?.Complete?.Invoke();
        }

        // PORTED_RVA: 0x58035f4
        private void StopPaymentAndHideActionInProgressDialog(string error)
        {
            IsPaying = false;
            _purchaseFlowData?.Fail?.Invoke(error);
        }

        // PORTED_RVA: 0x5803728
        [Conditional("LDOE_LOGS")]
        private void Log(string text)
        {
            _context.Log("Model; " + text);
        }

        // PORTED_RVA: 0x5803804
        [Conditional("LDOE_LOGS")]
        private void LogError(string text, bool logException = false)
        {
            _context.LogError("Model; " + text);
            if (logException)
            {
                LogCrashlyticsFirstCustomException(text);
                return;
            }
            CrashlyticsPaymentsLogsWriter.Log(text);
        }

        // PORTED_RVA: 0x580392c
        private void LogCrashlyticsFirstCustomException(string text)
        {
            CrashlyticsPaymentsLogsWriter.LogException(text);
        }

        // PORTED_RVA: 0x58026d8
        private static string GetProductId(Order order)
        {
            return order.CartOrdered?.Items()?.FirstOrDefault()?.Product?.definition.id ?? string.Empty;
        }

        // PORTED_RVA: 0x58027d0
        public void AnalyticsLog(string action, string label, string productId, int value = 1)
        {
            _context.StoreAnalytics.Log(action, label, productId, value);
        }

        // PORTED_RVA: 0x580211c
        public void AnalyticsLogError(string label, string productId)
        {
            _context.StoreAnalytics.LogError(label, productId);
        }

        // PORTED_RVA: 0x5801278
        public void CrashlyticsLogError(string message, string stackTrace = null)
        {
            string formatted = "[Payments] " + message;
            if (stackTrace == null)
            {
                stackTrace = new StackTrace().ToString();
            }
            CrashlyticsManager.LogException(new FirstCustomException(formatted, stackTrace));
        }
    }
}

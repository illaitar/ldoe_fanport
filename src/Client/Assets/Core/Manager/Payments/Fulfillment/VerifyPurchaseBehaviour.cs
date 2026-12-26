// PORTED_CLASS: Assets.Core.Manager.Payments.Fulfillment.VerifyPurchaseBehaviour
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.com.kefir.unity.PurchasingIosFirebase.Runtime;
using Assets.Core.Manager.AppsFlyerWrappers;
using Assets.Core.Manager.Payments.Products;
using Assets.Core.Manager.Requests;
using Assets.Core.Manager.Requests.Socket;
using Extensions;
using fastJSON;
using Framework.Legacy.Core.Now;
using Models.BehaviourStateMachine.States;
using UnityEngine.Purchasing;

namespace Assets.Core.Manager.Payments.Fulfillment
{
    public class VerifyPurchaseBehaviour : IStateBehaviour<IContext>, IBehaviourCompleteData<FulfillmentStatesEnum>
    {
        internal struct VerificationResponseData
        {
            // PORTED_RVA: 0x5825714
            public bool Success { get; }

            // PORTED_RVA: 0x582571c
            public IDictionary<string, object> ResponseDict { get; }

            // PORTED_RVA: 0x5825724
            public RequestStatus? Status { get; }

            // PORTED_RVA: 0x582572c
            public string ServerResponse { get; }

            // PORTED_RVA: 0x58245b8
            public VerificationResponseData(bool success, IDictionary<string, object> responseDict, RequestStatus? status, string serverResponse)
            {
                Success = success;
                ResponseDict = responseDict;
                Status = status;
                ServerResponse = serverResponse;
            }
        }

        private readonly IContext _context;
        private readonly int _retryTotal = 3;
        private readonly HashSet<string> _revenueSentPurchases = new HashSet<string>();
        private (int requestsFinishedCount, int requestsTotal) _pendingData;
        private int _retryCount;
        private int _successCount;

        // PORTED_RVA: 0x581fbac
        // PORTED_RVA: 0x581fbb4
        public (bool completed, FulfillmentStatesEnum nextStateId) CompleteData { get; private set; } = (false, FulfillmentStatesEnum.VerifyPurchase);

        // PORTED_RVA: 0x581fbbc
        // PORTED_RVA: 0x581fbc8
        public (string productId, string orderId) LastVerifiedPurchase { get; private set; } = (string.Empty, string.Empty);

        // PORTED_RVA: 0x581fbd4
        public VerifyPurchaseBehaviour(IContext context)
        {
            _context = context;
        }

        // PORTED_RVA: 0x581fd10
        public void Start(IContext context, INow now)
        {
            var ordersInProcess = context.Model.OrdersInProcess;
            context.Log(string.Format("VerifyPurchase start: pending {0}, deferred {1}, failed {2}", ordersInProcess.Pending.Count, ordersInProcess.Deferred.Count, ordersInProcess.Failed.Count));
            _retryCount = 0;
            _successCount = 0;
            LastVerifiedPurchase = (string.Empty, string.Empty);
            if (ordersInProcess.Pending.Count > 0)
            {
                ProcessPending();
                return;
            }
            if (ordersInProcess.Deferred.Count > 0)
            {
                ProcessDeferred();
            }
            else if (ordersInProcess.Failed.Count > 0)
            {
                ProcessFailed();
            }
            else
            {
                _context.LogError("VerifyPurchase started with no orders in process, returning to WaitPurchase");
                _context.Model.CrashlyticsLogError("verify_started_empty", null);
            }
            CompleteData = (true, FulfillmentStatesEnum.WaitPurchase);
        }

        // PORTED_RVA: 0x58201a0
        private void ProcessPending()
        {
            if (_context.CheatConditionsProvider.ShouldBreakConnection)
            {
                _context.Log("[CHEATS] ShouldBreakConnection: skip sending verification, leave order pending");
                _context.Model.OnError(_context.ErrorUnknown, _context.ErrorUnknown, string.Empty, false, true);
                _context.Model.FinishProcessingOrders();
                CompleteData = (true, FulfillmentStatesEnum.WaitPurchase);
                return;
            }
            _context.Log("ProcessPending");
            _pendingData = (0, _context.Model.OrdersInProcess.Pending.Count);
            foreach (IPurchasedProduct order in _context.Model.OrdersInProcess.Pending)
            {
                string requestId = order.RequestId;
                Dictionary<string, string> parameters = order.GetParameters();
                string rewardId = PlatformRewardAnalytics.GetRewardId(_context.GameManager, order.ProductId);
                if (rewardId != null)
                {
                    PlatformRewardAnalytics.Send(_context.GameManager, "send", rewardId, "");
                }
                _context.SendPurchaseFlowAnalytics("fulfillment_flow_verify_purchase", order.ProductId, order.OrderId, "");
                _context.GameManager.RequestManager.SendSocketRequest(requestId, parameters, OnRequestComplete, null);
            }
        }

        // PORTED_RVA: 0x5820df8
        private void ProcessDeferred()
        {
            _context.Log("ProcessDeferred");
            foreach (IPurchasedProduct order in _context.Model.OrdersInProcess.Deferred)
            {
                _context.SendPurchaseFlowAnalytics("fulfillment_flow_verify_purchase", order.ProductId, order.OrderId, "");
            }
            _context.GetPaymentSessionModel().Finish();
            _context.Model.IsPaying = false;
            _context.Model.GetPurchaseFlowData()?.Fail?.Invoke(_context.ErrorPendingOrder);
            _context.Model.FinishPurchaseFlow();
            _context.Model.FinishProcessingOrders();
        }

        // PORTED_RVA: 0x582167c
        private void ProcessFailed()
        {
            foreach (FailedOrder failedOrder in _context.Model.OrdersInProcess.Failed)
            {
                Product failedProduct = _context.Model.GetProduct(failedOrder.CartOrdered);
                _context.SendPurchaseFlowAnalytics("fulfillment_flow_verify_purchase", failedProduct.definition.id, "", "");
            }
            FailedOrder firstOrder = _context.Model.OrdersInProcess.Failed.First();
            Product firstProduct = firstOrder.CartOrdered.Items().First().Product;
            PurchaseFailureReason reason = firstOrder.FailureReason;
            string details = firstOrder.Details;
            string errorKey = firstOrder is TypedErrorFailedOrder typed ? typed.ErrorSource + "_" + typed.ErrorCode : reason.ToString();
            _context.Log(string.Format("ProcessFailed FailureReason: '{0}', details: '{1}'", reason, details));
            if (details != _context.ErrorSilent && details != _context.IncompletePurchase)
            {
                if (reason == PurchaseFailureReason.UserCancelled)
                {
                    details = _context.ErrorCancelPurchase;
                }
                else if (reason == PurchaseFailureReason.ExistingPurchasePending)
                {
                    details = _context.ErrorPendingOrder;
                }
                else
                {
                    details = _context.ErrorUnknown;
                }
            }
            if (reason == PurchaseFailureReason.DuplicateTransaction)
            {
                _context.StoreSettings.StoreController.ConfirmPurchase(new PendingOrder(firstOrder.CartOrdered, firstOrder.Info));
                _context.Model.AnalyticsLog("confirm", "duplicate", firstProduct.definition.id, 1);
            }
            _context.Model.OnError("ProcessFailed: '" + errorKey + "'", details, firstProduct.definition.storeSpecificId, true, false);
            _context.Model.FinishProcessingOrders();
        }

        // PORTED_RVA: 0x5822338
        private void OnRequestComplete(Request request, string response)
        {
            _context.Log("OnRequestComplete response: '" + response + "'");
            VerificationResponseData data = CalculateVerificationResponseData(request, response);
            if (!data.Success)
            {
                if (_retryCount < _retryTotal)
                {
                    _retryCount++;
                    _context.GameManager.RequestManager.SendSocketRequest(request.RequestId, request.Param, OnRequestComplete, null);
                    return;
                }
                string rewardId = PlatformRewardAnalytics.GetRewardId(_context.GameManager, request.Param.GetString("item", ""));
                if (rewardId != null)
                {
                    string error = string.IsNullOrEmpty(data.ServerResponse) ? request.GetError() : data.ServerResponse;
                    PlatformRewardAnalytics.Send(_context.GameManager, "send_error", rewardId, string.IsNullOrEmpty(error) ? _context.ErrorUnknown : error);
                }
            }
            else
            {
                _successCount++;
                string productId = data.ResponseDict.GetString("product_identifier", "");
                string transactionId = data.ResponseDict.GetString("transaction_identifier", "");
                string shopActionId = data.ResponseDict.GetString("shop_action_id", "");
                LastVerifiedPurchase = (productId, transactionId);
                IPurchasedProduct purchasedProduct = _context.Model.PurchasedProductsCollection.Get(transactionId).Item2;
                string rewardId = PlatformRewardAnalytics.GetRewardId(_context.GameManager, request.Param.GetString("item", ""));
                if (rewardId != null && data.ServerResponse != "ok" && data.ServerResponse != "match_in_user")
                {
                    PlatformRewardAnalytics.Send(_context.GameManager, "send_error", rewardId, data.ServerResponse);
                }
                if (data.ServerResponse == "wrong_user" || data.ServerResponse == "match_in_user" || data.ServerResponse == "wrong_product" || data.ServerResponse == "wrong_shop_action" || data.ServerResponse == "ok")
                {
                    ConfirmPurchase(purchasedProduct, shopActionId, data.ServerResponse != "match_in_user");
                }
            }
            _pendingData = (_pendingData.requestsFinishedCount + 1, _pendingData.requestsTotal);
            if (_pendingData.requestsFinishedCount < _pendingData.requestsTotal)
            {
                return;
            }
            FulfillmentStatesEnum nextState;
            if (_successCount <= 0)
            {
                string item = request.Param.GetString("item", "");
                _context.Model.OnError(_context.ErrorUnknown, _context.ErrorUnknown, item, false, PlatformRewardAnalytics.GetRewardId(_context.GameManager, item) == null);
                nextState = FulfillmentStatesEnum.WaitPurchase;
            }
            else
            {
                nextState = FulfillmentStatesEnum.UsePurchase;
            }
            _context.Model.FinishProcessingOrders();
            CompleteData = (true, nextState);
        }

        // PORTED_RVA: 0x5822ef4
        private VerificationResponseData CalculateVerificationResponseData(Request request, string response)
        {
            if (_context.CheatConditionsProvider.ShouldFailAtTransactionRequest)
            {
                return new VerificationResponseData(false, null, null, string.Empty);
            }
            IDictionary<string, object> responseDict = (IDictionary<string, object>)JSON.Parse(response);
            RequestStatus? status = (RequestStatus)Convert.ToInt32(responseDict["status"]);
            string serverResponse = responseDict.GetString("result", "");
            return new VerificationResponseData(status == RequestStatus.Ack, responseDict, status, serverResponse);
        }

        // PORTED_RVA: 0x58232fc
        private void ConfirmPurchase(IPurchasedProduct purchasedProduct, string shopActionId, bool sendRealPaymentAnalytics)
        {
            _context.Log("ConfirmPurchase, productId " + purchasedProduct.ProductId + ", orderId " + purchasedProduct.OrderId + ", shopAction " + shopActionId);
            if (PlatformRewardAnalytics.GetRewardId(_context.GameManager, shopActionId) != null || PlatformRewardAnalytics.GetRewardId(_context.GameManager, purchasedProduct.ProductId) != null)
            {
                if (purchasedProduct.Order is PendingOrder rewardPendingOrder)
                {
                    _context.StoreSettings.StoreController.ConfirmPurchase(rewardPendingOrder);
                }
                return;
            }
            if (_context.GameManager.TransactionManager.Transactions.GetCount() == 0)
            {
                _context.Log("SendPayingConversionEvent, productId " + purchasedProduct.ProductId + ", orderId " + purchasedProduct.OrderId + ", shopAction " + shopActionId);
                _context.GameManager.AnalyticsManager.SendPayingConversionEvent();
            }
            if (purchasedProduct is OPSPurchasedProduct opsPurchasedProduct)
            {
                _context.Log("ConfirmPurchase isOpsOrder true, productId: " + purchasedProduct.ProductId + ", orderId: " + purchasedProduct.OrderId + ", shopAction: " + shopActionId);
                _context.KefirOps.ConsumeOrder(opsPurchasedProduct.OrderId, null);
                purchasedProduct.Consume();
                SendOpsAnalytics(opsPurchasedProduct, shopActionId);
            }
            else
            {
                _context.Log("ConfirmPurchase ConfirmPendingPurchase, productId: " + purchasedProduct.ProductId + ", orderId: " + purchasedProduct.OrderId + ", shopAction: " + shopActionId);
                if (purchasedProduct.Order is PendingOrder pendingOrder)
                {
                    _context.StoreSettings.StoreController.ConfirmPurchase(pendingOrder);
                }
                else
                {
                    _context.Model.AnalyticsLogError("confirm_not_pending_" + purchasedProduct.Order.GetType().Name.ToLower(), purchasedProduct.ProductId);
                }
                if (sendRealPaymentAnalytics && MarkRevenueSent(purchasedProduct))
                {
                    SendRealPaymentAnalytics(purchasedProduct, shopActionId);
                }
                else
                {
                    _context.Log("Skip repeated 'Real payment' track, product id " + purchasedProduct.ProductId + ", orderId " + purchasedProduct.OrderId + ", shopAction " + shopActionId);
                }
            }
            _context.Model.CallTransactionPurchased(shopActionId);
        }

        // PORTED_RVA: 0x58245f8
        private void SendOpsAnalytics(OPSPurchasedProduct opsPurchasedProduct, string productShopAction)
        {
            string provider = opsPurchasedProduct.GetPaymentProvider();
            string currency = opsPurchasedProduct.GetCurrency();
            int currencyAmount = opsPurchasedProduct.GetCurrencyAmount();
            string productId = opsPurchasedProduct.ProductId;
            _context.Log("OPS payment success. productId: " + productId + ", orderId: " + opsPurchasedProduct.OrderId + ", " + string.Format("isExternalStore: {0}, store: {1},", _context.GameManager.PaymentsManagerSupervisor.Context.StoreSettings.IsExternalStore(), _context.GameManager.PaymentsManagerSupervisor.Context.StoreSettings.ExternalStoreType) + string.Format("provider: {0}, currency: {1}, currencyAmount: {2}", provider, currency, currencyAmount));
            AppsFlyerPurchaseSender.SendOpsPurchase(opsPurchasedProduct, productShopAction);
            _context.GameManager.AnalyticsManager.CustomTrack(false, true, "payments_ops", provider, productShopAction, currencyAmount, currency, new Dictionary<string, object>
            {
                { "product", productId }
            });
            _context.GameManager.AnalyticsManager.CustomTrack(true, false, "payments_ops", provider, productShopAction, currencyAmount, currency, new Dictionary<string, object>
            {
                { "product", productId },
                { "sublabel_1", opsPurchasedProduct.OrderId }
            });
            _context.GameManager.LdoeGoogleGroupingApi.RegisterPurchase();
        }

        // PORTED_RVA: 0x5824d6c
        private bool MarkRevenueSent(IPurchasedProduct purchasedProduct)
        {
            string orderId = purchasedProduct.OrderId;
            if (string.IsNullOrEmpty(orderId))
            {
                return true;
            }
            return _revenueSentPurchases.Add(orderId);
        }

        // PORTED_RVA: 0x5824e58
        private void SendRealPaymentAnalytics(IPurchasedProduct purchasedProduct, string productShopAction)
        {
            string productId = purchasedProduct.ProductId;
            _context.Log("Sending 'Real payment' track, product id " + productId + ", orderId " + purchasedProduct.OrderId + ", shopAction " + productShopAction);
            Product product = _context.Model.GetProduct(productId);
            if (product == null)
            {
                _context.Model.CrashlyticsLogError("SendRealPaymentAnalytics: product not found in cache, productId=" + productId + ", orderId=" + purchasedProduct.OrderId + ", shopAction=" + productShopAction, null);
            }
            AppsFlyerPurchaseSender.SendPurchase(purchasedProduct, productShopAction);
            _context.GameManager.AnalyticsManager.TransactionBuy(product, purchasedProduct.OrderId, productShopAction);
            FirebaseStoreKit2Analytics.Register(purchasedProduct.OrderId);
            _context.GameManager.LdoeGoogleGroupingApi.RegisterPurchase();
        }

        // PORTED_RVA: 0x5825628
        public void Update(IContext context, INow now)
        {
        }

        // PORTED_RVA: 0x582562c
        public IContext Complete(IContext context, INow now)
        {
            Reset();
            return context;
        }

        // PORTED_RVA: 0x5825644
        private void Reset()
        {
            _pendingData = default;
            _retryCount = 0;
            _successCount = 0;
            CompleteData = (false, FulfillmentStatesEnum.VerifyPurchase);
            LastVerifiedPurchase = (string.Empty, string.Empty);
        }

        // PORTED_RVA: 0x5825708
        public bool IsCompleted(IContext context, INow now)
        {
            return CompleteData.completed;
        }
    }
}

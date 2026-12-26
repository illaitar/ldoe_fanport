// PORTED_CLASS: Assets.Core.Manager.Payments.Yokassa.YookassaStore
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs.OverlayDialogs.ExtPaymentInfo;
using Assets.Core.Manager.IAPManagers;
using Assets.Core.Manager.IAPManagers.OPS;
using Assets.Core.Manager.Requests;
using fastJSON;
using Framework.Legacy.Core.Awaiter;
using UnityEngine;
using UnityEngine.Purchasing;
using UnityEngine.Purchasing.Extension;

namespace Assets.Core.Manager.Payments.Yokassa
{
    public class YookassaStore : Store
    {
        private readonly IContext _context;
        private readonly OpsProductsManager _opsProductsManager;
        private readonly string _emailErrorText = "value is not a valid email address";
        private WaitForSeconds _wait = new WaitForSeconds(1f);
        private Coroutine _waitForPurchaseCompleteCoroutine;
        private List<Order> _emptyFetchedPurchases = new List<Order>();

        // PORTED_RVA: 0x58092dc
        public YookassaStore(IContext context)
        {
            _context = context;
            _opsProductsManager = new OpsProductsManager(_context.GameManager, _context.GameManager.ConnectionInfo.OpsUrls);
        }

        // PORTED_RVA: 0x580951c
        public override void Connect()
        {
            _context.Model.IsConnected = true;
            ConnectCallback?.OnStoreConnectionSucceeded();
        }

        // PORTED_RVA: 0x58096bc
        // PORTED_RVA: 0x5809e0c
        // PORTED_RVA: 0x580a1fc
        public override async void FetchProducts(IReadOnlyCollection<ProductDefinition> products)
        {
            List<ProductDescription> result = await _opsProductsManager.RequestProductsData(products).ContinueInMainThread();
            ProductsCallback?.OnProductsFetched(result);
        }

        // PORTED_RVA: 0x580977c
        public override void FetchPurchases()
        {
            PurchaseFetchCallback?.OnAllPurchasesRetrieved(_emptyFetchedPurchases);
        }

        // PORTED_RVA: 0x580982c
        // PORTED_RVA: 0x580a208
        // PORTED_RVA: 0x580bac4
        public override async void Purchase(ICart cart)
        {
            YookassaEmail yookassaEmail = _context.GameManager.Player.TempModelsCollection.Get<YookassaEmail>(YookassaEmail.Id);
            string email = yookassaEmail.GetEmail();
            if (!yookassaEmail.CheckEmailFormat(email))
            {
                yookassaEmail.SetIsRequired(true);
                await RequestEmailDialog(cart).ContinueInMainThread();
                return;
            }
            (bool isSuccess, _, _, string skuName) = StoreHelpers.GetRuSkuName(_context.GameManager);
            if (!isSuccess)
            {
                PurchaseCallback?.OnPurchaseFailed(new FailedOrder(cart, PurchaseFailureReason.Unknown, _context.ErrorUnknown));
                return;
            }
            string sku = _context.Model.GetProduct(cart).definition.id;
            Dictionary<string, object> payload = new Dictionary<string, object>();
            payload["sku"] = sku;
            payload["email"] = email;
            payload["return_url"] = "ldoe://run";
            payload["sku_name"] = skuName;
            byte[] body = Encoding.UTF8.GetBytes(JSON.ToJSON(payload));
            (string key, string value) authHeader = await _context.KefirOps.GetAuthorizationHeader();
            Dictionary<string, string> headers = new Dictionary<string, string>
            {
                { "Content-Type", "application/json" },
                { authHeader.key, authHeader.value }
            };
            string url = _context.GameManager.ConnectionInfo.OpsUrls.YookassaOrder;
            Request request = await _context.GameManager.RequestManager.SendRawRESTRequestAsync(RESTRequestType.POST, 5f, url, string.Empty, body, headers).ContinueInMainThread();
            string error = request.GetError();
            if (string.IsNullOrEmpty(error))
            {
                IDictionary<string, object> response = (IDictionary<string, object>)JSON.Parse(request.GetResponse());
                string confirmationUrl = (string)response["confirmation_url"];
                string paymentId = (string)response["payment_id"];
                StopWaitCoroutine();
                _waitForPurchaseCompleteCoroutine = _context.GameManager.StartCoroutine(WaitForPurchaseComplete(paymentId, cart));
                Application.OpenURL(confirmationUrl);
                return;
            }
            string fullError = error + " " + request.GetErrorResponse();
            if (fullError.Contains(_emailErrorText))
            {
                yookassaEmail.SaveEmail("");
                await RequestEmailDialog(cart).ContinueInMainThread();
                return;
            }
            PurchaseCallback?.OnPurchaseFailed(new FailedOrder(cart, PurchaseFailureReason.Unknown, _context.ErrorUnknown));
        }

        // PORTED_RVA: 0x58098f0
        // PORTED_RVA: 0x580bad0
        // PORTED_RVA: 0x580c08c
        private async IAwaiter<bool> RequestEmailDialog(ICart cart)
        {
            PurchaseCallback?.OnPurchaseFailed(new FailedOrder(cart, PurchaseFailureReason.Unknown, _context.ErrorUnknown));
            await AsyncExtensions.WaitForFrames(15);
            _context.GameManager.ModelView.DialogsModel.OverlayDialogs.Get<ExtPaymentInfoDialog>("ext_payment_dialog").Show();
            return true;
        }

        // PORTED_RVA: 0x58099d8
        // PORTED_RVA: 0x5809a74
        // PORTED_RVA: 0x580c0e4
        // PORTED_RVA: 0x580c0e8
        // PORTED_RVA: 0x580c428
        // PORTED_RVA: 0x580c430
        // PORTED_RVA: 0x580c468
        private IEnumerator WaitForPurchaseComplete(string orderId, ICart cart)
        {
            for (int i = 0; i < 10; i++)
            {
                (bool delivered, OpsOrderScheme scheme) = _context.KefirOps.CheckIfDelivered(orderId, ArrivedOrderComparator);
                if (delivered)
                {
                    _context.KefirOps.FinishOrderWaiting(scheme.GetTransactionIdAsInt());
                    yield break;
                }
                yield return _wait;
            }
            PurchaseCallback?.OnPurchaseFailed(new FailedOrder(cart, PurchaseFailureReason.Unknown, _context.IncompletePurchase));
        }

        // PORTED_RVA: 0x5809a9c
        private bool ArrivedOrderComparator(string providerOrderId, OpsOrderScheme scheme)
        {
            return providerOrderId == scheme.ProviderOrderId;
        }

        // PORTED_RVA: 0x5809abc
        private void StopWaitCoroutine()
        {
            if (_waitForPurchaseCompleteCoroutine == null)
            {
                return;
            }
            _context.GameManager.StopCoroutine(_waitForPurchaseCompleteCoroutine);
            _waitForPurchaseCompleteCoroutine = null;
        }

        // PORTED_RVA: 0x5809b98
        public override void FinishTransaction(PendingOrder pendingOrder)
        {
            _context.KefirOps.ConsumeOrder(pendingOrder.Info.TransactionID);
        }

        // PORTED_RVA: 0x5809cd0
        private static string MaskEmail(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                return "<empty>";
            }
            int atIndex = email.IndexOf('@');
            char first = email[0];
            if (atIndex < 1)
            {
                return string.Format("{0}***", first);
            }
            return string.Format("{0}***{1}", first, email.Substring(atIndex));
        }

        // PORTED_RVA: 0x5809e00
        public override void CheckEntitlement(ProductDefinition product)
        {
        }

        // PORTED_RVA: 0x5809e04
        private void Log(string text)
        {
        }

        // PORTED_RVA: 0x5809e08
        private void LogError(string text)
        {
        }
    }
}

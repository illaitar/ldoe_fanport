// PORTED_CLASS: Assets.Core.Manager.Payments.Context
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Manager.IAPManagers.Models;
using Assets.Core.Manager.Payments.Products;
using Assets.Core.Manager.Payments.Yokassa;
using Assets.Core.Net;
using Client.Manager.Payments.PaymentsFailureProvider;
using Framework.Legacy.Core.Now;
using UnityEngine;
using UnityEngine.Purchasing;
using Utils;

namespace Assets.Core.Manager.Payments
{
    public class Context : IContext
    {
        public readonly string TransactionForCheckRegion = "transaction_donut_4";
        public readonly string ErrorCancelPurchase = "error_cancel_purchase";
        public readonly string ErrorSilent = "error_silent";
        public readonly string ErrorAlreadyPaying = "error_already_paying";
        public readonly string ErrorPendingOrder = "error_pending_order";
        public readonly string ErrorNotAuthorizedInKefir = "error_not_authorized_in_kefir";
        public readonly string ErrorUnknown = "error_unknown";
        public readonly string YandexNeedToUpdate = "yandex_need_to_update";
        public readonly string IncompletePurchase = "incomplete_purchase";
        private const string _analyticsCategory = "payments_flow";
        private Dictionary<string, object> _additionalFields = new Dictionary<string, object>(1);

        // PORTED_RVA: 0x57fa388
        // PORTED_RVA: 0x57fa424
        public event Action StoreChanged;

        // PORTED_RVA: 0x57fa4c0
        // PORTED_RVA: 0x57fa4c8
        public StoreSettings StoreSettings { get; private set; }

        // PORTED_RVA: 0x57fa4d0
        public GameManager GameManager { get; }

        // PORTED_RVA: 0x57fa4d8
        public KefirOPS KefirOps { get; }

        // PORTED_RVA: 0x57fa4e0
        // PORTED_RVA: 0x57fa4e8
        public IPaymentsModel Model { get; private set; }

        // PORTED_RVA: 0x57fa4f0
        public IStoreAnalytics StoreAnalytics { get; }

        // PORTED_RVA: 0x57fa4f8
        // PORTED_RVA: 0x57fa500
        public CheatConditionsProvider CheatConditionsProvider { get; set; } = new CheatConditionsProvider();

        // PORTED_RVA: 0x57fa508
        public INow Now => GameManager.SyncGameManager.UserNow;

        // PORTED_RVA: 0x57fa530
        public Context(GameManager manager, KefirOPS kefirOps)
        {
            GameManager = manager;
            KefirOps = kefirOps;
            StoreAnalytics = new StoreAnalytics(manager);
            Model = new Model(this);
        }

        // PORTED_RVA: 0x57faa10
        public void SetStore(StoreSettings storeSettings)
        {
            StoreSettings = storeSettings;
        }

        // PORTED_RVA: 0x57faa18
        public void CallStoreChanged()
        {
            StoreChanged?.Invoke();
        }

        // PORTED_RVA: 0x57faa34
        public PaymentSessionModel GetPaymentSessionModel()
        {
            return GameManager.Player.TempModelsCollection.Get<PaymentsManagerModel>("PaymentsManagerModel").PaymentSession;
        }

        // PORTED_RVA: 0x57faabc
        public string GetUid()
        {
            return GameManager.GameSessionManager.UidSocket;
        }

        // PORTED_RVA: 0x57fab64
        public void Log(string text)
        {
        }

        // PORTED_RVA: 0x57fab68
        public void LogError(string text)
        {
        }

        // PORTED_RVA: 0x57fab6c
        public void LogBigString(string text, string logPrefix)
        {
        }

        // PORTED_RVA: 0x57fab70
        private static string TestStoreName()
        {
            return Application.isMobilePlatform ? "fake" : null;
        }

        // PORTED_RVA: 0x57fabe4
        // PORTED_RVA: 0x57fb120
        // PORTED_RVA: 0x57fb188
        // PORTED_RVA: 0x57fb190
        // PORTED_RVA: 0x57fb1ec
        // PORTED_RVA: 0x57fb248
        public StoreSettings SelectStoreSettings()
        {
            if (Options.UseTestPaymentsProvider || Options.TestPayments)
            {
                return new StoreSettings("test", UnityIAPServices.StoreController(TestStoreName()), order => new TestPurchasedProduct(order), Platform.Store.None);
            }
            return new StoreSettings("google_v2", UnityIAPServices.StoreController(null), order => new GooglePurchasedProduct(order), Platform.Store.None);
        }

        // PORTED_RVA: 0x57fae28
        // PORTED_RVA: 0x57fb2a4
        public StoreSettings SelectRubStoreSettings()
        {
            UnityIAPServices.AddNewCustomStore(new YookassaStoreWrapper(this));
            return new StoreSettings("yookassa", UnityIAPServices.StoreController("yookassa"), order => new OPSPurchasedProduct(order), Platform.Store.Yookassa);
        }

        // PORTED_RVA: 0x57fafac
        public void SendPurchaseFlowAnalytics(string stage, string productId = "", string orderId = "", string offerPaymentId = "")
        {
            _additionalFields.Clear();
            if (!string.IsNullOrEmpty(orderId))
            {
                _additionalFields["value_1"] = orderId;
            }
            _additionalFields["connection_type"] = ConnectionHelper.GetConnectionType();
            GameManager.AnalyticsManager.CustomTrack(true, false, _analyticsCategory, stage, offerPaymentId, 1, productId, _additionalFields);
        }

        string IContext.TransactionForCheckRegion => TransactionForCheckRegion;
        string IContext.ErrorCancelPurchase => ErrorCancelPurchase;
        string IContext.ErrorSilent => ErrorSilent;
        string IContext.ErrorAlreadyPaying => ErrorAlreadyPaying;
        string IContext.ErrorPendingOrder => ErrorPendingOrder;
        string IContext.ErrorNotAuthorizedInKefir => ErrorNotAuthorizedInKefir;
        string IContext.ErrorUnknown => ErrorUnknown;
        string IContext.YandexNeedToUpdate => YandexNeedToUpdate;
        string IContext.IncompletePurchase => IncompletePurchase;
    }
}

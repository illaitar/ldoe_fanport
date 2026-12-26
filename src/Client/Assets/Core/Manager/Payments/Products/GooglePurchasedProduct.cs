// PORTED_CLASS: Assets.Core.Manager.Payments.Products.GooglePurchasedProduct
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Extensions;
using fastJSON;
using Models.Model.Transaction;
using UnityEngine.Purchasing;

namespace Assets.Core.Manager.Payments.Products
{
    public class GooglePurchasedProduct : PurchasedProduct
    {
        private string _payload;
        private readonly Product _product;
        private readonly string _appsflyerOrderId;
        private readonly IDictionary<string, object> _skuAsDict;
        private readonly int _purchaseState;

        // PORTED_RVA: 0x58164d8
        public string InnerPayload { get; }

        // PORTED_RVA: 0x5816a6c
        public override string RequestId => "transaction_google_v2_pay";

        // PORTED_RVA: 0x58164e0
        public GooglePurchasedProduct(Order order)
            : base(order)
        {
            _product = order.CartOrdered.Items().First().Product;
            IDictionary<string, object> receiptDict = (IDictionary<string, object>)JSON.Parse(order.Info.Receipt);
            string payload = receiptDict.GetString("Payload", "");
            IDictionary<string, object> payloadDict = (IDictionary<string, object>)JSON.Parse(payload);
            string json = payloadDict.GetString("json", "");
            IDictionary<string, object> jsonDict = (IDictionary<string, object>)JSON.Parse(json);
            string signature = payloadDict.GetString("signature", "");
            string orderId = jsonDict.GetString("orderId", "");
            PurchaseToken = jsonDict.GetString("purchaseToken", "");
            OrderId = TransactionHelper.GetGoogleTransactionId(orderId, PurchaseToken);
            string.IsNullOrEmpty(PurchaseToken);
            _payload = payload;
            ProductId = jsonDict.GetString("productId", "");
            Signature = signature;
            InnerPayload = json;
            _appsflyerOrderId = orderId;
            _purchaseState = jsonDict.GetInt("purchaseState", 0);
            List<string> skuDetails = payloadDict.GetStringList("skuDetails");
            _skuAsDict = (IDictionary<string, object>)JSON.Parse(skuDetails[0]);
        }

        // PORTED_RVA: 0x58169c4
        private void LogProduct(Order order)
        {
            _ = order.Info.Google;
        }

        // PORTED_RVA: 0x5816aac
        public override Dictionary<string, string> GetParameters()
        {
            Dictionary<string, string> parameters = new Dictionary<string, string>();
            parameters["payload"] = _payload;
            parameters["item"] = ProductId;
            parameters["order"] = OrderId;
            parameters["signature"] = Signature;
            parameters["inner_payload"] = InnerPayload;
            return parameters;
        }

        // PORTED_RVA: 0x5816c0c
        public override Dictionary<string, string> GetAppsFlyerData(string shopActionId)
        {
            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add("af_quantity", "1");
            data.Add("af_order_id", shopActionId);
            data.Add("af_receipt_id", _appsflyerOrderId);
            ValueTuple<string, string> currencyPrice = GetCurrencyPrice();
            data.Add("af_currency", currencyPrice.Item1);
            data.Add("af_revenue", currencyPrice.Item2);
            return data;
        }

        // PORTED_RVA: 0x5816d9c
        private ValueTuple<string, string> GetCurrencyPrice()
        {
            decimal price = _skuAsDict.GetInt("price_amount_micros", 0) / new decimal(1000000);
            string currency = _skuAsDict.GetString("price_currency_code", "");
            return new ValueTuple<string, string>(currency, price.ToString(new CultureInfo("en-US")));
        }

        // PORTED_RVA: 0x5816f70
        public bool IsPending()
        {
            return _purchaseState == 2 || _purchaseState == 4;
        }

        // PORTED_RVA: 0x5816f84
        public int GetPurchaseState()
        {
            return _purchaseState;
        }
    }
}

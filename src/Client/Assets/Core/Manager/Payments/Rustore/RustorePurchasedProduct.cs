// PORTED_CLASS: Assets.Core.Manager.Payments.Rustore.RustorePurchasedProduct
using System;
using System.Collections.Generic;
using System.Globalization;
using Assets.Core.Manager.Payments.Products;
using Extensions;
using fastJSON;
using UnityEngine.Purchasing;

namespace Assets.Core.Manager.Payments.Rustore
{
    public class RustorePurchasedProduct : PurchasedProduct
    {
        private readonly string _appsFlyerOrderId;
        private readonly IDictionary<string, object> _payloadAsDict;

        // PORTED_RVA: 0x580dfc8
        public override string RequestId => "transaction_rustore_v2_pay";

        // PORTED_RVA: 0x580dd28
        public RustorePurchasedProduct(Order order)
            : base(order)
        {
            RustoreOrderInfo orderInfo = (RustoreOrderInfo)order.Info;
            _payloadAsDict = (IDictionary<string, object>)JSON.Parse(orderInfo.Receipt);
            OrderId = _payloadAsDict.GetString("InvoiceId", "");
            PurchaseToken = OrderId;
            ProductId = _payloadAsDict.GetString("ProductId", "");
            Signature = string.Empty;
            _appsFlyerOrderId = order.Info.TransactionID;
        }

        // PORTED_RVA: 0x580e008
        public override Dictionary<string, string> GetParameters()
        {
            Dictionary<string, string> parameters = new Dictionary<string, string>();
            parameters["item"] = ProductId;
            parameters["order"] = OrderId;
            parameters["token"] = PurchaseToken;
            return parameters;
        }

        // PORTED_RVA: 0x580e110
        public override Dictionary<string, string> GetAppsFlyerData(string shopActionId)
        {
            Dictionary<string, string> data = new Dictionary<string, string>();
            ValueTuple<string, string> currencyPrice = GetCurrencyPrice();
            data.Add("af_currency", currencyPrice.Item1);
            data.Add("af_quantity", _payloadAsDict.GetInt("Quantity", 0).ToString(CultureInfo.InvariantCulture));
            data.Add("af_revenue", currencyPrice.Item2);
            data.Add("af_product_id", shopActionId);
            data.Add("af_transaction_id", _appsFlyerOrderId);
            data.Add("af_store", "rustore");
            return data;
        }

        // PORTED_RVA: 0x580e344
        private ValueTuple<string, string> GetCurrencyPrice()
        {
            decimal price = _payloadAsDict.GetInt("Amount", 0) / new decimal(100);
            string currency = _payloadAsDict.GetString("Currency", "");
            return new ValueTuple<string, string>(currency, price.ToString(new CultureInfo("en-US")));
        }
    }
}

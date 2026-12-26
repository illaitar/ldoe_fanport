// PORTED_CLASS: Assets.Core.Manager.Payments.Products.OPSPurchasedProduct
using System;
using System.Collections.Generic;
using Extensions;
using fastJSON;
using UnityEngine.Purchasing;

namespace Assets.Core.Manager.Payments.Products
{
    public class OPSPurchasedProduct : PurchasedProduct
    {
        private readonly OpsOrderInfo _orderInfo;
        private readonly IDictionary<string, object> _receiptAsDict;

        // PORTED_RVA: 0x5817650
        public override string RequestId => "transaction_pay_kefir";

        // PORTED_RVA: 0x5817690
        public OPSPurchasedProduct(Order order)
            : base(order)
        {
            _orderInfo = (OpsOrderInfo)order.Info;
            _receiptAsDict = (IDictionary<string, object>)JSON.Parse(_orderInfo.Receipt);
            OrderId = _receiptAsDict.GetString("id", "");
            ProductId = _receiptAsDict.GetString("sku", "");
            Signature = _orderInfo.OpsSignature;
        }

        // PORTED_RVA: 0x58178d4
        public override Dictionary<string, string> GetParameters()
        {
            Dictionary<string, string> parameters = new Dictionary<string, string>();
            parameters["payload"] = _orderInfo.Receipt;
            parameters["signature"] = Signature;
            parameters["item"] = ProductId;
            parameters["order"] = OrderId;
            return parameters;
        }

        // PORTED_RVA: 0x5817a14
        public override Dictionary<string, string> GetAppsFlyerData(string shopActionId)
        {
            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add("af_currency", GetCurrency());
            data.Add("af_quantity", "1");
            data.Add("af_revenue", GetCurrencyAmount().ToString());
            data.Add("af_product_id", shopActionId);
            data.Add("af_transaction_id", OrderId);
            data.Add("af_store", GetPaymentProvider());
            return data;
        }

        // PORTED_RVA: 0x5817d4c
        public string GetPaymentProvider()
        {
            return _receiptAsDict.GetString("provider", "");
        }

        // PORTED_RVA: 0x5817bf0
        public string GetCurrency()
        {
            IDictionary<string, object> meta = _receiptAsDict.TryGetNode("meta");
            if (meta == null)
            {
                return "";
            }
            return meta.GetString("currency", "");
        }

        // PORTED_RVA: 0x5817c88
        public int GetCurrencyAmount()
        {
            IDictionary<string, object> meta = _receiptAsDict.TryGetNode("meta");
            if (meta == null)
            {
                return 0;
            }
            return (int)Math.Ceiling(meta.GetFloat("amount", 0f));
        }
    }
}

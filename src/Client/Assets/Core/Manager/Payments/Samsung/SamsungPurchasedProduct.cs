// PORTED_CLASS: Assets.Core.Manager.Payments.Samsung.SamsungPurchasedProduct
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Assets.Core.Manager.Payments.Products;
using Extensions;
using fastJSON;
using UnityEngine.Purchasing;

namespace Assets.Core.Manager.Payments.Samsung
{
    public class SamsungPurchasedProduct : PurchasedProduct
    {
        private readonly IDictionary<string, object> _receiptAsDict;
        private SamsungOrderInfo _orderInfo;

        // PORTED_RVA: 0x580d4ec
        public override string RequestId => "transaction_samsung_pay";

        // PORTED_RVA: 0x580d234
        public SamsungPurchasedProduct(Order order)
            : base(order)
        {
            _orderInfo = (SamsungOrderInfo)order.Info;
            CartItem cartItem = order.CartOrdered.Items().First();
            _receiptAsDict = (IDictionary<string, object>)JSON.Parse(_orderInfo.Receipt);
            OrderId = _orderInfo.TransactionID;
            PurchaseToken = string.Empty;
            ProductId = cartItem.Product.definition.id;
            Signature = _orderInfo.SamsungPurchaseSignature;
        }

        // PORTED_RVA: 0x580d52c
        public override Dictionary<string, string> GetParameters()
        {
            Dictionary<string, string> parameters = new Dictionary<string, string>();
            parameters["payload"] = _orderInfo.Receipt;
            parameters["item"] = ProductId;
            parameters["order"] = OrderId;
            parameters["samsung_purchase_id"] = Signature;
            return parameters;
        }

        // PORTED_RVA: 0x580d66c
        public override Dictionary<string, string> GetAppsFlyerData(string shopActionId)
        {
            Dictionary<string, string> data = new Dictionary<string, string>();
            ValueTuple<string, string> currencyPrice = GetCurrencyPrice();
            data.Add("af_currency", currencyPrice.Item1);
            data.Add("af_quantity", "1");
            data.Add("af_revenue", currencyPrice.Item2);
            data.Add("af_product_id", shopActionId);
            data.Add("af_transaction_id", OrderId);
            data.Add("af_store", "samsung");
            return data;
        }

        // PORTED_RVA: 0x580d844
        private ValueTuple<string, string> GetCurrencyPrice()
        {
            double price = _receiptAsDict.GetDouble("mItemPrice", 0.0);
            string currency = _receiptAsDict.GetString("mCurrencyCode", "");
            return new ValueTuple<string, string>(currency, price.ToString(new CultureInfo("en-US")));
        }
    }
}

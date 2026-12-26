// PORTED_CLASS: Assets.Core.Manager.Payments.Xiaomi.XiaomiPurchasedProduct
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Manager.Payments.Products;
using Extensions;
using fastJSON;
using UnityEngine.Purchasing;

namespace Assets.Core.Manager.Payments.Xiaomi
{
    public class XiaomiPurchasedProduct : PurchasedProduct
    {
        private readonly (string currency, string price, int quantity) _appsFlyerParams;
        private readonly int _state;
        private XiaomiOrderInfo _orderInfo;
        private readonly IDictionary<string, object> _receiptAsDict;

        // PORTED_RVA: 0x580ccd4
        public override string RequestId => "transaction_xiaomi_pay";

        // PORTED_RVA: 0x580c8e4
        public XiaomiPurchasedProduct(Order order)
            : base(order)
        {
            Product product = order.CartOrdered.Items().First().Product;
            _orderInfo = (XiaomiOrderInfo)order.Info;
            _receiptAsDict = (IDictionary<string, object>)JSON.Parse(_orderInfo.Receipt);
            OrderId = _orderInfo.TransactionID;
            ProductId = product.definition.id;
            PurchaseToken = _receiptAsDict.GetString("purchase_token", "");
            Signature = _receiptAsDict.GetString("signature", "");
            _state = _receiptAsDict.GetInt("purchase_state", 0);
            _appsFlyerParams = (product.metadata.isoCurrencyCode, product.metadata.localizedPriceString, _receiptAsDict.GetInt("quantity", 0));
        }

        // PORTED_RVA: 0x580cd14
        public override Dictionary<string, string> GetParameters()
        {
            Dictionary<string, string> parameters = new Dictionary<string, string>();
            parameters["item"] = ProductId;
            parameters["order"] = OrderId;
            parameters["purchase_token"] = PurchaseToken;
            return parameters;
        }

        // PORTED_RVA: 0x580ce1c
        public override Dictionary<string, string> GetAppsFlyerData(string shopActionId)
        {
            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add("af_currency", _appsFlyerParams.currency);
            data.Add("af_quantity", _appsFlyerParams.quantity.ToString());
            data.Add("af_revenue", _appsFlyerParams.price);
            data.Add("af_product_id", shopActionId);
            data.Add("af_transaction_id", OrderId);
            data.Add("af_store", "xiaomi");
            return data;
        }

        // PORTED_RVA: 0x580cfd8
        public bool IsPending()
        {
            return false;
        }

        // PORTED_RVA: 0x580cfe0
        public int GetPurchaseState()
        {
            return _state;
        }
    }
}

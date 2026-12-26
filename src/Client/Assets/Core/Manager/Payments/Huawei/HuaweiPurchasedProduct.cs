// PORTED_CLASS: Assets.Core.Manager.Payments.Huawei.HuaweiPurchasedProduct
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Assets.Core.Manager.Payments.Products;
using Extensions;
using fastJSON;
using UnityEngine.Purchasing;

namespace Assets.Core.Manager.Payments.Huawei
{
    public class HuaweiPurchasedProduct : PurchasedProduct
    {
        private readonly Product _product;
        private HuaweiOrderInfo _orderInfo;
        private IDictionary<string, object> _receiptAsDict;

        // PORTED_RVA: 0x5818b98
        public override string RequestId => "transaction_huawei_pay";

        // PORTED_RVA: 0x58188d4
        public HuaweiPurchasedProduct(Order order)
            : base(order)
        {
            _orderInfo = (HuaweiOrderInfo)order.Info;
            _product = order.CartOrdered.Items().First().Product;
            _receiptAsDict = (IDictionary<string, object>)JSON.Parse(_orderInfo.Receipt);
            OrderId = _orderInfo.TransactionID;
            PurchaseToken = string.Empty;
            ProductId = _product.definition.id;
            Signature = _orderInfo.HuaweiPurchaseSignature;
        }

        // PORTED_RVA: 0x5818bd8
        public override Dictionary<string, string> GetParameters()
        {
            Dictionary<string, string> parameters = new Dictionary<string, string>();
            parameters["payload"] = _orderInfo.Receipt;
            parameters["item"] = ProductId;
            parameters["order"] = OrderId;
            parameters["huawei_purchase_signature"] = Signature;
            return parameters;
        }

        // PORTED_RVA: 0x5818d18
        public override Dictionary<string, string> GetAppsFlyerData(string shopActionId)
        {
            Dictionary<string, string> data = new Dictionary<string, string>();
            double price = _receiptAsDict.GetLong("price", 0L) * 0.01;
            string currency = _receiptAsDict.GetString("currency", "");
            data["af_currency"] = currency;
            data.Add("af_quantity", "1");
            data["af_revenue"] = price.ToString(CultureInfo.InvariantCulture);
            data.Add("af_product_id", shopActionId);
            data.Add("af_transaction_id", OrderId);
            data.Add("af_store", "huawei");
            return data;
        }
    }
}

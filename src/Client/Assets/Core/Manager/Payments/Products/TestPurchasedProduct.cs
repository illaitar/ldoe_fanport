// PORTED_CLASS: Assets.Core.Manager.Payments.Products.TestPurchasedProduct
using System.Collections.Generic;
using System.Linq;
using Extensions;
using fastJSON;
using UnityEngine.Purchasing;

namespace Assets.Core.Manager.Payments.Products
{
    public class TestPurchasedProduct : PurchasedProduct
    {
        private string _payload;

        // PORTED_RVA: 0x58185b0
        public override string RequestId => "transaction_test_pay";

        // PORTED_RVA: 0x58182c4
        public TestPurchasedProduct(Order order)
            : base(order)
        {
            Product product = order.CartOrdered.Items().First().Product;
            OrderId = order.Info.TransactionID;
            ProductId = product.definition.id;
            PurchaseToken = string.Empty;
            Signature = string.Empty;
            IDictionary<string, object> receiptDict = (IDictionary<string, object>)JSON.Parse(order.Info.Receipt);
            _payload = receiptDict.GetString("Payload", "");
        }

        // PORTED_RVA: 0x58185f0
        public override Dictionary<string, string> GetParameters()
        {
            Dictionary<string, string> parameters = new Dictionary<string, string>();
            parameters["payload"] = _payload;
            parameters["item"] = ProductId;
            parameters["order"] = OrderId;
            return parameters;
        }

        // PORTED_RVA: 0x58186f8
        public override Dictionary<string, string> GetAppsFlyerData(string shopActionId)
        {
            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add("af_quantity", "1");
            data.Add("af_order_id", shopActionId);
            data.Add("af_receipt_id", OrderId);
            return data;
        }
    }
}

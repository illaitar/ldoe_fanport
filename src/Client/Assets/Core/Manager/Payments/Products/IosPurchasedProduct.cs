// PORTED_CLASS: Assets.Core.Manager.Payments.Products.IosPurchasedProduct
using System.Collections.Generic;
using System.Linq;
using UnityEngine.Purchasing;

namespace Assets.Core.Manager.Payments.Products
{
    public class IosPurchasedProduct : PurchasedProduct
    {
        private readonly Product _product;
        private string _jwsToken;

        // PORTED_RVA: 0x58173e0
        public override string RequestId => "transaction_ios_v2_pay";

        // PORTED_RVA: 0x5816f8c
        public IosPurchasedProduct(Order order)
            : base(order)
        {
            _product = order.CartOrdered.Items().First().Product;
            _jwsToken = Order.Info.Apple.jwsRepresentation;
            ProductId = _product.definition.id;
            OrderId = order.Info.TransactionID;
            PurchaseToken = string.Empty;
            Signature = string.Empty;
        }

        // PORTED_RVA: 0x581733c
        private void LogProduct(Order order)
        {
            _ = order.Info.Apple;
        }

        // PORTED_RVA: 0x5817420
        public override Dictionary<string, string> GetParameters()
        {
            Dictionary<string, string> parameters = new Dictionary<string, string>();
            parameters["jws"] = _jwsToken;
            parameters["item"] = ProductId;
            parameters["order"] = OrderId;
            return parameters;
        }

        // PORTED_RVA: 0x5817528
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

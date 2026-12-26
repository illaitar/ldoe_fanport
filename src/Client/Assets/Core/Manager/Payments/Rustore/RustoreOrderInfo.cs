// PORTED_CLASS: Assets.Core.Manager.Payments.Rustore.RustoreOrderInfo
using System.Collections.Generic;
using UnityEngine.Purchasing;

namespace Assets.Core.Manager.Payments.Rustore
{
    public class RustoreOrderInfo : IOrderInfo
    {
        // PORTED_RVA: 0x580dc74
        public IAppleOrderInfo Apple => null;

        // PORTED_RVA: 0x580dc7c
        public IGoogleOrderInfo Google => null;

        // PORTED_RVA: 0x580dc84
        // PORTED_RVA: 0x580dc8c
        public List<IPurchasedProductInfo> PurchasedProductInfo { get; set; }

        // PORTED_RVA: 0x580dc94
        public string Receipt { get; }

        // PORTED_RVA: 0x580dc9c
        public string TransactionID { get; }

        // PORTED_RVA: 0x580dca4
        public string RustoreProductId { get; }

        // PORTED_RVA: 0x580dcac
        public string PurchaseId { get; }

        // PORTED_RVA: 0x580dcb4
        public RustoreOrderInfo(string productId, string receipt, string orderId, string purchaseId)
        {
            Receipt = receipt;
            TransactionID = orderId;
            RustoreProductId = productId;
            PurchaseId = purchaseId;
        }
    }
}

// PORTED_CLASS: Assets.Core.Manager.Payments.Products.OpsOrderInfo
using System.Collections.Generic;
using UnityEngine.Purchasing;

namespace Assets.Core.Manager.Payments.Products
{
    public class OpsOrderInfo : IOrderInfo
    {
        // PORTED_RVA: 0x5817db8
        public IAppleOrderInfo Apple { get; }

        // PORTED_RVA: 0x5817dc0
        public IGoogleOrderInfo Google { get; }

        // PORTED_RVA: 0x5817dc8
        // PORTED_RVA: 0x5817dd0
        public List<IPurchasedProductInfo> PurchasedProductInfo { get; set; }

        // PORTED_RVA: 0x5817dd8
        public string Receipt { get; }

        // PORTED_RVA: 0x5817de0
        public string TransactionID { get; }

        // PORTED_RVA: 0x5817de8
        public string OpsSignature { get; }

        // PORTED_RVA: 0x5817df0
        public string ProductId { get; }

        // PORTED_RVA: 0x5812da4
        public OpsOrderInfo(string productId, string receipt, string signature, string transactionId)
        {
            ProductId = productId;
            Receipt = receipt;
            OpsSignature = signature;
            TransactionID = transactionId;
        }

        // PORTED_RVA: 0x5817df8
        public override string ToString()
        {
            return string.Concat(new string[]
            {
                "productId: '",
                ProductId,
                "', OpsSignature: '",
                OpsSignature,
                "', TransactionID: '",
                TransactionID,
                "', Receipt: '",
                Receipt,
                "'"
            });
        }
    }
}

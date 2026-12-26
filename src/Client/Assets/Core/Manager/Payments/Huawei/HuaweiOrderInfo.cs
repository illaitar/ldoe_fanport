// PORTED_CLASS: Assets.Core.Manager.Payments.Huawei.HuaweiOrderInfo
using System.Collections.Generic;
using UnityEngine.Purchasing;

namespace Assets.Core.Manager.Payments.Huawei
{
    public class HuaweiOrderInfo : IOrderInfo
    {
        // PORTED_RVA: 0x5818820
        public IAppleOrderInfo Apple => null;

        // PORTED_RVA: 0x5818828
        public IGoogleOrderInfo Google => null;

        // PORTED_RVA: 0x5818830
        // PORTED_RVA: 0x5818838
        public List<IPurchasedProductInfo> PurchasedProductInfo { get; set; }

        // PORTED_RVA: 0x5818840
        public string Receipt { get; }

        // PORTED_RVA: 0x5818848
        public string TransactionID { get; }

        // PORTED_RVA: 0x5818850
        public string HuaweiPurchaseSignature { get; }

        // PORTED_RVA: 0x5818858
        public string PurchaseToken { get; }

        // PORTED_RVA: 0x5818860
        public HuaweiOrderInfo(string receipt, string orderID, string huaweiPurchaseSignature, string purchaseToken = "")
        {
            Receipt = receipt;
            TransactionID = orderID;
            HuaweiPurchaseSignature = huaweiPurchaseSignature;
            PurchaseToken = purchaseToken;
        }
    }
}

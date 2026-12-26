// PORTED_CLASS: Assets.Core.Manager.Payments.Samsung.SamsungOrderInfo
using System.Collections.Generic;
using UnityEngine.Purchasing;

namespace Assets.Core.Manager.Payments.Samsung
{
    public class SamsungOrderInfo : IOrderInfo
    {
        // PORTED_RVA: 0x580d19c
        public IAppleOrderInfo Apple => null;

        // PORTED_RVA: 0x580d1a4
        public IGoogleOrderInfo Google => null;

        // PORTED_RVA: 0x580d1ac
        // PORTED_RVA: 0x580d1b4
        public List<IPurchasedProductInfo> PurchasedProductInfo { get; set; }

        // PORTED_RVA: 0x580d1bc
        public string Receipt { get; }

        // PORTED_RVA: 0x580d1c4
        public string TransactionID { get; }

        // PORTED_RVA: 0x580d1cc
        public string SamsungPurchaseSignature { get; }

        // PORTED_RVA: 0x580d1d4
        public SamsungOrderInfo(string receipt, string orderID, string samsungPurchaseSignature)
        {
            Receipt = receipt;
            TransactionID = orderID;
            SamsungPurchaseSignature = samsungPurchaseSignature;
        }
    }
}

// PORTED_CLASS: Assets.Core.Manager.Payments.Xiaomi.XiaomiOrderInfo
using System.Collections.Generic;
using UnityEngine.Purchasing;

namespace Assets.Core.Manager.Payments.Xiaomi
{
    public class XiaomiOrderInfo : IOrderInfo
    {
        // PORTED_RVA: 0x580c870
        public IAppleOrderInfo Apple => null;

        // PORTED_RVA: 0x580c878
        public IGoogleOrderInfo Google => null;

        // PORTED_RVA: 0x580c880
        // PORTED_RVA: 0x580c888
        public List<IPurchasedProductInfo> PurchasedProductInfo { get; set; }

        // PORTED_RVA: 0x580c890
        public string Receipt { get; }

        // PORTED_RVA: 0x580c898
        public string TransactionID { get; }

        // PORTED_RVA: 0x580c8a0
        public XiaomiOrderInfo(string receipt, string orderID)
        {
            Receipt = receipt;
            TransactionID = orderID;
        }
    }
}

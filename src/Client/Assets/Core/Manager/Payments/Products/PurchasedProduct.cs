// PORTED_CLASS: Assets.Core.Manager.Payments.Products.PurchasedProduct
using System.Collections.Generic;
using UnityEngine.Purchasing;

namespace Assets.Core.Manager.Payments.Products
{
    public abstract class PurchasedProduct : IPurchasedProduct
    {
        protected bool Consumed;

        // PORTED_RVA: 0x5817fd8
        public Order Order { get; }

        // PORTED_RVA: 0x5817fe0
        // PORTED_RVA: 0x5817fe8
        public string OrderId { get; protected set; }

        // PORTED_RVA: 0x5817ff0
        // PORTED_RVA: 0x5817ff8
        public string PurchaseToken { get; protected set; }

        // PORTED_RVA: 0x5818000
        // PORTED_RVA: 0x5818008
        public string ProductId { get; protected set; }

        // PORTED_RVA: 0x5818010
        // PORTED_RVA: 0x5818018
        public string Signature { get; protected set; }

        public abstract string RequestId { get; }

        // PORTED_RVA: 0x580cca4
        public PurchasedProduct(Order order)
        {
            Order = order;
        }

        public abstract Dictionary<string, string> GetParameters();

        public abstract Dictionary<string, string> GetAppsFlyerData(string shopActionId);

        // PORTED_RVA: 0x5818020
        public void Consume()
        {
            Consumed = true;
        }

        // PORTED_RVA: 0x581802c
        public bool IsConsumed()
        {
            return Consumed;
        }

        // PORTED_RVA: 0x5818034
        protected void Log(string text)
        {
        }

        // PORTED_RVA: 0x5818038
        protected void LogBigStringPartial(string text)
        {
        }

        // PORTED_RVA: 0x581803c
        protected void LogError(string text, bool logException)
        {
            if (logException)
            {
                CrashlyticsPaymentsLogsWriter.LogException(text);
                return;
            }
            CrashlyticsPaymentsLogsWriter.Log(text);
        }
    }
}

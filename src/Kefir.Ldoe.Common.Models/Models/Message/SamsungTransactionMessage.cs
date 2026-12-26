// PORTED_CLASS: Models.Message.SamsungTransactionMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class SamsungTransactionMessage : TransactionMessage
    {
        private readonly StringProperty _purchaseId = new StringProperty("purchase_id");

        // PORTED_RVA: 0x8b211e4
        public SamsungTransactionMessage(string purchaseId, string transaction)
            : base("samsung_transaction", transaction)
        {
            _purchaseId.Value = purchaseId;
            AddProperties();
        }

        // PORTED_RVA: 0x8b212d0
        private void AddProperties()
        {
            _data.AddProperty(_purchaseId);
        }
    }
}

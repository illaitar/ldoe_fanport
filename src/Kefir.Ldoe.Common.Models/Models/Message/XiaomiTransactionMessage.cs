// PORTED_CLASS: Models.Message.XiaomiTransactionMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class XiaomiTransactionMessage : TransactionMessage
    {
        private readonly StringProperty _productId = new StringProperty("product_id");
        private readonly StringProperty _purchaseToken = new StringProperty("token");

        // PORTED_RVA: 0x8b24ef0
        public XiaomiTransactionMessage(string productId, string purchaseToken, string transaction) : base("xiaomi_transaction", transaction)
        {
            _productId.Value = productId;
            _purchaseToken.Value = purchaseToken;
            AddProperties();
        }

        // PORTED_RVA: 0x8b2503c
        private void AddProperties()
        {
            _data.AddProperty(_productId);
            _data.AddProperty(_purchaseToken);
        }
    }
}

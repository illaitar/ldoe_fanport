// PORTED_CLASS: Models.Message.CatappultTransactionMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class CatappultTransactionMessage : TransactionMessage
    {
        private readonly StringProperty _payload = new StringProperty("payload");
        private readonly StringProperty _signature = new StringProperty("signature");

        // PORTED_RVA: 0x8b19278
        public CatappultTransactionMessage(string payload, string signature, string transaction)
            : base("catappult_transaction", transaction)
        {
            _payload.Value = payload;
            _signature.Value = signature;
            AddProperties();
        }

        // PORTED_RVA: 0x8b193c4
        private void AddProperties()
        {
            _data.AddProperty(_payload);
            _data.AddProperty(_signature);
        }
    }
}

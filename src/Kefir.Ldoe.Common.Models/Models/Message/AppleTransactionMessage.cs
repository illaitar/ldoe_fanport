// PORTED_CLASS: Models.Message.AppleTransactionMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class AppleTransactionMessage : TransactionMessage
    {
        private readonly ByteArrayProperty _payload = new ByteArrayProperty("payload");
        private readonly ByteArrayProperty _guid = new ByteArrayProperty("guid");

        // PORTED_RVA: 0x8b17f2c
        public AppleTransactionMessage(string transaction, byte[] payload, byte[] guid)
            : base("apple_transaction", transaction)
        {
            _payload.Value = payload;
            _guid.Value = guid;
            AddProperties();
        }

        // PORTED_RVA: 0x8b18078
        private void AddProperties()
        {
            _data.AddProperty(_payload);
            _data.AddProperty(_guid);
        }
    }
}

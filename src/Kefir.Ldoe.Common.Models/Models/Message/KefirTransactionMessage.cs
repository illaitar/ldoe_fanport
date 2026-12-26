// PORTED_CLASS: Models.Message.KefirTransactionMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class KefirTransactionMessage : TransactionMessage
    {
        private readonly ByteArrayProperty _payload = new ByteArrayProperty("payload");
        private readonly ByteArrayProperty _signature = new ByteArrayProperty("signature");

        // PORTED_RVA: 0x8b1ea48
        public KefirTransactionMessage(byte[] payload, byte[] signature, string transaction)
            : base("kefir_transaction", transaction)
        {
            _payload.Value = payload;
            _signature.Value = signature;
            AddProperties();
        }

        // PORTED_RVA: 0x8b1eb94
        private void AddProperties()
        {
            _data.AddProperty(_payload);
            _data.AddProperty(_signature);
        }
    }
}

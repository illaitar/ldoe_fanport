// PORTED_CLASS: Models.Message.GoogleV2TransactionMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class GoogleV2TransactionMessage : TransactionMessage
    {
        private readonly ByteArrayProperty _payload = new ByteArrayProperty("payload");
        private readonly ByteArrayProperty _signature = new ByteArrayProperty("signature");

        // PORTED_RVA: 0x8b1c7fc
        public GoogleV2TransactionMessage(byte[] payload, byte[] signature, string transaction)
            : base("google_v2_transaction", transaction)
        {
            _payload.Value = payload;
            _signature.Value = signature;
            AddProperties();
        }

        // PORTED_RVA: 0x8b1c948
        private void AddProperties()
        {
            _data.AddProperty(_payload);
            _data.AddProperty(_signature);
        }
    }
}

// PORTED_CLASS: Models.Message.HuaweiTransactionMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class HuaweiTransactionMessage : TransactionMessage
    {
        private readonly ByteArrayProperty _payload = new ByteArrayProperty("payload");
        private readonly ByteArrayProperty _signature = new ByteArrayProperty("signature");

        // PORTED_RVA: 0x8b1cc38
        public HuaweiTransactionMessage(byte[] payload, byte[] signature, string transaction)
            : base("huawei_transaction", transaction)
        {
            _payload.Value = payload;
            _signature.Value = signature;
            AddProperties();
        }

        // PORTED_RVA: 0x8b1cd84
        private void AddProperties()
        {
            _data.AddProperty(_payload);
            _data.AddProperty(_signature);
        }
    }
}

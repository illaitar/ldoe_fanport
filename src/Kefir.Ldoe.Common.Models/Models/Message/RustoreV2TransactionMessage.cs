// PORTED_CLASS: Models.Message.RustoreV2TransactionMessage

namespace Models.Message
{
    public class RustoreV2TransactionMessage : TransactionMessage
    {
        // PORTED_RVA: 0x8b2118c
        public RustoreV2TransactionMessage(string invoiceId)
            : base("rustore_v2_transaction", invoiceId)
        {
        }
    }
}

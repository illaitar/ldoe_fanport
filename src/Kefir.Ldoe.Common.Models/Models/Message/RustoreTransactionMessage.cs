// PORTED_CLASS: Models.Message.RustoreTransactionMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class RustoreTransactionMessage : TransactionMessage
    {
        private readonly StringProperty _token = new StringProperty("token");

        // PORTED_RVA: 0x8b21028
        public RustoreTransactionMessage(string token, string transaction)
            : base("rustore_transaction", transaction)
        {
            _token.Value = token;
            AddProperties();
        }

        // PORTED_RVA: 0x8b21114
        private void AddProperties()
        {
            _data.AddProperty(_token);
        }
    }
}

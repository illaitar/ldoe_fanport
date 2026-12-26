// PORTED_CLASS: Models.Message.AppBazarTransactionMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class AppBazarTransactionMessage : TransactionMessage
    {
        private readonly StringProperty _token = new StringProperty("token");
        private readonly StringProperty _transactionId = new StringProperty("transaction_id");

        // PORTED_RVA: 0x8b17b00
        public AppBazarTransactionMessage(string token, string transaction)
            : base("appbazar_transaction", transaction)
        {
            _token.Value = token;
            _transactionId.Value = transaction;
            AddProperties();
        }

        // PORTED_RVA: 0x8b17d20
        private void AddProperties()
        {
            _data.AddProperty(_token);
            _data.AddProperty(_transactionId);
        }
    }
}

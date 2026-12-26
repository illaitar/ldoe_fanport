// PORTED_CLASS: Models.Message.TransactionMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public abstract class TransactionMessage : global::Framework.Legacy.Core.Message.Message
    {
        protected readonly StringProperty _transaction = new StringProperty("transaction");

        // PORTED_RVA: 0x8b17c48
        protected TransactionMessage(string type, string transaction) : base(type)
        {
            _transaction.Value = transaction;
            AddProperties();
        }

        // PORTED_RVA: 0x8b23cac
        private void AddProperties()
        {
            _data.AddProperty(_transaction);
        }
    }
}

// PORTED_CLASS: Models.Message.TestTransactionMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class TestTransactionMessage : TransactionMessage
    {
        private readonly StringProperty _product = new StringProperty("product");
        private readonly BoolProperty _isValid = new BoolProperty("is_valid", false);

        // PORTED_RVA: 0x8b23a68
        public TestTransactionMessage(string transaction, string product, bool isValid) : base("test_transaction", transaction)
        {
            _product.Value = product;
            _isValid.Value = isValid;
            AddProperties();
        }

        // PORTED_RVA: 0x8b23be8
        private void AddProperties()
        {
            _data.AddProperty(_product);
            _data.AddProperty(_isValid);
        }
    }
}

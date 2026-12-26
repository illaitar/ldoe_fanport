// PORTED_CLASS: Assets.Core.Manager.IAPManagers.OPS.OpsOrderScheme
namespace Assets.Core.Manager.IAPManagers.OPS
{
    public class OpsOrderScheme
    {
        public readonly string ProductId;
        public readonly string Receipt;
        public readonly string Signature;
        public readonly string TransactionId;
        public readonly string Provider;
        public readonly string ProviderOrderId;

        // PORTED_RVA: 0x58614c4
        public OpsOrderScheme(string productId, string receipt, string signature, string transactionId, string provider, string providerOrderId)
        {
            ProductId = productId;
            Receipt = receipt;
            Signature = signature;
            TransactionId = transactionId;
            Provider = provider;
            ProviderOrderId = providerOrderId;
        }

        // PORTED_RVA: 0x5861568
        public int GetTransactionIdAsInt()
        {
            int.TryParse(TransactionId, out int result);
            return result;
        }

        // PORTED_RVA: 0x586158c
        public override string ToString()
        {
            return $"ProductId: '{ProductId}', Signature: '{Signature}', TransactionId: '{TransactionId}', Provider: '{Provider}', ProviderOrderId: '{ProviderOrderId}', Receipt: '{Receipt}'";
        }
    }
}

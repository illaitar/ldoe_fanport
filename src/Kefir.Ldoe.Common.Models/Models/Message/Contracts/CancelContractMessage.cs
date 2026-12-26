// PORTED_CLASS: Models.Message.Contracts.CancelContractMessage
using Framework.Legacy.Core.Property;

namespace Models.Message.Contracts
{
    public class CancelContractMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _contract = new StringProperty("contract");

        // PORTED_RVA: 0x8b2863c
        public CancelContractMessage(string contract)
            : base("cancel_contract")
        {
            AddProperties();
            _contract.Value = contract;
        }

        // PORTED_RVA: 0x8b28724
        private void AddProperties()
        {
            _data.AddProperty(_contract);
        }
    }
}

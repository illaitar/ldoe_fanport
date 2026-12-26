// PORTED_CLASS: Models.Message.Contracts.StartContractMessage
using Framework.Legacy.Core.Property;

namespace Models.Message.Contracts
{
    public class StartContractMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _contract = new StringProperty("contract");

        // PORTED_RVA: 0x8b288fc
        public StartContractMessage(string contract)
            : base("start_contract")
        {
            AddProperties();
            _contract.Value = contract;
        }

        // PORTED_RVA: 0x8b289e4
        private void AddProperties()
        {
            _data.AddProperty(_contract);
        }
    }
}

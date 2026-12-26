// PORTED_CLASS: Models.Message.Contracts.FinishContractMessage
using Framework.Legacy.Core.Property;

namespace Models.Message.Contracts
{
    public class FinishContractMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _contract = new StringProperty("contract");

        // PORTED_RVA: 0x8b2879c
        public FinishContractMessage(string contract)
            : base("finish_contract")
        {
            AddProperties();
            _contract.Value = contract;
        }

        // PORTED_RVA: 0x8b28884
        private void AddProperties()
        {
            _data.AddProperty(_contract);
        }
    }
}

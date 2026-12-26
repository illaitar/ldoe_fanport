// PORTED_CLASS: Models.Message.GetResourceWithExpiringLimitMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class GetResourceWithExpiringLimitMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly IntProperty _amount = new IntProperty("amount", 0);
        private readonly StringProperty _pairId = new StringProperty("pair_id");
        private readonly StringProperty _source = new StringProperty("source");
        private readonly StringProperty _sourceSpecific = new StringProperty("source_specific");

        // PORTED_RVA: 0x8b1bec4
        public GetResourceWithExpiringLimitMessage(int amount, string pairId, string source = "other", string sourceSpecific = "")
            : base("get_resource_with_expiring_limit")
        {
            AddProperties();
            _amount.Value = amount;
            _pairId.Value = pairId;
            _source.Value = source;
            _sourceSpecific.Value = sourceSpecific;
        }

        // PORTED_RVA: 0x8b1c0f0
        private void AddProperties()
        {
            _data.AddProperty(_amount);
            _data.AddProperty(_pairId);
            _data.AddProperty(_source);
            _data.AddProperty(_sourceSpecific);
        }
    }
}

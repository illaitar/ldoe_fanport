// PORTED_CLASS: Models.Message.GetResourceCausedByLimitMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class GetResourceCausedByLimitMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly IntProperty _amount = new IntProperty("amount", 0);
        private readonly StringProperty _resourcePairId = new StringProperty("pair_id");
        private readonly StringProperty _source = new StringProperty("source");
        private readonly StringProperty _sourceSpecific = new StringProperty("source_specific");

        // PORTED_RVA: 0x8b1bb5c
        public GetResourceCausedByLimitMessage(int amount, string resourcePairId, string source = "other", string sourceSpecific = "")
            : base("get_resource_caused_by_limit")
        {
            AddProperties();
            _amount.Value = amount;
            _resourcePairId.Value = resourcePairId;
            _source.Value = source;
            _sourceSpecific.Value = sourceSpecific;
        }

        // PORTED_RVA: 0x8b1bd88
        private void AddProperties()
        {
            _data.AddProperty(_amount);
            _data.AddProperty(_resourcePairId);
            _data.AddProperty(_source);
            _data.AddProperty(_sourceSpecific);
        }
    }
}

// PORTED_CLASS: Models.Message.RemovePurchaseIntentMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class RemovePurchaseIntentMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _storeProviderId = new StringProperty("store_provider_id");
        private readonly StringProperty _storeProductId = new StringProperty("store_product_id");
        private readonly StringProperty _intentId = new StringProperty("intent_id");

        // PORTED_RVA: 0x8b20854
        public RemovePurchaseIntentMessage(string storeProviderId, string storeProductId, string intentId)
            : base("remove_purchase_intent")
        {
            _storeProviderId.Value = storeProviderId;
            _storeProductId.Value = storeProductId;
            _intentId.Value = intentId;
            AddProperties();
        }

        // PORTED_RVA: 0x8b209fc
        private void AddProperties()
        {
            _data.AddProperty(_storeProviderId);
            _data.AddProperty(_storeProductId);
            _data.AddProperty(_intentId);
        }
    }
}

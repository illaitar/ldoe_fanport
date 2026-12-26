// PORTED_CLASS: Models.Message.AddPurchaseIntentMessage
using System.Collections.Generic;
using Framework.Legacy.Core.Property;
using Models.Extensions;

namespace Models.Message
{
    public class AddPurchaseIntentMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _storeProvider = new StringProperty("store_provider");
        private readonly StringProperty _offerId = new StringProperty("offer_id");
        private readonly StringProperty _buildingId = new StringProperty("building_id");
        private readonly ValueProperty _payloadProperty = new ValueProperty("payload");

        // PORTED_RVA: 0x8b17410
        public AddPurchaseIntentMessage(string offerId, string storeProviderId, IDictionary<string, string> payload)
            : base("add_purchase_intent")
        {
            _offerId.Value = offerId;
            _storeProvider.Value = storeProviderId;
            _payloadProperty.Value = payload.ConvertToIValue();
            AddProperties();
        }

        // PORTED_RVA: 0x8b1762c
        private void AddProperties()
        {
            _data.AddProperty(_offerId);
            _data.AddProperty(_storeProvider);
            _data.AddProperty(_buildingId);
            _data.AddProperty(_payloadProperty);
        }
    }
}
